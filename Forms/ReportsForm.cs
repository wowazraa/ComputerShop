using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ClosedXML.Excel;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class ReportsForm : Form
    {
        private ComboBox reportCombo;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private DateTimePicker startDatePicker;
        private DateTimePicker endDatePicker;
        private ComboBox statusCombo;
        private NumericUpDown stockUpDown;
        private DataGridView grid;
        private DataTable currentTable;
        private string currentTitle;

        public ReportsForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Reports", 1100, 700);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;

            int y = 16;
            reportCombo = UiHelper.AddList(leftPanel, "Report", ref y,
                "Customer Search", "Sales", "Service", "Low Stock", "Sales Summary");
            firstNameTextBox = UiHelper.AddText(leftPanel, "First name", 50, ref y);
            lastNameTextBox = UiHelper.AddText(leftPanel, "Last name", 50, ref y);
            startDatePicker = UiHelper.AddDate(leftPanel, "Start date", ref y);
            endDatePicker = UiHelper.AddDate(leftPanel, "End date", ref y);
            statusCombo = UiHelper.AddList(leftPanel, "Status", ref y,
                "All", "Waiting", "In Progress", "Completed", "Delivered");
            stockUpDown = UiHelper.AddNumber(leftPanel, "Stock limit", 0, 1000000, 0, ref y);

            startDatePicker.Value = new DateTime(DateTime.Today.Year, 1, 1);
            endDatePicker.Value = DateTime.Today;
            stockUpDown.Value = 5;

            Button showButton = UiHelper.AddButton(leftPanel, "Show", 16, y, ShowButton_Click);
            y += 44;
            Button exportButton = UiHelper.CreateButton("Export to Excel");
            exportButton.Width = 312;
            exportButton.Location = new Point(16, y);
            exportButton.Click += ExportButton_Click;
            leftPanel.Controls.Add(exportButton);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);

            grid = UiHelper.CreateGrid();
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
        }

        private void ShowButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Read"))
                return;

            try
            {
                string report = reportCombo.SelectedItem.ToString();
                DataTable table = LoadReport(report);
                grid.DataSource = table;
                currentTable = table;
                currentTitle = report;
            }
            catch (Exception ex)
            {
                currentTable = null;
                currentTitle = "";
                UiHelper.ShowError(ex);
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Read"))
                return;

            if (currentTable == null)
            {
                UiHelper.ShowWarning("Show a report first.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            dialog.FileName = currentTitle + ".xlsx";
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet sheet = workbook.Worksheets.Add("Report");
                    for (int c = 0; c < currentTable.Columns.Count; c++)
                        sheet.Cell(1, c + 1).Value = currentTable.Columns[c].ColumnName;

                    for (int r = 0; r < currentTable.Rows.Count; r++)
                    {
                        for (int c = 0; c < currentTable.Columns.Count; c++)
                        {
                            object value = currentTable.Rows[r][c];
                            if (value == null || value == DBNull.Value)
                                sheet.Cell(r + 2, c + 1).Value = "";
                            else
                                sheet.Cell(r + 2, c + 1).Value = value.ToString();
                        }
                    }

                    workbook.SaveAs(dialog.FileName);
                }

                UiHelper.ShowInfo("Excel file saved.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private DataTable LoadReport(string report)
        {
            if (report == "Customer Search")
            {
                return Db.GetTable(
                    "EXEC dbo.sp_SearchCustomers @FirstName, @LastName",
                    NameParameter("@FirstName", firstNameTextBox.Text),
                    NameParameter("@LastName", lastNameTextBox.Text));
            }

            if (report == "Sales")
            {
                return Db.GetTable(
                    "EXEC dbo.sp_SalesReport @StartDate, @EndDate, @FirstName, @LastName",
                    DateParameter("@StartDate", startDatePicker.Value),
                    DateParameter("@EndDate", endDatePicker.Value),
                    NameParameter("@FirstName", firstNameTextBox.Text),
                    NameParameter("@LastName", lastNameTextBox.Text));
            }

            if (report == "Service")
            {
                return Db.GetTable(
                    "SELECT s.ServiceID AS [Service No], s.ReceivedDate AS [Received], " +
                    "c.FirstName + N' ' + c.LastName AS [Customer], s.DeviceName AS [Device], " +
                    "s.Status, s.ServiceFee AS [Fee], s.DeliveryDate AS [Delivery] " +
                    "FROM dbo.ServiceRecords s " +
                    "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                    "WHERE (@Status IS NULL OR s.Status = @Status) " +
                    "AND (@FirstName IS NULL OR c.FirstName LIKE @FirstName + N'%') " +
                    "AND (@LastName IS NULL OR c.LastName LIKE @LastName + N'%') " +
                    "ORDER BY s.ReceivedDate DESC",
                    StatusParameter(),
                    NameParameter("@FirstName", firstNameTextBox.Text),
                    NameParameter("@LastName", lastNameTextBox.Text));
            }

            if (report == "Low Stock")
            {
                SqlParameter limitParameter = new SqlParameter("@StockLimit", SqlDbType.Int);
                limitParameter.Value = Convert.ToInt32(stockUpDown.Value);
                return Db.GetTable(
                    "SELECT ProductID AS [No], ProductName AS [Product], Brand, Category, " +
                    "Stock, UnitPrice AS [Unit Price] FROM dbo.Products " +
                    "WHERE Stock <= @StockLimit ORDER BY Stock, ProductName",
                    limitParameter);
            }

            return Db.GetTable(
                "SELECT p.Brand + N' ' + p.ProductName AS [Product], " +
                "COUNT(*) AS [Sales], SUM(s.Quantity) AS [Quantity], " +
                "SUM(s.Quantity * s.UnitPrice) AS [Total] " +
                "FROM dbo.Sales s JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "WHERE CAST(s.SaleDate AS DATE) >= @StartDate AND CAST(s.SaleDate AS DATE) <= @EndDate " +
                "GROUP BY p.Brand, p.ProductName " +
                "ORDER BY SUM(s.Quantity * s.UnitPrice) DESC",
                DateParameter("@StartDate", startDatePicker.Value),
                DateParameter("@EndDate", endDatePicker.Value));
        }

        private SqlParameter NameParameter(string name, string text)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.NVarChar, 50);
            string value = text.Trim();
            parameter.Value = value == "" ? (object)DBNull.Value : value;
            return parameter;
        }

        private SqlParameter DateParameter(string name, DateTime value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Date);
            parameter.Value = value.Date;
            return parameter;
        }

        private SqlParameter StatusParameter()
        {
            SqlParameter parameter = new SqlParameter("@Status", SqlDbType.NVarChar, 20);
            if (statusCombo.SelectedIndex <= 0)
                parameter.Value = DBNull.Value;
            else
                parameter.Value = statusCombo.SelectedItem.ToString();
            return parameter;
        }
    }
}

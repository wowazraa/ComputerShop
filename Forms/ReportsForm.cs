using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class ReportsForm : Form
    {
        private ComboBox reportCombo;
        private Label firstNameLabel;
        private TextBox firstNameTextBox;
        private Label lastNameLabel;
        private TextBox lastNameTextBox;
        private Label startLabel;
        private DateTimePicker startDatePicker;
        private Label endLabel;
        private DateTimePicker endDatePicker;
        private Label statusLabel;
        private ComboBox statusCombo;
        private Label stockLabel;
        private NumericUpDown stockUpDown;
        private Button showButton;
        private Button clearButton;
        private Button exportButton;
        private DataGridView grid;
        private DataTable currentTable;
        private string currentTitle;
        private bool loading;

        public ReportsForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Reports", 1100, 680);
            this.MinimumSize = new Size(900, 520);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;
            leftPanel.AutoScroll = true;
            leftPanel.BackColor = UiHelper.PageBack;

            Label reportLabel = UiHelper.CreateLabel("Report");
            reportLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(reportLabel);

            reportCombo = new ComboBox();
            reportCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            reportCombo.Location = new Point(16, 38);
            reportCombo.Width = 330;
            reportCombo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            reportCombo.Items.Add("Customer Search");
            reportCombo.Items.Add("Sales");
            reportCombo.Items.Add("Service");
            reportCombo.Items.Add("Low Stock");
            reportCombo.Items.Add("Sales Summary");
            reportCombo.SelectedIndex = 0;
            leftPanel.Controls.Add(reportCombo);

            firstNameLabel = UiHelper.CreateLabel("First name");
            firstNameTextBox = CreateTextBox(50);
            lastNameLabel = UiHelper.CreateLabel("Last name");
            lastNameTextBox = CreateTextBox(50);
            startLabel = UiHelper.CreateLabel("Start date");
            startDatePicker = CreateDatePicker();
            endLabel = UiHelper.CreateLabel("End date");
            endDatePicker = CreateDatePicker();
            statusLabel = UiHelper.CreateLabel("Status");
            statusCombo = CreateStatusCombo();
            stockLabel = UiHelper.CreateLabel("Stock limit");
            stockUpDown = CreateStockBox();

            leftPanel.Controls.Add(firstNameLabel);
            leftPanel.Controls.Add(firstNameTextBox);
            leftPanel.Controls.Add(lastNameLabel);
            leftPanel.Controls.Add(lastNameTextBox);
            leftPanel.Controls.Add(startLabel);
            leftPanel.Controls.Add(startDatePicker);
            leftPanel.Controls.Add(endLabel);
            leftPanel.Controls.Add(endDatePicker);
            leftPanel.Controls.Add(statusLabel);
            leftPanel.Controls.Add(statusCombo);
            leftPanel.Controls.Add(stockLabel);
            leftPanel.Controls.Add(stockUpDown);

            showButton = UiHelper.CreateButton("Show");
            showButton.Width = 150;
            showButton.Click += ShowButton_Click;
            clearButton = UiHelper.CreateButton("Clear");
            clearButton.Width = 150;
            clearButton.Click += ClearButton_Click;
            exportButton = UiHelper.CreateButton("Export to Excel");
            exportButton.Width = 312;
            exportButton.Click += ExportButton_Click;
            leftPanel.Controls.Add(showButton);
            leftPanel.Controls.Add(clearButton);
            leftPanel.Controls.Add(exportButton);

            loading = true;
            startDatePicker.Value = YearStart();
            endDatePicker.Value = DateTime.Today;
            stockUpDown.Value = 5;
            ArrangeFilters();
            loading = false;

            reportCombo.SelectedIndexChanged += ReportCombo_SelectedIndexChanged;
            firstNameTextBox.TextChanged += FilterChanged;
            lastNameTextBox.TextChanged += FilterChanged;
            startDatePicker.ValueChanged += FilterChanged;
            endDatePicker.ValueChanged += FilterChanged;
            statusCombo.SelectedIndexChanged += FilterChanged;
            stockUpDown.ValueChanged += FilterChanged;

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);
            rightPanel.BackColor = UiHelper.PageBack;

            grid = UiHelper.CreateGrid();
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(UiHelper.CreateTitleBar("Reports"));
            this.Load += ReportsForm_Load;
        }

        private TextBox CreateTextBox(int maxLength)
        {
            TextBox box = new TextBox();
            box.Width = 330;
            box.MaxLength = maxLength;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            return box;
        }

        private DateTimePicker CreateDatePicker()
        {
            DateTimePicker picker = new DateTimePicker();
            picker.Width = 330;
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd";
            picker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            return picker;
        }

        private ComboBox CreateStatusCombo()
        {
            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Width = 330;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            box.Items.Add("All");
            box.Items.Add("Waiting");
            box.Items.Add("In Progress");
            box.Items.Add("Completed");
            box.Items.Add("Delivered");
            box.SelectedIndex = 0;
            return box;
        }

        private NumericUpDown CreateStockBox()
        {
            NumericUpDown box = new NumericUpDown();
            box.Width = 330;
            box.Minimum = 0;
            box.Maximum = 1000000;
            box.DecimalPlaces = 0;
            box.Value = 5;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            return box;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ReportCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ArrangeFilters();
            ClearResults();
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ClearResults();
        }

        private void ArrangeFilters()
        {
            string report = SelectedReport();
            bool names = report == "Customer Search" || report == "Sales" || report == "Service";
            bool dates = report == "Sales" || report == "Sales Summary";
            bool status = report == "Service";
            bool stock = report == "Low Stock";

            firstNameLabel.Visible = names;
            firstNameTextBox.Visible = names;
            lastNameLabel.Visible = names;
            lastNameTextBox.Visible = names;
            startLabel.Visible = dates;
            startDatePicker.Visible = dates;
            endLabel.Visible = dates;
            endDatePicker.Visible = dates;
            statusLabel.Visible = status;
            statusCombo.Visible = status;
            stockLabel.Visible = stock;
            stockUpDown.Visible = stock;

            int y = 96;
            if (names)
            {
                Place(firstNameLabel, firstNameTextBox, ref y);
                Place(lastNameLabel, lastNameTextBox, ref y);
            }
            if (dates)
            {
                Place(startLabel, startDatePicker, ref y);
                Place(endLabel, endDatePicker, ref y);
            }
            if (status)
                Place(statusLabel, statusCombo, ref y);
            if (stock)
                Place(stockLabel, stockUpDown, ref y);

            y += 8;
            showButton.Location = new Point(16, y);
            clearButton.Location = new Point(178, y);
            y += 44;
            exportButton.Location = new Point(16, y);
        }

        private void Place(Label label, Control input, ref int y)
        {
            label.Location = new Point(16, y);
            y += 22;
            input.Location = new Point(16, y);
            y += 36;
        }

        private void ShowButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            string report = SelectedReport();
            if (report == "")
            {
                UiHelper.ShowWarning("Select a report.");
                return;
            }

            if (UsesDates(report) && startDatePicker.Value.Date > endDatePicker.Value.Date)
            {
                ClearResults();
                UiHelper.ShowWarning("The start date is after the end date.");
                return;
            }

            try
            {
                DataTable table = LoadReport(report);
                grid.DataSource = table;
                grid.ClearSelection();
                if (grid.Rows.Count > 0)
                    grid.CurrentCell = null;

                if (table.Rows.Count == 0)
                {
                    currentTable = null;
                    currentTitle = "";
                    UiHelper.ShowWarning("No records found.");
                    return;
                }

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

        private void ClearButton_Click(object sender, EventArgs e)
        {
            loading = true;
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            startDatePicker.Value = YearStart();
            endDatePicker.Value = DateTime.Today;
            statusCombo.SelectedIndex = 0;
            stockUpDown.Value = 5;
            loading = false;
            ClearResults();
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (currentTable == null || currentTable.Rows.Count == 0)
            {
                UiHelper.ShowWarning("Show a report first.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            dialog.FileName = currentTitle + ".xlsx";
            dialog.Title = "Export to Excel";
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                ExportToExcel(currentTable, currentTitle, dialog.FileName);
                UiHelper.ShowInfo("Excel file saved.");
            }
            catch (Exception ex)
            {
                if (IsFileLocked(ex))
                    UiHelper.ShowWarning("The file is open in Excel. Close it and try again.");
                else
                    UiHelper.ShowError(ex);
            }
        }

        private void ExportToExcel(DataTable table, string title, string path)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet sheet = workbook.Worksheets.Add(title);
                int columnCount = table.Columns.Count;
                sheet.Range(1, 1, 1, columnCount).Merge();
                sheet.Cell(1, 1).Value = title;
                sheet.Cell(1, 1).Style.Font.Bold = true;
                sheet.Cell(1, 1).Style.Font.FontSize = 16;

                sheet.Range(2, 1, 2, columnCount).Merge();
                sheet.Cell(2, 1).Value = "Report date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                int headerRow = 4;
                for (int c = 0; c < columnCount; c++)
                {
                    IXLCell header = sheet.Cell(headerRow, c + 1);
                    header.Value = table.Columns[c].ColumnName;
                    header.Style.Font.Bold = true;
                }

                DataView view = table.DefaultView;
                for (int r = 0; r < view.Count; r++)
                {
                    DataRowView row = view[r];
                    for (int c = 0; c < columnCount; c++)
                        SetCellValue(sheet.Cell(headerRow + 1 + r, c + 1), row[c]);
                }

                sheet.Columns(1, columnCount).AdjustToContents();
                workbook.SaveAs(path);
            }
        }

        private void SetCellValue(IXLCell cell, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                cell.Value = "";
                return;
            }

            if (value is DateTime)
            {
                cell.Value = (DateTime)value;
                cell.Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
                return;
            }

            if (value is decimal)
            {
                cell.Value = (decimal)value;
                cell.Style.NumberFormat.Format = "#,##0.00";
                return;
            }

            if (value is int)
            {
                cell.Value = (int)value;
                return;
            }

            if (value is double)
            {
                cell.Value = (double)value;
                return;
            }

            if (value is bool)
            {
                cell.Value = (bool)value;
                return;
            }

            cell.Value = value.ToString();
        }

        private DataTable LoadReport(string report)
        {
            if (report == "Customer Search")
                return LoadCustomerSearch();
            if (report == "Sales")
                return LoadSales();
            if (report == "Service")
                return LoadService();
            if (report == "Low Stock")
                return LoadLowStock();
            if (report == "Sales Summary")
                return LoadSalesSummary();
            return new DataTable();
        }

        private DataTable LoadCustomerSearch()
        {
            return Db.GetTable(
                "EXEC dbo.sp_SearchCustomers @FirstName, @LastName",
                NameParameter("@FirstName", firstNameTextBox.Text),
                NameParameter("@LastName", lastNameTextBox.Text));
        }

        private DataTable LoadSales()
        {
            return Db.GetTable(
                "EXEC dbo.sp_SalesReport @StartDate, @EndDate, @FirstName, @LastName",
                DateParameter("@StartDate", startDatePicker.Value),
                DateParameter("@EndDate", endDatePicker.Value),
                NameParameter("@FirstName", firstNameTextBox.Text),
                NameParameter("@LastName", lastNameTextBox.Text));
        }

        private DataTable LoadService()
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

        private DataTable LoadLowStock()
        {
            SqlParameter limitParameter = new SqlParameter("@StockLimit", SqlDbType.Int);
            limitParameter.Value = Convert.ToInt32(stockUpDown.Value);
            return Db.GetTable(
                "SELECT ProductID AS [No], ProductName AS [Product], Brand, Category, " +
                "Stock, UnitPrice AS [Unit Price] " +
                "FROM dbo.Products " +
                "WHERE IsActive = 1 AND Stock <= @StockLimit " +
                "ORDER BY Stock, ProductName",
                limitParameter);
        }

        private DataTable LoadSalesSummary()
        {
            return Db.GetTable(
                "SELECT p.Brand + N' ' + p.ProductName AS [Product], " +
                "COUNT(*) AS [Sales], SUM(s.Quantity) AS [Quantity], " +
                "SUM(s.Quantity * s.UnitPrice) AS [Total] " +
                "FROM dbo.Sales s " +
                "JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "WHERE CAST(s.SaleDate AS DATE) >= @StartDate " +
                "AND CAST(s.SaleDate AS DATE) <= @EndDate " +
                "GROUP BY p.Brand, p.ProductName " +
                "ORDER BY SUM(s.Quantity * s.UnitPrice) DESC",
                DateParameter("@StartDate", startDatePicker.Value),
                DateParameter("@EndDate", endDatePicker.Value));
        }

        private SqlParameter NameParameter(string name, string text)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.NVarChar, 50);
            string value = text.Trim();
            if (value == "")
                parameter.Value = DBNull.Value;
            else
                parameter.Value = value;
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
            if (statusCombo.SelectedIndex <= 0 || statusCombo.SelectedItem == null)
                parameter.Value = DBNull.Value;
            else
                parameter.Value = statusCombo.SelectedItem.ToString();
            return parameter;
        }

        private void ClearResults()
        {
            currentTable = null;
            currentTitle = "";
            grid.DataSource = null;
        }

        private string SelectedReport()
        {
            if (reportCombo.SelectedItem == null)
                return "";
            return reportCombo.SelectedItem.ToString();
        }

        private bool UsesDates(string report)
        {
            return report == "Sales" || report == "Sales Summary";
        }

        private DateTime YearStart()
        {
            return new DateTime(DateTime.Today.Year, 1, 1);
        }

        private bool IsFileLocked(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                if (current is IOException || current is UnauthorizedAccessException)
                    return true;
                current = current.InnerException;
            }
            return false;
        }
    }
}

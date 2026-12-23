using System;
using System.Data;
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

            Label reportLabel = new Label();
            reportLabel.Text = "Report";
            reportLabel.AutoSize = true;
            reportLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(reportLabel);

            reportCombo = new ComboBox();
            reportCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            reportCombo.Location = new Point(16, 38);
            reportCombo.Width = 320;
            reportCombo.Items.Add("Customer Search");
            reportCombo.Items.Add("Sales");
            reportCombo.Items.Add("Service");
            reportCombo.Items.Add("Low Stock");
            reportCombo.Items.Add("Sales Summary");
            reportCombo.SelectedIndex = 0;
            leftPanel.Controls.Add(reportCombo);

            Label firstNameLabel = new Label();
            firstNameLabel.Text = "First name";
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(firstNameLabel);

            firstNameTextBox = new TextBox();
            firstNameTextBox.Location = new Point(16, 92);
            firstNameTextBox.Width = 320;
            firstNameTextBox.MaxLength = 50;
            leftPanel.Controls.Add(firstNameTextBox);

            Label lastNameLabel = new Label();
            lastNameLabel.Text = "Last name";
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(lastNameLabel);

            lastNameTextBox = new TextBox();
            lastNameTextBox.Location = new Point(16, 146);
            lastNameTextBox.Width = 320;
            lastNameTextBox.MaxLength = 50;
            leftPanel.Controls.Add(lastNameTextBox);

            Label startLabel = new Label();
            startLabel.Text = "Start date";
            startLabel.AutoSize = true;
            startLabel.Location = new Point(16, 178);
            leftPanel.Controls.Add(startLabel);

            startDatePicker = new DateTimePicker();
            startDatePicker.Location = new Point(16, 200);
            startDatePicker.Width = 320;
            startDatePicker.Format = DateTimePickerFormat.Custom;
            startDatePicker.CustomFormat = "yyyy-MM-dd";
            startDatePicker.Value = new DateTime(DateTime.Today.Year, 1, 1);
            leftPanel.Controls.Add(startDatePicker);

            Label endLabel = new Label();
            endLabel.Text = "End date";
            endLabel.AutoSize = true;
            endLabel.Location = new Point(16, 232);
            leftPanel.Controls.Add(endLabel);

            endDatePicker = new DateTimePicker();
            endDatePicker.Location = new Point(16, 254);
            endDatePicker.Width = 320;
            endDatePicker.Format = DateTimePickerFormat.Custom;
            endDatePicker.CustomFormat = "yyyy-MM-dd";
            endDatePicker.Value = DateTime.Today;
            leftPanel.Controls.Add(endDatePicker);

            Label statusLabel = new Label();
            statusLabel.Text = "Status";
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(16, 286);
            leftPanel.Controls.Add(statusLabel);

            statusCombo = new ComboBox();
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Location = new Point(16, 308);
            statusCombo.Width = 320;
            statusCombo.Items.Add("All");
            statusCombo.Items.Add("Waiting");
            statusCombo.Items.Add("In Progress");
            statusCombo.Items.Add("Completed");
            statusCombo.Items.Add("Delivered");
            statusCombo.SelectedIndex = 0;
            leftPanel.Controls.Add(statusCombo);

            Label stockLabel = new Label();
            stockLabel.Text = "Stock limit";
            stockLabel.AutoSize = true;
            stockLabel.Location = new Point(16, 340);
            leftPanel.Controls.Add(stockLabel);

            stockUpDown = new NumericUpDown();
            stockUpDown.Location = new Point(16, 362);
            stockUpDown.Width = 320;
            stockUpDown.Minimum = 0;
            stockUpDown.Maximum = 1000000;
            stockUpDown.Value = 5;
            leftPanel.Controls.Add(stockUpDown);

            Button showButton = new Button();
            showButton.Text = "Show";
            showButton.Location = new Point(16, 408);
            showButton.Size = new Size(150, 32);
            showButton.Click += ShowButton_Click;
            leftPanel.Controls.Add(showButton);

            Button exportButton = new Button();
            exportButton.Text = "Export to Excel";
            exportButton.Location = new Point(16, 452);
            exportButton.Size = new Size(312, 32);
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
                if ((report == "Sales" || report == "Sales Summary")
                    && startDatePicker.Value.Date > endDatePicker.Value.Date)
                {
                    UiHelper.ShowWarning("Start date cannot be after end date.");
                    return;
                }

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
            object firstName = EmptyToNull(firstNameTextBox.Text);
            object lastName = EmptyToNull(lastNameTextBox.Text);

            if (report == "Customer Search")
            {
                return Db.GetTable(
                    "EXEC dbo.sp_SearchCustomers @FirstName, @LastName",
                    Db.P("@FirstName", firstName),
                    Db.P("@LastName", lastName));
            }

            if (report == "Sales")
            {
                return Db.GetTable(
                    "EXEC dbo.sp_SalesReport @StartDate, @EndDate, @FirstName, @LastName",
                    Db.P("@StartDate", startDatePicker.Value.Date),
                    Db.P("@EndDate", endDatePicker.Value.Date),
                    Db.P("@FirstName", firstName),
                    Db.P("@LastName", lastName));
            }

            if (report == "Service")
            {
                object status = DBNull.Value;
                if (statusCombo.SelectedIndex > 0)
                    status = statusCombo.SelectedItem.ToString();

                return Db.GetTable(
                    "SELECT s.ServiceID AS [Service No], s.ReceivedDate AS [Received], " +
                    "c.FirstName + N' ' + c.LastName AS [Customer], s.DeviceName AS [Device], " +
                    "s.Status, s.ServiceFee AS [Fee], s.DeliveryDate AS [Delivery] " +
                    "FROM dbo.ServiceRecords s " +
                    "INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                    "WHERE (@Status IS NULL OR s.Status = @Status) " +
                    "AND (@FirstName IS NULL OR c.FirstName LIKE @FirstName + N'%') " +
                    "AND (@LastName IS NULL OR c.LastName LIKE @LastName + N'%') " +
                    "ORDER BY s.ReceivedDate DESC",
                    Db.P("@Status", status),
                    Db.P("@FirstName", firstName),
                    Db.P("@LastName", lastName));
            }

            if (report == "Low Stock")
            {
                return Db.GetTable(
                    "SELECT ProductID AS [No], ProductName AS [Product], Brand, Category, " +
                    "Stock, UnitPrice AS [Unit Price] FROM dbo.Products " +
                    "WHERE Stock <= @StockLimit ORDER BY Stock, ProductName",
                    Db.P("@StockLimit", Convert.ToInt32(stockUpDown.Value)));
            }

            return Db.GetTable(
                "SELECT p.Brand + N' ' + p.ProductName AS [Product], " +
                "COUNT(*) AS [Sales], SUM(s.Quantity) AS [Quantity], " +
                "SUM(s.Quantity * s.UnitPrice) AS [Total] " +
                "FROM dbo.Sales s INNER JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "WHERE CAST(s.SaleDate AS DATE) >= @StartDate AND CAST(s.SaleDate AS DATE) <= @EndDate " +
                "GROUP BY p.Brand, p.ProductName " +
                "ORDER BY SUM(s.Quantity * s.UnitPrice) DESC",
                Db.P("@StartDate", startDatePicker.Value.Date),
                Db.P("@EndDate", endDatePicker.Value.Date));
        }

        private object EmptyToNull(string text)
        {
            if (text.Trim() == "")
                return DBNull.Value;
            return text.Trim();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ReportsForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ReportsForm";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.ResumeLayout(false);

        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {

        }
    }
}

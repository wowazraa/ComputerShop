using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class SalesForm : Form
    {
        private ComboBox customerCombo;
        private ComboBox productCombo;
        private TextBox stockTextBox;
        private TextBox unitPriceTextBox;
        private NumericUpDown quantityUpDown;
        private TextBox totalTextBox;
        private DateTimePicker saleDatePicker;
        private TextBox employeeTextBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private DataGridView grid;
        private int selectedId;
        private int savedProductId;
        private decimal savedUnitPrice;
        private bool loading;
        private decimal currentUnitPrice;

        public SalesForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Sales", 1100, 700);
            this.MinimumSize = new Size(900, 480);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;
            leftPanel.AutoScroll = true;
            leftPanel.BackColor = UiHelper.PageBack;

            int y = 16;
            customerCombo = AddCombo(leftPanel, "Customer", ref y);
            productCombo = AddCombo(leftPanel, "Product", ref y);
            productCombo.SelectedIndexChanged += ProductCombo_SelectedIndexChanged;
            stockTextBox = AddReadOnlyBox(leftPanel, "Stock", ref y);
            unitPriceTextBox = AddReadOnlyBox(leftPanel, "Unit price", ref y);
            quantityUpDown = AddQuantityBox(leftPanel, ref y);
            quantityUpDown.ValueChanged += QuantityUpDown_ValueChanged;
            totalTextBox = AddReadOnlyBox(leftPanel, "Total", ref y);
            saleDatePicker = AddDatePicker(leftPanel, "Sale date", ref y);
            employeeTextBox = AddReadOnlyBox(leftPanel, "Employee", ref y);

            addButton = AddActionButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = AddActionButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = AddActionButton(leftPanel, "Delete", 16, y, DeleteButton_Click);
            clearButton = AddActionButton(leftPanel, "Clear", 178, y, ClearButton_Click);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);
            rightPanel.BackColor = UiHelper.PageBack;

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(UiHelper.CreateTitleBar("Sales"));
            this.Load += SalesForm_Load;
        }

        private ComboBox AddCombo(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private TextBox AddReadOnlyBox(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            TextBox box = new TextBox();
            box.Location = new Point(16, y);
            box.Width = 330;
            box.ReadOnly = true;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private NumericUpDown AddQuantityBox(Panel panel, ref int y)
        {
            Label label = UiHelper.CreateLabel("Quantity");
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            NumericUpDown box = new NumericUpDown();
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Minimum = 1;
            box.Maximum = 1000000;
            box.DecimalPlaces = 0;
            box.Value = 1;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private DateTimePicker AddDatePicker(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            DateTimePicker picker = new DateTimePicker();
            picker.Location = new Point(16, y);
            picker.Width = 330;
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd HH:mm";
            picker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(picker);
            y += 36;
            return picker;
        }

        private Button AddActionButton(Panel panel, string text, int x, int y, EventHandler click)
        {
            Button button = UiHelper.CreateButton(text);
            button.Location = new Point(x, y);
            button.Width = 150;
            button.Click += click;
            panel.Controls.Add(button);
            return button;
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                ApplyPermissions();
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ApplyPermissions()
        {
            addButton.Enabled = Session.Can("Insert");
            updateButton.Enabled = Session.Can("Update");
            deleteButton.Enabled = Session.Can("Delete");
        }

        private void LoadGrid()
        {
            loading = true;
            LoadCombos(0, 0);

            DataTable table = Db.GetTable(
                "SELECT s.SaleID, s.SaleDate, c.FirstName + N' ' + c.LastName AS Customer, " +
                "p.Brand + N' ' + p.ProductName AS Product, s.Quantity, s.UnitPrice, " +
                "s.Quantity * s.UnitPrice AS Total, u.FullName AS Employee, " +
                "s.CustomerID, s.ProductID " +
                "FROM dbo.Sales s " +
                "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "JOIN dbo.Users u ON u.UserID = s.UserID " +
                "ORDER BY s.SaleDate DESC");

            grid.DataSource = table;
            UiHelper.HideColumns(grid, "SaleID", "CustomerID", "ProductID");
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;
            ClearInputs();
            loading = false;
        }

        private void LoadCombos(int customerId, int productId)
        {
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
            customerParameter.Value = customerId;
            DataTable customers = Db.GetTable(
                "SELECT CustomerID, FirstName + N' ' + LastName + " +
                "CASE WHEN IsActive = 0 THEN N' (inactive)' ELSE N'' END AS FullName " +
                "FROM dbo.Customers WHERE IsActive = 1 OR CustomerID = @CustomerID " +
                "ORDER BY LastName, FirstName",
                customerParameter);
            DataRow blankCustomer = customers.NewRow();
            blankCustomer["CustomerID"] = 0;
            blankCustomer["FullName"] = "";
            customers.Rows.InsertAt(blankCustomer, 0);

            customerCombo.DataSource = null;
            customerCombo.DisplayMember = "FullName";
            customerCombo.ValueMember = "CustomerID";
            customerCombo.DataSource = customers;
            customerCombo.SelectedIndex = 0;

            SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
            productParameter.Value = productId;
            DataTable products = Db.GetTable(
                "SELECT ProductID, Brand + N' ' + ProductName + " +
                "CASE WHEN IsActive = 0 THEN N' (inactive)' ELSE N'' END AS ProductLabel, " +
                "UnitPrice, Stock " +
                "FROM dbo.Products WHERE IsActive = 1 OR ProductID = @ProductID " +
                "ORDER BY ProductName",
                productParameter);
            DataRow blankProduct = products.NewRow();
            blankProduct["ProductID"] = 0;
            blankProduct["ProductLabel"] = "";
            blankProduct["UnitPrice"] = 0;
            blankProduct["Stock"] = 0;
            products.Rows.InsertAt(blankProduct, 0);

            productCombo.DataSource = null;
            productCombo.DisplayMember = "ProductLabel";
            productCombo.ValueMember = "ProductID";
            productCombo.DataSource = products;
            productCombo.SelectedIndex = 0;
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            FillFromRow(grid.Rows[e.RowIndex]);
        }

        private void FillFromRow(DataGridViewRow gridRow)
        {
            DataRowView view = gridRow.DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            int customerId = Convert.ToInt32(row["CustomerID"]);
            int productId = Convert.ToInt32(row["ProductID"]);

            loading = true;
            LoadCombos(customerId, productId);
            selectedId = Convert.ToInt32(row["SaleID"]);
            customerCombo.SelectedValue = customerId;
            productCombo.SelectedValue = productId;
            quantityUpDown.Value = Clamp(Convert.ToDecimal(row["Quantity"]), quantityUpDown.Minimum, quantityUpDown.Maximum);
            savedProductId = productId;
            savedUnitPrice = Convert.ToDecimal(row["UnitPrice"]);
            currentUnitPrice = savedUnitPrice;
            unitPriceTextBox.Text = currentUnitPrice.ToString("0.00");
            ShowStock();
            saleDatePicker.Value = Convert.ToDateTime(row["SaleDate"]);
            employeeTextBox.Text = row["Employee"].ToString();
            ShowTotal();
            loading = false;
        }

        private void ProductCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            int productId = SelectedComboId(productCombo);
            if (productId == 0)
            {
                currentUnitPrice = 0;
                unitPriceTextBox.Text = "";
                stockTextBox.Text = "";
                ShowTotal();
                return;
            }

            DataRowView view = productCombo.SelectedItem as DataRowView;
            if (view == null)
                return;

            stockTextBox.Text = view["Stock"].ToString();
            if (selectedId != 0 && productId == savedProductId)
                currentUnitPrice = savedUnitPrice;
            else
                currentUnitPrice = Convert.ToDecimal(view["UnitPrice"]);
            unitPriceTextBox.Text = currentUnitPrice.ToString("0.00");
            ShowTotal();
        }

        private void QuantityUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            ShowTotal();
        }

        private void ShowStock()
        {
            DataRowView view = productCombo.SelectedItem as DataRowView;
            if (view == null || SelectedComboId(productCombo) == 0)
            {
                stockTextBox.Text = "";
                return;
            }
            stockTextBox.Text = view["Stock"].ToString();
        }

        private void ShowTotal()
        {
            if (unitPriceTextBox.Text == "")
            {
                totalTextBox.Text = "";
                return;
            }
            decimal total = currentUnitPrice * quantityUpDown.Value;
            totalTextBox.Text = total.ToString("0.00");
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Insert"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            int customerId = SelectedComboId(customerCombo);
            int productId = SelectedComboId(productCombo);
            int quantity = Convert.ToInt32(quantityUpDown.Value);
            if (customerId == 0)
            {
                UiHelper.ShowWarning("Select a customer.");
                return;
            }
            if (productId == 0)
            {
                UiHelper.ShowWarning("Select a product.");
                return;
            }

            try
            {
                decimal price;
                if (!TryGetPrice(productId, false, quantity, out price))
                    return;

                SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                customerParameter.Value = customerId;
                SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                productParameter.Value = productId;
                SqlParameter userParameter = new SqlParameter("@UserID", SqlDbType.Int);
                userParameter.Value = Session.UserID;
                SqlParameter quantityParameter = new SqlParameter("@Quantity", SqlDbType.Int);
                quantityParameter.Value = quantity;
                SqlParameter priceParameter = DecimalParameter("@UnitPrice", price);
                SqlParameter dateParameter = new SqlParameter("@SaleDate", SqlDbType.DateTime);
                dateParameter.Value = saleDatePicker.Value;

                Db.Execute(
                    "INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate) " +
                    "VALUES (@CustomerID, @ProductID, @UserID, @Quantity, @UnitPrice, @SaleDate)",
                    customerParameter, productParameter, userParameter, quantityParameter, priceParameter, dateParameter);

                UiHelper.ShowInfo("Sale added.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Update"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            int customerId = SelectedComboId(customerCombo);
            int productId = SelectedComboId(productCombo);
            int quantity = Convert.ToInt32(quantityUpDown.Value);
            if (customerId == 0)
            {
                UiHelper.ShowWarning("Select a customer.");
                return;
            }
            if (productId == 0)
            {
                UiHelper.ShowWarning("Select a product.");
                return;
            }

            try
            {
                decimal price;
                if (!TryGetPrice(productId, true, quantity, out price))
                    return;

                SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                customerParameter.Value = customerId;
                SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                productParameter.Value = productId;
                SqlParameter quantityParameter = new SqlParameter("@Quantity", SqlDbType.Int);
                quantityParameter.Value = quantity;
                SqlParameter priceParameter = DecimalParameter("@UnitPrice", price);
                SqlParameter dateParameter = new SqlParameter("@SaleDate", SqlDbType.DateTime);
                dateParameter.Value = saleDatePicker.Value;
                SqlParameter saleParameter = new SqlParameter("@SaleID", SqlDbType.Int);
                saleParameter.Value = selectedId;

                Db.Execute(
                    "UPDATE dbo.Sales SET CustomerID = @CustomerID, ProductID = @ProductID, " +
                    "Quantity = @Quantity, UnitPrice = @UnitPrice, SaleDate = @SaleDate " +
                    "WHERE SaleID = @SaleID",
                    customerParameter, productParameter, quantityParameter, priceParameter, dateParameter, saleParameter);

                UiHelper.ShowInfo("Sale updated.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Delete"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (grid.SelectedRows.Count == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (!UiHelper.Confirm("Do you want to delete this sale?"))
                return;

            try
            {
                DataRow row = ((DataRowView)grid.SelectedRows[0].DataBoundItem).Row;
                string recordText = row["Customer"] + ", " + row["Product"]
                    + ", Qty " + row["Quantity"] + ", Price " + Convert.ToDecimal(row["UnitPrice"]).ToString("0.00");
                DeleteSale(selectedId, LimitText(recordText));
                UiHelper.ShowInfo("Sale deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadCombos(0, 0);
                grid.ClearSelection();
                if (grid.Rows.Count > 0)
                    grid.CurrentCell = null;
                ClearInputs();
                loading = false;
            }
            catch (Exception ex)
            {
                loading = false;
                UiHelper.ShowError(ex);
            }
        }

        private bool TryGetPrice(int productId, bool isUpdate, int quantity, out decimal price)
        {
            price = 0;
            SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
            productParameter.Value = productId;
            DataTable productTable = Db.GetTable(
                "SELECT UnitPrice, Stock FROM dbo.Products WHERE ProductID = @ProductID",
                productParameter);
            if (productTable.Rows.Count == 0)
            {
                UiHelper.ShowWarning("Select a product.");
                return false;
            }

            int stock = Convert.ToInt32(productTable.Rows[0]["Stock"]);
            decimal catalogPrice = Convert.ToDecimal(productTable.Rows[0]["UnitPrice"]);
            int allowed = stock;
            price = catalogPrice;

            if (isUpdate)
            {
                SqlParameter saleParameter = new SqlParameter("@SaleID", SqlDbType.Int);
                saleParameter.Value = selectedId;
                DataTable saleTable = Db.GetTable(
                    "SELECT ProductID, Quantity, UnitPrice FROM dbo.Sales WHERE SaleID = @SaleID",
                    saleParameter);
                if (saleTable.Rows.Count == 0)
                {
                    UiHelper.ShowWarning("Select a record first.");
                    return false;
                }

                int savedProductId = Convert.ToInt32(saleTable.Rows[0]["ProductID"]);
                int savedQuantity = Convert.ToInt32(saleTable.Rows[0]["Quantity"]);
                if (savedProductId == productId)
                {
                    price = Convert.ToDecimal(saleTable.Rows[0]["UnitPrice"]);
                    allowed = stock + savedQuantity;
                }
            }

            currentUnitPrice = price;
            unitPriceTextBox.Text = price.ToString("0.00");
            stockTextBox.Text = stock.ToString();
            ShowTotal();

            if (quantity > allowed)
            {
                UiHelper.ShowWarning("Not enough stock.");
                return false;
            }

            return true;
        }

        private void DeleteSale(int saleId, string recordText)
        {
            SqlParameter recordId = new SqlParameter("@RecordID", SqlDbType.Int);
            recordId.Value = saleId;
            SqlParameter textParameter = new SqlParameter("@RecordText", SqlDbType.NVarChar, 500);
            textParameter.Value = recordText;
            SqlParameter userParameter = new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 30);
            userParameter.Value = Session.UserName;
            Db.Execute(
                "INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy) " +
                "VALUES (N'Sales', @RecordID, @RecordText, @DeletedBy)",
                recordId, textParameter, userParameter);

            SqlParameter saleParameter = new SqlParameter("@SaleID", SqlDbType.Int);
            saleParameter.Value = saleId;
            Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @SaleID", saleParameter);
        }

        private void ClearInputs()
        {
            selectedId = 0;
            savedProductId = 0;
            savedUnitPrice = 0;
            if (customerCombo.Items.Count > 0)
                customerCombo.SelectedIndex = 0;
            if (productCombo.Items.Count > 0)
                productCombo.SelectedIndex = 0;
            quantityUpDown.Value = 1;
            currentUnitPrice = 0;
            unitPriceTextBox.Text = "";
            stockTextBox.Text = "";
            totalTextBox.Text = "";
            saleDatePicker.Value = DateTime.Now;
            employeeTextBox.Text = Session.FullName;
        }

        private int SelectedComboId(ComboBox box)
        {
            if (box.SelectedValue == null || box.SelectedValue == DBNull.Value)
                return 0;
            return Convert.ToInt32(box.SelectedValue);
        }

        private SqlParameter DecimalParameter(string name, decimal value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Decimal);
            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = value;
            return parameter;
        }

        private decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
                return minimum;
            if (value > maximum)
                return maximum;
            return value;
        }

        private string LimitText(string text)
        {
            if (text.Length <= 500)
                return text;
            return text.Substring(0, 500);
        }
    }
}

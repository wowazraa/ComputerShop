using System;
using System.Data;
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
        private NumericUpDown quantityUpDown;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private DataGridView grid;
        private int selectedId;

        public SalesForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Sales", 1100, 640);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;

            Label customerLabel = new Label();
            customerLabel.Text = "Customer";
            customerLabel.AutoSize = true;
            customerLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(customerLabel);

            customerCombo = new ComboBox();
            customerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            customerCombo.Location = new Point(16, 38);
            customerCombo.Width = 320;
            leftPanel.Controls.Add(customerCombo);

            Label productLabel = new Label();
            productLabel.Text = "Product";
            productLabel.AutoSize = true;
            productLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(productLabel);

            productCombo = new ComboBox();
            productCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            productCombo.Location = new Point(16, 92);
            productCombo.Width = 320;
            leftPanel.Controls.Add(productCombo);

            Label quantityLabel = new Label();
            quantityLabel.Text = "Quantity";
            quantityLabel.AutoSize = true;
            quantityLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(quantityLabel);

            quantityUpDown = new NumericUpDown();
            quantityUpDown.Location = new Point(16, 146);
            quantityUpDown.Width = 320;
            quantityUpDown.Minimum = 1;
            quantityUpDown.Maximum = 1000000;
            quantityUpDown.Value = 1;
            leftPanel.Controls.Add(quantityUpDown);

            addButton = new Button();
            addButton.Text = "Add";
            addButton.Location = new Point(16, 192);
            addButton.Size = new Size(150, 32);
            addButton.Click += AddButton_Click;
            leftPanel.Controls.Add(addButton);

            updateButton = new Button();
            updateButton.Text = "Update";
            updateButton.Location = new Point(178, 192);
            updateButton.Size = new Size(150, 32);
            updateButton.Click += UpdateButton_Click;
            leftPanel.Controls.Add(updateButton);

            deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Location = new Point(16, 236);
            deleteButton.Size = new Size(150, 32);
            deleteButton.Click += DeleteButton_Click;
            leftPanel.Controls.Add(deleteButton);

            Button clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(178, 236);
            clearButton.Size = new Size(150, 32);
            clearButton.Click += ClearButton_Click;
            leftPanel.Controls.Add(clearButton);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Load += SalesForm_Load;
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            try
            {
                addButton.Enabled = Session.Can("Insert");
                updateButton.Enabled = Session.Can("Update");
                deleteButton.Enabled = Session.Can("Delete");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void LoadGrid()
        {
            LoadCombos();

            DataTable table = Db.GetTable(
                "SELECT s.SaleID, s.SaleDate, c.FirstName + N' ' + c.LastName AS Customer, " +
                "p.Brand + N' ' + p.ProductName AS Product, s.Quantity, s.UnitPrice, " +
                "s.Quantity * s.UnitPrice AS Total, u.FullName AS Employee, " +
                "s.CustomerID, s.ProductID " +
                "FROM dbo.Sales s " +
                "INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "INNER JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "INNER JOIN dbo.Users u ON u.UserID = s.UserID " +
                "ORDER BY s.SaleDate DESC");

            grid.DataSource = table;
            grid.Columns["SaleID"].Visible = false;
            grid.Columns["CustomerID"].Visible = false;
            grid.Columns["ProductID"].Visible = false;
            selectedId = 0;
            ClearFields();
        }

        private void ClearFields()
        {
            quantityUpDown.Value = 1;
            if (customerCombo.Items.Count > 0)
                customerCombo.SelectedIndex = 0;
            if (productCombo.Items.Count > 0)
                productCombo.SelectedIndex = 0;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            selectedId = 0;
            ClearFields();
        }

        private void LoadCombos()
        {
            DataTable customers = Db.GetTable(
                "SELECT CustomerID, FirstName + N' ' + LastName AS FullName " +
                "FROM dbo.Customers ORDER BY LastName, FirstName");
            customerCombo.DataSource = customers;
            customerCombo.DisplayMember = "FullName";
            customerCombo.ValueMember = "CustomerID";

            DataTable products = Db.GetTable(
                "SELECT ProductID, Brand + N' ' + ProductName AS ProductLabel " +
                "FROM dbo.Products ORDER BY ProductName");
            productCombo.DataSource = products;
            productCombo.DisplayMember = "ProductLabel";
            productCombo.ValueMember = "ProductID";
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView view = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            selectedId = Convert.ToInt32(row["SaleID"]);
            customerCombo.SelectedValue = Convert.ToInt32(row["CustomerID"]);
            productCombo.SelectedValue = Convert.ToInt32(row["ProductID"]);
            quantityUpDown.Value = Convert.ToDecimal(row["Quantity"]);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert") || !CheckSale())
                return;

            try
            {
                // Price comes from Products. The stock trigger then lowers Stock.
                Db.Execute(
                    "INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice) " +
                    "SELECT @CustomerID, @ProductID, @UserID, @Quantity, UnitPrice " +
                    "FROM dbo.Products WHERE ProductID = @ProductID",
                    Db.P("@CustomerID", Convert.ToInt32(customerCombo.SelectedValue)),
                    Db.P("@ProductID", Convert.ToInt32(productCombo.SelectedValue)),
                    Db.P("@UserID", Session.UserID),
                    Db.P("@Quantity", Convert.ToInt32(quantityUpDown.Value)));
                UiHelper.ShowInfo("Sale added.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                ShowSaleSaveError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId) || !CheckSale())
                return;

            try
            {
                // Keep the original sale price if the product did not change.
                // If the product changed, take the current price from Products.
                Db.Execute(
                    "UPDATE dbo.Sales SET CustomerID = @CustomerID, ProductID = @ProductID, " +
                    "Quantity = @Quantity, " +
                    "UnitPrice = CASE WHEN ProductID = @ProductID THEN UnitPrice " +
                    "ELSE (SELECT UnitPrice FROM dbo.Products WHERE ProductID = @ProductID) END " +
                    "WHERE SaleID = @SaleID",
                    Db.P("@CustomerID", Convert.ToInt32(customerCombo.SelectedValue)),
                    Db.P("@ProductID", Convert.ToInt32(productCombo.SelectedValue)),
                    Db.P("@Quantity", Convert.ToInt32(quantityUpDown.Value)),
                    Db.P("@SaleID", selectedId));

                UiHelper.ShowInfo("Sale updated.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                ShowSaleSaveError(ex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Delete") || !UiHelper.NeedRow(selectedId))
                return;

            if (!UiHelper.Confirm("Delete this sale?"))
                return;

            try
            {
                Db.Execute(
                    "EXEC dbo.sp_DeleteSale @SaleID, @DeletedBy",
                    Db.P("@SaleID", selectedId),
                    Db.P("@DeletedBy", Session.UserName));
                UiHelper.ShowInfo("Sale deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private bool CheckSale()
        {
            if (customerCombo.SelectedValue == null || productCombo.SelectedValue == null)
            {
                UiHelper.ShowWarning("Add a customer and a product first.");
                return false;
            }

            return true;
        }

        private void ShowSaleSaveError(Exception ex)
        {
            if (ex.Message.Contains("Stock"))
                UiHelper.ShowWarning("Not enough stock.");
            else
                UiHelper.ShowError(ex);
        }
    }
}

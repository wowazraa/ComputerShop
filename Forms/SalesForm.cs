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

            int y = 16;
            customerCombo = UiHelper.AddList(leftPanel, "Customer", ref y);
            productCombo = UiHelper.AddList(leftPanel, "Product", ref y);
            quantityUpDown = UiHelper.AddNumber(leftPanel, "Quantity", 1, 1000000, 0, ref y);
            quantityUpDown.Value = 1;

            addButton = UiHelper.AddButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = UiHelper.AddButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = UiHelper.AddButton(leftPanel, "Delete", 16, y, DeleteButton_Click);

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
                "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "JOIN dbo.Products p ON p.ProductID = s.ProductID " +
                "JOIN dbo.Users u ON u.UserID = s.UserID " +
                "ORDER BY s.SaleDate DESC");

            UiHelper.FillGrid(grid, table, "SaleID", "CustomerID", "ProductID");
            selectedId = 0;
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
            if (!UiHelper.Allow("Insert"))
                return;

            try
            {
                SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                customerParameter.Value = Convert.ToInt32(customerCombo.SelectedValue);
                SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                productParameter.Value = Convert.ToInt32(productCombo.SelectedValue);
                SqlParameter userParameter = new SqlParameter("@UserID", SqlDbType.Int);
                userParameter.Value = Session.UserID;
                SqlParameter quantityParameter = new SqlParameter("@Quantity", SqlDbType.Int);
                quantityParameter.Value = Convert.ToInt32(quantityUpDown.Value);

                Db.Execute(
                    "INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice) " +
                    "SELECT @CustomerID, @ProductID, @UserID, @Quantity, UnitPrice " +
                    "FROM dbo.Products WHERE ProductID = @ProductID",
                    customerParameter, productParameter, userParameter, quantityParameter);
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
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId))
                return;

            try
            {
                SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                customerParameter.Value = Convert.ToInt32(customerCombo.SelectedValue);
                SqlParameter productParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                productParameter.Value = Convert.ToInt32(productCombo.SelectedValue);
                SqlParameter quantityParameter = new SqlParameter("@Quantity", SqlDbType.Int);
                quantityParameter.Value = Convert.ToInt32(quantityUpDown.Value);
                SqlParameter saleParameter = new SqlParameter("@SaleID", SqlDbType.Int);
                saleParameter.Value = selectedId;

                Db.Execute(
                    "UPDATE s SET s.CustomerID = @CustomerID, s.ProductID = @ProductID, " +
                    "s.Quantity = @Quantity, s.UnitPrice = p.UnitPrice " +
                    "FROM dbo.Sales s " +
                    "JOIN dbo.Products p ON p.ProductID = @ProductID " +
                    "WHERE s.SaleID = @SaleID",
                    customerParameter, productParameter, quantityParameter, saleParameter);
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
            if (!UiHelper.Allow("Delete") || !UiHelper.NeedRow(selectedId))
                return;

            try
            {
                DataRow row = ((DataRowView)grid.SelectedRows[0].DataBoundItem).Row;
                string recordText = row["Customer"] + ", " + row["Product"] + ", Qty " + row["Quantity"];

                SqlParameter recordId = new SqlParameter("@RecordID", SqlDbType.Int);
                recordId.Value = selectedId;
                SqlParameter textParameter = new SqlParameter("@RecordText", SqlDbType.NVarChar, 500);
                textParameter.Value = recordText;
                SqlParameter userParameter = new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 30);
                userParameter.Value = Session.UserName;
                Db.Execute(
                    "INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy) " +
                    "VALUES (N'Sales', @RecordID, @RecordText, @DeletedBy)",
                    recordId, textParameter, userParameter);

                SqlParameter saleParameter = new SqlParameter("@SaleID", SqlDbType.Int);
                saleParameter.Value = selectedId;
                Db.Execute("DELETE FROM dbo.Sales WHERE SaleID = @SaleID", saleParameter);
                UiHelper.ShowInfo("Sale deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}

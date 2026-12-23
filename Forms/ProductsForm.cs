using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class ProductsForm : Form
    {
        private TextBox productNameTextBox;
        private ComboBox categoryComboBox;
        private TextBox brandTextBox;
        private NumericUpDown unitPriceUpDown;
        private NumericUpDown stockUpDown;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private DataGridView grid;
        private int selectedId;

        public ProductsForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Products", 1000, 600);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 360;

            int y = 16;
            productNameTextBox = UiHelper.AddText(leftPanel, "Product name", 100, ref y);
            categoryComboBox = UiHelper.AddList(leftPanel, "Category", ref y, "Desktop", "Laptop", "Component", "Peripheral");
            brandTextBox = UiHelper.AddText(leftPanel, "Brand", 50, ref y);
            unitPriceUpDown = UiHelper.AddNumber(leftPanel, "Unit price", 0.01m, 99999999.99m, 2, ref y);
            unitPriceUpDown.Value = 1m;
            stockUpDown = UiHelper.AddNumber(leftPanel, "Stock", 0m, 1000000m, 0, ref y);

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
            this.Load += ProductsForm_Load;
        }

        private void ProductsForm_Load(object sender, EventArgs e)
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
            DataTable table = Db.GetTable(
                "SELECT ProductID, ProductName, Category, Brand, UnitPrice, Stock " +
                "FROM dbo.Products ORDER BY Brand, ProductName");
            UiHelper.FillGrid(grid, table, "ProductID");
            selectedId = 0;
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView view = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            selectedId = Convert.ToInt32(row["ProductID"]);
            productNameTextBox.Text = row["ProductName"].ToString();
            categoryComboBox.SelectedItem = row["Category"].ToString();
            brandTextBox.Text = row["Brand"].ToString();
            unitPriceUpDown.Value = Convert.ToDecimal(row["UnitPrice"]);
            stockUpDown.Value = Convert.ToDecimal(row["Stock"]);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock) " +
                    "VALUES (@ProductName, @Category, @Brand, @UnitPrice, @Stock)",
                    CreateParameters());
                UiHelper.ShowInfo("Product added.");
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
                SqlParameter idParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] values = CreateParameters();
                SqlParameter[] allParameters = new SqlParameter[values.Length + 1];
                for (int i = 0; i < values.Length; i++)
                    allParameters[i] = values[i];
                allParameters[values.Length] = idParameter;

                Db.Execute(
                    "UPDATE dbo.Products SET ProductName = @ProductName, Category = @Category, Brand = @Brand, " +
                    "UnitPrice = @UnitPrice, Stock = @Stock WHERE ProductID = @ProductID",
                    allParameters);
                UiHelper.ShowInfo("Product updated.");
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
                SqlParameter idParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute("DELETE FROM dbo.Products WHERE ProductID = @ProductID", idParameter);
                UiHelper.ShowInfo("Product deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private SqlParameter[] CreateParameters()
        {
            SqlParameter productName = new SqlParameter("@ProductName", SqlDbType.NVarChar, 100);
            productName.Value = productNameTextBox.Text.Trim();
            SqlParameter category = new SqlParameter("@Category", SqlDbType.NVarChar, 30);
            category.Value = categoryComboBox.SelectedItem.ToString();
            SqlParameter brand = new SqlParameter("@Brand", SqlDbType.NVarChar, 50);
            brand.Value = brandTextBox.Text.Trim();
            SqlParameter unitPrice = new SqlParameter("@UnitPrice", SqlDbType.Decimal);
            unitPrice.Precision = 10;
            unitPrice.Scale = 2;
            unitPrice.Value = unitPriceUpDown.Value;
            SqlParameter stock = new SqlParameter("@Stock", SqlDbType.Int);
            stock.Value = Convert.ToInt32(stockUpDown.Value);
            return new SqlParameter[] { productName, category, brand, unitPrice, stock };
        }
    }
}

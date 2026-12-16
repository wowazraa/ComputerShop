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
        private NumericUpDown warrantyUpDown;
        private CheckBox showInactiveCheckBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button activateButton;
        private DataGridView grid;
        private int selectedId;

        public ProductsForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Products", 1000, 680);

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
            warrantyUpDown = UiHelper.AddNumber(leftPanel, "Warranty months", 0m, 1200m, 0, ref y);
            warrantyUpDown.Value = 24m;

            showInactiveCheckBox = UiHelper.AddCheck(leftPanel, "Show inactive", 16, y);
            showInactiveCheckBox.CheckedChanged += ShowInactiveCheckBox_CheckedChanged;
            y += 36;

            addButton = UiHelper.AddButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = UiHelper.AddButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = UiHelper.AddButton(leftPanel, "Delete", 16, y, DeleteButton_Click);
            clearButton = UiHelper.AddButton(leftPanel, "Clear", 178, y, ClearButton_Click);
            y += 44;
            activateButton = UiHelper.AddButton(leftPanel, "Activate", 16, y, ActivateButton_Click);
            activateButton.Width = 312;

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
            activateButton.Enabled = Session.Can("Update");
        }

        private void LoadGrid()
        {
            SqlParameter activeParameter = new SqlParameter("@IsActive", SqlDbType.Bit);
            activeParameter.Value = !showInactiveCheckBox.Checked;

            DataTable table = Db.GetTable(
                "SELECT ProductID, ProductName, Category, Brand, UnitPrice, Stock, WarrantyMonths, IsActive " +
                "FROM dbo.Products WHERE IsActive = @IsActive " +
                "ORDER BY Brand, ProductName",
                activeParameter);
            UiHelper.FillGrid(grid, table, "ProductID", "IsActive");
            selectedId = 0;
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
            selectedId = Convert.ToInt32(row["ProductID"]);
            productNameTextBox.Text = row["ProductName"].ToString();
            categoryComboBox.SelectedItem = row["Category"].ToString();
            brandTextBox.Text = row["Brand"].ToString();
            unitPriceUpDown.Value = Clamp(Convert.ToDecimal(row["UnitPrice"]), unitPriceUpDown.Minimum, unitPriceUpDown.Maximum);
            stockUpDown.Value = Clamp(Convert.ToDecimal(row["Stock"]), stockUpDown.Minimum, stockUpDown.Maximum);
            warrantyUpDown.Value = Clamp(Convert.ToDecimal(row["WarrantyMonths"]), warrantyUpDown.Minimum, warrantyUpDown.Maximum);
        }

        private void ShowInactiveCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            ClearInputs();
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            if (!TryReadInputs())
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock, WarrantyMonths) " +
                    "VALUES (@ProductName, @Category, @Brand, @UnitPrice, @Stock, @WarrantyMonths)",
                    CreateParameters());
                UiHelper.ShowInfo("Product added.");
                ClearInputs();
                if (showInactiveCheckBox.Checked)
                    showInactiveCheckBox.Checked = false;
                else
                    LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId) || !TryReadInputs())
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] parameters = CreateParameters();
                SqlParameter[] allParameters = new SqlParameter[parameters.Length + 1];
                for (int i = 0; i < parameters.Length; i++)
                    allParameters[i] = parameters[i];
                allParameters[parameters.Length] = idParameter;

                Db.Execute(
                    "UPDATE dbo.Products SET ProductName = @ProductName, Category = @Category, Brand = @Brand, " +
                    "UnitPrice = @UnitPrice, Stock = @Stock, WarrantyMonths = @WarrantyMonths " +
                    "WHERE ProductID = @ProductID",
                    allParameters);
                UiHelper.ShowInfo("Product updated.");
                int keepId = selectedId;
                LoadGrid();
                DataGridViewRow row = UiHelper.FindRow(grid, "ProductID", keepId);
                if (row != null)
                    FillFromRow(row);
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

            if (!SelectedIsActive())
            {
                UiHelper.ShowWarning("This product is already inactive.");
                return;
            }

            if (!UiHelper.Confirm("Do you want to deactivate this product?"))
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute(
                    "UPDATE dbo.Products SET IsActive = 0 WHERE ProductID = @ProductID",
                    idParameter);
                UiHelper.ShowInfo("Product deactivated.");
                ClearInputs();
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ActivateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId))
                return;

            if (SelectedIsActive())
            {
                UiHelper.ShowWarning("This product is already active.");
                return;
            }

            try
            {
                SqlParameter idParameter = new SqlParameter("@ProductID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute(
                    "UPDATE dbo.Products SET IsActive = 1 WHERE ProductID = @ProductID",
                    idParameter);
                UiHelper.ShowInfo("Product activated.");
                ClearInputs();
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearInputs();
            grid.ClearSelection();
            grid.CurrentCell = null;
        }

        private bool TryReadInputs()
        {
            productNameTextBox.Text = productNameTextBox.Text.Trim();
            brandTextBox.Text = brandTextBox.Text.Trim();

            if (ContainsSemicolon(productNameTextBox.Text) || ContainsSemicolon(brandTextBox.Text))
            {
                UiHelper.ShowWarning("The character ; is not allowed.");
                return false;
            }

            if (productNameTextBox.Text == "")
            {
                UiHelper.ShowWarning("Product name is required.");
                return false;
            }

            if (brandTextBox.Text == "")
            {
                UiHelper.ShowWarning("Brand is required.");
                return false;
            }

            if (categoryComboBox.SelectedIndex < 0)
            {
                UiHelper.ShowWarning("Select a category.");
                return false;
            }

            if (unitPriceUpDown.Value <= 0)
            {
                UiHelper.ShowWarning("Unit price must be greater than 0.");
                return false;
            }

            return true;
        }

        private SqlParameter[] CreateParameters()
        {
            SqlParameter productName = new SqlParameter("@ProductName", SqlDbType.NVarChar, 100);
            productName.Value = productNameTextBox.Text;
            SqlParameter category = new SqlParameter("@Category", SqlDbType.NVarChar, 30);
            category.Value = categoryComboBox.SelectedItem.ToString();
            SqlParameter brand = new SqlParameter("@Brand", SqlDbType.NVarChar, 50);
            brand.Value = brandTextBox.Text;
            SqlParameter unitPrice = new SqlParameter("@UnitPrice", SqlDbType.Decimal);
            unitPrice.Precision = 10;
            unitPrice.Scale = 2;
            unitPrice.Value = unitPriceUpDown.Value;
            SqlParameter stock = new SqlParameter("@Stock", SqlDbType.Int);
            stock.Value = Convert.ToInt32(stockUpDown.Value);
            SqlParameter warranty = new SqlParameter("@WarrantyMonths", SqlDbType.Int);
            warranty.Value = Convert.ToInt32(warrantyUpDown.Value);
            return new SqlParameter[] { productName, category, brand, unitPrice, stock, warranty };
        }

        private bool SelectedIsActive()
        {
            if (grid.SelectedRows.Count == 0)
                return false;
            DataRowView view = grid.SelectedRows[0].DataBoundItem as DataRowView;
            if (view == null)
                return false;
            return Convert.ToBoolean(view["IsActive"]);
        }

        private void ClearInputs()
        {
            selectedId = 0;
            productNameTextBox.Clear();
            categoryComboBox.SelectedIndex = 0;
            brandTextBox.Clear();
            unitPriceUpDown.Value = 1m;
            stockUpDown.Value = 0m;
            warrantyUpDown.Value = 24m;
        }

        private bool ContainsSemicolon(string text)
        {
            return text.IndexOf(';') >= 0;
        }

        private decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
                return minimum;
            if (value > maximum)
                return maximum;
            return value;
        }
    }
}

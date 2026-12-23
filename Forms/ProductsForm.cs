using System;
using System.Data;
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

            Label productNameLabel = new Label();
            productNameLabel.Text = "Product name";
            productNameLabel.AutoSize = true;
            productNameLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(productNameLabel);

            productNameTextBox = new TextBox();
            productNameTextBox.Location = new Point(16, 38);
            productNameTextBox.Width = 320;
            productNameTextBox.MaxLength = 100;
            leftPanel.Controls.Add(productNameTextBox);

            Label categoryLabel = new Label();
            categoryLabel.Text = "Category";
            categoryLabel.AutoSize = true;
            categoryLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(categoryLabel);

            categoryComboBox = new ComboBox();
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Location = new Point(16, 92);
            categoryComboBox.Width = 320;
            categoryComboBox.Items.Add("Desktop");
            categoryComboBox.Items.Add("Laptop");
            categoryComboBox.Items.Add("Component");
            categoryComboBox.Items.Add("Peripheral");
            categoryComboBox.SelectedIndex = 0;
            leftPanel.Controls.Add(categoryComboBox);

            Label brandLabel = new Label();
            brandLabel.Text = "Brand";
            brandLabel.AutoSize = true;
            brandLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(brandLabel);

            brandTextBox = new TextBox();
            brandTextBox.Location = new Point(16, 146);
            brandTextBox.Width = 320;
            brandTextBox.MaxLength = 50;
            leftPanel.Controls.Add(brandTextBox);

            Label priceLabel = new Label();
            priceLabel.Text = "Unit price";
            priceLabel.AutoSize = true;
            priceLabel.Location = new Point(16, 178);
            leftPanel.Controls.Add(priceLabel);

            unitPriceUpDown = new NumericUpDown();
            unitPriceUpDown.Location = new Point(16, 200);
            unitPriceUpDown.Width = 320;
            unitPriceUpDown.Minimum = 0.01m;
            unitPriceUpDown.Maximum = 99999999.99m;
            unitPriceUpDown.DecimalPlaces = 2;
            unitPriceUpDown.Value = 1m;
            leftPanel.Controls.Add(unitPriceUpDown);

            Label stockLabel = new Label();
            stockLabel.Text = "Stock";
            stockLabel.AutoSize = true;
            stockLabel.Location = new Point(16, 232);
            leftPanel.Controls.Add(stockLabel);

            stockUpDown = new NumericUpDown();
            stockUpDown.Location = new Point(16, 254);
            stockUpDown.Width = 320;
            stockUpDown.Minimum = 0;
            stockUpDown.Maximum = 1000000;
            stockUpDown.DecimalPlaces = 0;
            leftPanel.Controls.Add(stockUpDown);

            addButton = new Button();
            addButton.Text = "Add";
            addButton.Location = new Point(16, 300);
            addButton.Size = new Size(150, 32);
            addButton.Click += AddButton_Click;
            leftPanel.Controls.Add(addButton);

            updateButton = new Button();
            updateButton.Text = "Update";
            updateButton.Location = new Point(178, 300);
            updateButton.Size = new Size(150, 32);
            updateButton.Click += UpdateButton_Click;
            leftPanel.Controls.Add(updateButton);

            deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Location = new Point(16, 344);
            deleteButton.Size = new Size(150, 32);
            deleteButton.Click += DeleteButton_Click;
            leftPanel.Controls.Add(deleteButton);

            Button clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(178, 344);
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
            catch (Exception)
            {
                UiHelper.ShowWarning("Cannot delete this product because it has sales records.");
            }
        }

        private void LoadGrid()
        {
            DataTable table = Db.GetTable(
                "SELECT ProductID, ProductName, Category, Brand, UnitPrice, Stock " +
                "FROM dbo.Products ORDER BY Brand, ProductName");
            grid.DataSource = table;
            grid.Columns["ProductID"].Visible = false;
            selectedId = 0;
            ClearFields();
        }

        private void ClearFields()
        {
            productNameTextBox.Clear();
            categoryComboBox.SelectedIndex = 0;
            brandTextBox.Clear();
            unitPriceUpDown.Value = 1m;
            stockUpDown.Value = 0;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            selectedId = 0;
            ClearFields();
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
            if (!UiHelper.Allow("Insert") || !CheckProduct())
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock) " +
                    "VALUES (@ProductName, @Category, @Brand, @UnitPrice, @Stock)",
                    Db.P("@ProductName", productNameTextBox.Text.Trim()),
                    Db.P("@Category", categoryComboBox.SelectedItem.ToString()),
                    Db.P("@Brand", brandTextBox.Text.Trim()),
                    Db.P("@UnitPrice", unitPriceUpDown.Value),
                    Db.P("@Stock", Convert.ToInt32(stockUpDown.Value)));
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
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId) || !CheckProduct())
                return;

            try
            {
                Db.Execute(
                    "UPDATE dbo.Products SET ProductName = @ProductName, Category = @Category, Brand = @Brand, " +
                    "UnitPrice = @UnitPrice, Stock = @Stock WHERE ProductID = @ProductID",
                    Db.P("@ProductName", productNameTextBox.Text.Trim()),
                    Db.P("@Category", categoryComboBox.SelectedItem.ToString()),
                    Db.P("@Brand", brandTextBox.Text.Trim()),
                    Db.P("@UnitPrice", unitPriceUpDown.Value),
                    Db.P("@Stock", Convert.ToInt32(stockUpDown.Value)),
                    Db.P("@ProductID", selectedId));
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

            if (!UiHelper.Confirm("Delete this product?"))
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM dbo.Products WHERE ProductID = @ProductID",
                    Db.P("@ProductID", selectedId));
                UiHelper.ShowInfo("Product deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private bool CheckProduct()
        {
            if (productNameTextBox.Text.Trim() == "" || brandTextBox.Text.Trim() == "")
            {
                UiHelper.ShowWarning("Please fill in product name and brand.");
                return false;
            }

            return true;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ProductsForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ProductsForm";
            this.Load += new System.EventHandler(this.ProductsForm_Load_1);
            this.ResumeLayout(false);

        }

        private void ProductsForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

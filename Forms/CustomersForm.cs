using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class CustomersForm : Form
    {
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private TextBox phoneTextBox;
        private TextBox emailTextBox;
        private TextBox cityTextBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private DataGridView grid;
        private int selectedId;

        public CustomersForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Customers", 1000, 600);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 360;

            int y = 16;
            firstNameTextBox = UiHelper.AddText(leftPanel, "First name", 50, ref y);
            lastNameTextBox = UiHelper.AddText(leftPanel, "Last name", 50, ref y);
            phoneTextBox = UiHelper.AddText(leftPanel, "Phone", 11, ref y);
            emailTextBox = UiHelper.AddText(leftPanel, "Email", 100, ref y);
            cityTextBox = UiHelper.AddText(leftPanel, "City", 50, ref y);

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
            this.Load += CustomersForm_Load;
        }

        private void CustomersForm_Load(object sender, EventArgs e)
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
                "SELECT CustomerID, FirstName, LastName, Phone, Email, City " +
                "FROM dbo.Customers ORDER BY LastName, FirstName");
            UiHelper.FillGrid(grid, table, "CustomerID");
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
            selectedId = Convert.ToInt32(row["CustomerID"]);
            firstNameTextBox.Text = row["FirstName"].ToString();
            lastNameTextBox.Text = row["LastName"].ToString();
            phoneTextBox.Text = row["Phone"].ToString();
            emailTextBox.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            cityTextBox.Text = row["City"] == DBNull.Value ? "" : row["City"].ToString();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    CreateParameters());
                UiHelper.ShowInfo("Customer added.");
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
                SqlParameter idParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] values = CreateParameters();
                SqlParameter[] allParameters = new SqlParameter[values.Length + 1];
                for (int i = 0; i < values.Length; i++)
                    allParameters[i] = values[i];
                allParameters[values.Length] = idParameter;

                Db.Execute(
                    "UPDATE dbo.Customers SET FirstName = @FirstName, LastName = @LastName, " +
                    "Phone = @Phone, Email = @Email, City = @City WHERE CustomerID = @CustomerID",
                    allParameters);
                UiHelper.ShowInfo("Customer updated.");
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
                SqlParameter idParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute("DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID", idParameter);
                UiHelper.ShowInfo("Customer deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private SqlParameter[] CreateParameters()
        {
            SqlParameter firstName = new SqlParameter("@FirstName", SqlDbType.NVarChar, 50);
            firstName.Value = firstNameTextBox.Text.Trim();
            SqlParameter lastName = new SqlParameter("@LastName", SqlDbType.NVarChar, 50);
            lastName.Value = lastNameTextBox.Text.Trim();
            SqlParameter phone = new SqlParameter("@Phone", SqlDbType.VarChar, 11);
            phone.Value = phoneTextBox.Text.Trim();
            SqlParameter email = new SqlParameter("@Email", SqlDbType.NVarChar, 100);
            email.Value = emailTextBox.Text.Trim() == "" ? (object)DBNull.Value : emailTextBox.Text.Trim();
            SqlParameter city = new SqlParameter("@City", SqlDbType.NVarChar, 50);
            city.Value = cityTextBox.Text.Trim() == "" ? (object)DBNull.Value : cityTextBox.Text.Trim();
            return new SqlParameter[] { firstName, lastName, phone, email, city };
        }
    }
}

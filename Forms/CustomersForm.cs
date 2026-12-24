using System;
using System.Data;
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

            Label firstNameLabel = new Label();
            firstNameLabel.Text = "First name";
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(firstNameLabel);

            firstNameTextBox = new TextBox();
            firstNameTextBox.Location = new Point(16, 38);
            firstNameTextBox.Width = 320;
            firstNameTextBox.MaxLength = 50;
            leftPanel.Controls.Add(firstNameTextBox);

            Label lastNameLabel = new Label();
            lastNameLabel.Text = "Last name";
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(lastNameLabel);

            lastNameTextBox = new TextBox();
            lastNameTextBox.Location = new Point(16, 92);
            lastNameTextBox.Width = 320;
            lastNameTextBox.MaxLength = 50;
            leftPanel.Controls.Add(lastNameTextBox);

            Label phoneLabel = new Label();
            phoneLabel.Text = "Phone";
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(phoneLabel);

            phoneTextBox = new TextBox();
            phoneTextBox.Location = new Point(16, 146);
            phoneTextBox.Width = 320;
            phoneTextBox.MaxLength = 11;
            leftPanel.Controls.Add(phoneTextBox);

            Label emailLabel = new Label();
            emailLabel.Text = "Email";
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(16, 178);
            leftPanel.Controls.Add(emailLabel);

            emailTextBox = new TextBox();
            emailTextBox.Location = new Point(16, 200);
            emailTextBox.Width = 320;
            emailTextBox.MaxLength = 100;
            leftPanel.Controls.Add(emailTextBox);

            Label cityLabel = new Label();
            cityLabel.Text = "City";
            cityLabel.AutoSize = true;
            cityLabel.Location = new Point(16, 232);
            leftPanel.Controls.Add(cityLabel);

            cityTextBox = new TextBox();
            cityTextBox.Location = new Point(16, 254);
            cityTextBox.Width = 320;
            cityTextBox.MaxLength = 50;
            leftPanel.Controls.Add(cityTextBox);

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
            grid.DataSource = table;
            grid.Columns["CustomerID"].Visible = false;
            selectedId = 0;
            ClearFields();
        }

        private void ClearFields()
        {
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            phoneTextBox.Clear();
            emailTextBox.Clear();
            cityTextBox.Clear();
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
            selectedId = Convert.ToInt32(row["CustomerID"]);
            firstNameTextBox.Text = row["FirstName"].ToString();
            lastNameTextBox.Text = row["LastName"].ToString();
            phoneTextBox.Text = row["Phone"].ToString();
            emailTextBox.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            cityTextBox.Text = row["City"] == DBNull.Value ? "" : row["City"].ToString();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert") || !CheckCustomer())
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    Db.P("@FirstName", firstNameTextBox.Text.Trim()),
                    Db.P("@LastName", lastNameTextBox.Text.Trim()),
                    Db.P("@Phone", phoneTextBox.Text.Trim()),
                    Db.P("@Email", EmptyToNull(emailTextBox.Text)),
                    Db.P("@City", EmptyToNull(cityTextBox.Text)));
                UiHelper.ShowInfo("Customer added.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                ShowCustomerSaveError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId) || !CheckCustomer())
                return;

            try
            {
                Db.Execute(
                    "UPDATE dbo.Customers SET FirstName = @FirstName, LastName = @LastName, " +
                    "Phone = @Phone, Email = @Email, City = @City WHERE CustomerID = @CustomerID",
                    Db.P("@FirstName", firstNameTextBox.Text.Trim()),
                    Db.P("@LastName", lastNameTextBox.Text.Trim()),
                    Db.P("@Phone", phoneTextBox.Text.Trim()),
                    Db.P("@Email", EmptyToNull(emailTextBox.Text)),
                    Db.P("@City", EmptyToNull(cityTextBox.Text)),
                    Db.P("@CustomerID", selectedId));
                UiHelper.ShowInfo("Customer updated.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                ShowCustomerSaveError(ex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Delete") || !UiHelper.NeedRow(selectedId))
                return;

            if (!UiHelper.Confirm("Delete this customer?"))
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM dbo.Customers WHERE CustomerID = @CustomerID",
                    Db.P("@CustomerID", selectedId));
                UiHelper.ShowInfo("Customer deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE"))
                    UiHelper.ShowWarning("Cannot delete this customer because it has sales or service records.");
                else
                    UiHelper.ShowError(ex);
            }
        }

        private bool CheckCustomer()
        {
            if (firstNameTextBox.Text.Trim() == "" || lastNameTextBox.Text.Trim() == "")
            {
                UiHelper.ShowWarning("Please fill in first name and last name.");
                return false;
            }

            string phone = phoneTextBox.Text.Trim();
            long phoneNumber;
            if (phone.Length != 11 || phone[0] != '0' || !long.TryParse(phone, out phoneNumber))
            {
                UiHelper.ShowWarning("Phone must be 11 digits and start with 0.");
                return false;
            }

            string email = emailTextBox.Text.Trim();
            if (email != "")
            {
                int at = email.IndexOf("@");
                int dot = -1;
                if (at >= 1 && at + 2 < email.Length)
                    dot = email.IndexOf(".", at + 2);
                if (at < 1 || dot < 0 || dot == email.Length - 1)
                {
                    UiHelper.ShowWarning("Email is not valid.");
                    return false;
                }
            }

            return true;
        }

        private void ShowCustomerSaveError(Exception ex)
        {
            if (ex.Message.Contains("UNIQUE"))
                UiHelper.ShowWarning("This phone number is already used.");
            else if (ex.Message.Contains("CHECK"))
                UiHelper.ShowWarning("Email is not valid.");
            else
                UiHelper.ShowError(ex);
        }

        private object EmptyToNull(string text)
        {
            if (text.Trim() == "")
                return DBNull.Value;
            return text.Trim();
        }
    }
}

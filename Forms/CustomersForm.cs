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
        private CheckBox showInactiveCheckBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button activateButton;
        private DataGridView grid;
        private int selectedId;

        public CustomersForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Customers", 1000, 640);
            this.MinimumSize = new Size(860, 480);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 360;
            leftPanel.AutoScroll = true;
            leftPanel.BackColor = UiHelper.PageBack;

            int y = 16;
            firstNameTextBox = AddTextBox(leftPanel, "First name", 50, ref y);
            lastNameTextBox = AddTextBox(leftPanel, "Last name", 50, ref y);
            phoneTextBox = AddTextBox(leftPanel, "Phone", 11, ref y);
            emailTextBox = AddTextBox(leftPanel, "Email", 100, ref y);
            cityTextBox = AddTextBox(leftPanel, "City", 50, ref y);

            showInactiveCheckBox = new CheckBox();
            showInactiveCheckBox.Text = "Show inactive";
            showInactiveCheckBox.Location = new Point(16, y);
            showInactiveCheckBox.AutoSize = true;
            showInactiveCheckBox.CheckedChanged += ShowInactiveCheckBox_CheckedChanged;
            leftPanel.Controls.Add(showInactiveCheckBox);
            y += 36;

            addButton = AddActionButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = AddActionButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = AddActionButton(leftPanel, "Delete", 16, y, DeleteButton_Click);
            clearButton = AddActionButton(leftPanel, "Clear", 178, y, ClearButton_Click);
            y += 44;
            activateButton = AddActionButton(leftPanel, "Activate", 16, y, ActivateButton_Click);
            activateButton.Width = 312;

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);
            rightPanel.BackColor = UiHelper.PageBack;

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(UiHelper.CreateTitleBar("Customers"));
            this.Load += CustomersForm_Load;
        }

        private TextBox AddTextBox(Panel panel, string labelText, int maxLength, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            TextBox box = new TextBox();
            box.Location = new Point(16, y);
            box.Width = 320;
            box.MaxLength = maxLength;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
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

        private void CustomersForm_Load(object sender, EventArgs e)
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
                "SELECT CustomerID, FirstName, LastName, Phone, Email, City, IsActive " +
                "FROM dbo.Customers WHERE IsActive = @IsActive " +
                "ORDER BY LastName, FirstName",
                activeParameter);

            grid.DataSource = table;
            UiHelper.HideColumns(grid, "CustomerID", "IsActive");
            grid.ClearSelection();
            grid.CurrentCell = null;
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
            selectedId = Convert.ToInt32(row["CustomerID"]);
            firstNameTextBox.Text = row["FirstName"].ToString();
            lastNameTextBox.Text = row["LastName"].ToString();
            phoneTextBox.Text = row["Phone"].ToString();
            emailTextBox.Text = row["Email"] == DBNull.Value ? "" : row["Email"].ToString();
            cityTextBox.Text = row["City"] == DBNull.Value ? "" : row["City"].ToString();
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
            if (!Session.Can("Insert"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!TryReadInputs())
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    CreateParameters());
                UiHelper.ShowInfo("Customer added.");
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

            if (!TryReadInputs())
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] parameters = CreateParameters();
                SqlParameter[] allParameters = new SqlParameter[parameters.Length + 1];
                for (int i = 0; i < parameters.Length; i++)
                    allParameters[i] = parameters[i];
                allParameters[parameters.Length] = idParameter;

                Db.Execute(
                    "UPDATE dbo.Customers SET FirstName = @FirstName, LastName = @LastName, " +
                    "Phone = @Phone, Email = @Email, City = @City " +
                    "WHERE CustomerID = @CustomerID",
                    allParameters);
                UiHelper.ShowInfo("Customer updated.");
                int keepId = selectedId;
                LoadGrid();
                SelectRow(keepId);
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

            if (!SelectedIsActive())
            {
                UiHelper.ShowWarning("This customer is already inactive.");
                return;
            }

            if (!UiHelper.Confirm("Do you want to deactivate this customer?"))
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute(
                    "UPDATE dbo.Customers SET IsActive = 0 WHERE CustomerID = @CustomerID",
                    idParameter);
                UiHelper.ShowInfo("Customer deactivated.");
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

            if (SelectedIsActive())
            {
                UiHelper.ShowWarning("This customer is already active.");
                return;
            }

            try
            {
                SqlParameter idParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute(
                    "UPDATE dbo.Customers SET IsActive = 1 WHERE CustomerID = @CustomerID",
                    idParameter);
                UiHelper.ShowInfo("Customer activated.");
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
            firstNameTextBox.Text = firstNameTextBox.Text.Trim();
            lastNameTextBox.Text = lastNameTextBox.Text.Trim();
            phoneTextBox.Text = phoneTextBox.Text.Trim();
            emailTextBox.Text = emailTextBox.Text.Trim();
            cityTextBox.Text = cityTextBox.Text.Trim();

            if (ContainsSemicolon(firstNameTextBox.Text) || ContainsSemicolon(lastNameTextBox.Text)
                || ContainsSemicolon(phoneTextBox.Text) || ContainsSemicolon(emailTextBox.Text)
                || ContainsSemicolon(cityTextBox.Text))
            {
                UiHelper.ShowWarning("The character ; is not allowed.");
                return false;
            }

            if (firstNameTextBox.Text == "")
            {
                UiHelper.ShowWarning("First name is required.");
                return false;
            }

            if (lastNameTextBox.Text == "")
            {
                UiHelper.ShowWarning("Last name is required.");
                return false;
            }

            if (!IsValidPhone(phoneTextBox.Text))
            {
                UiHelper.ShowWarning("Phone must be 11 digits and start with 0.");
                return false;
            }

            if (!IsValidEmail(emailTextBox.Text))
            {
                UiHelper.ShowWarning("Email is not valid.");
                return false;
            }

            return true;
        }

        private SqlParameter[] CreateParameters()
        {
            SqlParameter firstName = new SqlParameter("@FirstName", SqlDbType.NVarChar, 50);
            firstName.Value = firstNameTextBox.Text;
            SqlParameter lastName = new SqlParameter("@LastName", SqlDbType.NVarChar, 50);
            lastName.Value = lastNameTextBox.Text;
            SqlParameter phone = new SqlParameter("@Phone", SqlDbType.VarChar, 11);
            phone.Value = phoneTextBox.Text;
            SqlParameter email = new SqlParameter("@Email", SqlDbType.NVarChar, 100);
            email.Value = emailTextBox.Text == "" ? (object)DBNull.Value : emailTextBox.Text;
            SqlParameter city = new SqlParameter("@City", SqlDbType.NVarChar, 50);
            city.Value = cityTextBox.Text == "" ? (object)DBNull.Value : cityTextBox.Text;
            return new SqlParameter[] { firstName, lastName, phone, email, city };
        }

        private void SelectRow(int customerId)
        {
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                DataRowView view = grid.Rows[i].DataBoundItem as DataRowView;
                if (view == null)
                    continue;
                if (Convert.ToInt32(view["CustomerID"]) != customerId)
                    continue;

                grid.Rows[i].Selected = true;
                for (int c = 0; c < grid.Columns.Count; c++)
                {
                    if (grid.Columns[c].Visible)
                    {
                        grid.CurrentCell = grid.Rows[i].Cells[c];
                        break;
                    }
                }
                FillFromRow(grid.Rows[i]);
                return;
            }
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
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            phoneTextBox.Clear();
            emailTextBox.Clear();
            cityTextBox.Clear();
        }

        private bool ContainsSemicolon(string text)
        {
            return text.IndexOf(';') >= 0;
        }

        private bool IsValidPhone(string phone)
        {
            if (phone.Length != 11)
                return false;
            if (phone[0] != '0')
                return false;
            for (int i = 0; i < phone.Length; i++)
            {
                if (phone[i] < '0' || phone[i] > '9')
                    return false;
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (email == "")
                return true;

            int at = email.IndexOf('@');
            if (at <= 0)
                return false;
            int dot = email.LastIndexOf('.');
            if (dot < at + 2)
                return false;
            if (dot >= email.Length - 1)
                return false;
            return true;
        }
    }
}

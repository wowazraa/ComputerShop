using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class UsersForm : Form
    {
        private TextBox userNameTextBox;
        private TextBox passwordTextBox;
        private TextBox fullNameTextBox;
        private CheckBox readCheckBox;
        private CheckBox insertCheckBox;
        private CheckBox updateCheckBox;
        private CheckBox deleteCheckBox;
        private CheckBox showInactiveCheckBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button activateButton;
        private Button clearButton;
        private Button savePermissionsButton;
        private DataGridView grid;
        private int selectedId;
        private bool selectedIsAdmin;
        private bool loading;

        public UsersForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Users", 1040, 700);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;

            int y = 16;
            userNameTextBox = UiHelper.AddText(leftPanel, "User name", 30, ref y);
            passwordTextBox = UiHelper.AddText(leftPanel, "Password", 50, ref y);
            passwordTextBox.UseSystemPasswordChar = true;
            fullNameTextBox = UiHelper.AddText(leftPanel, "Full name", 100, ref y);

            readCheckBox = UiHelper.AddCheck(leftPanel, "Read", 16, y);
            insertCheckBox = UiHelper.AddCheck(leftPanel, "Insert", 180, y);
            y += 32;
            updateCheckBox = UiHelper.AddCheck(leftPanel, "Update", 16, y);
            deleteCheckBox = UiHelper.AddCheck(leftPanel, "Delete", 180, y);
            y += 36;

            readCheckBox.CheckedChanged += ReadCheckBox_CheckedChanged;
            insertCheckBox.CheckedChanged += OtherPermissionCheckBox_CheckedChanged;
            updateCheckBox.CheckedChanged += OtherPermissionCheckBox_CheckedChanged;
            deleteCheckBox.CheckedChanged += OtherPermissionCheckBox_CheckedChanged;

            showInactiveCheckBox = UiHelper.AddCheck(leftPanel, "Show inactive", 16, y);
            showInactiveCheckBox.CheckedChanged += ShowInactiveCheckBox_CheckedChanged;
            y += 36;

            addButton = UiHelper.AddButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = UiHelper.AddButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = UiHelper.AddButton(leftPanel, "Delete", 16, y, DeleteButton_Click);
            activateButton = UiHelper.AddButton(leftPanel, "Activate", 178, y, ActivateButton_Click);
            y += 44;
            clearButton = UiHelper.AddButton(leftPanel, "Clear", 16, y, ClearButton_Click);
            y += 44;
            savePermissionsButton = UiHelper.AddButton(leftPanel, "Save Permissions", 16, y, SavePermissionsButton_Click);
            savePermissionsButton.Width = 312;

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Load += UsersForm_Load;
        }

        private void UsersForm_Load(object sender, EventArgs e)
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
            savePermissionsButton.Enabled = Session.Can("Update");
            SetPermissionBoxesEnabled(Session.Can("Update"));
        }

        private void SetPermissionBoxesEnabled(bool enabled)
        {
            readCheckBox.Enabled = enabled;
            insertCheckBox.Enabled = enabled;
            updateCheckBox.Enabled = enabled;
            deleteCheckBox.Enabled = enabled;
        }

        private void LoadGrid()
        {
            SqlParameter activeParameter = new SqlParameter("@IsActive", SqlDbType.Bit);
            activeParameter.Value = !showInactiveCheckBox.Checked;

            DataTable table = Db.GetTable(
                "SELECT UserID, UserName, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete, IsActive " +
                "FROM dbo.Users WHERE IsActive = @IsActive " +
                "ORDER BY UserName",
                activeParameter);

            grid.DataSource = table;
            UiHelper.HideColumns(grid, "UserID", "IsActive");
            grid.ClearSelection();
            grid.CurrentCell = null;
            selectedId = 0;
            selectedIsAdmin = false;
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
            loading = true;
            selectedId = Convert.ToInt32(row["UserID"]);
            selectedIsAdmin = Convert.ToBoolean(row["IsAdmin"]);
            userNameTextBox.Text = row["UserName"].ToString();
            userNameTextBox.ReadOnly = true;
            passwordTextBox.Clear();
            fullNameTextBox.Text = row["FullName"].ToString();
            readCheckBox.Checked = Convert.ToBoolean(row["CanRead"]);
            insertCheckBox.Checked = Convert.ToBoolean(row["CanInsert"]);
            updateCheckBox.Checked = Convert.ToBoolean(row["CanUpdate"]);
            deleteCheckBox.Checked = Convert.ToBoolean(row["CanDelete"]);
            loading = false;

            bool lockAdmin = selectedIsAdmin;
            userNameTextBox.ReadOnly = true;
            SetPermissionBoxesEnabled(Session.Can("Update") && !lockAdmin);
            savePermissionsButton.Enabled = Session.Can("Update") && !lockAdmin;
            deleteButton.Enabled = Session.Can("Delete") && !lockAdmin;
        }

        private void ReadCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (loading)
                return;
            if (readCheckBox.Checked)
                return;

            loading = true;
            insertCheckBox.Checked = false;
            updateCheckBox.Checked = false;
            deleteCheckBox.Checked = false;
            loading = false;
        }

        private void OtherPermissionCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (loading)
                return;

            CheckBox box = sender as CheckBox;
            if (box == null || !box.Checked)
                return;
            readCheckBox.Checked = true;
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
            if (!Session.IsAdmin || !Session.Can("Insert"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!TryReadIdentity(true))
                return;

            try
            {
                SqlParameter[] identity = CreateIdentityParameters(true);
                SqlParameter[] permissions = CreatePermissionParameters();
                SqlParameter[] allParameters = new SqlParameter[identity.Length + permissions.Length];
                for (int i = 0; i < identity.Length; i++)
                    allParameters[i] = identity[i];
                for (int i = 0; i < permissions.Length; i++)
                    allParameters[identity.Length + i] = permissions[i];

                Db.Execute(
                    "INSERT INTO dbo.Users (UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete) " +
                    "VALUES (@UserName, @Password, @FullName, 0, @CanRead, @CanInsert, @CanUpdate, @CanDelete)",
                    allParameters);
                UiHelper.ShowInfo("User added.");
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
            if (!Session.IsAdmin || !Session.Can("Update"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (!TryReadIdentity(false))
                return;

            try
            {
                string password = passwordTextBox.Text.Trim();
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter fullName = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
                fullName.Value = fullNameTextBox.Text;

                if (password == "")
                {
                    Db.Execute(
                        "UPDATE dbo.Users SET FullName = @FullName WHERE UserID = @UserID",
                        fullName, idParameter);
                }
                else
                {
                    SqlParameter passwordParameter = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
                    passwordParameter.Value = password;
                    Db.Execute(
                        "UPDATE dbo.Users SET FullName = @FullName, Password = @Password WHERE UserID = @UserID",
                        fullName, passwordParameter, idParameter);
                }

                UiHelper.ShowInfo("User updated.");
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
            if (!Session.IsAdmin || !Session.Can("Delete"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (selectedIsAdmin)
            {
                UiHelper.ShowWarning("The Admin account cannot be deactivated.");
                return;
            }

            if (!SelectedIsActive())
            {
                UiHelper.ShowWarning("This user is already inactive.");
                return;
            }

            if (!UiHelper.Confirm("Do you want to deactivate this user?"))
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                int rows = Db.Execute(
                    "UPDATE dbo.Users SET IsActive = 0 WHERE UserID = @UserID AND IsAdmin = 0",
                    idParameter);
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The Admin account cannot be deactivated.");
                    return;
                }

                UiHelper.ShowInfo("User deactivated.");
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
            if (!Session.IsAdmin || !Session.Can("Update"))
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
                UiHelper.ShowWarning("This user is already active.");
                return;
            }

            try
            {
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute(
                    "UPDATE dbo.Users SET IsActive = 1 WHERE UserID = @UserID",
                    idParameter);
                UiHelper.ShowInfo("User activated.");
                ClearInputs();
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void SavePermissionsButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin || !Session.Can("Update"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (selectedIsAdmin)
            {
                UiHelper.ShowWarning("The Admin account permissions cannot be changed.");
                return;
            }

            try
            {
                SqlParameter[] permissions = CreatePermissionParameters();
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] allParameters = new SqlParameter[permissions.Length + 1];
                for (int i = 0; i < permissions.Length; i++)
                    allParameters[i] = permissions[i];
                allParameters[permissions.Length] = idParameter;

                int rows = Db.Execute(
                    "UPDATE dbo.Users SET CanRead = @CanRead, CanInsert = @CanInsert, " +
                    "CanUpdate = @CanUpdate, CanDelete = @CanDelete " +
                    "WHERE UserID = @UserID AND IsAdmin = 0",
                    allParameters);
                if (rows == 0)
                {
                    UiHelper.ShowWarning("The Admin account permissions cannot be changed.");
                    return;
                }

                UiHelper.ShowInfo("Permissions saved.");
                int keepId = selectedId;
                LoadGrid();
                SelectRow(keepId);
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

        private bool TryReadIdentity(bool forAdd)
        {
            userNameTextBox.Text = userNameTextBox.Text.Trim();
            fullNameTextBox.Text = fullNameTextBox.Text.Trim();
            passwordTextBox.Text = passwordTextBox.Text.Trim();

            if (forAdd && userNameTextBox.Text == "")
            {
                UiHelper.ShowWarning("User name is required.");
                return false;
            }

            if (fullNameTextBox.Text == "")
            {
                UiHelper.ShowWarning("Full name is required.");
                return false;
            }

            if (forAdd)
            {
                if (passwordTextBox.Text.Length < 4)
                {
                    UiHelper.ShowWarning("Password must be at least 4 characters.");
                    return false;
                }
            }
            else if (passwordTextBox.Text != "" && passwordTextBox.Text.Length < 4)
            {
                UiHelper.ShowWarning("Password must be at least 4 characters.");
                return false;
            }

            return true;
        }

        private SqlParameter[] CreateIdentityParameters(bool includePassword)
        {
            SqlParameter userName = new SqlParameter("@UserName", SqlDbType.NVarChar, 30);
            userName.Value = userNameTextBox.Text;
            SqlParameter fullName = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
            fullName.Value = fullNameTextBox.Text;
            if (!includePassword)
                return new SqlParameter[] { userName, fullName };

            SqlParameter password = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
            password.Value = passwordTextBox.Text;
            return new SqlParameter[] { userName, password, fullName };
        }

        private SqlParameter[] CreatePermissionParameters()
        {
            SqlParameter canRead = new SqlParameter("@CanRead", SqlDbType.Bit);
            canRead.Value = readCheckBox.Checked;
            SqlParameter canInsert = new SqlParameter("@CanInsert", SqlDbType.Bit);
            canInsert.Value = insertCheckBox.Checked;
            SqlParameter canUpdate = new SqlParameter("@CanUpdate", SqlDbType.Bit);
            canUpdate.Value = updateCheckBox.Checked;
            SqlParameter canDelete = new SqlParameter("@CanDelete", SqlDbType.Bit);
            canDelete.Value = deleteCheckBox.Checked;
            return new SqlParameter[] { canRead, canInsert, canUpdate, canDelete };
        }

        private void SelectRow(int userId)
        {
            for (int i = 0; i < grid.Rows.Count; i++)
            {
                DataRowView view = grid.Rows[i].DataBoundItem as DataRowView;
                if (view == null)
                    continue;
                if (Convert.ToInt32(view["UserID"]) != userId)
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
            loading = true;
            selectedId = 0;
            selectedIsAdmin = false;
            userNameTextBox.Clear();
            userNameTextBox.ReadOnly = false;
            passwordTextBox.Clear();
            fullNameTextBox.Clear();
            readCheckBox.Checked = false;
            insertCheckBox.Checked = false;
            updateCheckBox.Checked = false;
            deleteCheckBox.Checked = false;
            loading = false;
            ApplyPermissions();
        }
    }
}

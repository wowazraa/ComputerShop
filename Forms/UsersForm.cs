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
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private DataGridView grid;
        private int selectedId;
        private bool selectedIsAdmin;

        public UsersForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Users", 1040, 620);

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
            this.Load += UsersForm_Load;
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            try
            {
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
                "SELECT UserID, UserName, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete " +
                "FROM dbo.Users ORDER BY UserName");
            UiHelper.FillGrid(grid, table, "UserID");
            selectedId = 0;
            selectedIsAdmin = false;
            userNameTextBox.ReadOnly = false;
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView view = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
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
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter userName = new SqlParameter("@UserName", SqlDbType.NVarChar, 30);
                userName.Value = userNameTextBox.Text.Trim();
                SqlParameter password = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
                password.Value = passwordTextBox.Text;
                SqlParameter fullName = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
                fullName.Value = fullNameTextBox.Text.Trim();
                SqlParameter canRead = new SqlParameter("@CanRead", SqlDbType.Bit);
                canRead.Value = readCheckBox.Checked;
                SqlParameter canInsert = new SqlParameter("@CanInsert", SqlDbType.Bit);
                canInsert.Value = insertCheckBox.Checked;
                SqlParameter canUpdate = new SqlParameter("@CanUpdate", SqlDbType.Bit);
                canUpdate.Value = updateCheckBox.Checked;
                SqlParameter canDelete = new SqlParameter("@CanDelete", SqlDbType.Bit);
                canDelete.Value = deleteCheckBox.Checked;

                Db.Execute(
                    "INSERT INTO dbo.Users (UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete) " +
                    "VALUES (@UserName, @Password, @FullName, 0, @CanRead, @CanInsert, @CanUpdate, @CanDelete)",
                    userName, password, fullName, canRead, canInsert, canUpdate, canDelete);
                UiHelper.ShowInfo("User added.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.NeedRow(selectedId))
                return;

            try
            {
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter fullName = new SqlParameter("@FullName", SqlDbType.NVarChar, 100);
                fullName.Value = fullNameTextBox.Text.Trim();
                SqlParameter password = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
                password.Value = passwordTextBox.Text;
                SqlParameter canRead = new SqlParameter("@CanRead", SqlDbType.Bit);
                canRead.Value = readCheckBox.Checked;
                SqlParameter canInsert = new SqlParameter("@CanInsert", SqlDbType.Bit);
                canInsert.Value = insertCheckBox.Checked;
                SqlParameter canUpdate = new SqlParameter("@CanUpdate", SqlDbType.Bit);
                canUpdate.Value = updateCheckBox.Checked;
                SqlParameter canDelete = new SqlParameter("@CanDelete", SqlDbType.Bit);
                canDelete.Value = deleteCheckBox.Checked;

                Db.Execute(
                    "UPDATE dbo.Users SET FullName = @FullName, " +
                    "Password = CASE WHEN @Password = N'' THEN Password ELSE @Password END, " +
                    "CanRead = CASE WHEN IsAdmin = 1 THEN CanRead ELSE @CanRead END, " +
                    "CanInsert = CASE WHEN IsAdmin = 1 THEN CanInsert ELSE @CanInsert END, " +
                    "CanUpdate = CASE WHEN IsAdmin = 1 THEN CanUpdate ELSE @CanUpdate END, " +
                    "CanDelete = CASE WHEN IsAdmin = 1 THEN CanDelete ELSE @CanDelete END " +
                    "WHERE UserID = @UserID",
                    fullName, password, canRead, canInsert, canUpdate, canDelete, idParameter);
                UiHelper.ShowInfo("User updated.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.NeedRow(selectedId))
                return;

            if (selectedIsAdmin)
            {
                UiHelper.ShowWarning("The Admin account cannot be deleted.");
                return;
            }

            try
            {
                SqlParameter idParameter = new SqlParameter("@UserID", SqlDbType.Int);
                idParameter.Value = selectedId;
                Db.Execute("DELETE FROM dbo.Users WHERE UserID = @UserID AND IsAdmin = 0", idParameter);
                UiHelper.ShowInfo("User deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}

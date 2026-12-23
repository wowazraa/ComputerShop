using System;
using System.Data;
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
        private string selectedUserName;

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

            Label userNameLabel = new Label();
            userNameLabel.Text = "User name";
            userNameLabel.AutoSize = true;
            userNameLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(userNameLabel);

            userNameTextBox = new TextBox();
            userNameTextBox.Location = new Point(16, 38);
            userNameTextBox.Width = 320;
            userNameTextBox.MaxLength = 30;
            leftPanel.Controls.Add(userNameTextBox);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(passwordLabel);

            passwordTextBox = new TextBox();
            passwordTextBox.Location = new Point(16, 92);
            passwordTextBox.Width = 320;
            passwordTextBox.MaxLength = 50;
            passwordTextBox.UseSystemPasswordChar = true;
            leftPanel.Controls.Add(passwordTextBox);

            Label fullNameLabel = new Label();
            fullNameLabel.Text = "Full name";
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(fullNameLabel);

            fullNameTextBox = new TextBox();
            fullNameTextBox.Location = new Point(16, 146);
            fullNameTextBox.Width = 320;
            fullNameTextBox.MaxLength = 100;
            leftPanel.Controls.Add(fullNameTextBox);

            readCheckBox = new CheckBox();
            readCheckBox.Text = "Read";
            readCheckBox.AutoSize = true;
            readCheckBox.Location = new Point(16, 186);
            leftPanel.Controls.Add(readCheckBox);

            insertCheckBox = new CheckBox();
            insertCheckBox.Text = "Insert";
            insertCheckBox.AutoSize = true;
            insertCheckBox.Location = new Point(180, 186);
            leftPanel.Controls.Add(insertCheckBox);

            updateCheckBox = new CheckBox();
            updateCheckBox.Text = "Update";
            updateCheckBox.AutoSize = true;
            updateCheckBox.Location = new Point(16, 214);
            leftPanel.Controls.Add(updateCheckBox);

            deleteCheckBox = new CheckBox();
            deleteCheckBox.Text = "Delete";
            deleteCheckBox.AutoSize = true;
            deleteCheckBox.Location = new Point(180, 214);
            leftPanel.Controls.Add(deleteCheckBox);

            addButton = new Button();
            addButton.Text = "Add";
            addButton.Location = new Point(16, 256);
            addButton.Size = new Size(150, 32);
            addButton.Click += AddButton_Click;
            leftPanel.Controls.Add(addButton);

            updateButton = new Button();
            updateButton.Text = "Update";
            updateButton.Location = new Point(178, 256);
            updateButton.Size = new Size(150, 32);
            updateButton.Click += UpdateButton_Click;
            leftPanel.Controls.Add(updateButton);

            deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Location = new Point(16, 300);
            deleteButton.Size = new Size(150, 32);
            deleteButton.Click += DeleteButton_Click;
            leftPanel.Controls.Add(deleteButton);

            Button clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(178, 300);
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
            grid.DataSource = table;
            grid.Columns["UserID"].Visible = false;
            selectedId = 0;
            selectedIsAdmin = false;
            selectedUserName = "";
            ClearFields();
        }

        private void ClearFields()
        {
            userNameTextBox.Clear();
            passwordTextBox.Clear();
            fullNameTextBox.Clear();
            readCheckBox.Checked = false;
            insertCheckBox.Checked = false;
            updateCheckBox.Checked = false;
            deleteCheckBox.Checked = false;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            selectedId = 0;
            selectedIsAdmin = false;
            selectedUserName = "";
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
            selectedId = Convert.ToInt32(row["UserID"]);
            selectedIsAdmin = Convert.ToBoolean(row["IsAdmin"]);
            selectedUserName = row["UserName"].ToString();
            userNameTextBox.Text = selectedUserName;
            passwordTextBox.Clear();
            fullNameTextBox.Text = row["FullName"].ToString();
            readCheckBox.Checked = Convert.ToBoolean(row["CanRead"]);
            insertCheckBox.Checked = Convert.ToBoolean(row["CanInsert"]);
            updateCheckBox.Checked = Convert.ToBoolean(row["CanUpdate"]);
            deleteCheckBox.Checked = Convert.ToBoolean(row["CanDelete"]);
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!CheckUser(true))
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Users (UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete) " +
                    "VALUES (@UserName, @Password, @FullName, 0, @CanRead, @CanInsert, @CanUpdate, @CanDelete)",
                    Db.P("@UserName", userNameTextBox.Text.Trim()),
                    Db.P("@Password", passwordTextBox.Text),
                    Db.P("@FullName", fullNameTextBox.Text.Trim()),
                    Db.P("@CanRead", readCheckBox.Checked),
                    Db.P("@CanInsert", insertCheckBox.Checked),
                    Db.P("@CanUpdate", updateCheckBox.Checked),
                    Db.P("@CanDelete", deleteCheckBox.Checked));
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
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!UiHelper.NeedRow(selectedId) || !CheckUser(false))
                return;

            if (userNameTextBox.Text.Trim() != selectedUserName)
            {
                UiHelper.ShowWarning("User name cannot be changed.");
                return;
            }

            try
            {
                // Empty password keeps the old password. Admin permissions stay as they are.
                string sql = "UPDATE dbo.Users SET FullName = @FullName";
                if (passwordTextBox.Text != "")
                    sql = sql + ", Password = @Password";
                if (!selectedIsAdmin)
                    sql = sql + ", CanRead = @CanRead, CanInsert = @CanInsert, CanUpdate = @CanUpdate, CanDelete = @CanDelete";
                sql = sql + " WHERE UserID = @UserID";

                Db.Execute(
                    sql,
                    Db.P("@FullName", fullNameTextBox.Text.Trim()),
                    Db.P("@Password", passwordTextBox.Text),
                    Db.P("@CanRead", readCheckBox.Checked),
                    Db.P("@CanInsert", insertCheckBox.Checked),
                    Db.P("@CanUpdate", updateCheckBox.Checked),
                    Db.P("@CanDelete", deleteCheckBox.Checked),
                    Db.P("@UserID", selectedId));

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
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!UiHelper.NeedRow(selectedId))
                return;

            if (selectedIsAdmin)
            {
                UiHelper.ShowWarning("The Admin account cannot be deleted.");
                return;
            }

            if (!UiHelper.Confirm("Delete this user?"))
                return;

            try
            {
                Db.Execute(
                    "DELETE FROM dbo.Users WHERE UserID = @UserID AND IsAdmin = 0",
                    Db.P("@UserID", selectedId));
                UiHelper.ShowInfo("User deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private bool CheckUser(bool needPassword)
        {
            if (userNameTextBox.Text.Trim().Length < 3)
            {
                UiHelper.ShowWarning("User name must be at least 3 characters.");
                return false;
            }

            if (fullNameTextBox.Text.Trim() == "")
            {
                UiHelper.ShowWarning("Please fill in the full name.");
                return false;
            }

            if (needPassword && passwordTextBox.Text == "")
            {
                UiHelper.ShowWarning("Please fill in the password.");
                return false;
            }

            if ((needPassword || !selectedIsAdmin) && !readCheckBox.Checked
                && (insertCheckBox.Checked || updateCheckBox.Checked || deleteCheckBox.Checked))
            {
                UiHelper.ShowWarning("Read must be selected before Insert, Update, or Delete.");
                return false;
            }

            return true;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // UsersForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "UsersForm";
            this.Load += new System.EventHandler(this.UsersForm_Load_1);
            this.ResumeLayout(false);

        }

        private void UsersForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

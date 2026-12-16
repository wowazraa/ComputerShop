using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class LoginForm : Form
    {
        private TextBox userNameTextBox;
        private TextBox passwordTextBox;
        private Button loginButton;

        public LoginForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Login", 440, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.BackColor = UiHelper.PageBack;

            Label userLabel = UiHelper.CreateLabel("User name");
            userLabel.Location = new Point(36, 24);

            userNameTextBox = new TextBox();
            userNameTextBox.Location = new Point(36, 48);
            userNameTextBox.Size = new Size(350, 28);
            userNameTextBox.MaxLength = 30;
            userNameTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Label passwordLabel = UiHelper.CreateLabel("Password");
            passwordLabel.Location = new Point(36, 92);

            passwordTextBox = new TextBox();
            passwordTextBox.Location = new Point(36, 116);
            passwordTextBox.Size = new Size(350, 28);
            passwordTextBox.MaxLength = 50;
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            loginButton = UiHelper.CreateButton("Log In");
            loginButton.Location = new Point(36, 164);
            loginButton.Click += LoginButton_Click;

            content.Controls.Add(userLabel);
            content.Controls.Add(userNameTextBox);
            content.Controls.Add(passwordLabel);
            content.Controls.Add(passwordTextBox);
            content.Controls.Add(loginButton);

            this.Controls.Add(content);
            this.Controls.Add(UiHelper.CreateTitleBar("Computer Shop"));
            this.AcceptButton = loginButton;
            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            userNameTextBox.Focus();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                SqlParameter userParameter = new SqlParameter("@UserName", SqlDbType.NVarChar, 30);
                userParameter.Value = userNameTextBox.Text;
                SqlParameter passwordParameter = new SqlParameter("@Password", SqlDbType.NVarChar, 50);
                passwordParameter.Value = passwordTextBox.Text;

                DataTable table = Db.GetTable(
                    "SELECT UserID, UserName, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete " +
                    "FROM dbo.Users " +
                    "WHERE UserName = @UserName AND IsActive = 1 " +
                    "AND Password = @Password",
                    userParameter,
                    passwordParameter);

                if (table.Rows.Count == 0)
                {
                    UiHelper.ShowWarning("Wrong user name or password.");
                    passwordTextBox.Clear();
                    passwordTextBox.Focus();
                    return;
                }

                Session.SetUser(table.Rows[0]);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}

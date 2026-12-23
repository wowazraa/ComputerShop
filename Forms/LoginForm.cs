using System;
using System.Data;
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

            Label userLabel = new Label();
            userLabel.Text = "User name";
            userLabel.AutoSize = true;
            userLabel.Location = new Point(36, 24);

            userNameTextBox = new TextBox();
            userNameTextBox.Location = new Point(36, 48);
            userNameTextBox.Size = new Size(350, 28);
            userNameTextBox.MaxLength = 30;

            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(36, 92);

            passwordTextBox = new TextBox();
            passwordTextBox.Location = new Point(36, 116);
            passwordTextBox.Size = new Size(350, 28);
            passwordTextBox.MaxLength = 50;
            passwordTextBox.PasswordChar = '*';

            loginButton = new Button();
            loginButton.Text = "Log In";
            loginButton.Location = new Point(36, 164);
            loginButton.Size = new Size(160, 32);
            loginButton.Click += LoginButton_Click;

            content.Controls.Add(userLabel);
            content.Controls.Add(userNameTextBox);
            content.Controls.Add(passwordLabel);
            content.Controls.Add(passwordTextBox);
            content.Controls.Add(loginButton);

            this.Controls.Add(content);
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
                DataTable table = Db.GetTable(
                    "SELECT UserID, UserName, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete " +
                    "FROM dbo.Users WHERE UserName = @UserName AND Password = @Password",
                    Db.P("@UserName", userNameTextBox.Text.Trim()),
                    Db.P("@Password", passwordTextBox.Text));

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
        S
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "LoginForm";
            this.Load += new System.EventHandler(this.LoginForm_Load_1);
            this.ResumeLayout(false);

        }

        private void LoginForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

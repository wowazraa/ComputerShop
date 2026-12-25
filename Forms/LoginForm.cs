// FILE:     Forms/LoginForm.cs
// PURPOSE:  Login window. Checks the user name and password, then opens the
//           main window.
// OPENED BY: Program.cs
// LAYOUT:   Forms/LoginForm.Layout.cs
// CONNECTS: Adapter.Auth (Lib/Adapters/AuthAdapter.cs), Forms/MainForm.cs

using System;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class LoginForm : AppForm
    {
        public LoginForm() : base("")
        {
            BuildLayout();
        }

        private void SignIn()
        {
            string userName = userNameBox.Text.Trim();
            string password = passwordBox.Text;

            if (userName.Length == 0 || password.Length == 0)
            {
                messages.ShowError("Enter your user name and password.");
                return;
            }

            bool good;

            try
            {
                UseWaitCursor = true;
                good = Adapter.Auth.SignIn(userName, password);
            }
            catch (Exception ex)
            {
                messages.ShowError(DbErrors.Describe(ex));
                return;
            }
            finally
            {
                UseWaitCursor = false;
            }

            passwordBox.Clear();

            if (!good)
            {
                messages.ShowError("Wrong user name or password.");
                passwordBox.Focus();
                return;
            }

            messages.Clear();
            OpenDashboard();
        }

        private void OpenDashboard()
        {
            Hide();

            using (MainForm dashboard = new MainForm())
            {
                // Anything except "Sign out" means the user closed the program.
                if (dashboard.ShowDialog() != DialogResult.OK)
                {
                    Close();
                    return;
                }
            }

            Adapter.Auth.SignOut();
            userNameBox.Clear();
            showPassword.Checked = false;
            Show();
            userNameBox.Focus();
        }
    }
}

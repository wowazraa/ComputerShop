using System;
using System.Windows.Forms;
using ComputerShop.Forms;
using ComputerShop.Helpers;

namespace ComputerShop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (MainForm mainForm = new MainForm())
                {
                    DialogResult result = mainForm.ShowDialog();
                    Session.Clear();
                    if (result != DialogResult.Retry)
                        return;
                }
            }
        }
    }
}

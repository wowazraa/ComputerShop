// FILE:     Program.cs
// PURPOSE:  Starting point of the application.
// OPENS:    Forms/LoginForm.cs
// CONNECTS: Components/Theme/ThemeSwitcher.cs, Components/Feedback/ErrorLog.cs
//           (unexpected errors)

using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ComputerShop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Sharp text on screens with 125% or 150% scaling. Must come first.
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => ErrorLog.Show(e.Exception);
            ThemeSwitcher.LoadSaved();

            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                ErrorLog.Show(ex);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}

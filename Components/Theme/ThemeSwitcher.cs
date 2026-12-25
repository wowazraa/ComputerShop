// FILE:     Components/Theme/ThemeSwitcher.cs
// PURPOSE:  Changes between light and dark mode while the program is running
//           and remembers the choice for the next start. Text that the user
//           has typed stays on the screen.
// USED BY:  Program.cs, Components/Buttons/ThemeToggle.cs, all forms
// CONNECTS: Components/Theme/Palette.cs, Theme.cs, Transition.cs

using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ComputerShop
{
    // For components that keep a colour themselves (text boxes, tables, logo).
    // All other components read the colour again each time they are drawn.
    internal interface IThemed
    {
        void ApplyTheme();
    }

    internal static class ThemeSwitcher
    {
        private static readonly string SavedFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ComputerShop", "theme.txt");

        // Called once when the program starts.
        public static void LoadSaved()
        {
            try
            {
                if (File.Exists(SavedFile) &&
                    File.ReadAllText(SavedFile).Trim() == "dark")
                    Theme.Current = Palette.Dark;
            }
            catch (Exception)
            {
                // Without the file the program simply starts in light mode.
            }
        }

        public static void Toggle(Form form)
        {
            Transition.Run(form, () =>
                Use(Theme.IsDark ? Palette.Light : Palette.Dark));

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SavedFile));
                File.WriteAllText(SavedFile, Theme.IsDark ? "dark" : "light");
            }
            catch (Exception)
            {
                // Not being able to save the choice is not a real problem.
            }
        }

        public static void Use(Palette palette)
        {
            Theme.Current = palette;

            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
            {
                ApplyTo(form);
                PaintTitleBar(form);
                form.Invalidate(true);
            }
        }

        private static void ApplyTo(Control control)
        {
            IThemed themed = control as IThemed;
            if (themed != null)
                themed.ApplyTheme();

            foreach (Control child in control.Controls)
                ApplyTo(child);
        }

        // Windows can draw the title bar dark as well.
        public static void PaintTitleBar(Form form)
        {
            int dark = Theme.IsDark ? 1 : 0;
            DwmSetWindowAttribute(form.Handle, 20, ref dark, 4);
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr window, int attribute, ref int value, int size);
    }
}

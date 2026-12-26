// FILE:     Forms/MainForm.cs
// PURPOSE:  Main window after login. Opens the chosen page and shows only the
//           menu items the user may see.
// OPENED BY: Forms/LoginForm.cs
// LAYOUT:   Forms/MainForm.Layout.cs (rail and menu)
// CONNECTS: Modules/ModuleCatalog.cs -> Pages/, Adapter.Auth

using System;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class MainForm : AppForm
    {
        private readonly AppModule[] modules;
        private bool wasWide = true;

        public MainForm() : base(Brand.Name)
        {
            modules = ModuleCatalog.All
                .Where(m => m.IsFor(Adapter.Auth.User)).ToArray();

            BuildLayout();
            Shown += (s, e) => OpenModule(modules[0].Name);
        }

        private PageBase OpenPage
        {
            get
            {
                return pageHost.Controls.OfType<PageBase>()
                    .FirstOrDefault(p => p.Visible);
            }
        }

        private void OpenModule(string name)
        {
            AppModule module = modules.FirstOrDefault(m => m.Name == name);

            if (module == null || (OpenPage != null && !OpenPage.CanLeave()))
                return;

            int from = links.FindIndex(l => l.IsOpen);
            int to = links.FindIndex(l => l.Name == name);

            foreach (NavLink link in links)
                link.Select(link.Name == name);

            // The old page stays until the new one is complete.
            Transition.Run(pageHost, () =>
            {
                Control[] old = pageHost.Controls.Cast<Control>().ToArray();
                module.Create().OpenIn(pageHost);

                foreach (Control control in old)
                    control.Dispose();
            }, from < 0 ? Slide.None : Transition.Along(from, to, true));
        }

        // ---------- Menu ----------

        private void ToggleMenu()
        {
            Transition.Run(this, () => ShowMenu(!menuOpen));
        }

        // In a narrow window the menu closes by itself; the rail stays.
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (menu == null || WindowState == FormWindowState.Minimized)
                return;

            bool wide = ClientSize.Width >= Sizes.HideMenuBelow;
            if (wide != wasWide)
                ShowMenu(wide);

            wasWide = wide;
        }

        // ---------- Leaving ----------

        // OK tells the login window to show again. Closing the window with X
        // ends the program instead.
        private void SignOut()
        {
            if (AskDialog.Ask(this, "Sign out?",
                "You go back to the sign in window.", "Sign out", false))
                DialogResult = DialogResult.OK;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing &&
                OpenPage != null && !OpenPage.CanLeave())
            {
                e.Cancel = true;
                DialogResult = DialogResult.None;
            }
        }
    }
}

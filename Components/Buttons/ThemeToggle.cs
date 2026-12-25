// FILE:     Components/Buttons/ThemeToggle.cs
// PURPOSE:  The sun/moon button that switches between light and dark mode.
//           The icon shows the mode that is on now.
// USED BY:  Forms/LoginForm.Layout.cs, Forms/MainForm.Layout.cs
// CONNECTS: Components/Theme/ThemeSwitcher.cs

using System;

namespace ComputerShop
{
    internal class ThemeToggle : IconButton, IThemed
    {
        public ThemeToggle(bool onRail) : base(Icons.Sun, "", onRail)
        {
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            SetIcon(Theme.IsDark ? Icons.Moon : Icons.Sun,
                Theme.IsDark ? "Switch to light mode" : "Switch to dark mode");
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            ThemeSwitcher.Toggle(FindForm());
        }
    }
}

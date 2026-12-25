// FILE:     Forms/AppForm.cs
// PURPOSE:  Parent of every window: colours, font, title bar and icon.
// EXTENDED: LoginForm.cs, MainForm.cs, AskDialog.cs, ContentDialog.cs

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    // The windows are built in code, so Visual Studio opens the code.
    [DesignerCategory("Code")]
    internal class AppForm : Form
    {
        protected AppForm(string title)
        {
            AutoScaleMode = AutoScaleMode.None;
            Text = title;
            Font = Theme.Body;
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterScreen;
        }

        public override Color BackColor
        {
            get { return Theme.Surface; }
            set { }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ThemeSwitcher.PaintTitleBar(this);
            LogoMark.SetIcon(this);
        }
    }
}

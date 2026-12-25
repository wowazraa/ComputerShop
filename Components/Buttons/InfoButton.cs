// FILE:     Components/Buttons/InfoButton.cs
// PURPOSE:  The small "i" next to the title of a page. It opens a window that
//           explains the page: what it is for, how to use it, what it links to.
// THE TEXT: Handbook/Pages/, one file with the name of the page
// USED BY:  Components/Layout/PageHeader.cs, TopBar.cs
// CONNECTS: Lib/Tools/Handbook.cs, Components/Layout/ContentDialog.cs

using System;
using System.Drawing;

namespace ComputerShop
{
    internal class InfoButton : IconButton
    {
        private readonly HandbookArticle help;

        // Without a text for this page the button stays hidden.
        public InfoButton(string page) : base(Icons.Info, "About this page", false)
        {
            help = Handbook.Page(page);
            Visible = help != null;
            Size = new Size(Sizes.Px(26), Sizes.Px(26));
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            using (ContentDialog dialog = new ContentDialog(
                "Help", help.Title, "About this page"))
                dialog.ShowText(this, help.Text);
        }
    }
}

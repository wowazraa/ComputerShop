// FILE:     Components/Cards/ActionCard.cs
// PURPOSE:  Card with an icon, a title, a short explanation and its buttons.
//           For a page with a few actions instead of a list.
// EXAMPLE:  new ActionCard(Icons.Backup, "Back up", "Saves ...", save)
// USED BY:  Pages/TransferPage.cs, Pages/BackupPage.cs
// BASED ON: Components/Cards/Card.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class ActionCard : Card
    {
        // The height of the card, for the CardGrid around it.
        public const int CardHeight = 196;

        private readonly string glyph, title, text;
        private readonly ButtonRow buttons;

        public ActionCard(
            string glyph, string title, string text, params AppButton[] buttons)
        {
            this.glyph = glyph;
            this.title = title;
            this.text = text;
            this.buttons = new ButtonRow(buttons);
            Controls.Add(this.buttons);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (buttons != null)
                buttons.Location = new Point(
                    Px(20), Height - Px(20) - buttons.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle icon = new Rectangle(Px(20), Px(20), Px(36), Px(36));
            int left = icon.Right + Px(12);

            Draw.Box(g, icon, Radius, Theme.PrimarySoft, Theme.PrimarySoft);
            Draw.Text(g, glyph, Theme.Icon, icon, Theme.PrimaryText, Align.Center);
            Draw.Text(g, title, Theme.Subtitle, new Rectangle(
                left, icon.Top, Width - left - Px(20), icon.Height), Theme.Ink);
            Draw.Lines(g, text, Theme.Body, new Rectangle(
                Px(20), Px(68), Width - Px(40), Px(62)), Theme.Muted);
        }
    }
}

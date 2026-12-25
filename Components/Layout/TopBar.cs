// FILE:     Components/Layout/TopBar.cs
// PURPOSE:  Bar at the top of a form: arrow back, where you are, what
//           you are editing, and the buttons on the right with the help "i".
// USED BY:  Pages/EditPage.Layout.cs
// CONNECTS: Components/Theme/Brand.cs (the name of the shop)

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class TopBar : Area
    {
        private readonly string path, action, item;
        private readonly Control[] buttons;
        private readonly IconButton back =
            new IconButton(Icons.Back, "Back to the list (Esc)", false);

        // path "Products", action "Edit product", item "HP 15". Without goBack
        // there is no arrow.
        public TopBar(string path, string action, string item,
            Action goBack, params Control[] buttons) : base(() => Theme.Sidebar)
        {
            this.path = path;
            this.action = action;
            this.item = item;
            this.buttons = buttons.Concat(new[] { new InfoButton(path) }).ToArray();
            Dock = DockStyle.Top;
            Height = Px(56);
            back.Visible = goBack != null;
            back.Click += (s, e) => goBack();
            Controls.Add(back);
            Controls.AddRange(this.buttons);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            back.Location = new Point(Px(20), (Height - back.Height) / 2);

            // buttons[0] is the one on the far right.
            int right = Width - PagePadding;
            foreach (Control button in buttons)
            {
                button.Location = new Point(
                    right - button.Width, (Height - button.Height) / 2);
                right = button.Left - Px(8);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = back.Visible ? Px(62) : PagePadding;
            int right = buttons[buttons.Length - 1].Left - Gap;

            Draw.Fill(g, new Rectangle(0, Height - 1, Width, 1), Theme.Border);
            Draw.Text(g, Brand.Upper(Brand.Name + " · " + path), Theme.Eyebrow,
                new Rectangle(left, Px(9), right - left, Px(16)), Theme.PrimaryText);

            int width = Math.Min(right - left,
                Draw.TextWidth(action, Theme.Subtitle) + 2);
            Draw.Text(g, action, Theme.Subtitle,
                new Rectangle(left, Px(25), width, Px(22)), Theme.Ink);

            left += width + Px(8);
            if (item != "" && right - left > Px(40))
                Draw.Text(g, item, Theme.Body,
                    new Rectangle(left, Px(26), right - left, Px(22)), Theme.Muted);
        }
    }
}

// FILE:     Components/Layout/PageHeader.cs
// PURPOSE:  Top of every page: name of the shop in small blue letters, title, one
//           line of explanation, the "i" that opens the help, and the main
//           button on the right.
// CONNECTS: Components/Buttons/InfoButton.cs
// USED BY:  Pages/

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class PageHeader : Area
    {
        private readonly TextLabel eyebrow =
            new TextLabel(Brand.Upper(Brand.Name), TextRole.Eyebrow);
        private readonly TextLabel title;
        private readonly TextLabel subtitle;
        private readonly Control action;
        private readonly InfoButton info;

        // action = the main button of the page, or null.
        public PageHeader(string name, string explanation, Control action = null)
        {
            title = new TextLabel(name, TextRole.Title);
            subtitle = new TextLabel(explanation, TextRole.Hint);
            info = new InfoButton(name);
            this.action = action;
            Height = Px(69);
            Controls.AddRange(new Control[] { eyebrow, info, title, subtitle });

            if (action != null)
                Controls.Add(action);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int width = Math.Max(Px(40), Width -
                (action == null ? 0 : action.Width + Gap));

            eyebrow.SetBounds(0, 0, width, Px(16));
            int text = Math.Min(width - info.Width - Px(6),
                Draw.TextWidth(title.Text, Theme.Title) + Px(4));
            title.SetBounds(0, Px(17), text, Px(28));
            info.Location = new Point(text + Px(6), Px(18));
            subtitle.SetBounds(0, Px(47), width, Px(20));

            if (action != null)
                action.SetBounds(Width - action.Width, Px(33), 0, 0,
                    BoundsSpecified.Location);
        }
    }
}

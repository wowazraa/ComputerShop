// FILE:     Components/Buttons/NavButton.cs
// PURPOSE:  One menu item: icon and text. The edit page uses it for its list
//           of sections, with a green tick when a section is complete.
// USED BY:  Forms/MainForm.Layout.cs, Pages/EditPage.Layout.cs
// BASED ON: Components/Buttons/PaintedButton.cs

using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class NavButton : PaintedButton
    {
        private readonly string glyph;
        private readonly Fade select;
        private bool complete;

        public NavButton(string text, string glyph)
        {
            this.glyph = glyph;
            select = new Fade(this);
            Text = text;
            AccessibleName = text;      // keeps "&" for screen readers
            Height = NavHeight;
        }

        // True for the page or section that is open now.
        public bool Selected
        {
            set { select.To(value); }
        }

        public bool Complete
        {
            set { complete = value; Invalidate(); }
        }

        protected override void DrawButton(Graphics g)
        {
            Palette colors = Theme.Current;
            // On the grey page background the light blue needs more strength.
            Color active = Parent.BackColor == colors.Canvas
                ? Draw.Mix(colors.PrimarySoft, colors.Accent, 0.1f)
                : colors.PrimarySoft;
            Color fill = Draw.Mix(
                Draw.Mix(Parent.BackColor, colors.NavHover, Hover.Value),
                active, select.Value);
            Color text = Draw.Mix(
                colors.NavText, colors.NavActiveText, select.Value);

            Draw.Box(g, ClientRectangle, Radius, fill,
                ShowFocusLine ? Theme.PrimaryText : fill);
            Draw.Text(g, glyph, Theme.Icon,
                new Rectangle(Px(12), 0, Px(20), Height), text);
            Draw.Text(g, Text, Theme.BodyMedium,
                new Rectangle(Px(38), 0, Width - Px(42), Height), text);

            if (complete)
                Draw.Text(g, Icons.CheckCircle, Theme.Icon,
                    new Rectangle(Width - Px(30), 0, Px(20), Height),
                    Theme.Success);
        }
    }
}

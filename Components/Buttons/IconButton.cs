// FILE:     Components/Buttons/IconButton.cs
// PURPOSE:  Square button with only an icon and a tooltip. Used in the navy
//           rail (large) and for small actions such as "back".
// EXAMPLE:  new IconButton(Icons.Close, "Close", false)
// BASED ON: Components/Buttons/PaintedButton.cs
// EXTENDED: Components/Buttons/ThemeToggle.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class IconButton : PaintedButton
    {
        private readonly bool onRail;
        private readonly Fade select;
        private readonly ToolTip tip = new ToolTip { InitialDelay = 300 };
        private string glyph;

        // onRail = true when the button lies on the dark rail.
        public IconButton(string glyph, string name, bool onRail)
        {
            this.glyph = glyph;
            this.onRail = onRail;
            select = new Fade(this);
            Size = onRail ? new Size(Px(40), Px(40))
                : new Size(ControlHeight, ControlHeight);
            SetIcon(glyph, name);
        }

        public void SetIcon(string glyph, string name)
        {
            this.glyph = glyph;
            AccessibleName = name;
            tip.SetToolTip(this, name);
            Invalidate();
        }

        // The page that is open now has a blue button.
        public bool Selected
        {
            set { select.To(value); }
        }

        protected override void DrawButton(Graphics g)
        {
            Color back = Parent.BackColor;
            Color hover = onRail
                ? Draw.Mix(back, Color.White, 0.1f) : Theme.SurfaceMuted;
            Color text = onRail ? Theme.RailText : Theme.Ink;
            Color fill = Draw.Mix(Draw.Mix(back, hover, Hover.Value),
                Palette.Light.Primary, select.Value);
            Color border = !ShowFocusLine ? fill
                : onRail ? Color.White : Theme.PrimaryText;

            Draw.Box(g, ClientRectangle, Radius, fill, border);
            Draw.Text(g, glyph, onRail ? Theme.IconLarge : Theme.Icon,
                ClientRectangle, Draw.Mix(text, Color.White, select.Value),
                Align.Center);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                tip.Dispose();

            base.Dispose(disposing);
        }
    }
}

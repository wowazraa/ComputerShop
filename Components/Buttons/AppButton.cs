// FILE:     Components/Buttons/AppButton.cs
// PURPOSE:  The normal button. Kinds: Primary (blue, the main action),
//           Secondary (white with a border), Ghost (only text) and
//           Danger (red text, for delete).
// EXAMPLE:  new AppButton("New product", ButtonKind.Primary, Icons.Add)
// USED BY:  All pages and forms
// BASED ON: Components/Buttons/PaintedButton.cs

using System;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal enum ButtonKind { Primary, Secondary, Ghost, Danger }

    internal class AppButton : PaintedButton
    {
        private ButtonKind kind;
        private string glyph;

        // The icon stands behind the text, for example "Next >".
        public bool IconRight;

        public AppButton(string text, ButtonKind kind, string glyph = null)
        {
            this.kind = kind;
            this.glyph = glyph;
            Height = ControlHeight;
            SetText(text);
        }

        public ButtonKind Kind
        {
            set { kind = value; Invalidate(); }
        }

        public string Glyph
        {
            set { glyph = value; Invalidate(); }
        }

        // Changes the text and makes the button as wide as it needs.
        public void SetText(string text)
        {
            Text = text;
            AccessibleName = text;      // keeps "&" for screen readers
            Width = ContentWidth + Px(28);
        }

        private int ContentWidth
        {
            get
            {
                return Draw.TextWidth(Text, Font) + (glyph == null ? 0 : Px(24));
            }
        }

        protected override void DrawButton(Graphics g)
        {
            Color fill, border, text;
            PickColors(out fill, out border, out text);

            // A pushed button is drawn slightly smaller.
            Rectangle area = Rectangle.Inflate(ClientRectangle,
                -(int)Math.Round(Press.Value * Px(1)),
                -(int)Math.Round(Press.Value * Px(1)));

            Draw.Box(g, area, Radius, fill, border);

            if (ShowFocusLine)
                Draw.Box(g, Rectangle.Inflate(area, -Px(2), -Px(2)), Radius - 1,
                    fill, kind == ButtonKind.Primary
                        ? Color.White : Theme.PrimaryText);

            // The icon and the text are centred together.
            int left = (Width - ContentWidth) / 2;
            int textLeft = left + (glyph == null || IconRight ? 0 : Px(24));

            Draw.Text(g, Text, Font,
                new Rectangle(textLeft, 0, Width - textLeft, Height), text);

            if (glyph != null)
                Draw.Text(g, glyph, Theme.Icon, new Rectangle(
                    IconRight ? left + ContentWidth - Px(16) : left,
                    0, Px(18), Height), text);
        }

        private void PickColors(out Color fill, out Color border, out Color text)
        {
            Color back = Parent == null ? Theme.Surface : Parent.BackColor;
            text = Enabled ? Theme.Ink : Theme.Disabled;

            if (!Enabled)
            {
                fill = kind == ButtonKind.Ghost ? back : Theme.SurfaceMuted;
                border = kind == ButtonKind.Ghost ? back : Theme.Border;
            }
            else if (kind == ButtonKind.Primary)
            {
                fill = border = Draw.Mix(
                    Theme.Primary, Theme.PrimaryHover, Hover.Value);
                text = Color.White;
            }
            else if (kind == ButtonKind.Ghost)
            {
                fill = border = Draw.Mix(back, Theme.SurfaceMuted, Hover.Value);
            }
            else if (kind == ButtonKind.Danger)
            {
                fill = Draw.Mix(back, Theme.DangerSoft, Hover.Value);
                border = Draw.Mix(Theme.InputBorder, Theme.Danger, Hover.Value);
                text = Theme.Danger;
            }
            else
            {
                fill = Draw.Mix(Theme.Surface, Theme.SurfaceMuted, Hover.Value);
                border = Theme.InputBorder;
            }
        }
    }
}

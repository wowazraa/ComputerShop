// FILE:     Components/Layout/TextLabel.cs
// PURPOSE:  Text with a fixed role (title, heading, hint ...). The role
//           decides the font and colour, so the same kind of text looks the
//           same everywhere and follows light and dark mode.
// EXAMPLE:  new TextLabel("Products", TextRole.Title)
// USED BY:  All pages, forms and components

using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal enum TextRole { Eyebrow, Title, Subtitle, Heading, Body, Hint, Group }

    internal class TextLabel : Label
    {
        private readonly TextRole role;
        private readonly bool wrap;

        public TextLabel(string text, TextRole role, bool wrap = false)
        {
            this.role = role;
            this.wrap = wrap;
            AutoSize = false;
            Margin = Padding.Empty;
            UseMnemonic = false;
            Font = PickFont();
            Text = text;
            Height = Font.Height + Sizes.Px(2);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        private Font PickFont()
        {
            switch (role)
            {
                case TextRole.Eyebrow: return Theme.Eyebrow;
                case TextRole.Title: return Theme.Title;
                case TextRole.Subtitle: return Theme.Subtitle;
                case TextRole.Heading: return Theme.Heading;
                case TextRole.Group: return Theme.Eyebrow;
                default: return Theme.Body;
            }
        }

        private Color PickColor()
        {
            switch (role)
            {
                case TextRole.Eyebrow: return Theme.PrimaryText;
                case TextRole.Hint:
                case TextRole.Group: return Theme.Muted;
                default: return Theme.Ink;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle inside = new Rectangle(Padding.Left, Padding.Top,
                Width - Padding.Horizontal, Height - Padding.Vertical);

            if (wrap)
                Draw.Lines(e.Graphics, Text, Font, inside, PickColor());
            else
                Draw.Text(e.Graphics, Text, Font, inside, PickColor());
        }
    }
}

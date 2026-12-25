// FILE:     Components/Inputs/FieldFrame.cs
// PURPOSE:  Rounded frame around a text box. The border turns blue while the
//           user types. Can show an icon, for example for search.
// EXAMPLE:  new FieldFrame(new HintTextBox("Search"), Icons.Search)
// CONNECTS: Components/Inputs/HintTextBox.cs
// USED BY:  Components/Inputs/FieldBox.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class FieldFrame : Area
    {
        private readonly TextBox inner;
        private readonly string glyph;
        private readonly Fade focus;
        private bool wrong;

        public FieldFrame(TextBox inner, string glyph = null)
        {
            this.inner = inner;
            this.glyph = glyph;
            focus = new Fade(this);

            Height = ControlHeight;
            Cursor = Cursors.IBeam;
            Controls.Add(inner);

            inner.Enter += (s, e) => focus.To(true);
            inner.Leave += (s, e) => focus.To(false);
            Click += (s, e) => inner.Focus();
            PlaceInner();
        }

        // A red border, set by FieldBox.
        public bool Wrong
        {
            set { wrong = value; Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            PlaceInner();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Field(e.Graphics, ClientRectangle, focus.Value, wrong);

            if (glyph != null)
                Draw.Text(e.Graphics, glyph, Theme.Icon,
                    new Rectangle(Px(10), 0, Px(20), Height), Theme.Muted);
        }

        private void PlaceInner()
        {
            if (inner == null)
                return;

            int left = glyph == null ? Px(10) : Px(34);
            int width = Math.Max(10, Width - left - Px(10));

            if (inner.Multiline)
                inner.SetBounds(left, Px(8), width, Math.Max(10, Height - Px(16)));
            else
                inner.SetBounds(left, (Height - inner.Height) / 2, width, inner.Height);
        }
    }
}

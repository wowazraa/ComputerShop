// FILE:     Components/Inputs/FieldBox.Layout.cs
// PURPOSE:  Size and look of an input: the label above it, and below it the
//           note or what is wrong.
// PART OF:  Components/Inputs/FieldBox.cs (the values are there)

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class FieldBox
    {
        private int LabelHeight
        {
            get { return check != null ? 0 : Px(20); }
        }

        private int InputHeight
        {
            get
            {
                switch (Field.Kind)
                {
                    case FieldKind.LongText: return Px(88);
                    case FieldKind.Picture: return Px(112);
                    case FieldKind.Pick: return Px(64);
                    default: return ControlHeight;
                }
            }
        }

        public int HeightFor(int width)
        {
            bool textBelow = (problem ?? Field.Note) != null;
            return LabelHeight + InputHeight + (textBelow ? Px(20) : 0);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            (frame ?? Input).SetBounds(0, LabelHeight, Width, InputHeight);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            if (check == null)
            {
                Rectangle label = new Rectangle(0, 0, Width, Px(16));
                Draw.Text(g, Field.Label, Theme.SmallMedium, label, Theme.Muted);

                label.X = Draw.TextWidth(Field.Label, Theme.SmallMedium) + Px(3);
                if (Field.Required)
                    Draw.Text(g, "*", Theme.SmallMedium, label, Theme.Danger);
            }

            int left = check != null ? Px(26) : 0;
            Draw.Text(g, problem ?? Field.Note ?? "", Theme.Small,
                new Rectangle(left, LabelHeight + InputHeight + Px(3),
                    Width - left, Px(17)),
                problem == null ? Theme.Muted : Theme.Danger);
        }
    }
}

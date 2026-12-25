// FILE:     Components/Inputs/CheckField.cs
// PURPOSE:  Checkbox in the theme colours. Works like a normal CheckBox.
// USED BY:  Components/Inputs/FieldBox.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class CheckField : CheckBox
    {
        private readonly Fade tick;

        public CheckField(string text)
        {
            tick = new Fade(this);
            Text = text;
            Font = Theme.Body;
            Cursor = Cursors.Hand;
            Size = new Size(Draw.TextWidth(text, Font) + Px(32), Px(28));

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            tick.To(Checked);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Surface : Parent.BackColor);

            Color on = Enabled ? Theme.Primary : Theme.Disabled;
            Color line = Focused && ShowFocusCues
                ? Theme.PrimaryText : Draw.Mix(Theme.InputBorder, on, tick.Value);
            Rectangle box = new Rectangle(0, (Height - Px(18)) / 2, Px(18), Px(18));

            Draw.Box(g, box, Px(4),
                Draw.Mix(Theme.Surface, on, tick.Value), line);

            if (tick.Value > 0.3f)
                Draw.Text(g, Icons.Check, Theme.IconSmall, box,
                    Color.White, Align.Center);

            Draw.Text(g, Text, Font,
                new Rectangle(Px(26), 0, Width - Px(26), Height),
                Enabled ? Theme.Ink : Theme.Muted);
        }
    }
}

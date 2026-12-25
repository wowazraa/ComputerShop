// FILE:     Components/Buttons/PaintedButton.cs
// PURPOSE:  Parent of all buttons. Gives every button the same mouse-over,
//           press and keyboard behaviour, so it is written only once.
// EXTENDED: AppButton.cs, IconButton.cs, NavButton.cs
// CONNECTS: Components/Theme/Motion.cs (Fade)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal abstract class PaintedButton : Button
    {
        protected readonly Fade Hover;
        protected readonly Fade Press;

        protected PaintedButton()
        {
            Hover = new Fade(this);
            Press = new Fade(this, Motion.Press);
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            UseMnemonic = false;        // "&" in a name is only a letter

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected abstract void DrawButton(Graphics g);

        // True while the user moves through the window with the Tab key.
        protected bool ShowFocusLine
        {
            get { return Focused && ShowFocusCues; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Theme.Surface : Parent.BackColor);
            DrawButton(e.Graphics);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Hover.To(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Hover.To(false);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Press.To(true);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            Press.To(false);
            base.OnMouseUp(e);
        }
    }
}

// FILE:     Components/Layout/ScrollStrip.cs
// PURPOSE:  Thin scroll bar in the theme colours. Invisible when everything
//           fits on the screen.
// USED BY:  Components/Layout/ScrollArea.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class ScrollStrip : Control
    {
        private readonly Fade hover;
        private int total = 1, view = 1, position;
        private int grabOffset = -1;

        // Tells the owner the new position while the user drags.
        public event Action<int> Moved;

        public ScrollStrip()
        {
            hover = new Fade(this);
            Width = Px(12);
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
        }

        public bool Needed
        {
            get { return total > view; }
        }

        // total = everything, view = what fits, position = first visible part.
        public void SetRange(int total, int view, int position)
        {
            this.total = Math.Max(1, total);
            this.view = Math.Max(1, view);
            this.position = position;
            Invalidate();
        }

        private Rectangle Thumb()
        {
            int height = Math.Max(Px(28), (int)((long)Height * view / total));
            int room = Height - height;
            int top = total == view ? 0
                : (int)((long)room * position / (total - view));

            return new Rectangle(Px(3), Math.Max(0, Math.Min(room, top)),
                Px(6), height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Theme.Surface : Parent.BackColor);

            if (!Needed)
                return;

            Color color = Draw.Mix(Theme.InputBorder, Theme.Muted, hover.Value);
            Draw.Box(e.Graphics, Thumb(), Px(3), color, color);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hover.To(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover.To(false);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Rectangle thumb = Thumb();
            grabOffset = thumb.Contains(thumb.X, e.Y)
                ? e.Y - thumb.Y : thumb.Height / 2;
            MoveTo(e.Y);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (grabOffset >= 0)
                MoveTo(e.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            grabOffset = -1;
        }

        private void MoveTo(int y)
        {
            int room = Height - Thumb().Height;

            if (!Needed || room <= 0)
                return;

            int next = (int)Math.Round(
                (y - grabOffset) * (double)(total - view) / room);
            position = Math.Max(0, Math.Min(total - view, next));
            Invalidate();

            if (Moved != null)
                Moved(position);
        }
    }
}

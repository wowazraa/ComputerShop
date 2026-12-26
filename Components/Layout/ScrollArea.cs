// FILE:     Components/Layout/ScrollArea.cs
// PURPOSE:  Shows content that can be higher than the window, with the thin
//           scroll bar. The content always gets at least the full height.
// EXAMPLE:  new ScrollArea(stack)
// CONNECTS: Components/Layout/ScrollStrip.cs, Area.cs (IFitHeight)
// USED BY:  Pages/PageBase.cs, Components/Inputs/FormCard.cs, the menu

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class ScrollArea : Area
    {
        private readonly ScrollStrip strip = new ScrollStrip();
        private readonly Control content;
        private int offset;

        public ScrollArea(Control content)
        {
            this.content = content;
            Dock = DockStyle.Fill;
            strip.Moved += position => ScrollTo(position);
            Controls.Add(strip);
            Controls.Add(content);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (content == null || Width < 10 || Height < 10)
                return;

            int height = Math.Max(Height, HeightOf(content, Width));
            offset = Math.Max(0, Math.Min(offset, height - Height));
            content.SetBounds(0, -offset, Width, height);
            content.PerformLayout();

            // The bar lies over the empty margin on the right.
            strip.SetBounds(Width - strip.Width, 0, strip.Width, Height);
            strip.SetRange(height, Height, offset);
            strip.Visible = height > Height;
        }

        public void ScrollBy(int distance)
        {
            ScrollTo(offset + distance);
        }

        private void ScrollTo(int position)
        {
            int next = Math.Max(0, Math.Min(content.Height - Height, position));

            if (next == offset)
                return;

            offset = next;
            content.Top = -offset;
            strip.SetRange(content.Height, Height, offset);

            // Draw at once, so that nothing lags behind the mouse wheel.
            Update();
        }

        // Scrolls until the control can be seen, for example with the Tab key.
        public static void Reveal(Control control)
        {
            for (Control c = control.Parent; c != null; c = c.Parent)
            {
                ScrollArea area = c as ScrollArea;
                if (area == null)
                    continue;

                int top = area.PointToClient(
                    control.PointToScreen(Point.Empty)).Y;
                int bottom = top + control.Height;

                if (bottom > area.Height)
                    area.ScrollBy(bottom - area.Height + Sizes.Gap);
                else if (top < 0)
                    area.ScrollBy(top - Sizes.Gap);

                return;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(-e.Delta * Sizes.Px(80) / 120);

            HandledMouseEventArgs handled = e as HandledMouseEventArgs;
            if (handled != null)
                handled.Handled = true;
        }
    }
}

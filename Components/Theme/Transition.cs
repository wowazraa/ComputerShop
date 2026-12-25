// FILE:     Components/Theme/Transition.cs
// PURPOSE:  Changes a part of the window without any flicker. A picture of the
//           old state covers the window while the new state is built and drawn
//           behind it. Then the picture fades out, and can slide a little to
//           one side. Half-finished screens are never visible.
// EXAMPLE:  Transition.Run(pageHost, () => ShowPage(page), Slide.Left);
// DIRECTION: Forward = Left, back = Right. In a vertical list: Up and Down.
// USED BY:  Dark/light switch, opening pages, the edit page, the menu, tabs
//           and messages. Every larger change must go through here.
// CONNECTS: Components/Theme/Snapshot.cs (the picture), Motion.cs

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ComputerShop
{
    // Where the old picture goes.
    internal enum Slide { None, Left, Right, Up, Down }

    internal static class Transition
    {
        private static bool running;

        public static void Run(
            Control area, Action change, Slide slide = Slide.None)
        {
            Run(area, area.ClientRectangle, change, slide);
        }

        // part = the piece of the area that changes.
        public static void Run(Control area, Rectangle part, Action change,
            Slide slide = Slide.None)
        {
            // A change inside another change is already covered.
            if (running)
            {
                change();
                return;
            }

            running = true;

            try
            {
                Rectangle place = VisiblePlace(area, part);

                if (place.IsEmpty)
                {
                    Quietly(area, change);
                    return;
                }

                using (Snapshot cover = new Snapshot(area.FindForm(), place))
                {
                    change();
                    Redraw(area);
                    cover.FadeOut(slide);
                }
            }
            finally
            {
                running = false;
            }
        }

        // For things in a row: which way to go from one place to another.
        public static Slide Along(int from, int to, bool vertical)
        {
            return from == to ? Slide.None : vertical
                ? (to > from ? Slide.Up : Slide.Down)
                : (to > from ? Slide.Left : Slide.Right);
        }

        // Changes something in one step, without drawing the steps between.
        public static void Quietly(Control area, Action change)
        {
            if (!area.IsHandleCreated || !area.Visible)
            {
                change();
                return;
            }

            SendMessage(area.Handle, SetRedraw, 0, 0);

            try
            {
                change();
            }
            finally
            {
                SendMessage(area.Handle, SetRedraw, 1, 0);
                Redraw(area);
            }
        }

        // The place on the screen, or empty when nothing can be animated.
        private static Rectangle VisiblePlace(Control area, Rectangle part)
        {
            Form form = area.FindForm();

            if (!Motion.Enabled || form == null || !form.Visible ||
                !area.Visible || form.WindowState == FormWindowState.Minimized)
                return Rectangle.Empty;

            // For a whole window the title bar changes as well.
            Rectangle place = area == form
                ? form.Bounds : area.RectangleToScreen(part);

            return Rectangle.Intersect(place,
                form.WindowState == FormWindowState.Maximized
                    ? Screen.FromControl(form).WorkingArea
                    : SystemInformation.VirtualScreen);
        }

        // Draws the area and everything in it right now.
        private static void Redraw(Control area)
        {
            RedrawWindow(area.Handle, IntPtr.Zero, IntPtr.Zero,
                Invalidate | Erase | AllChildren | UpdateNow);
        }

        private const int SetRedraw = 0x000B;
        private const uint Invalidate = 0x0001, Erase = 0x0004,
            AllChildren = 0x0080, UpdateNow = 0x0100;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(
            IntPtr window, int message, int first, int second);

        [DllImport("user32.dll")]
        private static extern bool RedrawWindow(
            IntPtr window, IntPtr area, IntPtr region, uint flags);
    }
}

// FILE:     Components/Theme/Snapshot.cs
// PURPOSE:  A picture of a part of the screen that lies on top of the window
//           and can fade out and slide. Windows gets the finished picture before the
//           cover is shown, so it never flashes empty.
// USED BY:  Components/Theme/Transition.cs

using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class Snapshot : NativeWindow, IDisposable
    {
        private readonly Rectangle place;
        private readonly IntPtr screen;
        private readonly IntPtr memory;
        private readonly IntPtr picture;
        private readonly IntPtr oldPicture;

        public Snapshot(Form owner, Rectangle place)
        {
            this.place = place;
            screen = GetDC(IntPtr.Zero);
            memory = CreateCompatibleDC(screen);
            picture = CreateCompatibleBitmap(screen, place.Width, place.Height);
            oldPicture = SelectObject(memory, picture);
            BitBlt(memory, 0, 0, place.Width, place.Height,
                screen, place.X, place.Y, 0x00CC0020);

            CreateHandle(new CreateParams
            {
                Style = unchecked((int)0x80000000),         // no border
                // layered, clicks go through, not in the task bar, no focus
                ExStyle = 0x80000 | 0x20 | 0x80 | 0x8000000,
                Parent = owner.Handle,
                X = place.X, Y = place.Y,
                Width = place.Width, Height = place.Height
            });

            Show(1, Slide.None, 0);
            ShowWindow(Handle, 8);                          // without focus
            DwmFlush();
        }

        public void FadeOut(Slide slide)
        {
            int duration = slide == Slide.None ? Motion.Page : Motion.Slide;
            Stopwatch clock = Stopwatch.StartNew();

            while (clock.ElapsedMilliseconds < duration)
            {
                float done = Motion.EaseOut(
                    clock.ElapsedMilliseconds / (float)duration);
                Show(1 - done, slide, (int)(Sizes.Px(48) * done));

                // Wait for the next picture of the monitor.
                if (DwmFlush() != 0)
                    Thread.Sleep(10);
            }
        }

        // moved = how far the picture has gone. What leaves the place is cut
        // off, so it never covers the menu next to it.
        private void Show(float opacity, Slide slide, int moved)
        {
            int x = slide == Slide.Left ? -moved : slide == Slide.Right ? moved : 0;
            int y = slide == Slide.Up ? -moved : slide == Slide.Down ? moved : 0;
            Point position = new Point(
                place.X + Math.Max(0, x), place.Y + Math.Max(0, y));
            Point start = new Point(Math.Max(0, -x), Math.Max(0, -y));
            Size size = new Size(Math.Max(1, place.Width - Math.Abs(x)),
                Math.Max(1, place.Height - Math.Abs(y)));
            Blend blend = new Blend { Opacity = (byte)(opacity * 255) };

            UpdateLayeredWindow(Handle, screen, ref position, ref size,
                memory, ref start, 0, ref blend, 2);
        }

        public void Dispose()
        {
            DestroyHandle();
            SelectObject(memory, oldPicture);
            DeleteObject(picture);
            DeleteDC(memory);
            ReleaseDC(IntPtr.Zero, screen);
        }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct Blend
        {
            public byte Operation, Flags, Opacity, Format;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr window);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr window, IntPtr dc);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr window, int command);

        [DllImport("user32.dll")]
        private static extern bool UpdateLayeredWindow(IntPtr window,
            IntPtr screen, ref Point position, ref Size size, IntPtr source,
            ref Point start, int key, ref Blend blend, int flags);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleDC(IntPtr dc);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateCompatibleBitmap(
            IntPtr dc, int width, int height);

        [DllImport("gdi32.dll")]
        private static extern IntPtr SelectObject(IntPtr dc, IntPtr item);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr item);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteDC(IntPtr dc);

        [DllImport("gdi32.dll")]
        private static extern bool BitBlt(IntPtr target, int x, int y,
            int width, int height, IntPtr source, int fromX, int fromY, int mode);

        [DllImport("dwmapi.dll")]
        private static extern int DwmFlush();
    }
}

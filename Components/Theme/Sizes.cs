// FILE:     Components/Theme/Sizes.cs
// PURPOSE:  Height, width, padding, margin and corner sizes of all components,
//           measured from the Medora admin panel.
// HOW:      Px(32) means 32 pixels on a normal screen. On a screen with 150%
//           scaling it becomes 48, so everything stays sharp.
// USED BY:  Every component, page and form (using static ...Sizes)

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal static class Sizes
    {
        private static readonly float Factor = ReadScreenFactor();

        // Heights
        public static readonly int ControlHeight = Px(32);  // button, input, list
        public static readonly int NavHeight = Px(36);      // menu item
        public static readonly int RowHeight = Px(48);      // table row
        public static readonly int HeadHeight = Px(36);     // table heading

        // Space
        public static readonly int PagePadding = Px(24);
        public static readonly int CardPadding = Px(13);
        public static readonly int Gap = Px(10);            // between cards
        public static readonly int CellPadding = Px(12);

        // Widths
        public static readonly int RailWidth = Px(56);
        public static readonly int MenuWidth = Px(264);

        // Corners
        public static readonly int Radius = Px(4);          // button, input
        public static readonly int CardRadius = Px(6);

        // Below these widths the window shows less next to each other.
        public static readonly int HideMenuBelow = Px(1080);

        public static int Px(int pixels)
        {
            return (int)Math.Round(pixels * Factor);
        }

        // Padding or margin in the order left, top, right, bottom.
        public static Padding Space(int left, int top, int right, int bottom)
        {
            return new Padding(Px(left), Px(top), Px(right), Px(bottom));
        }

        private static float ReadScreenFactor()
        {
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                return g.DpiX / 96f;
        }
    }
}

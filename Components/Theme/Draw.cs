// FILE:     Components/Theme/Draw.cs
// PURPOSE:  Drawing helpers shared by all components: rounded box, text,
//           input frame and mixing two colours.
// USED BY:  All components

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ComputerShop
{
    internal enum Align { Left, Center, Right }

    internal static class Draw
    {
        private const TextFormatFlags TextFlags =
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding |
            TextFormatFlags.EndEllipsis;

        private const TextFormatFlags LineFlags = TextFormatFlags.WordBreak |
            TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

        // Without a drawing surface Windows measures every text too wide.
        private static readonly Graphics Ruler = Graphics.FromHwnd(IntPtr.Zero);

        // One line of text, centred vertically in the area.
        public static void Text(Graphics g, string text, Font font,
            Rectangle area, Color color, Align align = Align.Left)
        {
            TextFormatFlags side = align == Align.Center
                ? TextFormatFlags.HorizontalCenter
                : align == Align.Right
                    ? TextFormatFlags.Right : TextFormatFlags.Left;

            TextRenderer.DrawText(g, text, font, area, color, TextFlags | side);
        }

        public static int TextWidth(string text, Font font)
        {
            // EndEllipsis would reserve room for the dots.
            return TextRenderer.MeasureText(Ruler, text, font,
                new Size(int.MaxValue, int.MaxValue),
                TextFlags & ~TextFormatFlags.EndEllipsis).Width + 1;
        }

        // Text over several lines.
        public static void Lines(
            Graphics g, string text, Font font, Rectangle area, Color color)
        {
            TextRenderer.DrawText(g, text, font, area, color, LineFlags);
        }

        public static int LinesHeight(string text, Font font, int width)
        {
            return TextRenderer.MeasureText(Ruler, text, font,
                new Size(width, int.MaxValue), LineFlags).Height;
        }

        // Rounded, smooth box with a one pixel border.
        public static void Box(
            Graphics g, Rectangle area, int radius, Color fill, Color border)
        {
            if (area.Width < 3 || area.Height < 3)
                return;

            area.Width -= 1;
            area.Height -= 1;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = RoundedBox(area, radius))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            g.SmoothingMode = SmoothingMode.Default;
        }

        public static GraphicsPath RoundedBox(Rectangle area, int radius)
        {
            int size = Math.Min(radius * 2, Math.Min(area.Width, area.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(area.Left, area.Top, size, size, 180, 90);
            path.AddArc(area.Right - size, area.Top, size, size, 270, 90);
            path.AddArc(area.Right - size, area.Bottom - size, size, size, 0, 90);
            path.AddArc(area.Left, area.Bottom - size, size, size, 90, 90);
            path.CloseFigure();
            return path;
        }

        // The frame around text inputs and drop-down lists.
        public static void Field(
            Graphics g, Rectangle area, float focus, bool wrong)
        {
            Color active = wrong ? Theme.Danger : Theme.PrimaryText;
            Box(g, area, Sizes.Radius, Theme.Surface,
                Mix(wrong ? active : Theme.InputBorder, active, focus));

            // A second line makes the focused input easy to see.
            if (focus > 0.5f)
                Box(g, Rectangle.Inflate(area, -1, -1), Sizes.Radius - 1,
                    Theme.Surface, active);
        }

        public static void Fill(Graphics g, Rectangle area, Color color)
        {
            using (SolidBrush brush = new SolidBrush(color))
                g.FillRectangle(brush, area);
        }

        // amount 0 = first colour, amount 1 = second colour.
        public static Color Mix(Color first, Color second, float amount)
        {
            return Color.FromArgb(
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount));
        }
    }
}

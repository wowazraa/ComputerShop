// FILE:     Components/Charts/AreaChart.cs
// PURPOSE:  Line over time with a soft area below it. Shows the month and
//           the exact value under the mouse.
// USED BY:  Pages/HomePage.cs ("Sales per month")
// BASED ON: Components/Charts/Chart.cs

using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class AreaChart : Chart
    {
        private const int Lines = 4;

        private Rectangle Plot
        {
            get { return new Rectangle(Px(50), Px(8), Width - Px(56), Height - Px(34)); }
        }

        protected override string NameOf(DataRow row)
        {
            return ((DateTime)row["Month"]).ToString("MMM yy", CultureInfo.InvariantCulture);
        }

        protected override void DrawChart(Graphics g)
        {
            Rectangle plot = Plot;
            decimal top = RoundUp(Most);

            using (Pen grid = new Pen(Theme.Border) { DashStyle = DashStyle.Dash })
            {
                for (int i = 0; i <= Lines; i++)
                {
                    int y = plot.Bottom - plot.Height * i / Lines;
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    Draw.Text(g, (top * i / Lines).ToString("N0"), Theme.Tiny,
                        new Rectangle(0, y - Px(8), Px(42), Px(16)),
                        Theme.Muted, Align.Right);
                }
            }

            PointF[] points = Values.Select((v, i) => new PointF(
                X(i), plot.Bottom - (float)(plot.Height * v / top))).ToArray();
            PointF[] area = points.Concat(new[]
            {
                new PointF(plot.Right, plot.Bottom), new PointF(plot.Left, plot.Bottom)
            }).ToArray();

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(36, Theme.Accent)))
                g.FillPolygon(brush, area);
            using (Pen pen = new Pen(Theme.Accent, Px(2)) { LineJoin = LineJoin.Round })
                g.DrawLines(pen, points);

            if (Hover >= 0)
                DrawMark(g, points[Hover], plot);

            g.SmoothingMode = SmoothingMode.Default;
            DrawDays(g, plot);
        }

        private static void DrawMark(Graphics g, PointF point, Rectangle plot)
        {
            using (Pen line = new Pen(Theme.Muted))
                g.DrawLine(line, point.X, plot.Top, point.X, plot.Bottom);

            Rectangle dot = new Rectangle(
                (int)point.X - Px(5), (int)point.Y - Px(5), Px(11), Px(11));
            Draw.Box(g, dot, Px(5), Theme.Accent, Theme.Surface);
        }

        private void DrawDays(Graphics g, Rectangle plot)
        {
            int count = Math.Max(2, Math.Min(6, plot.Width / Px(70)));

            for (int i = 0; i < count; i++)
            {
                int index = (Values.Length - 1) * i / (count - 1);
                int left = Math.Min(Width - Px(60), (int)X(index) - Px(30));
                Draw.Text(g, Names[index], Theme.Tiny,
                    new Rectangle(left, plot.Bottom + Px(8), Px(60), Px(16)),
                    Theme.Muted, i == count - 1 ? Align.Right : Align.Center);
            }
        }

        private float X(int index)
        {
            return Plot.Left + Plot.Width * (float)index / (Values.Length - 1);
        }

        // 31,775 becomes 40,000: a number that divides well by four.
        private static decimal RoundUp(decimal value)
        {
            decimal step = 4;
            while (step * 10 < value)
                step *= 10;

            return Math.Ceiling(value / step) * step;
        }

        protected override int Find(Point mouse)
        {
            float part = (mouse.X - Plot.Left) / (float)Math.Max(1, Plot.Width);
            return (int)Math.Round(
                Math.Max(0, Math.Min(1, part)) * (Values.Length - 1));
        }
    }
}

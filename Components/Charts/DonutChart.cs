// FILE:     Components/Charts/DonutChart.cs
// PURPOSE:  Ring that shows parts of a whole, with the total in the middle
//           and a list of names and percentages next to it.
// USED BY:  Pages/HomePage.cs ("Repairs by status")
// BASED ON: Components/Charts/Chart.cs

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DonutChart : Chart
    {
        private const int Row = 28;

        private Rectangle Ring
        {
            get
            {
                int size = Math.Min(Height - Px(12), Math.Min(Px(150), Width / 2));
                return new Rectangle(Px(10), (Height - size) / 2, size, size);
            }
        }

        private int ListTop
        {
            get { return (Height - Values.Length * Px(Row)) / 2; }
        }

        protected override void DrawChart(Graphics g)
        {
            Rectangle ring = Ring;
            float line = ring.Width * 0.13f;
            RectangleF middle = RectangleF.Inflate(ring, -line / 2, -line / 2);
            decimal total = Values.Sum();
            float angle = -90;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            for (int i = 0; i < Values.Length; i++)
            {
                float part = (float)(Values[i] / total) * 360;
                // A small gap keeps neighbours apart.
                float gap = Values.Length > 1 ? 2 : 0;

                using (Pen pen = new Pen(ColorOf(i), i == Hover ? line * 1.15f : line))
                    g.DrawArc(pen, middle, angle + gap / 2, Math.Max(1, part - gap));

                angle += part;
            }
            g.SmoothingMode = SmoothingMode.Default;

            int center = ring.Top + ring.Height / 2;
            Draw.Text(g, total.ToString("N0"), Theme.Title,
                new Rectangle(ring.Left, center - Px(24), ring.Width, Px(28)),
                Theme.Ink, Align.Center);
            Draw.Text(g, "Total", Theme.Small,
                new Rectangle(ring.Left, center + Px(3), ring.Width, Px(18)),
                Theme.Muted, Align.Center);

            DrawList(g, ring.Right + Px(28), total);
        }

        private void DrawList(Graphics g, int left, decimal total)
        {
            for (int i = 0; i < Values.Length; i++)
            {
                Rectangle row = new Rectangle(left, ListTop + i * Px(Row),
                    Width - left - Px(6), Px(Row));

                Draw.Box(g, new Rectangle(left, row.Top + Px(9), Px(10), Px(10)),
                    Px(5), ColorOf(i), ColorOf(i));
                Draw.Text(g, Names[i], Theme.Body, new Rectangle(left + Px(18),
                    row.Top, row.Width - Px(66), row.Height), Theme.Muted);
                Draw.Text(g, (Values[i] / total).ToString("0%"), Theme.BodyMedium,
                    row, Theme.Ink, Align.Right);
            }
        }

        private static Color ColorOf(int index)
        {
            Color[] colors = Theme.Current.Charts;
            return colors[index % colors.Length];
        }

        protected override int Find(Point mouse)
        {
            Rectangle ring = Ring;

            if (mouse.X > ring.Right)
                return mouse.Y < ListTop ? -1 : (mouse.Y - ListTop) / Px(Row);

            double x = mouse.X - ring.Left - ring.Width / 2.0;
            double y = mouse.Y - ring.Top - ring.Height / 2.0;
            double angle = (Math.Atan2(y, x) * 180 / Math.PI + 450) % 360;
            decimal limit = 0;

            for (int i = 0; i < Values.Length; i++)
            {
                limit += Values[i] / Values.Sum() * 360;
                if (angle <= (double)limit)
                    return i;
            }

            return -1;
        }
    }
}

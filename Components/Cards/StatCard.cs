// FILE:     Components/Cards/StatCard.cs
// PURPOSE:  Card with one key number: name, value, icon and, when there is
//           room, one line below it or a small trend line.
// EXAMPLE:  new StatCard("Customers", Icons.Customers) { Value = "5" }
// USED BY:  Pages/HomePage.cs, Pages/ListPage.cs
// BASED ON: Components/Cards/Card.cs

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class StatCard : Card
    {
        private readonly string name;
        private readonly string glyph;

        public string Value = "";
        public string Foot = "";
        public decimal[] Trend;

        public StatCard(string name, string glyph)
        {
            this.name = name;
            this.glyph = glyph;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle tile = new Rectangle(
                Width - CardPadding - Px(36), CardPadding, Px(36), Px(36));
            int width = tile.Left - CardPadding - Px(4);

            Draw.Text(g, name, Theme.SmallMedium,
                new Rectangle(CardPadding, Px(12), width, Px(18)), Theme.Muted);
            Draw.Text(g, Value, Theme.Number,
                new Rectangle(CardPadding, Px(31), width, Px(30)), Theme.Ink);

            Draw.Box(g, tile, Radius, Theme.PrimarySoft, Theme.PrimarySoft);
            Draw.Text(g, glyph, Theme.Icon, tile, Theme.PrimaryText, Align.Center);

            Rectangle line = new Rectangle(Width - CardPadding - Px(84),
                Px(56), Px(82), Px(28));
            bool hasTrend = Trend != null && Trend.Max() > 0;

            if (hasTrend)
                PaintTrend(g, line);

            Draw.Text(g, Foot, Theme.Small, new Rectangle(
                CardPadding, Px(68), (hasTrend ? line.Left : Width) -
                CardPadding * 2, Px(18)), Theme.Muted);
        }

        private void PaintTrend(Graphics g, Rectangle area)
        {
            decimal most = Trend.Max();
            PointF[] points = Trend.Select((v, i) => new PointF(
                area.Left + area.Width * (float)i / (Trend.Length - 1),
                area.Bottom - area.Height * (float)(v / most))).ToArray();

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Theme.Accent, Px(2)))
            {
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, points);
            }
            g.SmoothingMode = SmoothingMode.Default;
        }
    }
}

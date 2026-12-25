// FILE:     Components/Charts/RankChart.cs
// PURPOSE:  Ranked list: number, name, value and a thin bar.
// USED BY:  Pages/HomePage.cs ("Top products")
// BASED ON: Components/Charts/Chart.cs

using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class RankChart : Chart
    {
        private static readonly int Row = Px(38);

        protected override void DrawChart(Graphics g)
        {
            for (int i = 0; i < Values.Length && (i + 1) * Row <= Height; i++)
            {
                int top = i * Row;
                int left = Px(24);
                int width = Width - left;

                Draw.Text(g, (i + 1).ToString(), Theme.Body,
                    new Rectangle(0, top, left, Px(22)), Theme.Muted);
                Draw.Text(g, Names[i], Theme.Body,
                    new Rectangle(left, top, width - Px(90), Px(22)),
                    i == Hover ? Theme.PrimaryText : Theme.Ink);
                Draw.Text(g, Values[i].ToString("N0"), Theme.BodyMedium,
                    new Rectangle(Width - Px(90), top, Px(90), Px(22)),
                    Theme.Ink, Align.Right);

                Rectangle bar = new Rectangle(left, top + Px(24), width, Px(6));
                Draw.Box(g, bar, Px(3), Theme.SurfaceMuted, Theme.SurfaceMuted);
                bar.Width = (int)(width * Values[i] / Most);
                Draw.Box(g, bar, Px(3), Theme.Accent, Theme.Accent);
            }
        }

        protected override int Find(Point mouse)
        {
            return mouse.Y / Row;
        }
    }
}

// FILE:     Components/Charts/BarChart.cs
// PURPOSE:  Standing bars with the value above and the name below each bar.
// USED BY:  Pages/HomePage.cs ("Stock by category")
// BASED ON: Components/Charts/Chart.cs

using System;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class BarChart : Chart
    {
        protected override void DrawChart(Graphics g)
        {
            int slot = Width / Values.Length;
            int width = Math.Min(Px(48), slot - Px(8));
            int bottom = Height - Px(24);
            int room = bottom - Px(22);

            for (int i = 0; i < Values.Length; i++)
            {
                int height = (int)(room * Values[i] / Most);
                Rectangle place = new Rectangle(i * slot, 0, slot, Height);
                Rectangle bar = new Rectangle(place.Left + (slot - width) / 2,
                    bottom - height, width, height);
                Color color = i == Hover ? Theme.PrimaryHover : Theme.Accent;

                // Only the top corners are round.
                Draw.Box(g, bar, Px(3), color, color);
                Draw.Fill(g, new Rectangle(bar.Left, bar.Top + height / 2,
                    width, height - height / 2), color);

                Draw.Text(g, Values[i].ToString("N0"), Theme.SmallMedium,
                    new Rectangle(place.Left, bar.Top - Px(20), slot, Px(18)),
                    Theme.Ink, Align.Center);
                Draw.Text(g, Names[i], Theme.Small,
                    new Rectangle(place.Left + 2, bottom + Px(5), slot - 4, Px(18)),
                    Theme.Muted, Align.Center);
            }
        }

        protected override int Find(Point mouse)
        {
            return mouse.X / Math.Max(1, Width / Values.Length);
        }
    }
}

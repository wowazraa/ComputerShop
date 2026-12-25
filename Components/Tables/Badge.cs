// FILE:     Components/Tables/Badge.cs
// PURPOSE:  Small coloured label for a status in a table, for example
//           "Completed" in green. The word is always shown, never only a colour.
// ADD MORE: Put a new status word into ToneOf.
// USED BY:  Components/Tables/TableView.Painting.cs

using System;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal enum Tone { Good, Warning, Bad, Neutral }

    internal static class Badge
    {
        public static Tone ToneOf(string status)
        {
            switch (status)
            {
                case "Admin":
                case "Completed":
                case "Delivered":
                case "In stock": return Tone.Good;

                case "In Progress":
                case "Low stock": return Tone.Warning;

                case "Out of stock": return Tone.Bad;
                default: return Tone.Neutral;
            }
        }

        public static void Paint(Graphics g, Rectangle cell, string text,
            Tone tone, bool dot, bool right)
        {
            Palette colors = Theme.Current;
            Color strong = tone == Tone.Good ? colors.Success
                : tone == Tone.Warning ? colors.Warning
                : tone == Tone.Bad ? colors.Danger : colors.Muted;
            Color soft = tone == Tone.Good ? colors.SuccessSoft
                : tone == Tone.Warning ? colors.WarningSoft
                : tone == Tone.Bad ? colors.DangerSoft : colors.SurfaceMuted;

            int start = dot ? Px(20) : Px(8);
            int width = Math.Min(cell.Width,
                Draw.TextWidth(text, Theme.SmallMedium) + start + Px(9));
            Rectangle area = new Rectangle(
                right ? cell.Right - width : cell.Left,
                cell.Top + (cell.Height - Px(24)) / 2, width, Px(24));

            Draw.Box(g, area, Px(3), soft, soft);

            if (dot)
                Draw.Box(g, new Rectangle(area.Left + Px(8),
                    area.Top + (area.Height - Px(6)) / 2, Px(6), Px(6)),
                    Px(3), strong, strong);

            Draw.Text(g, text, Theme.SmallMedium, new Rectangle(area.Left + start,
                area.Top, width - start - Px(4), area.Height), strong);
        }
    }
}

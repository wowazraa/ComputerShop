// FILE:     Components/Pick/PickArt.cs
// PURPOSE:  Draws one record of a picker: picture, name, a grey line, and for a
//           product its price and stock. The same in the form and in the window.
// CONNECTS: Components/Pictures/PictureArt.cs, Components/Tables/Badge.cs
// USED BY:  Components/Pick/PickField.cs, Components/Pick/PickCard.cs

using System.Data;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal static class PickArt
    {
        // Returns where the text starts, for the lines below it.
        public static int PaintName(Graphics g, Picker picker, DataRow row,
            Image photo, Rectangle area, int photoSize, int right)
        {
            string name = row[picker.Title].ToString();
            Rectangle frame = new Rectangle(area.Left + Px(10),
                area.Top + (area.Height - photoSize) / 2, photoSize, photoSize);
            int left = frame.Right + Px(12);
            int top = picker.ForSale && photoSize > Px(48)
                ? area.Top + Px(10) : area.Top + area.Height / 2 - Px(19);

            PictureArt.Paint(g, photo, name, frame, picker.Person);
            Draw.Text(g, name, Theme.BodyMedium,
                new Rectangle(left, top, right - left, Px(20)), Theme.Ink);
            Draw.Text(g, picker.Below(row), Theme.Small,
                new Rectangle(left, top + Px(20), right - left, Px(17)),
                Theme.Muted);
            return left;
        }

        // Price on the left, stock on the right of the line.
        public static void PaintPrice(Graphics g, DataRow row, Rectangle line)
        {
            Draw.Text(g, ((decimal)row["UnitPrice"]).ToString("N2"),
                Theme.BodyBold, line, Theme.Ink);
            Badge.Paint(g, line, StockText(row),
                Badge.ToneOf((string)row["StockLevel"]), false, true);
        }

        private static string StockText(DataRow row)
        {
            int stock = (int)row["Stock"];
            return stock == 0 ? "Out of stock" : stock + " in stock";
        }
    }
}

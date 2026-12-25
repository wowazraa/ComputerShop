// FILE:     Components/Pick/PickCard.cs
// PURPOSE:  One customer or product in the window where it is chosen. A blue
//           frame marks the one that is chosen now.
// BASED ON: Components/Buttons/PaintedButton.cs
// CONNECTS: Components/Pick/PickArt.cs
// USED BY:  Components/Pick/PickDialog.cs

using System.Data;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class PickCard : PaintedButton
    {
        public readonly DataRow Row;
        private readonly Picker picker;
        private readonly Image photo;       // belongs to the cache
        private readonly bool chosen;

        public PickCard(Picker picker, DataRow row, Image photo, bool chosen)
        {
            this.picker = picker;
            this.photo = photo;
            this.chosen = chosen;
            Row = row;
            Text = AccessibleName = row[picker.Title].ToString();
            Enabled = chosen || picker.CanChoose(row);
        }

        public static int HeightFor(Picker picker)
        {
            return Px(picker.ForSale ? 86 : 66);
        }

        protected override void DrawButton(Graphics g)
        {
            Color border = chosen || ShowFocusLine ? Theme.PrimaryText
                : Draw.Mix(Theme.Border, Theme.PrimaryText, Hover.Value);
            Color fill = chosen ? Theme.PrimarySoft : Draw.Mix(
                Theme.Surface, Theme.Current.NavHover, Hover.Value);
            int right = Width - Px(10);

            Draw.Box(g, ClientRectangle, CardRadius, fill, border);
            int left = PickArt.PaintName(g, picker, Row, photo, ClientRectangle,
                Px(picker.ForSale ? 66 : 42), right);

            if (picker.ForSale)
                PickArt.PaintPrice(g, Row, new Rectangle(
                    left, Px(52), right - left, Px(24)));

            // What cannot be chosen looks pale.
            if (!Enabled)
                using (SolidBrush pale = new SolidBrush(
                    Color.FromArgb(120, Theme.Surface)))
                    g.FillRectangle(pale, 1, 1, Width - 2, Height - 2);
        }
    }
}

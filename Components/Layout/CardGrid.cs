// FILE:     Components/Layout/CardGrid.cs
// PURPOSE:  Puts cards next to each other in equal columns. When the window
//           gets narrow it uses fewer columns, down to one.
// EXAMPLE:  new CardGrid(4, 200, 74): up to 4 columns, each at least 200 wide
// USED BY:  Pages/HomePage.cs, Pages/ListPage.cs

using System;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class CardGrid : Area, IFitHeight
    {
        private readonly int most;
        private readonly int minWidth;
        private readonly int rowHeight;

        public CardGrid(int most, int minWidth, int rowHeight)
        {
            this.most = most;
            this.minWidth = Px(minWidth);
            this.rowHeight = Px(rowHeight);
        }

        private int ColumnsFor(int width)
        {
            int columns = Math.Max(1, Math.Min(
                Math.Min(most, Controls.Count), (width + Gap) / (minWidth + Gap)));

            // Four cards look better as 2 + 2 than as 3 + 1.
            return columns == 3 && Controls.Count == 4 ? 2 : columns;
        }

        public int HeightFor(int width)
        {
            int columns = ColumnsFor(width);
            int rows = (Controls.Count + columns - 1) / columns;
            return rows * rowHeight + (rows - 1) * Gap;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int columns = ColumnsFor(Width);
            int room = Width - Gap * (columns - 1);

            for (int i = 0; i < Controls.Count; i++)
            {
                // Rounding this way leaves no crooked last pixel.
                int column = i % columns;
                int left = room * column / columns;
                int right = room * (column + 1) / columns;

                Controls[i].SetBounds(left + Gap * column,
                    i / columns * (rowHeight + Gap), right - left, rowHeight);
            }
        }
    }
}

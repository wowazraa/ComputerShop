// FILE:     Components/Layout/TabRow.cs
// PURPOSE:  Row of buttons to switch between the parts of one page. The open
//           part is coloured. In a small window it takes two lines.
// EXAMPLE:  new TabRow(new[] { "Users", "Access" }, 0, number => ...)
// USED BY:  Pages/ListPage.cs, Pages/StockDialog.cs, Components/Pick/PickDialog.cs
// CONNECTS: Components/Buttons/AppButton.cs, Components/Layout/Stack.cs

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class TabRow : FlowLayoutPanel, IFitHeight
    {
        private int open;

        public TabRow(string[] names, int open, Action<int> choose)
        {
            this.open = open;

            for (int i = 0; i < names.Length; i++)
            {
                int tab = i;
                AppButton button = new AppButton(names[i],
                    i == open ? ButtonKind.Primary : ButtonKind.Secondary)
                {
                    Margin = Sizes.Space(0, 0, 8, 8)
                };
                button.Click += (s, e) => choose(tab);
                Controls.Add(button);
            }
        }

        // The coloured button.
        public int Open
        {
            get { return open; }
            set
            {
                ((AppButton)Controls[open]).Kind = ButtonKind.Secondary;
                ((AppButton)Controls[value]).Kind = ButtonKind.Primary;
                open = value;
            }
        }

        // Without the space below the last line.
        public int HeightFor(int width)
        {
            return GetPreferredSize(new Size(width, 0)).Height - Sizes.Px(8);
        }
    }
}

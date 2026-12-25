// FILE:     Components/Buttons/ButtonRow.cs
// PURPOSE:  Buttons next to each other, for example Import and New. It is as
//           wide as its buttons.
// EXAMPLE:  new ButtonRow(import, add)
// USED BY:  Pages/ListPage.cs, Pages/ImportDialog.cs, Components/Cards/ActionCard.cs

using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class ButtonRow : Area
    {
        public ButtonRow(params AppButton[] buttons)
        {
            int left = 0;
            Height = ControlHeight;

            foreach (AppButton button in buttons)
            {
                button.Left = left;
                left += button.Width + Px(8);
                Controls.Add(button);
            }

            Width = left - Px(8);
        }
    }
}

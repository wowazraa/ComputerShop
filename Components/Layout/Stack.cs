// FILE:     Components/Layout/Stack.cs
// PURPOSE:  Puts controls below each other with the same space between them.
//           Every control gets the full width.
// EXAMPLE:  stack.Add(header); stack.Add(cards); stack.Add(table);
// USED BY:  Pages/, Forms/ (everything that stands below each other)

using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class Stack : Area, IFitHeight
    {
        private readonly int gap;

        // The last control also fills the height that is left.
        public bool StretchLast;

        public Stack(int gap)
        {
            this.gap = gap;
        }

        public T Add<T>(T control) where T : Control
        {
            Controls.Add(control);
            return control;
        }

        public int HeightFor(int width)
        {
            int inside = width - Padding.Horizontal;
            int[] heights = Controls.Cast<Control>()
                .Select(c => HeightOf(c, inside)).ToArray();

            return Padding.Vertical + heights.Sum() +
                   gap * System.Math.Max(0, heights.Length - 1);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            int inside = Width - Padding.Horizontal;
            int top = Padding.Top;

            for (int i = 0; i < Controls.Count; i++)
            {
                int height = HeightOf(Controls[i], inside);

                if (StretchLast && i == Controls.Count - 1)
                    height = System.Math.Max(
                        height, Height - Padding.Bottom - top);

                Controls[i].SetBounds(Padding.Left, top, inside, height);
                top += height + gap;
            }
        }
    }
}

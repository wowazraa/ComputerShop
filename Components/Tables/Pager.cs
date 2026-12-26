// FILE:     Components/Tables/Pager.cs
// PURPOSE:  Pagination: "21-40 of 53", Previous, the page numbers and Next. It
//           only shows and reports clicks, so it fits below any long list.
//           With one page it is empty. In a narrow place the numbers hide.
// EXAMPLE:  pager.Chosen += page => ShowPage(page);
//           pager.Show(page, rowsPerPage, totalRows);     first page = 0
// USED BY:  Components/Tables/TableCard.cs
// CONNECTS: Components/Buttons/AppButton.cs, PaintedButton.cs

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class Pager : Area
    {
        private const int Slots = 7;
        private const int Gap = -1;         // shown as "..."

        // The page the user wants to see.
        public event Action<int> Chosen;

        private readonly AppButton previous =
            new AppButton("Previous", ButtonKind.Secondary, Icons.Left);
        private readonly AppButton next =
            new AppButton("Next", ButtonKind.Secondary, Icons.Right) { IconRight = true };
        private readonly NumberButton[] numbers = new NumberButton[Slots];
        private int page, pages = 1;
        private string range = "";

        public Pager()
        {
            previous.Click += (s, e) => Choose(page - 1);
            next.Click += (s, e) => Choose(page + 1);
            Controls.Add(previous);

            for (int i = 0; i < Slots; i++)
            {
                NumberButton button = numbers[i] = new NumberButton();
                button.Click += (s, e) => Choose(button.Page);
                Controls.Add(button);
            }

            Controls.Add(next);
            Show(0, 1, 0);
        }

        public void Show(int page, int rowsPerPage, int total)
        {
            pages = Math.Max(1, (total - 1) / rowsPerPage + 1);
            this.page = Math.Max(0, Math.Min(pages - 1, page));
            range = this.page * rowsPerPage + 1 + "-" +
                Math.Min(total, (this.page + 1) * rowsPerPage) + " of " + total;

            int[] shown = Numbers(this.page, pages);
            for (int i = 0; i < Slots; i++)
                numbers[i].Set(i < shown.Length ? shown[i] : Gap, this.page);

            previous.Enabled = this.page > 0;
            next.Enabled = this.page < pages - 1;
            Height = pages > 1 ? Px(50) : 0;
            PerformLayout();
            Invalidate();
        }

        private void Choose(int wanted)
        {
            if (wanted >= 0 && wanted < pages && wanted != page && Chosen != null)
                Chosen(wanted);
        }

        // The first, the last and the pages around the open one:
        // 1 ... 4 5 6 ... 12
        private static int[] Numbers(int page, int pages)
        {
            if (pages <= Slots)
                return Enumerable.Range(0, pages).ToArray();

            int middle = Math.Max(3, Math.Min(pages - 4, page));
            return new[]
            {
                0, middle == 3 ? 1 : Gap, middle - 1, middle, middle + 1,
                middle == pages - 4 ? pages - 2 : Gap, pages - 1
            };
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (numbers == null || numbers[Slots - 1] == null)
                return;

            bool many = pages > 1;
            int count = Math.Min(Slots, pages);
            int step = NumberButton.Side + Px(4);
            int right = Width - CardPadding;
            int top = Px(12);
            bool roomy = Width >= Px(200) + next.Width + previous.Width + count * step;

            next.Visible = previous.Visible = many;
            next.Location = new Point(right - next.Width, top);
            right = next.Left - Px(8);

            for (int i = Slots - 1; i >= 0; i--)
            {
                bool fits = many && roomy && i < count;
                numbers[i].Visible = fits;

                if (!fits)
                    continue;

                right -= step;
                numbers[i].Location = new Point(right + Px(4), top);
            }

            previous.Location = new Point(right - previous.Width -
                (roomy ? Px(4) : 0), top);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (pages > 1)
                Draw.Text(e.Graphics, range, Theme.Small, new Rectangle(
                    CardPadding, Px(12), Px(140), ControlHeight), Theme.Muted);
        }

        // One page number. The open page is blue.
        private class NumberButton : PaintedButton
        {
            public static int Side { get { return ControlHeight; } }

            public int Page { get; private set; }
            private bool open;

            public NumberButton()
            {
                Size = new Size(Side, Side);
            }

            public void Set(int page, int openPage)
            {
                Page = page;
                open = page == openPage;
                Text = page == Gap ? "..." : (page + 1).ToString();
                AccessibleName = page == Gap ? "More pages" : "Page " + Text;
                Enabled = page != Gap;
                Invalidate();
            }

            protected override void DrawButton(Graphics g)
            {
                Color fill = open ? Theme.Primary : Draw.Mix(
                    Parent.BackColor, Theme.SurfaceMuted, Hover.Value);

                Draw.Box(g, ClientRectangle, Radius, fill,
                    ShowFocusLine ? Theme.PrimaryText : fill);
                Draw.Text(g, Text, Theme.SmallMedium, ClientRectangle,
                    open ? Color.White : Page == Gap ? Theme.Muted : Theme.Ink,
                    Align.Center);
            }
        }
    }
}

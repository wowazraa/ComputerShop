// FILE:     Components/Layout/ContentDialog.cs
// PURPOSE:  Wide window with a title, content and buttons below it. It is as
//           high as its content and only scrolls when that does not fit.
// EXTENDED: Pages/DetailsDialog.cs, Pages/StockDialog.cs,
//           Components/Pick/PickDialog.cs, Components/Layout/SidePanel.cs
// USED BY:  Components/Buttons/InfoButton.cs (the help of a page)
// CONNECTS: Components/Docs/Article.cs, Components/Layout/ScrollArea.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class ContentDialog : AppForm
    {
        private readonly string title;
        private AppButton close, main;
        protected string Note;

        public ContentDialog(string window, string title, string note) : base(window)
        {
            this.title = title;
            Note = note;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        }

        protected static int TopHeight { get { return Px(84); } }
        protected static int FootHeight { get { return Px(64); } }

        // The largest content that fits on the screen.
        protected static int MostHeight(Rectangle screen)
        {
            return screen.Height - TopHeight - FootHeight - Px(60);
        }

        // An article: long texts scroll, so the window stays wide.
        public void ShowText(Control owner, string text)
        {
            Fill(new Article(text), Px(760), Px(500));
            AddButtons(null);
            ShowDialog(owner.FindForm());
        }

        // side = room on the left, for a picture. Returns the height.
        protected int Fill(Stack content, int width, int most, int side = 0)
        {
            int height = content.HeightFor(width) + Px(4);

            // Leaves room for the scroll bar.
            if (height > most)
            {
                content.Padding = Space(0, 0, 16, 0);
                height = most;
            }

            height = Math.Max(height, side - Px(24));
            ClientSize = new Size(Px(48) + side + width,
                TopHeight + height + FootHeight);

            ScrollArea scroll = new ScrollArea(content) { Dock = DockStyle.None };
            scroll.SetBounds(Px(24) + side, TopHeight, width, height);
            Controls.Add(scroll);
            return height;
        }

        // Close, and next to it the main button if there is one.
        protected void AddButtons(AppButton main)
        {
            this.main = main;
            close = new AppButton("Close", ButtonKind.Secondary)
            {
                DialogResult = DialogResult.Cancel
            };

            if (main != null)
            {
                Controls.Add(main);
                AcceptButton = main;
            }

            Controls.Add(close);
            CancelButton = close;
            PlaceButtons();
        }

        // Also needed when the main button gets another text.
        protected void PlaceButtons()
        {
            int right = ClientSize.Width - Px(24);
            int top = ClientSize.Height - Px(16) - ControlHeight;

            if (main != null)
            {
                main.Location = new Point(right - main.Width, top);
                right = main.Left - Px(8);
            }

            close.Location = new Point(right - close.Width, top);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int width = ClientSize.Width - Px(48);

            e.Graphics.Clear(BackColor);
            Draw.Text(e.Graphics, title, Theme.Subtitle,
                new Rectangle(Px(24), Px(14), width, Px(26)), Theme.Ink);
            Draw.Text(e.Graphics, Note, Theme.Small,
                new Rectangle(Px(24), Px(40), width, Px(18)), Theme.Muted);
        }
    }
}

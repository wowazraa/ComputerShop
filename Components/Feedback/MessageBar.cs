// FILE:     Components/Feedback/MessageBar.cs
// PURPOSE:  Short message after an action. On pages it appears at the bottom
//           left, on top of the page, so nothing moves. In the login window it
//           stands between the title and the fields.
// EXAMPLE:  Messages.ShowSuccess("The product was added.")
// USED BY:  Pages/PageBase.cs, Forms/LoginForm.Layout.cs, Pages/ImportDialog.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class MessageBar : Area, IFitHeight
    {
        private readonly bool floating;
        private readonly Timer hideTimer;
        private bool isError;

        // Keeps a success message until the next one.
        public bool Stays;

        public string Message { get; private set; }

        public MessageBar(bool floating)
        {
            this.floating = floating;
            Message = "";
            Visible = false;
            Height = 0;

            // Success messages disappear by themselves. Errors stay.
            hideTimer = new Timer { Interval = 4000 };
            hideTimer.Tick += (s, e) => Clear();
            Click += (s, e) => Clear();
        }

        public void Show(string text, bool isProblem)
        {
            if (isProblem)
                ShowError(text);
            else
                ShowSuccess(text);
        }

        public void ShowSuccess(string text)
        {
            Display(text, false);

            if (!Stays)
                hideTimer.Start();
        }

        public void ShowError(string text)
        {
            Display(text, true);
        }

        public void Clear()
        {
            hideTimer.Stop();

            if (Message != "")
                Change(() =>
                {
                    Message = "";
                    Visible = false;
                });
        }

        // Keeps the message at the bottom left when the window changes size.
        public void Place()
        {
            if (!floating || Parent == null)
                return;

            Bounds = PlaceOf(Message);
            BringToFront();
        }

        private Rectangle PlaceOf(string text)
        {
            int width = Math.Min(Parent.ClientSize.Width - PagePadding * 2,
                Draw.TextWidth(text, Theme.BodyMedium) + Px(60));
            int height = NeededHeight(text, width);

            return new Rectangle(PagePadding,
                Parent.ClientSize.Height - height - PagePadding, width, height);
        }

        private void Display(string text, bool error)
        {
            hideTimer.Stop();

            Change(() =>
            {
                Message = text;
                AccessibleName = text;      // for screen readers
                isError = error;
                Visible = true;
                Place();
                Invalidate();
            });
        }

        // Fades only the place of the message, not the whole page.
        private void Change(Action change)
        {
            if (Parent == null)
                change();
            else if (!floating)
                Transition.Run(FindForm() ?? Parent, () =>
                {
                    change();
                    Refit(this);
                });
            else
                Transition.Run(Parent, new Rectangle(PagePadding,
                    Math.Max(0, Parent.ClientSize.Height - Px(120)),
                    Parent.ClientSize.Width - PagePadding * 2, Px(120)), change);
        }

        // Only used in the login window: no message, no height.
        public int HeightFor(int width)
        {
            return Message == "" ? 0 : NeededHeight(Message, width) + Px(4);
        }

        // Long messages use two or more lines.
        private static int NeededHeight(string text, int width)
        {
            return Math.Max(Px(44), TextHeight(text, width) + Px(20));
        }

        private static int TextHeight(string text, int width)
        {
            return Draw.LinesHeight(text, Theme.BodyMedium, width - Px(56));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = ClientRectangle;
            Color fill, text;

            if (isError)
            {
                fill = Theme.DangerSoft;
                text = Theme.Danger;
            }
            else
            {
                fill = Theme.IsDark ? Theme.Border : Theme.Rail;
                text = Color.White;
            }

            Draw.Box(g, area, Radius, fill, isError ? Theme.Danger : fill);
            Draw.Text(g, isError ? Icons.Alert : Icons.CheckCircle, Theme.Icon,
                new Rectangle(Px(14), 0, Px(20), area.Height), text);
            int height = TextHeight(Message, Width);
            Draw.Lines(g, Message, Theme.BodyMedium,
                new Rectangle(Px(40), (area.Height - height) / 2,
                    Width - Px(54), height), text);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                hideTimer.Dispose();

            base.Dispose(disposing);
        }
    }
}

// FILE:     Components/Docs/DocText.cs
// PURPOSE:  One paragraph, or one point of a list with its sign in front.
// USED BY:  Components/Docs/Article.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DocText : Area, IFitHeight
    {
        private readonly string text, marker;

        public DocText(string text, string marker = null)
        {
            this.text = text;
            this.marker = marker;
        }

        private int Indent
        {
            get { return marker == null ? 0 : Px(20); }
        }

        public int HeightFor(int width)
        {
            return Draw.LinesHeight(text, Theme.Body, width - Indent) + Px(2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (marker != null)
                Draw.Lines(e.Graphics, marker, Theme.Body,
                    new Rectangle(Px(2), 0, Indent, Height), Theme.PrimaryText);

            Draw.Lines(e.Graphics, text, Theme.Body,
                new Rectangle(Indent, 0, Width - Indent, Height), Theme.Ink);
        }
    }
}

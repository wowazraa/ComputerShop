// FILE:     Components/Docs/DocCode.cs
// PURPOSE:  Grey box with code or a drawing made of letters. Every line stays
//           as it was written.
// USED BY:  Components/Docs/Article.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DocCode : Area
    {
        private readonly string[] lines;

        public DocCode(string[] lines)
        {
            this.lines = lines;
            Height = lines.Length * LineHeight + Px(20);
        }

        private static int LineHeight
        {
            get { return Theme.Code.Height + Px(2); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Draw.Box(e.Graphics, ClientRectangle, Radius,
                Theme.SurfaceMuted, Theme.Border);

            for (int i = 0; i < lines.Length; i++)
            {
                Rectangle place = new Rectangle(Px(12),
                    Px(10) + i * LineHeight, Width - Px(24), LineHeight);

                // Long code: draw only the lines that can be seen.
                if (place.IntersectsWith(e.ClipRectangle))
                    Draw.Text(e.Graphics, lines[i].Replace("\t", "    "),
                        Theme.Code, place, Theme.Ink);
            }
        }
    }
}

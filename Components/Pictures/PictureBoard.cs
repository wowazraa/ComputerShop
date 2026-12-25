// FILE:     Components/Pictures/PictureBoard.cs
// PURPOSE:  Shows one large picture, for example in the details window.
// USED BY:  Pages/DetailsDialog.cs, Pages/StockDialog.cs,
//           Components/Pictures/PictureField.cs
// CONNECTS: Components/Pictures/PictureArt.cs

using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class PictureBoard : Area
    {
        private readonly bool person;
        private Image image;
        private string name;

        public PictureBoard(bool person)
        {
            this.person = person;
        }

        // Takes over the image and disposes the old one.
        public void Show(Image next, string name)
        {
            if (image != null)
                image.Dispose();

            image = next;
            this.name = name;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            PictureArt.Paint(e.Graphics, image, name,
                new Rectangle(0, 0, Width - 1, Height - 1), person);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && image != null)
                image.Dispose();

            base.Dispose(disposing);
        }
    }
}

// FILE:     Components/Docs/DocImage.cs
// PURPOSE:  Picture inside a text, as wide as the text. A click opens it large
//           in the picture viewer of Windows.
// USED BY:  Components/Docs/Article.cs

using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class DocImage : Area, IFitHeight
    {
        private readonly Image image;
        private readonly string path;

        // file = a file in the folder Assets.
        public DocImage(string file, string name)
        {
            path = Path.Combine(Application.StartupPath, "Assets", file);
            AccessibleName = name;

            if (!File.Exists(path))
                return;

            image = PictureArt.Decode(File.ReadAllBytes(path));
            Cursor = Cursors.Hand;
            new ToolTip().SetToolTip(this, "Click to open it large");
        }

        public int HeightFor(int width)
        {
            return image == null ? 0 : image.Height * width / image.Width;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (image != null)
                Process.Start(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (image == null)
                return;

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.DrawImage(image, ClientRectangle);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && image != null)
                image.Dispose();

            base.Dispose(disposing);
        }
    }
}

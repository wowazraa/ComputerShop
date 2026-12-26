// FILE:     Components/Pictures/PictureArt.cs
// PURPOSE:  Draws a picture in a frame. A person gets a circle, a thing gets a
//           square. Without a picture it draws the first letters of the name,
//           or an icon.
// USED BY:  Components/Pictures/, Components/Pick/, Components/Layout/AccountBar.cs,
//           Components/Tables/TableView.Photos.cs, Pages/

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;

namespace ComputerShop
{
    internal static class PictureArt
    {
        // data = null gives null.
        public static Image Decode(byte[] data)
        {
            if (data == null)
                return null;

            // The copy does not need the stream any more.
            using (MemoryStream stream = new MemoryStream(data))
            using (Image image = Image.FromStream(stream))
                return new Bitmap(image);
        }

        public static void Paint(Graphics g, Image image, string name,
            Rectangle frame, bool person)
        {
            int corner = person ? frame.Width / 2 : Sizes.Radius;

            if (image == null)
            {
                PaintEmpty(g, name, frame, person, corner);
                return;
            }

            // No empty stripes; the edges of the picture may be cut off.
            Rectangle inside = Rectangle.Inflate(frame, -1, -1);
            float scale = Math.Max((float)inside.Width / image.Width,
                (float)inside.Height / image.Height);
            float width = image.Width * scale, height = image.Height * scale;

            Draw.Box(g, frame, corner, Theme.SurfaceMuted, Theme.Border);

            GraphicsState before = g.Save();
            using (GraphicsPath shape = Draw.RoundedBox(inside, corner))
                g.SetClip(shape, CombineMode.Intersect);

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(image, inside.Left + (inside.Width - width) / 2,
                inside.Top + (inside.Height - height) / 2, width, height);
            g.Restore(before);

            // The line on top hides the steps at the edge of a round picture.
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath shape = Draw.RoundedBox(inside, corner))
            using (Pen line = new Pen(Theme.Border, 1.5f))
                g.DrawPath(line, shape);

            g.SmoothingMode = SmoothingMode.Default;
        }

        private static void PaintEmpty(
            Graphics g, string name, Rectangle frame, bool person, int corner)
        {
            bool large = frame.Height > Sizes.Px(56);
            Color back = person ? Theme.PrimarySoft : Theme.SurfaceMuted;
            Draw.Box(g, frame, corner, back, person ? back : Theme.Border);

            if (person && !string.IsNullOrWhiteSpace(name))
                Draw.Text(g, Letters(name), large ? Theme.Title : Theme.SmallBold,
                    frame, Theme.PrimaryText, Align.Center);
            else
                Draw.Text(g, person ? Icons.User : Icons.Picture,
                    large ? Theme.IconLarge : Theme.Icon, frame, Theme.Muted,
                    Align.Center);
        }

        // "Elif Kaya" -> "EK"
        private static string Letters(string name)
        {
            string[] words = name.Split(
                new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string last = words.Length > 1 ? words.Last().Substring(0, 1) : "";
            return (words[0].Substring(0, 1) + last).ToUpper();
        }
    }
}

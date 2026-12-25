// FILE:     Lib/Tools/Picture.cs
// PURPOSE:  Reads a picture file and makes it ready for the bucket: turned the
//           right way up, a JPEG of at most 1000 pixels, plus a small copy for
//           lists.
// USED BY:  Components/Pictures/PictureField.cs, Lib/Adapters/BucketAdapter.cs

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace ComputerShop
{
    internal class Picture
    {
        public const string Types = "*.jpg;*.jpeg;*.png;*.bmp;*.gif";

        private const long MostBytes = 25 * 1024 * 1024;
        private const int RotationTag = 0x0112;

        public byte[] Large, Small;

        public static Picture Read(string path)
        {
            string name = Path.GetFileName(path);

            if (new FileInfo(path).Length > MostBytes)
                throw new InvalidOperationException(
                    name + " is larger than 25 MB. Choose a smaller picture.");

            try
            {
                using (Image original = Image.FromStream(
                    new MemoryStream(File.ReadAllBytes(path))))
                {
                    TurnUpright(original);
                    return new Picture
                    {
                        Large = Shrink(original, 1000, 88L),
                        Small = Shrink(original, 200, 85L)
                    };
                }
            }
            catch (ArgumentException)
            {
                // Windows reports every unknown file type like this.
                throw new InvalidOperationException(
                    name + " is not a picture. Use JPG, PNG, BMP or GIF.");
            }
        }

        // Phones save photos sideways with a note how to turn them.
        private static void TurnUpright(Image image)
        {
            if (!image.PropertyIdList.Contains(RotationTag))
                return;

            switch (BitConverter.ToUInt16(image.GetPropertyItem(RotationTag).Value, 0))
            {
                case 3: image.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                case 6: image.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                case 8: image.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
            }
        }

        private static byte[] Shrink(Image image, int longestSide, long quality)
        {
            double scale = Math.Min(1.0,
                (double)longestSide / Math.Max(image.Width, image.Height));
            int width = Math.Max(1, (int)(image.Width * scale));
            int height = Math.Max(1, (int)(image.Height * scale));

            using (Bitmap small = new Bitmap(width, height, PixelFormat.Format24bppRgb))
            using (Graphics g = Graphics.FromImage(small))
            using (MemoryStream file = new MemoryStream())
            using (EncoderParameters options = new EncoderParameters(1))
            {
                // Transparent parts of a PNG become white.
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(image, 0, 0, width, height);

                options.Param[0] = new EncoderParameter(Encoder.Quality, quality);
                small.Save(file, ImageCodecInfo.GetImageEncoders()
                    .First(c => c.FormatID == ImageFormat.Jpeg.Guid), options);
                return file.ToArray();
            }
        }
    }
}

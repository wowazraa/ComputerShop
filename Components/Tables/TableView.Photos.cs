// FILE:     Components/Tables/TableView.Photos.cs
// PURPOSE:  Draws a name with its small picture, and a second line below it.
// PART OF:  Components/Tables/TableView.cs
// CONNECTS: Components/Pictures/PhotoCache.cs, Components/Pictures/PictureArt.cs

using System.Data;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class TableView
    {
        // After the colon stands the column for the second line.
        private const string Photo = "photo:";
        private const string Person = "person:";

        private readonly PhotoCache photos = new PhotoCache();

        private static bool HasPhoto(string format)
        {
            return format.StartsWith(Photo) || format.StartsWith(Person);
        }

        private void PaintPhoto(
            Graphics g, Rectangle inside, string name, int row, string format)
        {
            DataRowView data = (DataRowView)Grid.Rows[row].DataBoundItem;
            string below = data[format.Split(':')[1]].ToString();
            Rectangle frame = new Rectangle(inside.Left,
                inside.Top + (inside.Height - Px(36)) / 2, Px(36), Px(36));
            int left = frame.Right + Px(10);

            PictureArt.Paint(g, photos.Get(data[PictureAdapter.Column]), name,
                frame, format.StartsWith(Person));
            Draw.Text(g, name, Theme.BodyMedium, new Rectangle(left, below == ""
                ? inside.Top + (inside.Height - Px(19)) / 2 : inside.Top + Px(6),
                inside.Right - left, Px(19)), Theme.Ink);
            Draw.Text(g, below, Theme.Small, new Rectangle(left,
                inside.Top + Px(25), inside.Right - left, Px(17)), Theme.Muted);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                photos.Dispose();

            base.Dispose(disposing);
        }
    }
}

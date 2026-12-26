// FILE:     Components/Pictures/PhotoCache.cs
// PURPOSE:  The small pictures of one list. Each one is read from the bucket
//           once, not every time a row is drawn. Clear frees the memory.
// CONNECTS: Adapter.Buckets, Components/Pictures/PictureArt.cs
// USED BY:  Components/Tables/TableView.Photos.cs, Components/Pick/PickDialog.cs

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ComputerShop
{
    internal class PhotoCache : IDisposable
    {
        private readonly Dictionary<string, Image> photos =
            new Dictionary<string, Image>();

        // address = the column ImageUrl. Null when there is no picture.
        public Image Get(object address)
        {
            string url = address as string;
            Image photo;

            if (url == null || photos.TryGetValue(url, out photo))
                return url == null ? null : photos[url];

            return photos[url] = Load(url, true);
        }

        // A damaged or locked file must not stop a list from being shown.
        public static Image Load(string url, bool small)
        {
            try
            {
                return PictureArt.Decode(Adapter.Buckets.Read(url, small));
            }
            catch (Exception ex) when (ex is ArgumentException ||
                ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        public void Clear()
        {
            foreach (Image photo in photos.Values.Where(p => p != null))
                photo.Dispose();

            photos.Clear();
        }

        public void Dispose()
        {
            Clear();
        }
    }
}

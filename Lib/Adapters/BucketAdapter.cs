// FILE:     Lib/Adapters/BucketAdapter.cs
// PURPOSE:  Keeps the pictures. A bucket is a folder: one for products, one for
//           customers, one for accounts. A table only stores the address of a
//           picture, for example products/3f9c.jpg.
// SETTING:  BucketFolder in App.config. Several computers can use one shared
//           folder, for example \\server\shop\Buckets.
// CHANGE:   To use a cloud bucket, only this file has to be different.
// USED BY:  Lib/Adapters/PictureAdapter.cs, BackupAdapter.cs, and
//           Components/Pictures/PhotoCache.cs, through Adapter.Buckets

using System;
using System.Configuration;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;

namespace ComputerShop
{
    internal class BucketAdapter
    {
        public const string Products = "products";
        public const string Customers = "customers";
        public const string Accounts = "accounts";

        private const string SmallFolder = "small";

        // Nothing else is an address, so nobody can reach another folder.
        private static readonly Regex Address = new Regex(
            "^(products|customers|accounts)/(small/)?[a-z0-9-]+[.]jpg$");

        // A short path starts at the folder of the program.
        private static string Folder
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    ConfigurationManager.AppSettings["BucketFolder"] ?? "Buckets");
            }
        }

        // Saves a picture and its small copy. Returns the address.
        public string Add(string bucket, Picture picture)
        {
            string url = bucket + "/" +
                Guid.NewGuid().ToString("N").Substring(0, 12) + ".jpg";
            Write(url, picture.Large);
            Write(SmallOf(url), picture.Small);
            return url;
        }

        // The bytes of a picture, or null when there is none.
        public byte[] Read(string url, bool small)
        {
            if (!IsAddress(url))
                return null;

            string path = PathOf(small ? SmallOf(url) : url);

            if (small && !File.Exists(path))
                path = PathOf(url);

            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        public void Remove(string url)
        {
            if (!IsAddress(url))
                return;

            try
            {
                File.Delete(PathOf(url));
                File.Delete(PathOf(SmallOf(url)));
            }
            catch (Exception ex) when (ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                // The record is already saved. A file that stays only takes
                // a little space.
            }
        }

        // ---------- Backup ----------

        // Writes all buckets to one zip file.
        public void Pack(string path)
        {
            using (ZipArchive zip = ZipFile.Open(path, ZipArchiveMode.Create))
            {
                if (!Directory.Exists(Folder))
                    return;

                string root = Path.GetFullPath(Folder).TrimEnd('\\') + "\\";
                foreach (string file in Directory.GetFiles(
                    root, "*.jpg", SearchOption.AllDirectories))
                {
                    string url = file.Substring(root.Length).Replace('\\', '/');
                    if (IsAddress(url))
                        zip.CreateEntryFromFile(file, url);
                }
            }
        }

        // Brings back the pictures that are missing now.
        public void Unpack(string path)
        {
            using (ZipArchive zip = ZipFile.OpenRead(path))
            {
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    if (!IsAddress(entry.FullName) ||
                        File.Exists(PathOf(entry.FullName)))
                        continue;

                    Directory.CreateDirectory(
                        Path.GetDirectoryName(PathOf(entry.FullName)));
                    entry.ExtractToFile(PathOf(entry.FullName));
                }
            }
        }

        // ---------- Addresses ----------

        private static bool IsAddress(string url)
        {
            return url != null && Address.IsMatch(url);
        }

        private static string SmallOf(string url)
        {
            return url.Replace("/", "/" + SmallFolder + "/");
        }

        private static string PathOf(string url)
        {
            return Path.Combine(Folder, url.Replace('/', '\\'));
        }

        private static void Write(string url, byte[] data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PathOf(url)));
            File.WriteAllBytes(PathOf(url), data);
        }
    }
}

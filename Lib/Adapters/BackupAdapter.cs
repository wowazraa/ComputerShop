// FILE:     Lib/Adapters/BackupAdapter.cs
// PURPOSE:  Saves the whole database to a file and brings it back. The pictures
//           go to a zip file next to it. Only for an admin. A file is checked
//           before anything is replaced, and it may come from another computer.
// CONNECTS: Lib/Queries/Backup.cs, Lib/Adapters/DbAdapter.cs,
//           Lib/Adapters/BucketAdapter.cs
// USED BY:  Pages/BackupPage.cs through Adapter.Backup

using System;
using System.Data;
using System.IO;

namespace ComputerShop
{
    internal class BackupAdapter
    {
        public const string Folder = @"C:\SqlBackup";

        // Returns the path of the new file.
        public string Save()
        {
            Adapter.Auth.DemandAdmin();
            Directory.CreateDirectory(Folder);

            string path = Path.Combine(Folder, DbAdapter.DatabaseName + "_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
            Run(Queries.SaveBackup, path);
            Adapter.Buckets.Pack(PicturesOf(path));
            return path;
        }

        public void Restore(string path)
        {
            Adapter.Auth.DemandAdmin();

            // SQL Server may not open files in the folders of a person, such as
            // Downloads. A copy in our folder can always be read.
            bool isOurs = Path.GetDirectoryName(Path.GetFullPath(path))
                .Equals(Folder, StringComparison.OrdinalIgnoreCase);
            string copy = Path.Combine(Folder, "Restore_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");

            try
            {
                if (!isOurs)
                {
                    Directory.CreateDirectory(Folder);
                    File.Copy(path, copy);
                }

                CheckAndReplace(isOurs ? path : copy);
            }
            finally
            {
                File.Delete(copy);
            }

            // Older backups have no pictures.
            if (File.Exists(PicturesOf(path)))
                Adapter.Buckets.Unpack(PicturesOf(path));
        }

        // Fails before anything is lost when the file is damaged.
        private static void CheckAndReplace(string path)
        {
            DataTable content = Run(Queries.ReadBackup, path);
            string name = (string)content.Rows[0]["DatabaseName"];

            if (!name.Equals(DbAdapter.DatabaseName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "This is a backup of " + name + ", not of this program.");

            Run(Queries.CheckBackup, path);
            Replace(path);
        }

        // Puts the content of the backup into the files of our database.
        private static void Replace(string path)
        {
            DataTable inBackup = Run(Queries.FilesInBackup, path);
            DataTable ours = DbAdapter.Query(Queries.OurFiles);
            Record values = new Record
            {
                { "Path", path }, { "Name", DbAdapter.DatabaseName },
                { "Data", inBackup.Select("Type = 'D'")[0]["LogicalName"] },
                { "Log", inBackup.Select("Type = 'L'")[0]["LogicalName"] },
                { "DataPath", ours.Rows[0][0] }, { "LogPath", ours.Rows[1][0] }
            };

            DbAdapter.CloseConnections();
            Switch(Queries.GoOffline);

            try
            {
                DbAdapter.OnServer(Queries.RestoreBackup, values);
            }
            catch
            {
                // Not restored: the old database comes back.
                Switch(Queries.GoOnline);
                throw;
            }
        }

        private static void Switch(string sql)
        {
            DbAdapter.OnServer(string.Format(
                sql, DbAdapter.DatabaseName.Replace("]", "]]")), null);
        }

        // Shop_1.bak -> Shop_1.pictures.zip
        private static string PicturesOf(string path)
        {
            return Path.ChangeExtension(path, ".pictures.zip");
        }

        private static DataTable Run(string sql, string path)
        {
            return DbAdapter.OnServer(sql, new Record
            {
                { "Path", path }, { "Name", DbAdapter.DatabaseName }
            });
        }
    }
}

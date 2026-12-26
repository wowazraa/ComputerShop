// FILE:     Lib/Queries/Backup.cs
// PURPOSE:  The SQL for backup and restore. @Name is the name of the database
//           and @Path the file.
// TABLES:   None, these commands work on the whole database.
// USED BY:  Lib/Adapters/BackupAdapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public const string SaveBackup =
            "BACKUP DATABASE @Name TO DISK = @Path WITH INIT, CHECKSUM";

        public const string ReadBackup = "RESTORE HEADERONLY FROM DISK = @Path";

        public const string FilesInBackup = "RESTORE FILELISTONLY FROM DISK = @Path";

        public const string CheckBackup = "RESTORE VERIFYONLY FROM DISK = @Path";

        // Where the two files of our database are on this computer.
        public const string OurFiles =
            "SELECT physical_name FROM sys.database_files ORDER BY type";

        // MOVE: the backup may come from a computer with other folders.
        // REPLACE: the database there may have been made separately.
        public const string RestoreBackup = @"
            RESTORE DATABASE @Name FROM DISK = @Path WITH REPLACE,
                MOVE @Data TO @DataPath, MOVE @Log TO @LogPath";

        // {0} is the name. Nobody can use the database while it is offline.
        public const string GoOffline =
            "ALTER DATABASE [{0}] SET OFFLINE WITH ROLLBACK IMMEDIATE";

        public const string GoOnline = "ALTER DATABASE [{0}] SET ONLINE";
    }
}

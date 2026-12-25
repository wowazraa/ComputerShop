// FILE:     Lib/Queries/Users.cs
// PURPOSE:  The SQL of the accounts: sign in and the page Users.
// TABLES:   Users
// JOINS:    None
// USED BY:  Lib/Adapters/UserAdapter.cs, Lib/Adapters/AuthAdapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Users = new Source
        {
            Table = "Users", Key = "UserID", Order = "UserName",
            Search = "UserName, FullName",
            Bucket = BucketAdapter.Accounts,
            Write = "UserName, Password, FullName, ImageUrl, " +
                    "CanRead, CanInsert, CanUpdate, CanDelete",
            // The password is never read here.
            Select = @"
                SELECT UserID, UserName, FullName, ImageUrl, IsAdmin,
                    CanRead, CanInsert, CanUpdate, CanDelete,
                    CASE WHEN IsAdmin = 1 THEN 'Admin' ELSE 'Staff' END AS Kind,
                    CONCAT(CASE WHEN CanRead = 1 THEN 'View' ELSE 'None' END,
                        CASE WHEN CanInsert = 1 THEN ', Add' END,
                        CASE WHEN CanUpdate = 1 THEN ', Edit' END,
                        CASE WHEN CanDelete = 1 THEN ', Delete' END) AS Access
                FROM Users",
            Filters =
            {
                { "Kind", "Kind = @Kind" },
                { "May", "Access LIKE '%' + @May + '%'" }
            },
            Stats = @"
                SELECT COUNT(*) AS Total,
                    (SELECT COUNT(*) FROM Users WHERE IsAdmin = 1) AS Admins,
                    (SELECT COUNT(*) FROM Users
                     WHERE CanUpdate = 1 OR CanDelete = 1) AS Editors,
                    (SELECT COUNT(*) FROM Users WHERE CanInsert = 0
                        AND CanUpdate = 0 AND CanDelete = 0) AS Viewers
                FROM Users"
        };

        // Large and small letters count in the password, not in the name.
        public const string SignIn = Account + @"UserName = @UserName
                AND Password COLLATE Latin1_General_BIN2 = @Password";

        public const string SignedIn = Account + "UserID = @Id";

        private const string Account = @"
            SELECT UserID, UserName, FullName, ImageUrl, IsAdmin,
                CanRead, CanInsert, CanUpdate, CanDelete
            FROM Users WHERE ";

        public const string IsAdmin =
            "SELECT IsAdmin FROM Users WHERE UserID = @Id";
    }
}

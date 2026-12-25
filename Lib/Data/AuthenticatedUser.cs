// FILE:     Lib/Data/AuthenticatedUser.cs
// PURPOSE:  The account that is signed in and what it is allowed to do.
// MADE BY:  Lib/Adapters/AuthAdapter.cs
// USED BY:  Everything, through Adapter.Auth.User

using System.Data;

namespace ComputerShop
{
    internal class AuthenticatedUser
    {
        public readonly int UserID;
        public readonly string UserName, FullName, ImageUrl;
        public readonly bool IsAdmin;
        private readonly DataRow row;

        public AuthenticatedUser(DataRow row)
        {
            this.row = row;
            UserID = (int)row["UserID"];
            UserName = (string)row["UserName"];
            FullName = (string)row["FullName"];
            ImageUrl = row["ImageUrl"] as string;
            IsAdmin = (bool)row["IsAdmin"];
        }

        // Permission.Insert belongs to the column CanInsert, and so on.
        public bool Has(Permission permission)
        {
            return IsAdmin || (bool)row["Can" + permission];
        }
    }
}

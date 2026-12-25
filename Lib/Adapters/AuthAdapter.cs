// FILE:     Lib/Adapters/AuthAdapter.cs
// PURPOSE:  Sign in, sign out, and the permission check that all other
//           adapters use.
// CONNECTS: Lib/Queries/Users.cs, Lib/Adapters/DbAdapter.cs
// USED BY:  Forms/ and all adapters, through Adapter.Auth

using System;
using System.Data;

namespace ComputerShop
{
    internal enum Permission { Read, Insert, Update, Delete }

    internal class AuthAdapter
    {
        // The signed-in user, or null.
        public AuthenticatedUser User { get; private set; }

        // The name or the picture of the signed-in user has changed.
        public event Action Changed;

        // False when the name or the password is wrong.
        public bool SignIn(string userName, string password)
        {
            User = null;

            DataTable found = DbAdapter.Query(Queries.SignIn, new Record
            {
                { "UserName", (userName ?? "").Trim() }, { "Password", password }
            });

            if (found.Rows.Count == 0)
                return false;

            User = new AuthenticatedUser(found.Rows[0]);
            return true;
        }

        // Reads the account again after it was edited.
        public void Reload()
        {
            User = new AuthenticatedUser(DbAdapter.Query(Queries.SignedIn,
                new Record { { "Id", User.UserID } }).Rows[0]);

            if (Changed != null)
                Changed();
        }

        public void SignOut()
        {
            User = null;
        }

        public bool Can(Permission permission)
        {
            return User != null && User.Has(permission);
        }

        public void Demand(Permission permission)
        {
            if (!Can(permission))
                throw new UnauthorizedAccessException(
                    "Your account does not have permission to do this.");
        }

        public void DemandAdmin()
        {
            if (User == null || !User.IsAdmin)
                throw new UnauthorizedAccessException(
                    "Only an admin can open or change this.");
        }
    }
}

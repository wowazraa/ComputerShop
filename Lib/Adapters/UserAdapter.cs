// FILE:     Lib/Adapters/UserAdapter.cs
// PURPOSE:  User accounts. Works like every other table, with extra rules:
//           only an admin gets in, a user name never changes, the Admin
//           account keeps all permissions and cannot be deleted.
// BASED ON: Lib/Adapters/PictureAdapter.cs
// CONNECTS: Lib/Queries/Users.cs
// USED BY:  Modules/UsersModule.cs through Adapter.Users

using System;
using System.Data;

namespace ComputerShop
{
    internal class UserAdapter : PictureAdapter
    {
        public const int ShortestName = 3;

        public static readonly string[] Permissions =
            { "CanRead", "CanInsert", "CanUpdate", "CanDelete" };

        public UserAdapter(Source source) : base(source)
        {
        }

        public override int Insert(Record values)
        {
            if (values.Text("UserName").Length < ShortestName)
                throw new ArgumentException("A user name needs at least " +
                    ShortestName + " characters.");

            CheckRead(values);
            return base.Insert(values);
        }

        public override void Update(int id, Record values)
        {
            Check(Permission.Update);
            Record result = new Record(values);
            result.Remove("UserName");

            // An empty password means: keep the current one.
            if (result.Text("Password") == "")
                result.Remove("Password");

            if (IsAdmin(id))
            {
                foreach (string permission in Permissions)
                    result.Remove(permission);
            }

            CheckRead(result);
            base.Update(id, result);

            if (id == Adapter.Auth.User.UserID)
                Adapter.Auth.Reload();
        }

        // One switch on the page Access: turns a permission on or off.
        public void Switch(DataRow row, string column)
        {
            if ((bool)row["IsAdmin"])
                throw new InvalidOperationException(
                    "The Admin account always has all permissions.");

            bool on = !(bool)row[column];
            Record values = new Record { { column, on } };

            // Who cannot see records cannot change them either.
            if (on)
                values["CanRead"] = true;
            else if (column == "CanRead")
                values["CanInsert"] = values["CanUpdate"] =
                    values["CanDelete"] = false;

            Update((int)row[Key], values);
        }

        public override void Delete(int id)
        {
            Check(Permission.Delete);

            if (IsAdmin(id))
                throw new InvalidOperationException(
                    "The Admin account cannot be deleted.");

            base.Delete(id);
        }

        protected override void Check(Permission permission)
        {
            Adapter.Auth.DemandAdmin();
        }

        private static bool IsAdmin(int id)
        {
            return true.Equals(DbAdapter.Scalar(
                Queries.IsAdmin, new Record { { "Id", id } }));
        }

        private static void CheckRead(Record values)
        {
            if (false.Equals(Given(values, "CanRead")) &&
                (true.Equals(Given(values, "CanInsert")) ||
                 true.Equals(Given(values, "CanUpdate")) ||
                 true.Equals(Given(values, "CanDelete"))))
                throw new ArgumentException(
                    "Allow \"View\" first. Without it nobody can add, edit or delete.");
        }

        private static object Given(Record values, string column)
        {
            object value;
            return values.TryGetValue(column, out value) ? value : null;
        }
    }
}

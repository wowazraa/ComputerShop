using System;
using System.Data;
using System.Data.SqlClient;
using ComputerShop.Data;

namespace ComputerShop.Helpers
{
    public static class Session
    {
        public static int UserID;
        public static string UserName = "";
        public static string FullName = "";
        public static bool IsAdmin;

        private static bool canRead;
        private static bool canInsert;
        private static bool canUpdate;
        private static bool canDelete;

        public static void SetUser(DataRow row)
        {
            UserID = Convert.ToInt32(row["UserID"]);
            UserName = row["UserName"].ToString();
            FullName = row["FullName"].ToString();
            IsAdmin = Convert.ToBoolean(row["IsAdmin"]);
            canRead = Convert.ToBoolean(row["CanRead"]);
            canInsert = Convert.ToBoolean(row["CanInsert"]);
            canUpdate = Convert.ToBoolean(row["CanUpdate"]);
            canDelete = Convert.ToBoolean(row["CanDelete"]);
        }

        public static void LoadPermissions()
        {
            SqlParameter userIdParameter = new SqlParameter("@UserID", SqlDbType.Int);
            userIdParameter.Value = UserID;

            DataTable table = Db.GetTable(
                "SELECT IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete " +
                "FROM dbo.Users WHERE UserID = @UserID AND IsActive = 1",
                userIdParameter);

            if (table.Rows.Count == 0)
            {
                IsAdmin = false;
                canRead = false;
                canInsert = false;
                canUpdate = false;
                canDelete = false;
                return;
            }

            DataRow row = table.Rows[0];
            IsAdmin = Convert.ToBoolean(row["IsAdmin"]);
            canRead = Convert.ToBoolean(row["CanRead"]);
            canInsert = Convert.ToBoolean(row["CanInsert"]);
            canUpdate = Convert.ToBoolean(row["CanUpdate"]);
            canDelete = Convert.ToBoolean(row["CanDelete"]);
        }

        public static bool Can(string action)
        {
            if (action == null || action == "")
                return false;

            if (IsAdmin)
                return true;

            if (action == "Read")
                return canRead;
            if (action == "Insert")
                return canInsert;
            if (action == "Update")
                return canUpdate;
            if (action == "Delete")
                return canDelete;

            return false;
        }

        public static void Clear()
        {
            UserID = 0;
            UserName = "";
            FullName = "";
            IsAdmin = false;
            canRead = false;
            canInsert = false;
            canUpdate = false;
            canDelete = false;
        }
    }
}

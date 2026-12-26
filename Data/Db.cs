using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ComputerShop.Data
{
    public static class Db
    {
        private static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["ComputerShopDB"].ConnectionString;
            return new SqlConnection(connectionString);
        }

        public static SqlParameter P(string name, object value)
        {
            if (value == null)
                value = System.DBNull.Value;
            return new SqlParameter(name, value);
        }

        public static object EmptyToNull(string text)
        {
            if (text == null || text.Trim() == "")
                return System.DBNull.Value;
            return text.Trim();
        }

        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                adapter.Fill(table);
            }
            return table;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}

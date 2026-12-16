using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ComputerShop.Data
{
    public static class Db
    {
        public static SqlConnection GetConnection()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["ComputerShopDB"];
            if (settings == null || settings.ConnectionString == null || settings.ConnectionString == "")
                throw new InvalidOperationException("Connection string was not found.");

            return new SqlConnection(settings.ConnectionString);
        }

        public static DataTable GetTable(string sql, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                AddParameters(command, parameters);
                adapter.Fill(table);
            }
            return table;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters == null)
                return;

            for (int i = 0; i < parameters.Length; i++)
                command.Parameters.Add(parameters[i]);
        }
    }
}

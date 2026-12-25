// FILE:     Lib/Adapters/DbAdapter.cs
// PURPOSE:  Talks to SQL Server. This is the only file that opens a database
//           connection. Values always travel as parameters, never as part of
//           the SQL text, so nobody can inject SQL through a text box.
// CONNECTS: App.config (connection string "ComputerShopDB")
// USED BY:  The other adapters in this folder

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ComputerShop
{
    internal static class DbAdapter
    {
        private static string Address
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["ComputerShopDB"].ConnectionString;
            }
        }

        // The same server, but not our database: needed for a restore.
        private static string ServerAddress
        {
            get
            {
                return new SqlConnectionStringBuilder(Address)
                    { InitialCatalog = "master" }.ConnectionString;
            }
        }

        // The name of our database, as it is written in App.config.
        public static string DatabaseName
        {
            get { return new SqlConnectionStringBuilder(Address).InitialCatalog; }
        }

        // Returns rows.
        public static DataTable Query(string sql, Record values = null)
        {
            return Run(sql, values, ReadAll);
        }

        // Returns one value.
        public static object Scalar(string sql, Record values = null)
        {
            return Run(sql, values, command => command.ExecuteScalar());
        }

        // Changes data. Returns how many rows were changed.
        public static int Execute(string sql, Record values = null)
        {
            return Run(sql, values, command => command.ExecuteNonQuery());
        }

        // For backup and restore. These may take some minutes.
        public static DataTable OnServer(string sql, Record values)
        {
            return Run(sql, values, command =>
            {
                command.CommandTimeout = 600;
                return ReadAll(command);
            }, true);
        }

        // A restore needs the database for itself.
        public static void CloseConnections()
        {
            SqlConnection.ClearAllPools();
        }

        private static DataTable ReadAll(SqlCommand command)
        {
            DataTable table = new DataTable();
            using (SqlDataAdapter reader = new SqlDataAdapter(command))
                reader.Fill(table);

            return table;
        }

        private static T Run<T>(string sql, Record values,
            Func<SqlCommand, T> action, bool onServer = false)
        {
            using (SqlConnection connection = new SqlConnection(
                onServer ? ServerAddress : Address))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                if (values != null)
                {
                    foreach (KeyValuePair<string, object> value in values)
                        command.Parameters.Add(ToParameter(value));
                }

                connection.Open();
                return action(command);
            }
        }

        private static SqlParameter ToParameter(KeyValuePair<string, object> value)
        {
            SqlParameter parameter = new SqlParameter(
                "@" + value.Key, value.Value ?? DBNull.Value);

            // Without a fixed size SQL Server makes a new plan for every length.
            string text = value.Value as string;
            if (text != null && text.Length <= 4000)
                parameter.Size = 4000;

            return parameter;
        }
    }
}

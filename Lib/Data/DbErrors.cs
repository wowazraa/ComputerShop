// FILE:     Lib/Data/DbErrors.cs
// PURPOSE:  Turns technical SQL Server errors into simple sentences.
// USED BY:  Pages/PageBase.cs, Forms/LoginForm.cs, ErrorLog.cs, ImportAdapter.cs

using System;
using System.Data.SqlClient;

namespace ComputerShop
{
    internal static class DbErrors
    {
        // The value breaks a rule of the table: a CHECK, a value that must be
        // unique, or a text that is too long.
        public static bool IsRule(SqlException error)
        {
            return error.Number == 547 || error.Number == 2601 ||
                   error.Number == 2627 || error.Number == 2628 ||
                   error.Number == 8152;
        }

        public static string Describe(Exception error)
        {
            SqlException sql = error as SqlException;

            if (sql == null)
                return error.Message;

            switch (sql.Number)
            {
                case 547:
                    return DescribeRule(sql.Message);
                case 2601:
                case 2627:
                    return DescribeDouble(sql.Message);
                case 208:
                case 207:
                case 2812:
                    return "A table, column or procedure is missing. Run " +
                           "Database\\Install.ps1, then try again.";
                case 4060:
                    return "The database does not exist yet. Run the setup of " +
                           "Computer Shop again, or Database\\Install.ps1.";
                case 2:
                case 53:
                case -1:
                    return "Cannot reach the database. Check that SQL Server " +
                           "is running and App.config is correct.";
                case 3169:
                    return "This backup was made with a newer SQL Server. " +
                           "Install that version here, then try again.";
                case -2:
                    return "The database took too long to answer. Try again.";
                default:
                    return sql.Message;
            }
        }

        // The message contains the name of the table or the column.
        private static string DescribeRule(string message)
        {
            if (message.Contains("'Stock'"))
                return "There are not enough pieces in stock.";

            if (message.Contains("'Phone'"))
                return "The phone number needs 11 digits and starts with 0.";

            if (message.Contains("FK_Products_Categories"))
                return "This category still has products, so it cannot be deleted.";

            // FK_ is the start of the name of every link between two tables.
            if (message.Contains("FK_"))
                return "This record is used by sales or service records, " +
                       "so it cannot be deleted.";

            return "The database does not allow this value.";
        }

        private static string DescribeDouble(string message)
        {
            return message.Contains("dbo.Customers")
                ? "Another customer already has this phone number."
                : message.Contains("dbo.Products")
                    ? "This brand already has a product with this name."
                : message.Contains("dbo.Categories")
                    ? "There is already a category with this name."
                : message.Contains("dbo.Users")
                    ? "This user name is already in use."
                    : "This value is already in use. Enter a different one.";
        }
    }
}

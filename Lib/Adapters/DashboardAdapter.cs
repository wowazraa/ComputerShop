// FILE:     Lib/Adapters/DashboardAdapter.cs
// PURPOSE:  The numbers and charts of the Dashboard page.
// CONNECTS: Lib/Queries/Dashboard.cs, Lib/Adapters/DbAdapter.cs
// USED BY:  Pages/HomePage.cs through Adapter.Dashboard

using System;
using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal class DashboardAdapter
    {
        public DataRow Numbers()
        {
            return Read(Queries.DashboardNumbers).Rows[0];
        }

        // One row for each of the last 12 months, also without sales.
        public DataTable SalesPerMonth()
        {
            DateTime start = DateTime.Today.AddDays(1 - DateTime.Today.Day).AddMonths(-11);
            DataRow[] found = Read(Queries.SalesPerMonth,
                new Record { { "Start", start } }).Rows.Cast<DataRow>().ToArray();
            DataTable months = new DataTable();
            months.Columns.Add("Month", typeof(DateTime));
            months.Columns.Add("Value", typeof(decimal));

            for (DateTime month = start; month <= DateTime.Today; month = month.AddMonths(1))
            {
                DataRow sold = found.FirstOrDefault(r =>
                    (int)r["Year"] == month.Year && (int)r["Month"] == month.Month);
                months.Rows.Add(month, sold == null ? 0m : sold["Value"]);
            }

            return months;
        }

        public DataTable StockPerCategory()
        {
            return Read(Queries.StockPerCategory);
        }

        public DataTable TopProducts()
        {
            return Read(Queries.TopProducts);
        }

        public DataTable RepairsByStatus()
        {
            return Read(Queries.RepairsByStatus);
        }

        private static DataTable Read(string sql, Record values = null)
        {
            Adapter.Auth.Demand(Permission.Read);
            return DbAdapter.Query(sql, values);
        }
    }
}

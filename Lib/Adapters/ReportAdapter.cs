// FILE:     Lib/Adapters/ReportAdapter.cs
// PURPOSE:  Runs a report. A report is a procedure or a SELECT with its own
//           parameters, so the filters become parameters. The pages are cut
//           here, because a procedure always gives all rows.
// BASED ON: Lib/Adapters/TableAdapter.cs
// CONNECTS: Lib/Queries/Reports.cs, Lib/Tools/ExcelFile.cs
// USED BY:  Modules/ReportsModule.cs, Pages/ListPage.Actions.cs (Excel)

using System;
using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal class ReportAdapter : TableAdapter
    {
        // An empty date means: from the beginning, or until the end.
        private static readonly DateTime First = new DateTime(1900, 1, 1);
        private static readonly DateTime Last = new DateTime(9998, 12, 31);

        public ReportAdapter(Source source) : base(source)
        {
        }

        public override PageResult List(Filter filter = null, PageRequest wanted = null)
        {
            wanted = wanted ?? new PageRequest();
            DataTable all = All(filter, wanted);
            int number = Math.Max(0,
                Math.Min((all.Rows.Count - 1) / wanted.Size, wanted.Number));
            DataTable page = all.Clone();

            foreach (DataRow row in all.Rows.Cast<DataRow>()
                .Skip(number * wanted.Size).Take(wanted.Size))
                page.ImportRow(row);

            return new PageResult
            {
                Total = all.Rows.Count, Number = number, Size = wanted.Size,
                Rows = page
            };
        }

        // Every row in the wanted order, also for the Excel file.
        public DataTable All(Filter filter, PageRequest wanted)
        {
            Check(Permission.Read);
            DataTable rows = DbAdapter.Query(source.Select, ReadParameters(filter));

            if (wanted.SortColumn == null)
                return rows;

            rows.DefaultView.Sort = "[" + wanted.SortColumn + "]" +
                (wanted.SortDown ? " DESC" : "");
            return rows.DefaultView.ToTable();
        }

        private Record ReadParameters(Filter filter)
        {
            Record values = new Record();

            foreach (string name in Filter.Columns(source.Parameters))
                values[name] = (filter == null ? null : filter.Value(name)) ??
                    EmptyMeans(name);

            if (values.ContainsKey("StartDate") &&
                (DateTime)values["StartDate"] > (DateTime)values["EndDate"])
                throw new InvalidOperationException(
                    "The start date cannot be after the end date.");

            return values;
        }

        // The value of a filter that is not filled in.
        private static object EmptyMeans(string name)
        {
            switch (name)
            {
                case "StartDate": return First;
                case "EndDate": return Last;
                case "Limit": return 5;
                default: return "";
            }
        }
    }
}

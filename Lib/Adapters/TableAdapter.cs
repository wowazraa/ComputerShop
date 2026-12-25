// FILE:     Lib/Adapters/TableAdapter.cs
// PURPOSE:  List, Find, Stats, Insert, Update and Delete for any table.
//           The code is written once; the SQL parts come from Lib/Queries/.
//           Every action first checks the permission of the signed-in user.
// CONNECTS: Lib/Data/Source.cs, Filter.cs and Paging.cs, and DbAdapter.cs,
//           AuthAdapter.cs in this folder
// EXTENDED: PictureAdapter, SaleAdapter, ServiceAdapter, ReportAdapter,
//           ArchiveAdapter, SchemaAdapter
// USED BY:  Everything, through Lib/Adapters/Adapter.cs

using System;
using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal class TableAdapter
    {
        protected readonly Source source;

        public TableAdapter(Source source)
        {
            this.source = source;
        }

        public string Key
        {
            get { return source.Key; }
        }

        // ---------- Read ----------

        // One page of the list. Only these rows leave the database.
        public virtual PageResult List(Filter filter = null, PageRequest wanted = null)
        {
            Check(Permission.Read);

            wanted = wanted ?? new PageRequest();
            Record values = new Record();
            string found = " FROM (" + source.Select + ") AS found" +
                (filter == null ? "" : filter.ToSql(source, values));
            int total = (int)DbAdapter.Scalar("SELECT COUNT(*)" + found, values);

            // The last page may be gone, for example after a delete.
            int number = Math.Max(0,
                Math.Min((total - 1) / wanted.Size, wanted.Number));
            string order = " ORDER BY " + OrderOf(wanted);
            values["Skip"] = number * wanted.Size;
            values["Take"] = wanted.Size;

            return new PageResult
            {
                Total = total, Number = number, Size = wanted.Size,
                Rows = DbAdapter.Query("SELECT *" +
                    " FROM (SELECT *" + found + order + " OFFSET @Skip ROWS " +
                    "FETCH NEXT @Take ROWS ONLY) AS list" + order, values)
            };
        }

        // The key at the end keeps equal rows in the same order, so that no
        // row is on two pages.
        private string OrderOf(PageRequest wanted)
        {
            string column = wanted.SortColumn;

            if (column == null)
                return source.Order.Contains(source.Key)
                    ? source.Order : source.Order + ", " + source.Key;

            // The name becomes part of the SQL, so it must be a simple name.
            if (!column.All(c => char.IsLetterOrDigit(c) || c == '_'))
                throw new ArgumentException("Wrong column: " + column);

            return "[" + column + "]" + (wanted.SortDown ? " DESC" : "") +
                (column == source.Key ? "" : ", " + source.Key);
        }

        // One record with the same columns as the list, or null.
        public DataRow Find(int id)
        {
            Check(Permission.Read);
            return DbAdapter.Query("SELECT * FROM (" + source.Select +
                ") AS found WHERE " + source.Key + " = @Id",
                new Record { { "Id", id } }).Rows.Cast<DataRow>().FirstOrDefault();
        }

        // The numbers for the cards above the list.
        public DataRow Stats()
        {
            Check(Permission.Read);
            return DbAdapter.Query(source.Stats).Rows[0];
        }

        // ---------- Change ----------

        // Returns the new id.
        public virtual int Insert(Record values)
        {
            Check(Permission.Insert);
            string[] columns = Writable(values);

            return (int)DbAdapter.Scalar(
                "INSERT INTO " + source.Table + " (" +
                string.Join(", ", columns) + ") VALUES (@" +
                string.Join(", @", columns) + "); " +
                "SELECT CAST(SCOPE_IDENTITY() AS int);", values);
        }

        // Saves only the columns that are in "values".
        public virtual void Update(int id, Record values)
        {
            Check(Permission.Update);
            string[] columns = Writable(values);
            Record all = new Record(values) { { "Id", id } };

            int changed = DbAdapter.Execute(
                "UPDATE " + source.Table + " SET " +
                string.Join(", ", columns.Select(c => c + " = @" + c)) +
                " WHERE " + source.Key + " = @Id", all);
            CheckSaved(changed);
        }

        public virtual void Delete(int id)
        {
            Check(Permission.Delete);

            // Sales and repairs are copied to DeletedRecords by a procedure.
            DbAdapter.Execute(source.DeleteWith != null
                ? "EXEC " + source.DeleteWith + " @Id, @DeletedBy"
                : "DELETE FROM " + source.Table +
                  " WHERE " + source.Key + " = @Id",
                new Record
                {
                    { "Id", id }, { "DeletedBy", Adapter.Auth.User.UserName }
                });
        }

        // ---------- Rules ----------

        // Somebody else may have deleted the record in the meantime.
        protected static void CheckSaved(int changed)
        {
            if (changed == 0)
                throw new InvalidOperationException(
                    "Not saved. This record no longer exists.");
        }

        protected virtual void Check(Permission permission)
        {
            Adapter.Auth.Demand(permission);
        }

        // Only columns listed in "Write" can be saved.
        private string[] Writable(Record values)
        {
            string[] allowed = source.Write == null
                ? new string[0] : Filter.Columns(source.Write);

            foreach (string column in values.Keys)
            {
                if (!allowed.Contains(column))
                    throw new ArgumentException(source.Table +
                        "." + column + " cannot be saved.");
            }

            return values.Keys.ToArray();
        }
    }
}

// FILE:     Lib/Adapters/SchemaAdapter.cs
// PURPOSE:  Reads how the database itself is built: tables, links, procedures
//           and triggers. Only admins may see it, and nothing can be changed.
// BASED ON: Lib/Adapters/TableAdapter.cs
// CONNECTS: Lib/Queries/Schema.cs
// USED BY:  Modules/DatabaseModule.cs through Adapter.Tables, Links and Code

using System.Data;

namespace ComputerShop
{
    internal class SchemaAdapter : TableAdapter
    {
        public SchemaAdapter(Source source) : base(source)
        {
        }

        protected override void Check(Permission permission)
        {
            Adapter.Auth.DemandAdmin();
        }

        public DataTable Columns(string table)
        {
            Check(Permission.Read);
            return DbAdapter.Query(
                Queries.TableColumns, new Record { { "Table", table } });
        }

        // The SQL of a procedure or trigger, with the comment above it.
        public string Text(int code)
        {
            Check(Permission.Read);
            return DbAdapter.Scalar(
                Queries.CodeText, new Record { { "Id", code } }) as string ?? "";
        }
    }
}

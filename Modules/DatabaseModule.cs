// FILE:     Modules/DatabaseModule.cs
// PURPOSE:  The Database page, to learn and explain the database: the ER diagram,
//           every table with its columns and the SQL that creates it, the links
//           with their JOIN, and the code of all procedures and triggers.
// CONNECTS: Adapter.Tables, Adapter.Links, Adapter.Code (Lib/Queries/Schema.cs),
//           Lib/Tools/SqlText.cs
// OPENED BY: Modules/ModuleCatalog.cs, only for admins

using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal static class DatabaseModule
    {
        private static readonly string[] DatabaseCards =
        {
            "Tables|Tables|N0|" + Icons.Table, "Links|Links|N0|" + Icons.Link,
            "Procedures|Procedures|N0|" + Icons.Flow,
            "Triggers|Triggers|N0|" + Icons.Alert
        };

        public static ListModule[] All()
        {
            return new[] { Diagram(), Tables(), Links(), Code() };
        }

        private static ListModule Diagram()
        {
            return new ListModule
            {
                Name = "ER diagram", Note = "All tables and how they are linked.",
                Text = "![ER diagram](../Assets/er-diagram.png)\n" +
                    "## How to read it\n" +
                    "- PK is the primary key, the number of a row. FK is a foreign " +
                    "key, the number of a row in another table.\n" +
                    "- A line links two tables. The end with one stroke means one, " +
                    "the end with three toes means many.\n" +
                    "- Example: one customer can have many sales, but each sale has " +
                    "one customer.\n" +
                    "- DeletedRecords has no line. The original row is gone, so " +
                    "there is nothing to link to."
            };
        }

        private static ListModule Tables()
        {
            return new ListModule
            {
                Name = "Tables", One = "table", TitleColumn = "TableName",
                Note = "Click on a table to see its columns and how it is created.",
                Data = Adapter.Tables, Cards = DatabaseCards,
                Document = TableText,
                Columns = new[]
                {
                    "TableName|Table|34", "Columns|Columns|14|N0",
                    "Records|Rows|14|N0", "LinksTo|Links to others*|19|N0",
                    "LinkedBy|Used by others*|19|N0"
                },
                SearchExample = "Name of a table",
                Filters = new[]
                {
                    Field.List("Linked", "Links", "Linked", "Alone").WithEmpty("All")
                }
            };
        }

        private static string TableText(DataRow row)
        {
            string table = (string)row["TableName"], sql = SqlText.OfTable(table);

            return "## Columns\n| Column | Type | Longest text | May be empty |\n" +
                string.Join("\n", Adapter.Tables.Columns(table)
                    .Rows.Cast<DataRow>().Select(c =>
                        "| " + string.Join(" | ", c.ItemArray) + " |")) + "\n\n" +
                (sql == "" ? "" : SqlText.Explain(sql));
        }

        private static ListModule Links()
        {
            return new ListModule
            {
                Name = "Links", One = "link", TitleColumn = "LinkName",
                Note = "How the tables belong together, and the JOIN that reads them.",
                Data = Adapter.Links, Cards = DatabaseCards,
                Document = JoinText,
                Columns = new[]
                {
                    "FromTable|From table|25", "FromColumn|Foreign key|25",
                    "ToTable|To table|25", "ToColumn|Primary key*|25"
                },
                SearchExample = "Table or column",
                Filters = new[]
                {
                    Field.List("From", "From table", "Products", "Sales",
                        "ServiceRecords").WithEmpty("All")
                }
            };
        }

        private static string JoinText(DataRow row)
        {
            return string.Format("## In words\nEvery row in {0} belongs to one row in " +
                "{1}. One row in {1} can have many rows in {0}.\n\nA row in {1} cannot " +
                "be deleted while {0} still uses it.\n" +
                "## Read both together\n```\nSELECT *\nFROM {0} a\n" +
                "INNER JOIN {1} b ON b.{2} = a.{3};\n```\n" +
                "## How the link is made\n```\nCONSTRAINT {4}\n" +
                "    FOREIGN KEY ({3}) REFERENCES {1} ({2})\n```",
                row["FromTable"], row["ToTable"], row["ToColumn"],
                row["FromColumn"], row["LinkName"]);
        }

        private static ListModule Code()
        {
            return new ListModule
            {
                Name = "Procedures and triggers", One = "procedure",
                TitleColumn = "CodeName",
                Note = "SQL that is saved in the database. Click on one to read it.",
                Data = Adapter.Code, Cards = DatabaseCards,
                Document = row => SqlText.Explain(
                    Adapter.Code.Text((int)row["ObjectID"])),
                Columns = new[]
                {
                    "CodeName|Name|36", "Kind|Kind|18", "Starts|When it runs|46"
                },
                SearchExample = "Name or table",
                Filters = new[]
                {
                    Field.List("Kind", "Kind", "Procedure", "Trigger").WithEmpty("All")
                }
            };
        }
    }
}

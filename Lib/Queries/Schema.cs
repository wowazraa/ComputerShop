// FILE:     Lib/Queries/Schema.cs
// PURPOSE:  Asks SQL Server how our own database is built, for the page
//           Database. SQL Server keeps these lists itself; their names begin
//           with sys. or INFORMATION_SCHEMA.
// TABLES:   None of ours
// JOINS:    None
// USED BY:  Lib/Adapters/SchemaAdapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        private const string SchemaNumbers = @"
            SELECT (SELECT COUNT(*) FROM sys.tables) AS Tables,
                (SELECT COUNT(*) FROM sys.foreign_keys) AS Links,
                (SELECT COUNT(*) FROM sys.procedures) AS Procedures,
                (SELECT COUNT(*) FROM sys.triggers WHERE parent_id > 0) AS Triggers";

        public static readonly Source Tables = new Source
        {
            Table = "Tables", Key = "ObjectID", Order = "TableName",
            Search = "TableName", Stats = SchemaNumbers,
            Select = @"
                SELECT t.object_id AS ObjectID, t.name AS TableName,
                    (SELECT COUNT(*) FROM sys.columns c
                     WHERE c.object_id = t.object_id) AS Columns,
                    (SELECT SUM(p.rows) FROM sys.partitions p
                     WHERE p.object_id = t.object_id AND p.index_id = 1) AS Records,
                    (SELECT COUNT(*) FROM sys.foreign_keys f
                     WHERE f.parent_object_id = t.object_id) AS LinksTo,
                    (SELECT COUNT(*) FROM sys.foreign_keys f
                     WHERE f.referenced_object_id = t.object_id) AS LinkedBy
                FROM sys.tables t",
            Filters =
            {
                { "Linked", "(@Linked = 'Linked' AND LinksTo + LinkedBy > 0) " +
                    "OR (@Linked = 'Alone' AND LinksTo + LinkedBy = 0)" }
            }
        };

        public const string TableColumns = @"
            SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH,
                CASE WHEN IS_NULLABLE = 'YES' THEN 'Yes' ELSE 'No' END AS MayBeEmpty
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_NAME = @Table ORDER BY ORDINAL_POSITION";

        public static readonly Source Links = new Source
        {
            Table = "Links", Key = "ObjectID", Order = "FromTable, ToTable",
            Search = "LinkName, FromTable, FromColumn, ToTable",
            Stats = SchemaNumbers,
            Select = @"
                SELECT constraint_object_id AS ObjectID,
                    OBJECT_NAME(constraint_object_id) AS LinkName,
                    OBJECT_NAME(parent_object_id) AS FromTable,
                    COL_NAME(parent_object_id, parent_column_id) AS FromColumn,
                    OBJECT_NAME(referenced_object_id) AS ToTable,
                    COL_NAME(referenced_object_id, referenced_column_id) AS ToColumn
                FROM sys.foreign_key_columns",
            Filters = { { "From", "FromTable = @From" } }
        };

        public static readonly Source Code = new Source
        {
            Table = "Code", Key = "ObjectID", Order = "Kind, CodeName",
            Search = "CodeName, Starts", Stats = SchemaNumbers,
            Select = @"
                SELECT object_id AS ObjectID, name AS CodeName, 'Procedure' AS Kind,
                    'When the program calls it' AS Starts
                FROM sys.procedures
                UNION ALL
                SELECT object_id, name, 'Trigger',
                    CONCAT('By itself, after a change in ', OBJECT_NAME(parent_id))
                FROM sys.triggers WHERE parent_id > 0",
            Filters = { { "Kind", "Kind = @Kind" } }
        };

        public const string CodeText = "SELECT OBJECT_DEFINITION(@Id)";
    }
}

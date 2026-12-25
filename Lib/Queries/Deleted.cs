// FILE:     Lib/Queries/Deleted.cs
// PURPOSE:  The SQL of the deleted records.
// TABLES:   DeletedRecords. It has no links: the original row is gone.
// JOINS:    None
// FILLED BY: The procedures sp_DeleteSale and sp_DeleteService
// USED BY:  Lib/Adapters/ArchiveAdapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Deleted = new Source
        {
            Table = "DeletedRecords", Key = "DeletedID",
            Order = "DeletedAt DESC, DeletedID DESC",
            Search = "RecordText, DeletedBy",
            Select = @"
                SELECT *, CONCAT(Kind, ' ', RecordID) AS Title
                FROM (SELECT *, CASE WHEN TableName = 'Sales' THEN 'Sale'
                        ELSE 'Service' END AS Kind
                      FROM DeletedRecords) AS d",
            Filters =
            {
                { "Kind", "Kind = @Kind" },
                { "Since", "DeletedAt >= @Since" }
            },
            Stats = @"
                SELECT COUNT(*) AS Total,
                    (SELECT COUNT(*) FROM DeletedRecords
                     WHERE TableName = 'Sales') AS Sales,
                    (SELECT COUNT(*) FROM DeletedRecords
                     WHERE TableName = 'ServiceRecords') AS Services,
                    COUNT(DISTINCT DeletedBy) AS People
                FROM DeletedRecords"
        };
    }
}

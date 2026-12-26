// FILE:     Lib/Queries/Customers.cs
// PURPOSE:  The SQL of the customers.
// TABLES:   Customers, Sales, ServiceRecords (counts only)
// JOINS:    None. Two small SELECTs count the sales and repairs.
// USED BY:  Lib/Adapters/Adapter.cs, Modules/ImportCatalog.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Customers = new Source
        {
            Table = "Customers", Key = "CustomerID", Order = "LastName, FirstName",
            Search = "FullName, Phone, Email, City",
            Write = "FirstName, LastName, Phone, Email, City, ImageUrl",
            Bucket = BucketAdapter.Customers,
            Select = @"
                SELECT c.*, c.FirstName + ' ' + c.LastName AS FullName,
                    (SELECT COUNT(*) FROM Sales s
                     WHERE s.CustomerID = c.CustomerID) AS Sales,
                    (SELECT COUNT(*) FROM ServiceRecords r
                     WHERE r.CustomerID = c.CustomerID) AS Repairs
                FROM Customers c",
            Filters =
            {
                { "Buyer", "(@Buyer = 'With sales' AND Sales > 0) " +
                    "OR (@Buyer = 'No sales yet' AND Sales = 0)" },
                { "Repair", "(@Repair = 'With repairs' AND Repairs > 0) " +
                    "OR (@Repair = 'No repairs' AND Repairs = 0)" }
            },
            Stats = CustomerNumbers
        };

        // Also shown above the report Customer search.
        private const string CustomerNumbers = @"
            SELECT COUNT(*) AS Total, COUNT(DISTINCT City) AS Cities,
                (SELECT COUNT(DISTINCT CustomerID) FROM Sales) AS Buyers,
                (SELECT COUNT(DISTINCT CustomerID) FROM ServiceRecords
                 WHERE Status <> 'Delivered') AS InRepair
            FROM Customers";

        // For import and export.
        public const string CustomersForFile = @"
            SELECT FirstName, LastName, Phone, Email, City
            FROM Customers ORDER BY LastName, FirstName";

        // A sale or repair in a file names its customer by the phone number.
        public const string CustomersByPhone = @"
            SELECT CustomerID, Phone, FirstName + ' ' + LastName AS Name, City
            FROM Customers ORDER BY LastName, FirstName";
    }
}

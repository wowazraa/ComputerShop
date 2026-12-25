// FILE:     Lib/Queries/Sales.cs
// PURPOSE:  The SQL of the sales. The total is always calculated, there is no
//           column for it.
// TABLES:   Sales, Customers, Products, Categories, Users
// JOINS:    INNER JOIN to all: every sale has a customer, a product with a
//           category, and a seller.
// TRIGGERS: trg_Sales_Stock after adding and changing, trg_Sales_Delete when
//           deleting. Both keep Products.Stock correct.
// PROCEDURE: sp_DeleteSale copies the sale to DeletedRecords and deletes it.
// USED BY:  Lib/Adapters/SaleAdapter.cs, Lib/Adapters/Adapter.cs,
//           Modules/ImportCatalog.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Sales = new Source
        {
            Table = "Sales", Key = "SaleID", Order = "SaleDate DESC, SaleID DESC",
            Search = "Customer, Product, Employee",
            Select = @"
                SELECT s.*, CONCAT('Sale ', s.SaleID) AS Title,
                    c.FirstName + ' ' + c.LastName AS Customer,
                    p.Brand + ' ' + p.ProductName AS Product,
                    g.CategoryName AS Category, p.ImageUrl,
                    s.Quantity * s.UnitPrice AS Total, u.FullName AS Employee
                FROM Sales s
                INNER JOIN Customers c ON c.CustomerID = s.CustomerID
                INNER JOIN Products p ON p.ProductID = s.ProductID
                INNER JOIN Categories g ON g.CategoryID = p.CategoryID
                INNER JOIN Users u ON u.UserID = s.UserID",
            Filters =
            {
                { "Category", "Category = @Category" },
                { "Since", "SaleDate >= @Since" },
                { "MinTotal", "Total >= @MinTotal" },
                { "MaxTotal", "Total <= @MaxTotal" }
            },
            Stats = SaleNumbers,
            DeleteWith = "sp_DeleteSale"
        };

        // Also shown above the reports Sales and Sales summary.
        private const string SaleNumbers = @"
            SELECT COUNT(*) AS Total, ISNULL(SUM(Quantity), 0) AS Units,
                ISNULL(SUM(Quantity * UnitPrice), 0) AS Revenue,
                (SELECT ISNULL(SUM(Quantity * UnitPrice), 0) FROM Sales
                 WHERE SaleDate >= DATEADD(day, -29, CAST(GETDATE() AS date))) AS Recent
            FROM Sales";

        // The price of today is copied, so a later price change does not
        // change old sales.
        public const string AddSale = @"
            INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice)
            SELECT @CustomerID, @ProductID, @UserID, @Quantity, UnitPrice
            FROM Products WHERE ProductID = @ProductID;
            SELECT CAST(SCOPE_IDENTITY() AS int);";

        // Stops the same file from being imported twice.
        public const string SalesOfToday = @"
            SELECT CustomerID, ProductID, Quantity FROM Sales
            WHERE SaleDate >= CAST(GETDATE() AS date)";

        public const string ChangeSale = @"
            UPDATE Sales SET CustomerID = @CustomerID, ProductID = @ProductID,
                Quantity = @Quantity, UnitPrice = @UnitPrice
            WHERE SaleID = @Id";
    }
}

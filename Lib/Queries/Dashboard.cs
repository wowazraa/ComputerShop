// FILE:     Lib/Queries/Dashboard.cs
// PURPOSE:  The SQL of the numbers and charts on the dashboard.
// TABLES:   Sales, Products, Categories, Customers, ServiceRecords
// JOINS:    INNER JOIN from sales to products, and from products to categories
// USED BY:  Lib/Adapters/DashboardAdapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        private const string ThisMonth = " YEAR(SaleDate) = YEAR(GETDATE()) " +
            "AND MONTH(SaleDate) = MONTH(GETDATE()) ";

        public const string DashboardNumbers = @"
            SELECT (SELECT ISNULL(SUM(Quantity * UnitPrice), 0) FROM Sales
                    WHERE" + ThisMonth + @") AS Revenue,
                (SELECT COUNT(*) FROM Sales WHERE" + ThisMonth + @") AS Sales,
                (SELECT COUNT(*) FROM Products) AS Products,
                (SELECT COUNT(*) FROM Products WHERE Stock <= 5) AS LowStock,
                (SELECT COUNT(*) FROM Customers) AS Customers,
                (SELECT COUNT(DISTINCT CustomerID) FROM Sales) AS Buyers,
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status IN ('Waiting', 'In Progress')) AS Repairs,
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status = 'Completed') AS Ready";

        // Only months with a sale. DashboardAdapter adds the others with 0.
        public const string SalesPerMonth = @"
            SELECT YEAR(SaleDate) AS Year, MONTH(SaleDate) AS Month,
                SUM(Quantity * UnitPrice) AS Value
            FROM Sales WHERE SaleDate >= @Start
            GROUP BY YEAR(SaleDate), MONTH(SaleDate)";

        public const string StockPerCategory = @"
            SELECT TOP 6 c.CategoryName AS Name, SUM(p.Stock) AS Value
            FROM Products p
            INNER JOIN Categories c ON c.CategoryID = p.CategoryID
            GROUP BY c.CategoryName ORDER BY c.CategoryName";

        public const string TopProducts = @"
            SELECT TOP 5 p.Brand + ' ' + p.ProductName AS Name,
                SUM(s.Quantity * s.UnitPrice) AS Value
            FROM Sales s
            INNER JOIN Products p ON p.ProductID = s.ProductID
            GROUP BY p.Brand, p.ProductName ORDER BY Value DESC, Name";

        public const string RepairsByStatus = @"
            SELECT Status AS Name, COUNT(*) AS Value FROM ServiceRecords
            GROUP BY Status ORDER BY Status DESC";
    }
}

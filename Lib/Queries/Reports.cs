// FILE:     Lib/Queries/Reports.cs
// PURPOSE:  The SQL of the five reports. Two of them are procedures in the
//           database, three are normal queries.
// TABLES:   Customers, Products, Categories, Sales, ServiceRecords, Users
// JOINS:    INNER JOIN from sales and repairs to customers and products
// EMPTY FILTERS: An empty text is '', and LIKE '%' finds everything.
// PROCEDURES: sp_SearchCustomers, sp_SalesReport
// USED BY:  Lib/Adapters/ReportAdapter.cs, Lib/Adapters/Adapter.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source CustomerSearch = new Source
        {
            Table = "Customer search", Key = "No",
            Parameters = "FirstName, LastName", Stats = CustomerNumbers,
            Select = "EXEC sp_SearchCustomers @FirstName, @LastName"
        };

        public static readonly Source SalesReport = new Source
        {
            Table = "Sales report", Key = "Sale No",
            Parameters = "StartDate, EndDate, FirstName, LastName",
            Stats = SaleNumbers,
            Select = "EXEC sp_SalesReport @StartDate, @EndDate, @FirstName, @LastName"
        };

        public static readonly Source ServiceReport = new Source
        {
            Table = "Service report", Key = "Service No",
            Parameters = "Status, FirstName, LastName", Stats = ServiceNumbers,
            Select = @"
                SELECT r.ServiceID AS [Service No], r.ReceivedDate AS [Received],
                    c.FirstName + ' ' + c.LastName AS [Customer],
                    r.DeviceName AS [Device], r.Status, r.ServiceFee AS [Fee],
                    r.DeliveryDate AS [Delivery]
                FROM ServiceRecords r
                INNER JOIN Customers c ON c.CustomerID = r.CustomerID
                WHERE r.Status LIKE @Status + '%'
                    AND c.FirstName LIKE @FirstName + '%'
                    AND c.LastName LIKE @LastName + '%'
                ORDER BY r.ReceivedDate DESC"
        };

        public static readonly Source LowStockReport = new Source
        {
            Table = "Low stock report", Key = "No",
            Parameters = "Limit", Stats = ProductNumbers,
            Select = @"
                SELECT p.ProductID AS [No], p.ProductName AS [Product], p.Brand,
                    c.CategoryName AS [Category], p.Stock, p.UnitPrice AS [Unit Price]
                FROM Products p
                INNER JOIN Categories c ON c.CategoryID = p.CategoryID
                WHERE p.Stock <= @Limit
                ORDER BY p.Stock, p.ProductName"
        };

        public static readonly Source SalesSummary = new Source
        {
            Table = "Sales summary", Key = "Product",
            Parameters = "StartDate, EndDate", Stats = SaleNumbers,
            Select = @"
                SELECT p.Brand + ' ' + p.ProductName AS [Product],
                    COUNT(*) AS [Sales], SUM(s.Quantity) AS [Quantity],
                    SUM(s.Quantity * s.UnitPrice) AS [Total]
                FROM Sales s
                INNER JOIN Products p ON p.ProductID = s.ProductID
                WHERE CAST(s.SaleDate AS date) BETWEEN @StartDate AND @EndDate
                GROUP BY p.Brand, p.ProductName
                ORDER BY SUM(s.Quantity * s.UnitPrice) DESC"
        };
    }
}

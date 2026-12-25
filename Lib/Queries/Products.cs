// FILE:     Lib/Queries/Products.cs
// PURPOSE:  The SQL of the products.
// TABLES:   Products, Categories
// JOINS:    INNER JOIN to the category: every product has one
// USED BY:  Lib/Adapters/ProductAdapter.cs, Lib/Adapters/Adapter.cs,
//           Modules/ImportCatalog.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Products = new Source
        {
            Table = "Products", Key = "ProductID", Order = "Brand, ProductName",
            Search = "ProductName, Brand, Category",
            Write = "ProductName, CategoryID, Brand, UnitPrice, Stock, ImageUrl",
            Bucket = BucketAdapter.Products,
            Select = @"
                SELECT p.*, c.CategoryName AS Category,
                    p.Brand + ' ' + p.ProductName AS FullName,
                    CASE WHEN p.Stock = 0 THEN 'Out of stock'
                        WHEN p.Stock <= 5 THEN 'Low stock'
                        ELSE 'In stock' END AS StockLevel
                FROM Products p
                INNER JOIN Categories c ON c.CategoryID = p.CategoryID",
            Filters =
            {
                { "Category", "Category = @Category" },
                { "Level", "StockLevel = @Level" },
                { "MinPrice", "UnitPrice >= @MinPrice" },
                { "MaxPrice", "UnitPrice <= @MaxPrice" }
            },
            Stats = ProductNumbers
        };

        // Adds to the stock as it is at this moment. Below 0 the table refuses.
        public const string ChangeStock = @"
            UPDATE Products SET Stock = Stock + @Pieces WHERE ProductID = @Id;
            SELECT Stock FROM Products WHERE ProductID = @Id;";

        // For import and export, in the order of the columns in the file.
        public const string ProductsForFile = @"
            SELECT p.Brand, p.ProductName, c.CategoryName, p.UnitPrice, p.Stock
            FROM Products p
            INNER JOIN Categories c ON c.CategoryID = p.CategoryID
            ORDER BY p.Brand, p.ProductName";

        // A sale in a file names its product. Most pieces come first.
        public const string ProductsByName = @"
            SELECT ProductID, Brand + ' ' + ProductName AS Product,
                UnitPrice AS Price, Stock
            FROM Products ORDER BY Stock DESC, Brand, ProductName";

        // Also shown above the report Low stock.
        private const string ProductNumbers = @"
            SELECT COUNT(*) AS Total,
                ISNULL(SUM(UnitPrice * Stock), 0) AS StockValue,
                (SELECT COUNT(*) FROM Products
                 WHERE Stock BETWEEN 1 AND 5) AS LowStock,
                (SELECT COUNT(*) FROM Products WHERE Stock = 0) AS OutOfStock
            FROM Products";
    }
}

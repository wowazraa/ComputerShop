// FILE:     Lib/Queries/Categories.cs
// PURPOSE:  The SQL of the categories, with the numbers of their products.
// TABLES:   Categories, Products
// JOINS:    LEFT JOIN to the products: a category without products must stay
//           in the list
// USED BY:  Lib/Adapters/Adapter.cs, Modules/ImportCatalog.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Categories = new Source
        {
            Table = "Categories", Key = "CategoryID", Order = "CategoryName",
            Search = "CategoryName", Write = "CategoryName",
            Select = @"
                SELECT c.CategoryID, c.CategoryName, COUNT(p.ProductID) AS Products,
                    ISNULL(SUM(p.Stock), 0) AS Pieces,
                    ISNULL(SUM(p.UnitPrice * p.Stock), 0) AS StockValue
                FROM Categories c
                LEFT JOIN Products p ON p.CategoryID = c.CategoryID
                GROUP BY c.CategoryID, c.CategoryName",
            Filters =
            {
                { "Use", "(@Use = 'With products' AND Products > 0) " +
                    "OR (@Use = 'Empty' AND Products = 0)" }
            },
            Stats = @"
                SELECT COUNT(*) AS Total,
                    (SELECT COUNT(DISTINCT CategoryID) FROM Products) AS InUse,
                    (SELECT COUNT(*) FROM Categories WHERE CategoryID NOT IN
                        (SELECT CategoryID FROM Products)) AS Empty,
                    (SELECT ISNULL(SUM(Stock), 0) FROM Products) AS Pieces
                FROM Categories"
        };

        // For the lists to choose from, and for import and export.
        public const string CategoryNames =
            "SELECT CategoryName, CategoryID FROM Categories ORDER BY CategoryName";

        public const string CategoriesForFile =
            "SELECT CategoryName FROM Categories ORDER BY CategoryName";
    }
}

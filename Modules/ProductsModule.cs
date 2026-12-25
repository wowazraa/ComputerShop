// FILE:     Modules/ProductsModule.cs
// PURPOSE:  The Products page: columns, filters and form fields, and how a
//           product is chosen for a sale.
// CONNECTS: Adapter.Products (Lib/Queries/Products.cs), Pages/StockDialog.cs
// OPENED BY: Modules/ModuleCatalog.cs

using System.Linq;

namespace ComputerShop
{
    internal static class ProductsModule
    {
        // A filter with the names of the categories. Also used by Sales.
        public static Field CategoryFilter()
        {
            return Field.From("Category", "Category", () => Adapter.Categories.Names()
                .Select(n => new Choice { Text = n, Value = n }))
                .WithEmpty("All categories");
        }

        // Also used by the report Low stock.
        public static readonly string[] Cards =
        {
            "Total|Products|N0|" + Icons.Products,
            "StockValue|Stock value|N0|" + Icons.Wallet,
            "LowStock|Low stock|N0|" + Icons.Alert,
            "OutOfStock|Out of stock|N0|" + Icons.PackageOut
        };

        // The window to choose a product, used by Sales.
        public static readonly Picker Picker = new Picker
        {
            One = "product", Data = Adapter.Products, Title = "FullName",
            Below = row => row["Category"].ToString(), ForSale = true,
            SearchExample = "Search by name, brand or category",
            Filter = "Category", FilterValues = Adapter.Categories.Names,
            FromFile = new Lookup
            {
                Label = "Product", Many = "products",
                Hint = "Brand and name, as in the list of products.",
                Sql = Queries.ProductsByName
            }
        };

        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Products", One = "product", TitleColumn = "ProductName",
                Note = "What you sell, what it costs and how many are left.",
                Data = Adapter.Products, Cards = Cards, HasPicture = true,
                ExtraGlyph = Icons.PackageAdd, ExtraName = "Change stock",
                Extra = StockDialog.Show, Prepare = Prepare,
                Import = ImportCatalog.Products,
                Columns = new[]
                {
                    "ProductName|Product|34|photo:Brand",
                    "Category|Category*|16", "UnitPrice|Price|15|N2",
                    "Stock|Stock|15|stock", "StockLevel|Level**|15|badge"
                },
                SearchExample = "Name, brand or category",
                Filters = new[]
                {
                    CategoryFilter(),
                    Field.List("Level", "Stock level", "In stock", "Low stock",
                        "Out of stock").WithEmpty("All levels"),
                    Field.Money("MinPrice", "Price from").WithExample("0"),
                    Field.Money("MaxPrice", "Price to").WithExample("50000")
                },
                Form = new[]
                {
                    new Section("Product", Icons.Products,
                        "The name, the price and how many you have.",
                        Field.Heading("Product",
                            "A brand can have each product name only once."),
                        Field.Text("Brand", "Brand", 50).Needed().WithExample("Lenovo"),
                        Field.Text("ProductName", "Product name", 100).Needed()
                            .WithExample("ThinkPad E14"),
                        Field.From("CategoryID", "Category", Adapter.Categories.Choices)
                            .Needed().WithEmpty("Choose a category"),
                        Field.Heading("Price and stock",
                            "A sale takes pieces out of the stock by itself."),
                        Field.Money("UnitPrice", "Price").Needed()
                            .WithExample("24500").WithRule(FieldRules.AboveZero),
                        Field.Number("Stock", "Stock").Needed().StartsWith(0)
                            .WithExample("10"),
                        Field.Heading("Picture", "Helps to find it in a sale."),
                        Field.Picture("Picture", false))
                }
            };
        }

        // Only a new product gets its stock here.
        private static void Prepare(EditPage page)
        {
            FieldBox stock = page.Box("Stock");
            stock.Locked = !page.IsNew;
            stock.ShowNote(page.IsNew ? "How many you have now."
                : "To change it, use Change stock in the list.");
        }
    }
}

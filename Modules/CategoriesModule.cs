// FILE:     Modules/CategoriesModule.cs
// PURPOSE:  The tab Categories on the page Products: the groups of products, with
//           how many products and pieces are in each one. A click shows its
//           products, the button in the row imports products into it.
// CONNECTS: Adapter.Categories (Lib/Queries/Categories.cs), Pages/ImportDialog.cs
// OPENED BY: Modules/ModuleCatalog.cs

using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal static class CategoriesModule
    {
        private const int MostShown = 200;

        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Categories", One = "category", TitleColumn = "CategoryName",
                Note = "Groups that keep the products in order.",
                Data = Adapter.Categories, Document = Products,
                Import = ImportCatalog.Categories,
                Cards = new[]
                {
                    "Total|Categories|N0|" + Icons.Archive,
                    "InUse|With products|N0|" + Icons.Products,
                    "Empty|Empty|N0|" + Icons.PackageOut,
                    "Pieces|Pieces in stock|N0|" + Icons.PackageAdd
                },
                Columns = new[]
                {
                    "CategoryName|Category|36", "Products|Products|16|N0",
                    "Pieces|Pieces*|16|N0", "StockValue|Stock value|20|N2"
                },
                SearchExample = "Name of a category",
                Filters = new[]
                {
                    Field.List("Use", "Products", "With products", "Empty")
                        .WithEmpty("All")
                },
                Form = new[]
                {
                    new Section("Category", Icons.Archive,
                        "Every product belongs to one category.",
                        Field.Heading("Name", "Each name can be used only once."),
                        Field.Text("CategoryName", "Category name", 50).Needed()
                            .WithExample("Printer").AsWide())
                },
                ExtraGlyph = Icons.FileIn, ExtraName = "Import into this category",
                ExtraNeeds = Permission.Insert,
                Extra = (owner, row) => ImportDialog.Show(
                    owner, ImportCatalog.Products((string)row["CategoryName"]))
            };
        }

        // The text of the details window.
        private static string Products(DataRow category)
        {
            PageResult found = Adapter.Products.List(
                new Filter().With("Category", category["CategoryName"]),
                new PageRequest { Size = MostShown });

            if (found.Total == 0)
                return "There are no products in this category yet.";

            return "## " + found.Total + (found.Total == 1 ? " product" : " products") +
                "\n| Product | Price | Stock |\n" + string.Join("\n",
                found.Rows.Rows.Cast<DataRow>().Select(p => "| " +
                    p["FullName"].ToString().Replace("|", "/") + " | " +
                    ((decimal)p["UnitPrice"]).ToString("N2") + " | " +
                    p["Stock"] + " |")) + (found.Total <= MostShown ? ""
                    : "\n\nOnly the first " + MostShown + " are shown.");
        }
    }
}

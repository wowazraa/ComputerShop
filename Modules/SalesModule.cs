// FILE:     Modules/SalesModule.cs
// PURPOSE:  The Sales page: columns, filters and form fields. One sale is for
//           one product and one customer.
// CONNECTS: Adapter.Sales (Lib/Queries/Sales.cs), CustomersModule.Picker,
//           ProductsModule.Picker
// OPENED BY: Modules/ModuleCatalog.cs

using System;

namespace ComputerShop
{
    internal static class SalesModule
    {
        // Also used by the reports Sales and Sales summary.
        public static readonly string[] Cards =
        {
            "Revenue|Revenue|N0|" + Icons.Wallet,
            "Recent|Last 30 days|N0|" + Icons.Calendar,
            "Total|Sales|N0|" + Icons.Sales,
            "Units|Products sold|N0|" + Icons.Products
        };

        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Sales", One = "sale", TitleColumn = "Title",
                Note = "Who bought what, and for how much.",
                Data = Adapter.Sales, Cards = Cards, HasPicture = true,
                Prepare = Prepare, Import = ImportCatalog.Sales,
                Columns = new[]
                {
                    "SaleDate|Date|13|yyyy-MM-dd", "Customer|Customer|18",
                    "Product|Product|27|photo:Category", "Quantity|Qty*|8|N0",
                    "UnitPrice|Price**|13|N2", "Total|Total|14|N2",
                    "Employee|Sold by**|18"
                },
                SearchExample = "Customer, product or employee",
                Filters = new[]
                {
                    ProductsModule.CategoryFilter(),
                    Field.Period("Since", "Date"),
                    Field.Money("MinTotal", "Total from").WithExample("0"),
                    Field.Money("MaxTotal", "Total to").WithExample("50000")
                },
                Form = new[]
                {
                    new Section("Sale", Icons.Sales,
                        "The price comes from the product, the seller is you.",
                        Field.Heading("Customer", "Add new people on the page Customers."),
                        Field.Pick("CustomerID", "Customer", CustomersModule.Picker)
                            .Needed(),
                        Field.Heading("Product",
                            "Saving takes the pieces out of the stock."),
                        Field.Pick("ProductID", "Product", ProductsModule.Picker)
                            .Needed(),
                        Field.Number("Quantity", "Quantity").Needed().StartsWith(1)
                            .WithExample("1"))
                },
                MoreDetails = new[]
                {
                    Field.Heading("Payment", ""),
                    Field.Money("UnitPrice", "Price of one"),
                    Field.Money("Total", "Total"),
                    Field.Heading("Made by", ""),
                    Field.Text("Employee", "Sold by", 0),
                    Field.Date("SaleDate", "Date")
                }
            };
        }

        // Shows the stock and the total while somebody types. A sale that is
        // changed keeps its own price, and its own pieces are free again.
        private static void Prepare(EditPage page)
        {
            PickField product = (PickField)page.Box("ProductID").Input;
            FieldBox quantity = page.Box("Quantity");
            object soldBefore = product.Value;
            int piecesBefore = page.IsNew ? 0 : (int)quantity.Value;

            Func<bool> same = () => !page.IsNew && Equals(product.Value, soldBefore);
            Func<int> stock = () => product.Row == null ? int.MaxValue
                : (int)product.Row["Stock"] + (same() ? piecesBefore : 0);

            quantity.Field.Rule = text => FieldRules.AboveZero(text) ??
                (int.Parse(text) <= stock() ? null
                    : "There are only " + stock() + " in stock.");

            Action show = () =>
            {
                quantity.Problem = null;
                quantity.ShowNote(product.Row == null
                ? "Choose a product first."
                : quantity.FindProblem() != null
                    ? stock() + " in stock."
                    : "Total " + ((int)quantity.Value * (decimal)(same()
                        ? page.Saved("UnitPrice") : product.Row["UnitPrice"]))
                        .ToString("N2") + ", " + stock() + " in stock.");
            };

            product.Changed += show;
            quantity.Changed += show;
            show();
        }
    }
}

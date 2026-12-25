// FILE:     Modules/ImportCatalog.cs
// PURPOSE:  Everything that can be imported from a file. The columns are the
//           fields of the form, so both have the same rules. To import one more
//           kind of record, add a method here.
// CONNECTS: Lib/Data/ImportPlan.cs, Lib/Queries/ (what is already there)
// USED BY:  Pages/TransferPage.cs, and the modules for the button Import

using System.Collections.Generic;
using System.Linq;

namespace ComputerShop
{
    internal static class ImportCatalog
    {
        // {0} is a category of this shop.
        private static readonly string[] Samples =
        {
            "Example|{0} A|{0}|21500|6", "Example|{0} B|{0}|749.90|12",
            "Example|{0} C|{0}|2450|20", "Example|{0} D|{0}|19900|4"
        };

        public static ImportPlan[] All()
        {
            return new[] { Products(), Categories(), Customers(), Sales(), Service() };
        }

        public static ImportPlan Categories()
        {
            return new ImportPlan
            {
                Name = "Categories", One = "category", Many = "categories",
                Glyph = Icons.Archive, Note = "Only the name of each category.",
                Data = Adapter.Categories, Columns = ColumnsOf(CategoriesModule.Create()),
                Examples = new[] { "Printer", "Network" },
                KeyColumns = "CategoryName", Existing = Queries.CategoriesForFile,
                SameText = "There is already a category with this name.",
                CanExport = true
            };
        }

        public static ImportPlan Products()
        {
            return new ImportPlan
            {
                Name = "Products", One = "product", Many = "products",
                Glyph = Icons.Products,
                Note = "Brand, name, category, price and stock.",
                Data = Adapter.Products, Columns = ColumnsOf(ProductsModule.Create()),
                Examples = Adapter.Categories.Names().Take(4)
                    .Select((name, i) => string.Format(Samples[i], name)).ToArray(),
                KeyColumns = "Brand, ProductName", Existing = Queries.ProductsForFile,
                SameText = "This brand already has a product with this name.",
                CanExport = true
            };
        }

        // Only products of one category: the sample and the check know it.
        public static ImportPlan Products(string category)
        {
            ImportPlan plan = Products();
            plan.Note = "Category " + category + ".";
            plan.Columns = plan.Columns.Select(c => c.Column != "CategoryID" ? c
                : Field.From(c.Column, c.Label, () => Adapter.Categories.Choices()
                    .Where(o => o.Text == category))).ToArray();
            plan.Examples = Samples.Take(2)
                .Select(line => string.Format(line, category)).ToArray();
            plan.CanExport = false;
            return plan;
        }

        public static ImportPlan Customers()
        {
            return new ImportPlan
            {
                Name = "Customers", One = "customer", Many = "customers",
                Glyph = Icons.Customers,
                Note = "Name, phone, email and city.",
                Data = Adapter.Customers, Columns = ColumnsOf(CustomersModule.Create()),
                Examples = new[]
                {
                    "Deniz|Arslan|05321234567|deniz@example.com|Ankara",
                    "Ali|Koç|05359876543||"
                },
                KeyColumns = "Phone", Existing = Queries.CustomersForFile,
                SameText = "A customer already has this phone number.",
                CanExport = true
            };
        }

        public static ImportPlan Sales()
        {
            return new ImportPlan
            {
                Name = "Sales", One = "sale", Many = "sales", Glyph = Icons.Sales,
                Note = "Customer phone, product and quantity. The stock goes down.",
                Data = Adapter.Sales, Columns = ColumnsOf(SalesModule.Create()),
                Examples = new[] { "||1", "||2" },
                KeyColumns = "CustomerID, ProductID, Quantity",
                Existing = Queries.SalesOfToday,
                SameText = "The same sale was already saved today.",
                NewRule = EnoughStock
            };
        }

        public static ImportPlan Service()
        {
            return new ImportPlan
            {
                Name = "Service", One = "service record", Many = "service records",
                Glyph = Icons.Service,
                Note = "Customer phone, device, fault and fee.",
                // A new repair always starts as Waiting.
                Data = Adapter.Services,
                Columns = ColumnsOf(ServiceModule.Create(), "Status"),
                Examples = new[]
                {
                    "|HP Pavilion 15|SN-HP-4410|Screen flickers after startup|450|No",
                    "|Canon Pixma printer||Does not pull in paper|0|Yes"
                },
                KeyColumns = "CustomerID, DeviceName, FaultDescription",
                Existing = Queries.OpenRepairs,
                SameText = "This repair is already open."
            };
        }

        // A picture is added later, in the record itself.
        private static Field[] ColumnsOf(ListModule module, string without = null)
        {
            return module.Form.SelectMany(s => s.Fields).Where(f =>
                f.Kind != FieldKind.Heading && f.Kind != FieldKind.Picture &&
                f.Column != without).ToArray();
        }

        // Several lines can sell the same product, so the pieces are counted.
        private static LineRule EnoughStock()
        {
            Dictionary<int, int> sold = new Dictionary<int, int>();

            return (values, found) =>
            {
                int product = (int)values["ProductID"];
                int before;
                sold.TryGetValue(product, out before);
                int left = (int)found["ProductID"]["Stock"] - before;
                int wanted = (int)values["Quantity"];

                if (wanted > left)
                    return "Quantity: only " + left + " left in stock.";

                sold[product] = before + wanted;
                return null;
            };
        }
    }
}

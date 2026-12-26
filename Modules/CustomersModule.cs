// FILE:     Modules/CustomersModule.cs
// PURPOSE:  The Customers page: columns, filters and form fields, and how a
//           customer is chosen for a sale or a repair.
// CONNECTS: Adapter.Customers (Lib/Queries/Customers.cs)
// OPENED BY: Modules/ModuleCatalog.cs

using System.Linq;

namespace ComputerShop
{
    internal static class CustomersModule
    {
        // Also used by the report Customer search.
        public static readonly string[] Cards =
        {
            "Total|Customers|N0|" + Icons.Customers,
            "Buyers|With sales|N0|" + Icons.Sales,
            "InRepair|With an open repair|N0|" + Icons.Service,
            "Cities|Cities|N0|" + Icons.Map
        };

        // The window to choose a customer, used by Sales and Service.
        public static readonly Picker Picker = new Picker
        {
            One = "customer", Data = Adapter.Customers, Title = "FullName",
            Below = row => string.Join(", ", new[] { "Phone", "City" }
                .Select(c => row[c].ToString()).Where(t => t != "")),
            SearchExample = "Search by name, phone, email or city", Person = true,
            FromFile = new Lookup
            {
                Label = "Customer phone", Many = "customers", IsPhone = true,
                Hint = "The phone number of a customer who is in the list.",
                Sql = Queries.CustomersByPhone
            }
        };

        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Customers", One = "customer", TitleColumn = "FullName",
                Note = "People who buy from you or bring in a device.",
                Data = Adapter.Customers, Cards = Cards,
                HasPicture = true, IsPerson = true, Import = ImportCatalog.Customers,
                Columns = new[]
                {
                    "FullName|Customer|34|person:Email", "Phone|Phone|16|code",
                    "City|City|15",
                    "Sales|Sales**|10|N0", "Repairs|Repairs**|10|N0"
                },
                SearchExample = "Name, phone, email or city",
                Filters = new[]
                {
                    Field.List("Buyer", "Sales", "With sales", "No sales yet")
                        .WithEmpty("All"),
                    Field.List("Repair", "Repairs", "With repairs", "No repairs")
                        .WithEmpty("All")
                },
                Form = new[]
                {
                    new Section("Customer", Icons.User,
                        "Who the customer is and how to reach them.",
                        Field.Heading("Name", "Shown on sales and repairs."),
                        Field.Text("FirstName", "First name", 50).Needed()
                            .WithExample("Elif"),
                        Field.Text("LastName", "Last name", 50).Needed()
                            .WithExample("Kaya"),
                        Field.Heading("Contact", "A phone number can be used only once."),
                        Field.Text("Phone", "Phone", 11).Needed()
                            .WithExample("05321234567").WithRule(FieldRules.Phone),
                        Field.Email("Email", "Email"),
                        Field.Text("City", "City", 50).WithExample("Ankara"),
                        Field.Heading("Picture", "Without one the first letters are shown."),
                        Field.Picture("Picture", true))
                }
            };
        }
    }
}

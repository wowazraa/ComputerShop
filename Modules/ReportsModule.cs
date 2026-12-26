// FILE:     Modules/ReportsModule.cs
// PURPOSE:  The five reports. Each one is a tab with its own filters, and can
//           be saved as an Excel file.
// ADD MORE: Write a method like LowStock and add it in All.
// CONNECTS: Lib/Queries/Reports.cs through Adapter
// OPENED BY: Modules/ModuleCatalog.cs

using System;

namespace ComputerShop
{
    internal static class ReportsModule
    {
        public static ListModule[] All()
        {
            return new[]
            {
                CustomerSearch(), Sales(), Service(), LowStock(), SalesSummary()
            };
        }

        private static ListModule Create(string name, string note,
            TableAdapter data, string[] cards, params string[] columns)
        {
            return new ListModule
            {
                Name = name, Note = note, Data = data, Cards = cards,
                Columns = columns, CanExport = true
            };
        }

        private static ListModule CustomerSearch()
        {
            ListModule report = Create("Customer search",
                "Find customers by first name, last name or both.",
                Adapter.CustomerSearch, CustomersModule.Cards,
                "No|No|8|N0", "First Name|First name|20", "Last Name|Last name|20",
                "Phone|Phone|16|code", "Email|Email*|24", "City|City*|14");
            report.Filters = new[] { FirstName(), LastName() };
            return report;
        }

        private static ListModule Sales()
        {
            ListModule report = Create("Sales report",
                "Every sale between two dates.",
                Adapter.SalesReport, SalesModule.Cards,
                "Sale No|No**|8|N0", "Date|Date|14|yyyy-MM-dd",
                "Customer|Customer|18", "Product|Product|20",
                "Quantity|Qty*|8|N0", "Unit Price|Price**|13|N2",
                "Total|Total|14|N2", "Employee|Sold by**|18");
            report.Filters = new[] { From(), To(), FirstName(), LastName() };
            return report;
        }

        private static ListModule Service()
        {
            ListModule report = Create("Service report",
                "Repairs by status and customer.",
                Adapter.ServiceReport, ServiceModule.Cards,
                "Service No|No**|8|N0", "Received|Received|14|yyyy-MM-dd",
                "Customer|Customer|18", "Device|Device|22", "Status|Status|15|badge",
                "Fee|Fee*|12|N2", "Delivery|Delivered**|14|yyyy-MM-dd");
            report.Filters = new[]
            {
                Field.List("Status", "Status", ServiceModule.States).WithEmpty("All"),
                FirstName(), LastName()
            };
            return report;
        }

        private static ListModule LowStock()
        {
            ListModule report = Create("Low stock",
                "Products to order again.",
                Adapter.LowStock, ProductsModule.Cards,
                "No|No**|8|N0", "Product|Product|26", "Brand|Brand|16",
                "Category|Category*|16", "Stock|Stock|10|N0",
                "Unit Price|Price*|14|N2");
            report.Filters = new[]
            {
                Field.Number("Limit", "This many or fewer").StartsWith(5)
                    .WithExample("5")
            };
            return report;
        }

        private static ListModule SalesSummary()
        {
            ListModule report = Create("Sales summary",
                "What each product brought in between two dates.",
                Adapter.SalesSummary, SalesModule.Cards,
                "Product|Product|40", "Sales|Sales|14|N0",
                "Quantity|Pieces|14|N0", "Total|Total|20|N2");
            report.Filters = new[] { From(), To() };
            return report;
        }

        // ---------- Filters ----------

        private static Field FirstName()
        {
            return Field.Text("FirstName", "First name", 50).WithExample("Elif");
        }

        private static Field LastName()
        {
            return Field.Text("LastName", "Last name", 50).WithExample("Kaya");
        }

        private static Field From()
        {
            return Field.Date("StartDate", "Start date")
                .StartsWith(new DateTime(DateTime.Today.Year, 1, 1));
        }

        private static Field To()
        {
            return Field.Date("EndDate", "End date").StartsWith(DateTime.Today);
        }
    }
}

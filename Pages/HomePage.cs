// FILE:     Pages/HomePage.cs
// PURPOSE:  First page after login: key numbers, stock and sales charts, and
//           the latest sales. Every number is read from the database.
// OPENED BY: Modules/ModuleCatalog.cs -> "Dashboard"
// CONNECTS: Adapter.Dashboard, Adapter.Sales (Lib/),
//           Components/Cards, Components/Charts, Components/Tables

using System.Data;
using System.Linq;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class HomePage : PageBase
    {
        private const int LatestSales = 6;

        private readonly StatCard sales = new StatCard("Sales this month", Icons.Wallet);
        private readonly StatCard products = new StatCard("Products", Icons.Products);
        private readonly StatCard customers = new StatCard("Customers", Icons.Customers);
        private readonly StatCard repairs = new StatCard("Open repairs", Icons.Service);

        private readonly BarChart stock = new BarChart { Unit = " pieces" };
        private readonly AreaChart months = new AreaChart
        {
            EmptyText = "No sales in the last 12 months"
        };
        private readonly RankChart top = new RankChart { EmptyText = "No sales yet" };
        private readonly DonutChart states = new DonutChart
        {
            Unit = " repairs", EmptyText = "No repairs yet"
        };

        private readonly TableView latest = new TableView(
            "SaleDate|Date|15|yyyy-MM-dd", "Customer|Customer|22",
            "Product|Product|28", "Quantity|Qty*|9|N0",
            "Total|Total|16|N2", "Employee|Sold by*|20")
        {
            EmptyText = "No sales yet"
        };

        protected override void Build()
        {
            Stack stack = NewStack(new PageHeader(
                "Dashboard", "Your shop at a glance."));

            stack.Add(new CardGrid(4, 190, 98)).Controls.AddRange(
                new[] { sales, products, customers, repairs });

            stack.Add(new CardGrid(2, 360, 249)).Controls.AddRange(new[]
            {
                new Card("Stock by category").With(stock),
                new Card("Sales per month").With(months)
            });

            stack.Add(new CardGrid(2, 360, 245)).Controls.AddRange(new[]
            {
                new Card("Top products").With(top),
                new Card("Repairs by status").With(states)
            });

            Card table = stack.Add(new Card("Latest sales").With(latest));
            table.Padding = Space(1, 45, 1, 1);
            table.Height = Px(46) + HeadHeight + LatestSales * RowHeight;
        }

        protected override void LoadData()
        {
            DashboardAdapter data = Adapter.Dashboard;
            DataRow numbers = data.Numbers();
            DataTable perMonth = data.SalesPerMonth();

            Fill(sales, numbers, "Revenue", Count(numbers["Sales"], "sale"));
            Fill(products, numbers, "Products", numbers["LowStock"] + " low on stock");
            Fill(customers, numbers, "Customers", numbers["Buyers"] + " bought something");
            Fill(repairs, numbers, "Repairs", numbers["Ready"] + " ready to collect");
            sales.Trend = perMonth.Rows.Cast<DataRow>()
                .Select(r => (decimal)r["Value"]).ToArray();

            stock.Show(data.StockPerCategory());
            months.Show(perMonth);
            top.Show(data.TopProducts());
            states.Show(data.RepairsByStatus());

            latest.Show(Adapter.Sales.List(
                null, new PageRequest { Size = LatestSales }).Rows);
        }

        private static string Count(object number, string name)
        {
            return number + " " + name + ((int)number == 1 ? "" : "s");
        }

        private static void Fill(StatCard card, DataRow numbers, string column, string foot)
        {
            card.Value = string.Format("{0:N0}", numbers[column]);
            card.Foot = foot;
            card.Invalidate();
        }
    }
}

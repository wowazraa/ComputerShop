<!-- icon: Info -->
# Dashboard

Your shop at a glance: what was sold, what is in stock and what needs attention.

## How to use it

1. Look at the four cards first: sales of this month, products, customers and open repairs.
2. The charts show the stock, the sales of the last 12 months, the best products and the repairs.
3. The table at the bottom shows the newest sales.

## Good to know

- A product is low on stock with 5 pieces or fewer.
- An open repair is waiting or in progress.
- Nothing can be changed on this page.

## How it is linked

| Linked with | How |
|---|---|
| Sales | This month, the chart, top products and the latest sales |
| Products | Stock by category and low stock |
| Service | Open and finished repairs |

## For the team

Pages/HomePage.cs shows it, Lib/Adapters/DashboardAdapter.cs reads the numbers, Lib/Queries/Dashboard.cs has the SQL.

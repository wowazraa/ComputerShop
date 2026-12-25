<!-- icon: Info -->
# Sales summary

What each product brought in between two dates.

## How to use it

1. Choose the first and the last day. Both days count.
2. Click Export to Excel to save the result.

## Good to know

- The product with the most money is at the top. Click a heading to sort differently.
- Products without a sale in this time are not in the list.
- Export to Excel saves all rows, not only the open page.

## How it is linked

| Linked with | How |
|---|---|
| Sales report | The same period, one row for each sale |

## For the team

Modules/ReportsModule.cs describes the report, Lib/Adapters/ReportAdapter.cs runs it, Lib/Queries/Reports.cs has the SQL, with GROUP BY.

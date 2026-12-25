<!-- icon: Info -->
# Sales report

Every sale between two dates, with the total.

## How to use it

1. Choose the first and the last day. Both days count.
2. Type a name to see one customer only.
3. Click Export to Excel to save the result.

## Good to know

- An empty date means: no limit.
- The cards show all sales.
- Export to Excel saves all rows, not only the open page.

## How it is linked

| Linked with | How |
|---|---|
| Sales | The same sales, there you can change them |
| Sales summary | The same period, added up for each product |

## For the team

Modules/ReportsModule.cs describes the report, Lib/Adapters/ReportAdapter.cs runs it, Lib/Queries/Reports.cs has the SQL: the procedure sp_SalesReport.

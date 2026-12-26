<!-- icon: Info -->
# Service report

Repairs by status and customer.

## How to use it

1. Choose a status, or leave it on All.
2. Type a name to see one customer only.
3. Click Export to Excel to save the result.

## Good to know

- The newest device is at the top.
- Export to Excel saves all rows, not only the open page.

## How it is linked

| Linked with | How |
|---|---|
| Service | The same repairs, there you can change them |

## For the team

Modules/ReportsModule.cs describes the report, Lib/Adapters/ReportAdapter.cs runs it, Lib/Queries/Reports.cs has the SQL.

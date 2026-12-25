<!-- icon: Info -->
# Customer search

Finds customers by first name, last name or both.

## How to use it

1. Type the beginning of a name.
2. Click Export to Excel to save the result.

## Good to know

- The cards show all customers, not only the ones you found.
- Export to Excel saves all rows, not only the open page.

## How it is linked

| Linked with | How |
|---|---|
| Customers | The same people, there you can change them |

## For the team

Modules/ReportsModule.cs describes the report, Lib/Adapters/ReportAdapter.cs runs it, Lib/Queries/Reports.cs has the SQL: the procedure sp_SearchCustomers.

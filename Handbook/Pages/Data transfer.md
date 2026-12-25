<!-- icon: Info -->
# Data transfer

Adds many records from an Excel or CSV file, and saves lists to a file. There is one card for each kind: products, categories, customers, sales and service.

## How to use it

1. Click Import on a card. A panel opens.
2. Download the sample. It has the right columns and a few example lines.
3. Replace the examples with your own lines. Keep the first line.
4. Choose your file. You see how many lines are new, already there, or wrong.
5. Click Add. Only now something is saved.

## Good to know

- Importing only adds. It never changes a record that is already there.
- A wrong line never stops the others. The panel says which line it is and why.
- The same Import button is on the pages Products, Categories, Customers, Sales and Service.
- Import needs the permission Add. Export needs only View.
- Users cannot be imported, because a file with passwords is not safe.

## How it is linked

| Linked with | How |
|---|---|
| Products, Categories, Customers | Import and export |
| Sales, Service | Import. For a list to save, use Reports |

## For the team

Modules/ImportCatalog.cs describes each file, Lib/Adapters/ImportAdapter.cs checks and saves, Pages/ImportDialog.cs is the panel. SampleData/customers.csv has one new line, one that is already there and one mistake.

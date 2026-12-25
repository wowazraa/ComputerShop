<!-- icon: Database -->
# The adapter system

One class, Adapter, gives the whole program its data. This is the same for every table:

```
PageResult found = Adapter.Products.List(
    new Filter { Search = "laptop" });   // found.Rows, found.Total
int id = Adapter.Customers.Insert(new Record
{
    { "FirstName", "Elif" }, { "LastName", "Kaya" },
    { "Phone", "05321234567" }
});
Adapter.Customers.Update(id, new Record { { "City", "Ankara" } });
Adapter.Customers.Delete(id);
bool ok = Adapter.Auth.SignIn("Admin", password);
```

## The parts

All adapters are in one folder, Lib/Adapters. If something is wrong with the data, start there.

| Adapter | Used for | Pages |
|---|---|---|
| Adapter.cs | List of all adapters. Everything starts here. | All |
| TableAdapter.cs | List, Find, Stats, Insert, Update, Delete. Written once for all tables. | All lists |
| PictureAdapter.cs | The same, and saves the picture of a record | Customers |
| CategoryAdapter.cs | The names of the categories, for lists to choose from | Categories, Products |
| ProductAdapter.cs | Changes the stock. The form can never overwrite it. | Products |
| SaleAdapter.cs | Takes the price of the product and the signed-in user | Sales |
| ServiceAdapter.cs | A new repair waits, warranty has no fee | Service |
| UserAdapter.cs | Rules for accounts and permissions | Users, Access |
| AuthAdapter.cs | Sign in, sign out, permission check | Sign in, all pages |
| ReportAdapter.cs | Runs the five reports | Reports |
| ArchiveAdapter.cs | Copies of deleted sales and repairs, read only | Deleted records |
| DashboardAdapter.cs | Numbers and charts | Dashboard |
| ImportAdapter.cs | Checks and saves the lines of an Excel or CSV file, writes samples and exports | Data transfer, all lists with Import |
| BucketAdapter.cs | The picture files, in three buckets | All with pictures |
| BackupAdapter.cs | Backup and restore of the database and the pictures | Backup |
| SchemaAdapter.cs | The database as it is now, admins only | Database |
| DbAdapter.cs | The only file that opens a connection and sends SQL | None directly |

The other folders in Lib help the adapters:

| Folder | What is inside |
|---|---|
| Queries | The SQL, one file for each table |
| Data | Source (describes a table), Filter, Paging, Record (values of one row), DbErrors |
| Tools | Excel and CSV files, sample files, picture files, handbook, SQL files |

## Add an adapter for something new

An adapter does not need a table. ImportAdapter, BucketAdapter and BackupAdapter work with files. A new job gets its own adapter in the same way, so a problem there never touches the rest.

1. Make one file in Lib/Adapters.
2. Give it few and clear methods, like Check, Save and Export in ImportAdapter. Only this file knows how it works inside.
3. Add one line to Adapter.cs. Pages then call it through Adapter.

## How a table is described

This is the start of Lib/Queries/Products.cs. TableAdapter needs nothing else.

```
public static readonly Source Products = new Source
{
    Table = "Products", Key = "ProductID",
    Order = "Brand, ProductName",
    Search = "ProductName, Brand, Category", // for the search box
    Write = "ProductName, CategoryID, Brand, UnitPrice, Stock, ImageUrl",
    Bucket = "products",
    Filters = { { "Category", "Category = @Category" } },
    ...
};
```

A new table needs four things: a script in Database/1_Tables, a file like this in Lib/Queries, one line in Lib/Adapters/Adapter.cs, and a description of its page in Modules. The list, the filters, the form, the details window and the messages come with it.

## Add a filter

Write two lines with the same name. An empty filter is ignored.

```
{ "MinPrice", "UnitPrice >= @MinPrice" }    // Lib/Queries
Field.Money("MinPrice", "Price from")       // Modules
```

## When a table needs its own rules

Extend TableAdapter and change only what is different. SaleAdapter, ServiceAdapter, ReportAdapter and PictureAdapter do this. ProductAdapter and UserAdapter extend PictureAdapter, because their records have a picture.

## Only the open page is read

A list can have thousands of rows, but the program asks SQL Server for 20 of them. TableAdapter does this for every list:

1. Count the rows that match the filters.
2. Read the open page with OFFSET and FETCH.

A click on a page number or a heading reads again. So sorting covers all rows, not only the ones on the screen. Reports are different: a procedure always returns every row, so ReportAdapter cuts the pages itself.

## Memory

- A page is removed with Dispose when another page opens.
- A list loads small pictures, only for the open page, and frees them when the page changes.
- Icons and fonts are made once and used by all windows.
- Connections are closed after every query, also after an error.

## Rules that are always checked

- Nobody reads or changes data without signing in and having the permission.
- Typed text is sent as a parameter, so it can never become SQL.
- Only columns in Write can be saved, and only names in Filters can be used.
- A password is never read for a list. It is saved as plain text, as the report describes, so do not use a password from somewhere else.

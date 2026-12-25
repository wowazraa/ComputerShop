<!-- icon: Flow -->
# How the code works

## The way from a click to the database

```
Program.cs                 starts the program
   |
Forms/                     windows: sign in, main window
   |
Modules/                   describes each page: columns, filters, form
   |
Pages/                     shows the description on the screen
   |
Lib/Adapters/Adapter.cs    the only door to the data
   |
Lib/Queries/               the SQL, one file for each table
   |
Lib/Adapters/DbAdapter.cs  the only file that opens a connection
   |
SQL Server
```

Each layer only talks to the one below it. A page never opens a connection, and a query never knows about a button.

## The folders

| Folder | What is inside |
|---|---|
| Forms | The windows: sign in, main window |
| Pages | The screens inside the main window |
| Modules | One short description for each page, and the menu |
| Lib/Adapters | The adapters: every one has its own job, listed in Adapter.cs |
| Lib/Data | Small helpers for the adapters: filters, page numbers, records, errors |
| Lib/Queries | All SQL of the program, one file for each table |
| Lib/Tools | Excel and CSV files, sample files, picture files, reading the handbook and SQL files |
| Components | Buttons, inputs, tables, cards, colours, icons |
| Buckets | The pictures of products, customers and accounts |
| Database | The scripts that build the database |
| Handbook | The texts you are reading now |
| Assets | Fonts and icons |

## Example: somebody makes a sale

1. The customer and the product are chosen in PickDialog, a window with search and pictures. It reads through the same adapters as the lists.
2. EditPage checks every field: a customer, a product, and a quantity that is above 0 and in stock.
3. It calls `Adapter.Sales.Insert(values)` with the values of the form.
4. SaleAdapter checks the permission "add". It takes the price from the product and the seller from the signed-in user.
5. DbAdapter opens the connection, runs the SQL and closes the connection.
6. In SQL Server the trigger trg_Sales_Stock takes the pieces out of the stock.
7. Somebody else may have sold the last pieces a moment ago. Then the table Products refuses. Nothing is saved, and DbErrors.cs turns the error into "There are not enough pieces in stock."
8. When all is well, the list opens again with a green message.

## Example: somebody searches for "laptop"

1. The text box in FilterBar waits a moment, then tells ListPage that a filter has changed.
2. ListPage calls `module.Data.List(filter)`. For products, Data is Adapter.Products.
3. TableAdapter checks the permission "view" of the signed-in user.
4. Filter turns the text into a condition for the columns in Search, with the text as a parameter.
5. TableAdapter puts the SELECT from Queries/Products.cs and the condition together.
6. ListPage gives the rows to the table.

## The comment at the top of a file

Every code file starts with the same kind of comment. Read it first.

| Word | Meaning |
|---|---|
| FILE | Folder and name |
| PURPOSE | What the file does |
| CONNECTS | Files it works with |
| USED BY | Files that need it. Check them after a change. |
| BASED ON | The class it extends |
| PART OF | The rest of the class is in this file |

<!-- icon: Customers -->
# The work of four people

Who explains what in the presentation, and which files to read for it. The division follows the project report. Every member should still know the whole idea.

| Member | Topic | Pages to show |
|---|---|---|
| Member 1 | Idea, ER diagram, tables, people and products | Sign in, Database, Products, Customers, Users |
| Member 2 | Sales and service, the three triggers | Sales, Service |
| Member 3 | Procedures, reports, deleted records, permissions | Reports, Deleted records, Users with the tab Access |
| Member 4 | Import and export, backup, setup | Data transfer, Backup |

## Member 1

- Say what the shop needs, then show the ER diagram.
- Explain one CREATE TABLE, for example Products: primary key, foreign key, CHECK.
- Add a category and a product with a picture.

| Read | To understand |
|---|---|
| Database/1_Tables | How the tables are made |
| Forms/LoginForm.cs, Lib/Adapters/AuthAdapter.cs | Sign in |
| Modules/ProductsModule.cs, CategoriesModule.cs, CustomersModule.cs, UsersModule.cs | The pages |
| Lib/Queries/Products.cs, Customers.cs, Users.cs | Their SQL |

## Member 2

- Sell a product and show that the stock goes down.
- Try to sell more than there is and show the message.
- Change a repair to Delivered and show the date that appears.

| Read | To understand |
|---|---|
| Database/3_Triggers | What happens by itself |
| Modules/SalesModule.cs, ServiceModule.cs | The pages |
| Lib/Adapters/SaleAdapter.cs, ServiceAdapter.cs | The rules when saving |
| Lib/Queries/Sales.cs, Services.cs | The SQL with JOIN |

## Member 3

- Delete a sale and show its copy in Deleted records.
- Run the sales report between two dates and export it to Excel.
- Sign in as staff and show what is missing in the menu.

| Read | To understand |
|---|---|
| Database/2_Procedures | The four procedures |
| Modules/ReportsModule.cs, Lib/Queries/Reports.cs | The five reports |
| Lib/Adapters/ReportAdapter.cs | How a procedure is called |
| Lib/Adapters/UserAdapter.cs, Pages/ListPage.cs | Permissions |

## Member 4

- Download a sample, import it, then import it again: nothing is added twice.
- Make a backup, delete something, restore the backup.
- Explain how the program is installed with one command.

| Read | To understand |
|---|---|
| Modules/ImportCatalog.cs, Lib/Adapters/ImportAdapter.cs | Import and export |
| Pages/ImportDialog.cs | The panel with its three steps |
| Lib/Adapters/BackupAdapter.cs, Lib/Queries/Backup.cs | Backup and restore |
| Database/Install.ps1, README.md | The setup |

## A plan for ten minutes

| Minute | Who | What |
|---|---|---|
| 0 to 3 | Member 1 | The shop, the ER diagram, one table, a new product |
| 3 to 5 | Member 2 | A sale, the stock, a repair, one trigger |
| 5 to 7 | Member 3 | A report, a deleted record, the account staff |
| 7 to 9 | Member 4 | An import, a backup, the setup |
| 9 to 10 | All | Questions |

Before you begin: run the program once, sign in, and make a backup. Then a mistake in the presentation can be undone.

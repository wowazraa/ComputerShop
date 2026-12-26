# Presentation plan

Who explains what, and which files to open. Every member should still know the whole idea.

| Member | Topic | Screens to show |
| --- | --- | --- |
| Member 1 | Idea, ER diagram, tables, people and products | Login, Customers, Products, Users |
| Member 2 | Sales and service, the three triggers | Sales, Service |
| Member 3 | Procedures, reports, deleted records, permissions | Reports, Deleted Records, Users |
| Member 4 | Import and export, backup, setup | Data Transfer, Backup |

## Member 1

- Say what the shop needs, then show the ER diagram.
- Explain one `CREATE TABLE`, for example `Products`: primary key, foreign key, `CHECK`.
- Add a customer and a product.

| Read | To understand |
| --- | --- |
| `Database/01_setup.sql` | How the tables are made |
| `Forms/LoginForm.cs` | Sign in |
| `Forms/CustomersForm.cs`, `Forms/ProductsForm.cs`, `Forms/UsersForm.cs` | The pages |

## Member 2

- Sell a product and show that the stock goes down.
- Try to sell more than there is and show the message.
- Change a repair to Delivered and show the date that appears.

| Read | To understand |
| --- | --- |
| `Database/01_setup.sql` | The three triggers |
| `Forms/SalesForm.cs`, `Forms/ServiceForm.cs` | The pages |

## Member 3

- Delete a sale and show its copy in Deleted Records.
- Run the sales report between two dates and export it to Excel.
- Sign in as `staff` and show what is missing in the menu.

| Read | To understand |
| --- | --- |
| `Database/01_setup.sql` | The four procedures |
| `Forms/ReportsForm.cs` | The five reports |
| `Forms/DeletedRecordsForm.cs`, `Helpers/Session.cs` | Archive and permissions |

## Member 4

- Import `SampleData/customers.csv`, then import it again: the repeated phone is skipped.
- Make a backup, delete something, restore the backup.
- Explain `01_setup.sql`, `02_seed.sql`, and `App.config`.

| Read | To understand |
| --- | --- |
| `Forms/DataTransferForm.cs` | Import and export |
| `Forms/BackupForm.cs` | Backup and restore |
| `REPORT.md` setup section | How to start the program |

## Ten minutes

| Minute | Who | What |
| --- | --- | --- |
| 0 to 3 | Member 1 | The shop, the ER diagram, one table, a new product |
| 3 to 5 | Member 2 | A sale, the stock, a repair, one trigger |
| 5 to 7 | Member 3 | A report, a deleted record, the account `staff` |
| 7 to 9 | Member 4 | An import, a backup, the setup |
| 9 to 10 | All | Questions |

Before you begin: run the program once, sign in, and make a backup. Then a mistake in the presentation can be undone.

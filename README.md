# ComputerShop

A Windows desktop application for a computer shop that also repairs devices. It keeps customers, products, stock, sales and repair records in one SQL Server database.

This was our group project for the Database Management Systems course at Düzce University (2026-2027 fall semester).

![Main menu](docs/images/main-menu.png)

## Features

- Customer, product, sales and technical service records
- Stock that updates automatically when a sale is added, changed or deleted
- User accounts with separate read, insert, update and delete permissions
- Five reports: customer search, sales, service, low stock and sales summary
- Excel export for every report
- Customer import and export with CSV files
- Archive of deleted sales and service records
- Database backup and restore from the application

## Technologies

- C# Windows Forms, .NET Framework 4.8
- Microsoft SQL Server
- ADO.NET with parameterized queries
- ClosedXML for Excel files

## Database

The database has 6 tables, 8 indexes, 3 triggers and 4 stored procedures.

![ER diagram](docs/images/er-diagram.png)

| Trigger | Type | What it does |
|---|---|---|
| `trg_Sales_Stock` | FOR INSERT, UPDATE | Changes the stock when a sale is added or edited |
| `trg_Sales_Delete` | INSTEAD OF DELETE | Returns the quantity to stock, then deletes the sale |
| `trg_Service_Status` | FOR UPDATE | Sets the delivery date when a repair is delivered |

| Stored procedure | What it does |
|---|---|
| `sp_SearchCustomers` | Searches customers by first name, last name or both |
| `sp_SalesReport` | Lists sales between two dates, with an optional customer name |
| `sp_DeleteSale` | Archives a sale, then deletes it |
| `sp_DeleteService` | Archives a service record, then deletes it |

## Getting started

You need Windows, SQL Server and Visual Studio with the .NET desktop development workload.

1. Create the database and add the sample data. Run these commands in the project folder:

   ```powershell
   sqlcmd -S localhost -E -C -b -i Database\01_setup.sql
   sqlcmd -S localhost -E -C -b -f 65001 -i Database\02_seed.sql
   ```

   You can also run the two files in SQL Server Management Studio, in the same order. Open `02_seed.sql` as UTF-8 so the Turkish names stay correct.

2. If your SQL Server is not on `localhost`, change the server name in `App.config` and in `Forms/BackupForm.cs`.

3. Open `ComputerShop.sln` in Visual Studio and press F5.

4. Log in with one of the sample accounts:

   | User name | Password | Permissions |
   |---|---|---|
   | `Admin` | `Admin123!` | Everything |
   | `staff` | `1234` | Read and insert |

Backups are saved in `C:\SqlBackup`. Restart the application after a restore.

## Screenshots

**Sales**

![Sales form](docs/images/sales.png)

**Technical service**

![Service form](docs/images/service.png)

**Sales summary report**

![Sales summary report](docs/images/sales-summary.png)

## Project structure

| Path | Contents |
|---|---|
| `Data/` | Database connection and query methods |
| `Database/` | Setup and sample data scripts |
| `Forms/` | Application screens |
| `Helpers/` | User session, permissions and shared UI methods |
| `SampleData/` | Example CSV file for the import |
| `docs/` | Project report and images |

The full report is in [docs/Group13_ComputerShop_Project_Report.pdf](docs/Group13_ComputerShop_Project_Report.pdf).

## Known limitations

- Passwords are stored as plain text. A real system should store salted hashes.
- Permissions are checked in the application, not with SQL Server accounts.
- Each sale contains one product.
- The delete procedures use a transaction but have no TRY/CATCH block.

## Team

| Member | Main work |
|---|---|
| Zakaryae Ben Brahim | Sales and stock management |
| Sinem Özdemir | Technical service, deleted records and backup |
| Azra İrem Derin | User management, authorization, reports and Excel export |
| Shahzaib Rehman | Customers, products and CSV transfer |

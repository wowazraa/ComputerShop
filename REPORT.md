# Computer Sales and Technical Service Tracking System

Course: ____________________

Members:

| Member | Name | Student number |
| --- | --- | --- |
| Member 1 | ____________________ | ____________________ |
| Member 2 | ____________________ | ____________________ |
| Member 3 | ____________________ | ____________________ |
| Member 4 | ____________________ | ____________________ |

Department: ____________________

Instructor: ____________________

Date: ____________________

## 1. Scenario and requirement analysis

A shop sells computers and parts, and it also repairs devices. The program keeps the daily work in SQL Server and shows it in a Windows Forms application.

The shop needs these records:

- Customers, with a phone number that can be used only once.
- Products, with a price and a stock count.
- Sales. One sale is for one product. The quantity can be more than one. The employee who sold it is stored.
- Service jobs. The device may not have been bought from this shop, so the device name is ordinary text.
- A short archive line when a sale or a service job is deleted.
- Users who can log in, with different rights.

A customer, a product, or a user is deleted with `DELETE`. SQL Server blocks that delete when a sale or a service job still uses the row. The Admin account cannot be deleted.

A sale stores the unit price of that sale. The sales grid and the sales report show quantity times that price. The `Sales` table has no total column.

Two people are in the sample data. `Admin` can do everything. `staff` can look and add, but cannot update or delete.

## 2. Entities and relationships

There are six entities.

| Entity | Meaning |
| --- | --- |
| Customer | A person who buys or brings a device |
| Product | An item the shop sells |
| User | An employee who logs in |
| Sale | One sale of one product to one customer, recorded by one user |
| Service record | One repair job for one customer, received by one user |
| Deleted record | A text copy of a sale or a service job after it is deleted |

Relationships:

- One customer can have many sales. Each sale has one customer.
- One product can appear in many sales. Each sale has one product.
- One user can record many sales. Each sale has one user.
- One customer can have many service records. Each service record has one customer.
- One user can receive many service jobs. Each service record has one user.

`DeletedRecords` has no foreign keys. The original sale or service row is already gone, so a foreign key could not point at it. `TableName` says which table the row came from, and `RecordID` keeps the old id as a number.

## 3. ER diagram

The ER diagram shows the six tables, their columns, primary keys, foreign keys, and the one-to-many relationships.

- `Customers` is related to `Sales` and `ServiceRecords`.
- `Products` is related to `Sales`.
- `Users` is related to `Sales` and `ServiceRecords`.
- `DeletedRecords` stands alone. It keeps a text copy after the original row is deleted.

The crow's foot is on the many side: `Sales` and `ServiceRecords`. The one side is `Customers`, `Products`, or `Users`.

## 4. Mermaid ER diagram

```mermaid
erDiagram
    CUSTOMERS ||--o{ SALES : places
    PRODUCTS ||--o{ SALES : includes
    USERS ||--o{ SALES : records
    CUSTOMERS ||--o{ SERVICE_RECORDS : requests
    USERS ||--o{ SERVICE_RECORDS : receives

    CUSTOMERS {
        int CustomerID PK
        string FirstName
        string LastName
        string Phone
        string Email
        string City
    }
    PRODUCTS {
        int ProductID PK
        string ProductName
        string Category
        string Brand
        decimal UnitPrice
        int Stock
    }
    USERS {
        int UserID PK
        string UserName
        string Password
        string FullName
        bit IsAdmin
        bit CanRead
        bit CanInsert
        bit CanUpdate
        bit CanDelete
    }
    SALES {
        int SaleID PK
        int CustomerID FK
        int ProductID FK
        int UserID FK
        int Quantity
        decimal UnitPrice
        datetime SaleDate
    }
    SERVICE_RECORDS {
        int ServiceID PK
        int CustomerID FK
        int UserID FK
        string DeviceName
        string SerialNo
        string FaultDescription
        bit IsUnderWarranty
        string Status
        decimal ServiceFee
        datetime ReceivedDate
        datetime DeliveryDate
    }
    DELETED_RECORDS {
        int DeletedID PK
        string TableName
        int RecordID
        string RecordText
        string DeletedBy
        datetime DeletedAt
    }
```

## 5. Relational schema

Primary keys are underlined. Foreign keys are marked FK.

**Customers** ( <u>CustomerID</u>, FirstName, LastName, Phone, Email, City )

**Products** ( <u>ProductID</u>, ProductName, Category, Brand, UnitPrice, Stock )

**Users** ( <u>UserID</u>, UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete )

**Sales** ( <u>SaleID</u>, CustomerID FK, ProductID FK, UserID FK, Quantity, UnitPrice, SaleDate )

**ServiceRecords** ( <u>ServiceID</u>, CustomerID FK, UserID FK, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate )

**DeletedRecords** ( <u>DeletedID</u>, TableName, RecordID, RecordText, DeletedBy, DeletedAt )

## 6. Normalization

**First normal form.** Every column holds one value. A sale does not store a list of products in one cell. It stores one `ProductID` and a `Quantity`.

**Second normal form.** Every column depends on the whole primary key. Each table uses one integer primary key, so a column cannot depend on only part of the key.

**Third normal form.** A column depends on the key, not on another non-key column. The city belongs to the customer, so it stays in `Customers`. The product name and the catalog price belong to the product, so they stay in `Products`.

`Sales.UnitPrice` is still stored on the sale. When a sale is added, the program writes the current `Products.UnitPrice`. When a sale is updated and the product stays the same, the old sale price stays. If the product changes, the program writes the new product's current price. If the shop changes the catalog price later, an old sale keeps the price that was stored on it. That value is a fact about the sale, so it does not break third normal form. The sales grid and the sales report multiply `Quantity` by `UnitPrice`. There is no `TotalPrice` column to keep in step with those two numbers.

## 7. Tables

`Users` stores the login name, the password as plain text, the full name, the admin flag, and four permission bits.

`Customers` stores the name, the phone, an optional email, and an optional city.

`Products` stores the name, the category, the brand, the catalog price, and the stock. The category is Desktop, Laptop, Component, or Peripheral.

`Sales` stores the customer, the product, the employee, the quantity, the unit price of that sale, and the sale date.

`ServiceRecords` stores the customer, the employee, the device name, an optional serial number, the fault text, the warranty flag, the status, the fee, the received date, and the delivery date. The status is Waiting, In Progress, Completed, or Delivered. A new job starts as Waiting. The Status box is used when a job is updated.

`DeletedRecords` stores the table name (`Sales` or `ServiceRecords`), the old id, a short text, the user name of the person who deleted it, and the time.

## 8. Constraints

- Every table has an identity primary key.
- Defaults: permission bits and `IsAdmin` are 0, `Stock` is 0, `Quantity` is 1, `SaleDate` and `ReceivedDate` and `DeletedAt` are `GETDATE()`, `Status` is Waiting, `ServiceFee` is 0, `IsUnderWarranty` is 0.
- `Users.UserName` is unique and at least 3 characters. `Password` is `NVARCHAR(50)` and cannot be empty. `FullName` cannot be empty.
- Customer first name and last name cannot be empty. Product name and brand cannot be empty. Device name and fault text cannot be empty.
- If a user is not allowed to read, that user also cannot insert, update, or delete.
- If `IsAdmin` is 1, all four permission bits are 1.
- `Customers.Phone` is unique. It must be 11 digits and start with 0.
- Email may be null. If it is filled in, it must contain `@` and a dot after `@`.
- City may be null.
- `Products` cannot repeat the same brand and product name. `UnitPrice` is greater than 0. `Stock` is 0 or more.
- `Sales.Quantity` is greater than 0. `Sales.UnitPrice` is greater than 0.
- `ServiceRecords.ServiceFee` is 0 or more. If the job is under warranty, the fee is 0.
- `DeliveryDate` is null, or it is on or after `ReceivedDate`.
- `DeletedRecords.TableName` is only `Sales` or `ServiceRecords`.
- Foreign keys: `Sales` and `ServiceRecords` point at `Customers`, `Products` (sales only), and `Users`.

## 9. Indexes

- `IX_Customers_Name` on `Customers (LastName, FirstName)` for name order and name search.
- `IX_Sales_SaleDate` on `Sales (SaleDate)` for the date reports.
- `IX_Sales_CustomerID`, `IX_Sales_ProductID`, and `IX_Sales_UserID` for the foreign keys.
- `IX_Service_Status` on `ServiceRecords (Status)` for the service report.
- `IX_Service_CustomerID` and `IX_Service_UserID` for the foreign keys.

The unique phone, the unique user name, and the unique brand plus product name are also indexes.

## 10. Triggers

`trg_Sales_Stock` runs after a sale is inserted or updated. It adds the new quantities and subtracts the old quantities for each product. The net change is applied once, so one command can change more than one sale. A new sale only subtracts, because there is no old row. Changing the quantity or the product is handled by the same net change. `Stock` cannot go below 0 because of the check constraint. If a sale would make the stock negative, SQL Server rejects the save.

`trg_Sales_Delete` runs instead of a delete on `Sales`. It adds the sold quantities back to the products, then deletes the sales. The quantities are summed by `ProductID`. It does not write the archive row.

`trg_Service_Status` runs after an update of `ServiceRecords`. If the status really changed and the new status is Delivered, it sets `DeliveryDate` to `GETDATE()`. If the status changed to anything else, it sets `DeliveryDate` to null. The service screen never writes `DeliveryDate`.

## 11. Procedures and the reports

There are four stored procedures.

`sp_SearchCustomers` takes an optional first name and last name. If a name is empty, the procedure sets it to `''`. Then `LIKE '%'` keeps that part unfiltered. This is the customer search report.

`sp_SalesReport` takes a start date, an end date, and optional first and last names. It lists sales in that date range. The total in the result is `Quantity * UnitPrice`. It is calculated in the query. It is not a column in the table.

`sp_DeleteSale` copies the sale to `DeletedRecords`, then deletes the sale. The delete trigger returns the stock. Both commands run in one transaction. If the sale id does not exist, the procedure stops.

`sp_DeleteService` copies the service job to `DeletedRecords`, then deletes the service job. Both commands run in one transaction. If the service id does not exist, the procedure stops.

The other three reports are ordinary `SELECT` statements in `ReportsForm`:

- Service filters by status, first name, and last name.
- Low Stock lists products whose stock is less than or equal to the limit.
- Sales Summary groups by brand and product name between two dates. It shows the number of sales, the total quantity, and the sum of quantity times unit price.

The report screen shows the report list and the filter boxes. Show runs the selected report. Export writes the rows on the screen to an `.xlsx` file with ClosedXML. The sheet has the column names and those rows.

## 12. Authorization

Rights are four bits on `Users`: `CanRead`, `CanInsert`, `CanUpdate`, and `CanDelete`. They are not stored in another table.

`Session.Can` returns true for every action when `IsAdmin` is 1. For anyone else it returns the matching bit that was read at login. A user with no Read right cannot log in.

The menu enables Customers, Products, Sales, Service, Reports, and Data Transfer when the user can read. Deleted Records needs delete permission. Users and Backup are enabled only for an admin.

Each action button is disabled when the right is missing, and the click handler checks the same right again.

`staff` has read and insert. Update, Delete, Deleted Records, Users, and Backup stay disabled. `Admin` has every right.

On the Users screen the Admin account cannot be deleted, and its permission bits cannot be changed. Update does not change the user name. If the password box is empty, the old password stays. If Read is off, Insert, Update, and Delete must also be off. The table `CHECK` rejects any other combination. A repeated user name is rejected. After a row is selected, a new user can still be added by typing a different user name.

## 13. How delete, import, and backup behave

Customer, product, and user Delete runs `DELETE`. If a sale or a service job still uses that row, SQL Server rejects the delete and the screen shows a short warning. The Admin account cannot be deleted.

Deleting a sale runs `sp_DeleteSale`. Deleting a service job runs `sp_DeleteService`. Each procedure inserts one row into `DeletedRecords` and then deletes the business row. `DeletedBy` is the login name. A direct `DELETE` of a sale in SSMS does not write that archive row. The delete trigger still returns the stock.

CSV files use a semicolon. The header must be exactly `FirstName;LastName;Phone;Email;City`. Import needs insert permission. Values are trimmed. An empty email or city is stored as null. Empty lines are ignored. A bad phone, an empty name, a repeated phone, or a broken table rule is skipped. One bad row does not stop the other rows. The message is "X added, Y skipped." If the database connection fails, the import stops and the error is shown. A wrong header imports nothing. Export needs read permission and writes the customers in the same format. `SampleData/customers.csv` has one new valid row, one row with the existing phone `05321110001`, and one row whose phone does not start with 0.

Backup and Restore are for the admin. The program creates `C:\SqlBackup` if it is missing. If the folder cannot be created or SQL Server cannot write the file, the screen shows the error message. The backup command is `BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT`. The file name contains the date and time. The database uses the SIMPLE recovery model, so restore does not ask for a log backup.

Restore clears the connection pools, connects to `master`, sets the database to single user with rollback immediate, and runs `RESTORE DATABASE ComputerShopDB FROM DISK = @path WITH REPLACE`. It sets the database back to multi user afterwards. After a successful restore the user must restart the application.

## 14. Screenshots

[Screenshot: Login screen]

[Screenshot: Main menu for Admin]

[Screenshot: Main menu for staff, with Deleted Records, Users, and Backup unavailable]

[Screenshot: Customers screen]

[Screenshot: Products screen]

[Screenshot: Sales screen]

[Screenshot: Service screen, with a delivery date after Delivered]

[Screenshot: Deleted Records screen]

[Screenshot: Users screen]

[Screenshot: Reports screen and the Excel file]

[Screenshot: Data Transfer screen and the import message]

[Screenshot: Backup screen and the backup file name]

## 15. Setup

1. Install SQL Server with the default instance `MSSQLSERVER`, and install SQL Server Management Studio.
2. If `ComputerShopDB` already exists, drop it first. `01_setup.sql` creates a new database.
3. Open `Database/01_setup.sql` and execute it. This creates `ComputerShopDB`, the six tables, the indexes, the three triggers, and the four procedures. It also sets the recovery model to SIMPLE.
4. Open `Database/02_seed.sql` as UTF-8 and execute it. Customer and product ids follow the insert order. Admin is user 1 and staff is user 2. This adds `Admin` / `Admin123!`, `staff` / `1234`, 8 customers, 10 products, 8 sales, and 6 service records. The sale inserts reduce stock through the trigger.
5. Open `ComputerShop.sln` in Visual Studio.
6. The project targets .NET Framework 4.8. The connection string is in `App.config`: `Server=localhost;Database=ComputerShopDB;Integrated Security=True;TrustServerCertificate=True`.
7. Press F5.
8. Log in as `Admin` with password `Admin123!`, or as `staff` with password `1234`.

## 16. Work division

The four members share the project. Each member can still explain the whole application and the database. Member 1 prepares the full report alone.

| Member | Work |
| --- | --- |
| Member 1 | Full written report, ER diagram, screenshots, scenario, schema, `Customers`, `Products`, `Users`, Login, Customers, Products, Users |
| Member 2 | `Sales`, `ServiceRecords`, the three triggers, Sales, Service, seed sales and service rows |
| Member 3 | The four procedures, five reports, Excel export, `DeletedRecords`, authorization |
| Member 4 | CSV import and export, Backup and Restore, setup notes, sample data file |

## 17. Tests

These cases match the current program and database.

| Case | Expected result |
| --- | --- |
| Sell 2 pieces of a product with stock 7 | Stock becomes 5 |
| Change that sale to 5 pieces | Stock becomes 2 |
| Delete that sale | Stock returns to 7, one row appears in `DeletedRecords` |
| Sell more pieces than the stock | The save is refused with "Not enough stock." |
| Add a customer with a phone that already exists | The save is refused with "This phone number is already used." |
| Sign in as a user with no Read right | The login is refused |
| Delete a product that has sales | The save is refused with a warning |
| Set a repair to Delivered | The trigger writes the delivery date |
| Import `SampleData/customers.csv` | One row is added, the bad rows are skipped |
| Sign in as `staff` | Update, Delete, Deleted Records, Users, and Backup stay closed |

Known limits: passwords are stored as plain text, because this is a course project. One sale has one product.

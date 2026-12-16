# Computer Sales and Technical Service Tracking System

Course: ____________________

Student name: ____________________

Student number: ____________________

Department: ____________________

Instructor: ____________________

Date: ____________________

## 1. Scenario and requirement analysis

A shop sells computers and parts, and it also repairs devices. The program keeps the daily work in SQL Server and shows it in a Windows Forms application.

The shop needs these records:

- Customers, with a phone number that can be used only once.
- Products, with a price, a stock count, and a warranty period.
- Sales. One sale is for one product. The quantity can be more than one. The employee who sold it is stored.
- Service jobs. The device may not have been bought from this shop, so the device name is ordinary text.
- A short archive line when a sale or a service job is deleted.
- Users who can log in, with different rights.

Customers, products, and users are not removed from the tables. Delete on those screens sets `IsActive` to 0. Old sales can still show the customer and the product.

A sale stores the unit price of that sale. The screen total is quantity times that price. The `Sales` table has no total column.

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

## 3. How to draw the Chen diagram in draw.io

1. Open [diagrams.net](https://app.diagrams.net) and create a blank diagram.
2. Draw six rectangles. Write these entity names inside them: Customer, Product, User, Sale, Service Record, Deleted Record.
3. Draw an oval for each attribute and connect the oval to its entity. Underline the primary key in the oval.
   - Customer: CustomerID, FirstName, LastName, Phone, Email, City, IsActive, CreatedAt.
   - Product: ProductID, ProductName, Category, Brand, UnitPrice, Stock, WarrantyMonths, IsActive.
   - User: UserID, UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete, IsActive, CreatedAt.
   - Sale: SaleID, Quantity, UnitPrice, SaleDate.
   - Service Record: ServiceID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate.
   - Deleted Record: DeletedID, TableName, RecordID, RecordText, DeletedBy, DeletedAt.
4. Draw a diamond between Customer and Sale. Name it Places. Write 1 on the Customer side and N on the Sale side.
5. Draw a diamond between Product and Sale. Name it Includes. Write 1 on the Product side and N on the Sale side.
6. Draw a diamond between User and Sale. Name it Records. Write 1 on the User side and N on the Sale side.
7. Draw a diamond between Customer and Service Record. Name it Requests. Write 1 on the Customer side and N on the Service Record side.
8. Draw a diamond between User and Service Record. Name it Receives. Write 1 on the User side and N on the Service Record side.
9. Do not draw a diamond from Deleted Record to the other entities. It stores a copy, and it has no foreign key.
10. Check that every Sale and every Service Record has exactly one customer and exactly one user, and that every Sale has exactly one product.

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
        bit IsActive
    }
    PRODUCTS {
        int ProductID PK
        string ProductName
        string Category
        string Brand
        decimal UnitPrice
        int Stock
        int WarrantyMonths
        bit IsActive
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
        bit IsActive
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

**Customers** ( <u>CustomerID</u>, FirstName, LastName, Phone, Email, City, IsActive, CreatedAt )

**Products** ( <u>ProductID</u>, ProductName, Category, Brand, UnitPrice, Stock, WarrantyMonths, IsActive )

**Users** ( <u>UserID</u>, UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete, IsActive, CreatedAt )

**Sales** ( <u>SaleID</u>, CustomerID FK, ProductID FK, UserID FK, Quantity, UnitPrice, SaleDate )

**ServiceRecords** ( <u>ServiceID</u>, CustomerID FK, UserID FK, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate )

**DeletedRecords** ( <u>DeletedID</u>, TableName, RecordID, RecordText, DeletedBy, DeletedAt )

## 6. Normalization

**First normal form.** Every column holds one value. A sale does not store a list of products in one cell. It stores one `ProductID` and a `Quantity`.

**Second normal form.** Every column depends on the whole primary key. Each table uses one integer primary key, so a column cannot depend on only part of the key.

**Third normal form.** A column depends on the key, not on another non-key column. The city belongs to the customer, so it stays in `Customers`. The product name and the catalog price belong to the product, so they stay in `Products`.

`Sales.UnitPrice` is still stored on the sale. It is the price charged on that day. If the shop changes `Products.UnitPrice` later, the old sale must keep the old price. That value is a fact about the sale, so it does not break third normal form. The screen and the sales report multiply `Quantity` by `UnitPrice`. There is no `TotalPrice` column to keep in step with those two numbers.

## 7. Tables

`Users` stores the login name, the password as plain text, the full name, the admin flag, four permission bits, and `IsActive`.

`Customers` stores the name, the phone, an optional email, an optional city, and `IsActive`.

`Products` stores the name, the category, the brand, the catalog price, the stock, the warranty months, and `IsActive`. The category is Desktop, Laptop, Component, or Peripheral.

`Sales` stores the customer, the product, the employee, the quantity, the unit price of that sale, and the sale date.

`ServiceRecords` stores the customer, the employee, the device name, an optional serial number, the fault text, the warranty flag, the status, the fee, the received date, and the delivery date. The status is Waiting, In Progress, Completed, or Delivered. A new job starts as Waiting.

`DeletedRecords` stores the table name (`Sales` or `ServiceRecords`), the old id, a short text, the user name of the person who deleted it, and the time.

## 8. Constraints

- Every table has an identity primary key.
- `Users.UserName` is unique and at least 3 characters. `Password` is `NVARCHAR(50)`.
- If a user is not allowed to read, that user also cannot insert, update, or delete.
- If `IsAdmin` is 1, all four permission bits are 1.
- `Customers.Phone` is unique. It must be 11 digits and start with 0.
- Email may be null. If it is filled, it must look like an email address.
- `Products` cannot repeat the same brand and product name. `UnitPrice` is greater than 0. `Stock` is 0 or more. `WarrantyMonths` is 0 or more.
- `Sales.Quantity` is greater than 0. `Sales.UnitPrice` is greater than 0.
- `ServiceRecords.ServiceFee` is 0 or more. If the job is under warranty, the fee is 0.
- `DeliveryDate` is null, or it is on or after `ReceivedDate`.
- `DeletedRecords.TableName` is only `Sales` or `ServiceRecords`.
- Foreign keys: `Sales` and `ServiceRecords` point at `Customers`, `Products` (sales only), and `Users`.

## 9. Indexes

- `IX_Customers_Name` on `Customers (LastName, FirstName)` for name order and name search.
- `IX_Sales_SaleDate` on `Sales (SaleDate)` for the date reports.
- `IX_Sales_CustomerID` and `IX_Sales_ProductID` for the foreign keys.
- `IX_Service_Status` on `ServiceRecords (Status)` for the service report.
- `IX_Service_CustomerID` for the customer foreign key.

The unique phone, the unique user name, and the unique brand plus product name are also indexes.

## 10. Triggers

`trg_Sales_Stock` runs after a sale is inserted or updated. It takes the new quantity, subtracts the old quantity when this is an update, and subtracts that difference from `Products.Stock`. A new sale lowers the stock by the sold quantity. Changing the quantity lowers or raises the stock by the difference. Changing the product returns the quantity to the old product and takes it from the new one. `Stock` cannot go below 0 because of the check constraint. The program blocks a sale that would do that and shows "Not enough stock." before it saves.

`trg_Sales_Delete` runs instead of a delete on `Sales`. It adds the sold quantity back to the product, then deletes the sale. It does not write the archive row.

`trg_Service_Status` runs after an update of `ServiceRecords`. If the status really changed and the new status is Delivered, it sets `DeliveryDate` to `GETDATE()`. If the status changed to anything else, it sets `DeliveryDate` to null. The service screen never writes `DeliveryDate`.

## 11. Procedures and the other reports

There are two stored procedures.

`sp_SearchCustomers` takes an optional first name and last name. It lists active customers whose names start with the typed text. Empty text means that part is not filtered.

`sp_SalesReport` takes a start date, an end date, and optional first and last names. It lists sales in that date range. The total in the result is `Quantity * UnitPrice`. It is calculated in the query. It is not a column in the table.

The other three reports are ordinary `SELECT` statements in `ReportsForm`:

- Service filters by status, first name, and last name.
- Low Stock lists active products whose stock is less than or equal to the limit.
- Sales Summary groups by brand and product name between two dates. It shows the number of sales, the total quantity, and the sum of quantity times unit price.

The report screen shows only the filters for the selected report. Changing a filter clears the old rows. An empty result says "No records found." A start date after the end date is rejected. Export writes the rows on the screen to an `.xlsx` file with ClosedXML. The sheet has the column names and those rows. If that file is already open in Excel, the program asks the user to close it.

## 12. Authorization

Rights are four bits on `Users`: `CanRead`, `CanInsert`, `CanUpdate`, and `CanDelete`. They are not stored in another table.

`Session.Can` returns true for every action when `IsAdmin` is 1. For anyone else it returns the matching bit. The bits are read again from the database each time a form opens.

The menu enables Customers, Products, Sales, Service, Reports, and Data Transfer when the user can read. Deleted Records needs delete permission. Users and Backup are enabled only for an admin.

Each action button is disabled when the right is missing, and the click handler checks the same right again.

`staff` has read and insert. Update, Delete, Activate, Deleted Records, Users, and Backup stay disabled. `Admin` has every right.

On the Users screen the Admin account cannot be deactivated, and its user name and permission bits cannot be changed. Clearing Read also clears Insert, Update, and Delete. Checking one of those three turns Read on. A password shorter than 4 characters is rejected. A repeated user name is rejected.

## 13. How delete, import, and backup behave

Customer and product Delete sets `IsActive` to 0. Show inactive lists those rows. Activate sets `IsActive` back to 1 and needs update permission.

Deleting a sale or a service job first inserts one row into `DeletedRecords`, then deletes the business row. `DeletedBy` is the login name. A direct `DELETE` in SSMS does not write that archive row. For a sale, the delete trigger still returns the stock.

CSV files use a semicolon and UTF-8 with a byte order mark. The header must be exactly `FirstName;LastName;Phone;Email;City`. Import needs insert permission. Values are trimmed. An empty email is stored as null. The phone rule is the same 11-digit rule. Empty lines are ignored. A phone that is already in the table is skipped. One bad row does not stop the other rows. The message is "X added, Y skipped" plus the line numbers and reasons. A wrong header imports nothing. Export needs read permission and writes the active customers in the same format. `SampleData/customers.csv` has one new valid row, one row with the existing phone `05321110001`, and one row whose phone does not start with 0. Edit that file in Notepad. Excel can drop the leading 0 from the phone.

Backup and Restore are for the admin. The program creates `C:\SqlBackup` if it is missing. If the SQL Server service account cannot write there, the screen says `NT Service\MSSQLSERVER cannot write to C:\SqlBackup.` The backup command is `BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT`. The file name contains the date and time. The database uses the SIMPLE recovery model, so restore does not ask for a log backup.

Restore asks for confirmation, clears the connection pools, connects to `master`, sets the database to single user with rollback immediate, and runs `RESTORE DATABASE ComputerShopDB FROM DISK = @path` with no `REPLACE`. It sets the database back to multi user afterwards. The command timeout is 0. A backup of another database raises error 3154, and the message is "This backup belongs to another database." After a successful restore the user must restart the application.

## 14. Screenshots

[Screenshot: Login screen]

[Screenshot: Main menu for Admin]

[Screenshot: Main menu for staff, with Update, Delete, Users, and Backup unavailable]

[Screenshot: Customers screen]

[Screenshot: Products screen]

[Screenshot: Sales screen, including the stock warning]

[Screenshot: Service screen, with a delivery date after Delivered]

[Screenshot: Deleted Records screen]

[Screenshot: Users screen]

[Screenshot: Reports screen and the Excel file]

[Screenshot: Data Transfer result, with added and skipped counts]

[Screenshot: Backup screen and the backup file name]

## 15. Setup

1. Install SQL Server with the default instance `MSSQLSERVER`, and install SQL Server Management Studio.
2. Open `Database/01_setup.sql` and execute it. This creates `ComputerShopDB`, the six tables, the indexes, the three triggers, and the two procedures. It also sets the recovery model to SIMPLE.
3. Open `Database/02_seed.sql` and execute it. This adds `Admin` / `Admin123!`, `staff` / `1234`, 8 customers, 10 products, 8 sales, and 6 service records. The sale inserts reduce stock through the trigger.
4. Open `ComputerShop.sln` in Visual Studio.
5. The project targets .NET Framework 4.8. The connection string is in `App.config`: `Server=localhost;Database=ComputerShopDB;Integrated Security=True;TrustServerCertificate=True`.
6. Press F5.
7. Log in as `Admin` with password `Admin123!`, or as `staff` with password `1234`.

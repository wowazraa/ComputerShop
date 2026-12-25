# Computer Sales and Technical Service Tracking System

Course: ____________________

Members:

| Member | Name | Student number |
| --- | --- | --- |
| Member 1 | Shahzaib Rehman Khattak | ____________________ |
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
- Products, with a price and a stock count. Every product belongs to a category.
- Sales. One sale is for one product. The quantity can be more than one. The employee who sold it is stored.
- Service jobs. The device may not have been bought from this shop, so the device name is ordinary text.
- A short archive line when a sale or a service job is deleted.
- Users who can log in, with different rights.

A customer, a product, a category, or a user is deleted with `DELETE`. SQL Server blocks that delete when another table still uses the row. The Admin account cannot be deleted.

A sale stores the unit price of that sale. The sales grid and the sales report show quantity times that price. The `Sales` table has no total column.

Two people are in the sample data. `Admin` can do everything. `staff` can look and add, but cannot update or delete.

## 2. Entities and relationships

There are seven entities.

| Entity | Meaning |
| --- | --- |
| Customer | A person who buys or brings a device |
| Category | A group of products, for example Laptop |
| Product | An item the shop sells |
| User | An employee who logs in |
| Sale | One sale of one product to one customer, recorded by one user |
| Service record | One repair job for one customer, received by one user |
| Deleted record | A text copy of a sale or a service job after it is deleted |

Relationships:

- One customer can have many sales. Each sale has one customer.
- One category can have many products. Each product has one category.
- One product can appear in many sales. Each sale has one product.
- One user can record many sales. Each sale has one user.
- One customer can have many service records. Each service record has one customer.
- One user can receive many service jobs. Each service record has one user.

`DeletedRecords` has no foreign keys. The original sale or service row is already gone, so a foreign key could not point at it. `TableName` says which table the row came from, and `RecordID` keeps the old id as a number.

## 3. ER diagram

The ER diagram shows the seven tables, their columns, primary keys, foreign keys, and the one-to-many relationships.

- `Categories` is related to `Products`.
- `Customers` is related to `Sales` and `ServiceRecords`.
- `Products` is related to `Sales`.
- `Users` is related to `Sales` and `ServiceRecords`.
- `DeletedRecords` stands alone. It keeps a text copy after the original row is deleted.

The crow's foot is on the many side: `Products`, `Sales`, and `ServiceRecords`. The program shows the same picture on the page Database.

![ER diagram of ComputerShopDB](Assets/er-diagram.png)

## 4. Relational schema

Primary keys are underlined. Foreign keys are marked FK.

**Customers** ( <u>CustomerID</u>, FirstName, LastName, Phone, Email, City, ImageUrl )

**Categories** ( <u>CategoryID</u>, CategoryName )

**Products** ( <u>ProductID</u>, CategoryID FK, Brand, ProductName, UnitPrice, Stock, ImageUrl )

**Users** ( <u>UserID</u>, UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete, ImageUrl )

**Sales** ( <u>SaleID</u>, CustomerID FK, ProductID FK, UserID FK, Quantity, UnitPrice, SaleDate )

**ServiceRecords** ( <u>ServiceID</u>, CustomerID FK, UserID FK, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate )

**DeletedRecords** ( <u>DeletedID</u>, TableName, RecordID, RecordText, DeletedBy, DeletedAt )

## 5. Normalization

**First normal form.** Every column holds one value. A sale does not store a list of products in one cell. It stores one `ProductID` and a `Quantity`.

**Second normal form.** Every column depends on the whole primary key. Each table uses one integer primary key, so a column cannot depend on only part of the key.

**Third normal form.** A column depends on the key, not on another non-key column. The city belongs to the customer, so it stays in `Customers`. The product name and the catalog price belong to the product, so they stay in `Products`. The name of a category is written once, in `Categories`. A product only keeps its number, so renaming a category is one `UPDATE`.

`Sales.UnitPrice` is still stored on the sale. When a sale is added, the program writes the current `Products.UnitPrice`. When a sale is updated and the product stays the same, the old sale price stays. If the product changes, the program writes the new product's current price. If the shop changes the catalog price later, an old sale keeps the price that was stored on it. That value is a fact about the sale, so it does not break third normal form. The sales grid and the sales report multiply `Quantity` by `UnitPrice`. There is no `TotalPrice` column to keep in step with those two numbers.

## 6. Tables

Every table is made by one `CREATE TABLE` command in its own file in `Database/1_Tables`. This is the file for products:

```sql
CREATE TABLE Products
(
    ProductID   INT IDENTITY(1, 1) PRIMARY KEY,
    CategoryID  INT            NOT NULL,
    Brand       NVARCHAR(50)   NOT NULL,
    ProductName NVARCHAR(100)  NOT NULL,
    UnitPrice   DECIMAL(10, 2) NOT NULL CHECK (UnitPrice > 0),
    Stock       INT            NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    ImageUrl    NVARCHAR(200)  NULL,

    UNIQUE (Brand, ProductName),

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryID) REFERENCES Categories (CategoryID)
);
```

`Users` stores the login name, the password as plain text, the full name, the admin flag, and four permission bits.

`Customers` stores the name, the phone, an optional email, and an optional city.

`Categories` stores the name of a group of products. The sample data has Desktop, Laptop, Component, and Peripheral. The user can add more.

`Products` stores the number of its category, the brand, the name, the catalog price, and the stock.

`Users`, `Customers`, and `Products` also have an optional `ImageUrl`. It is the address of a picture, for example `products/dell-optiplex-7090.jpg`. The picture itself is a file in one of three buckets: `products`, `customers`, or `accounts`.

`Sales` stores the customer, the product, the employee, the quantity, the unit price of that sale, and the sale date.

`ServiceRecords` stores the customer, the employee, the device name, an optional serial number, the fault text, the warranty flag, the status, the fee, the received date, and the delivery date. The status is Waiting, In Progress, Completed, or Delivered. A new job starts as Waiting. The Status box is used when a job is updated.

`DeletedRecords` stores the table name (`Sales` or `ServiceRecords`), the old id, a short text, the user name of the person who deleted it, and the time.

## 7. Constraints

The tables hold the rules that must never be broken. The program checks the other rules before it saves, so that the user gets a clear message.

In the database:

- Every table has an identity primary key.
- `NOT NULL` on every column that must be filled in. Email, city, serial number, delivery date, and `ImageUrl` may be null.
- Defaults: `Stock` is 0, `Quantity` is 1, `SaleDate`, `ReceivedDate`, and `DeletedAt` are `GETDATE()`, `Status` is Waiting, `ServiceFee` is 0, and `IsUnderWarranty` and the permission bits are 0.
- `UNIQUE`: `Users.UserName`, `Customers.Phone`, `Categories.CategoryName`, and the brand together with the product name.
- `CHECK`: the phone has 11 digits and starts with 0, `UnitPrice` and `Quantity` are greater than 0, `Stock` and `ServiceFee` are 0 or more, and `Status` is one of the four words.
- Six foreign keys: `Products` points at `Categories`. `Sales` points at `Customers`, `Products`, and `Users`. `ServiceRecords` points at `Customers` and `Users`.

In the program:

- Names and texts cannot be empty, and an email address needs the form `name@example.com` (`Components/Inputs`).
- A job under warranty has the fee 0 (`ServiceAdapter`).
- A user name has at least 3 characters. A user without Read has no other permission, and an admin has all of them (`UserAdapter`).
- The stock is enough for the sale. The form says how many are left, and the `CHECK` on `Stock` is the last guard.

## 8. Indexes

- `IX_Customers_Name` on `Customers (LastName, FirstName)` for name order and name search.
- `IX_Products_CategoryID` for the category foreign key.
- `IX_Sales_SaleDate` on `Sales (SaleDate)` for the date reports.
- `IX_Sales_CustomerID` and `IX_Sales_ProductID` for the foreign keys.
- `IX_Service_Status` on `ServiceRecords (Status)` for the service report.
- `IX_Service_CustomerID` for the customer foreign key.

The unique phone, the unique user name, the unique category name, and the unique brand plus product name are also indexes.

## 9. Triggers

The three triggers use only `UPDATE`. SQL Server gives them two small tables: `deleted` has the rows as they were, `inserted` has the rows as they are now.

`trg_Sales_Stock` runs after a sale is inserted or updated. It has two steps:

```sql
-- 1. The pieces of the old sale go back.
UPDATE Products
SET Stock = Stock + (SELECT SUM(Quantity) FROM deleted
                     WHERE deleted.ProductID = Products.ProductID)
WHERE ProductID IN (SELECT ProductID FROM deleted);

-- 2. The pieces of the new sale go out.
UPDATE Products
SET Stock = Stock - (SELECT SUM(Quantity) FROM inserted
                     WHERE inserted.ProductID = Products.ProductID)
WHERE ProductID IN (SELECT ProductID FROM inserted);
```

A new sale has no old row, so only the second step changes something. With `SUM`, one command can change more than one sale. `Stock` cannot go below 0 because of the check constraint. If a sale would make the stock negative, SQL Server rejects the save.

`trg_Sales_Delete` runs after a sale is deleted. It adds the pieces back to the product. It does not write the archive row.

`trg_Service_Status` runs after an update of `ServiceRecords`. If the status is Delivered and there is no date yet, it sets `DeliveryDate` to `GETDATE()`. For every other status it sets `DeliveryDate` to null. The service screen never writes `DeliveryDate`.

The stock can also be changed by hand on the Products screen. That runs one `UPDATE` that adds the pieces to `Stock` or takes them out. The product form itself never writes the stock of an existing product.

## 10. Procedures and the reports

There are four stored procedures.

`sp_SearchCustomers` takes an optional first name and last name. Without a name the parameter is `''`. Then `LIKE '%'` keeps that part unfiltered. This is the customer search report.

`sp_SalesReport` takes a start date, an end date, and optional first and last names. It lists sales in that date range. The total in the result is `Quantity * UnitPrice`. It is calculated in the query. It is not a column in the table.

`sp_DeleteSale` copies the sale to `DeletedRecords`, then deletes the sale. The delete trigger returns the stock. Both commands run in one transaction.

```sql
BEGIN TRANSACTION;

INSERT INTO DeletedRecords (TableName, RecordID, RecordText, DeletedBy)
SELECT 'Sales', s.SaleID,
       CONCAT(c.FirstName, ' ', c.LastName, ', ', p.ProductName, ', Qty ', s.Quantity),
       @DeletedBy
FROM Sales s
INNER JOIN Customers c ON c.CustomerID = s.CustomerID
INNER JOIN Products p ON p.ProductID = s.ProductID
WHERE s.SaleID = @SaleID;

DELETE FROM Sales WHERE SaleID = @SaleID;

COMMIT TRANSACTION;
```

`sp_DeleteService` copies the service job to `DeletedRecords`, then deletes the service job. Both commands run in one transaction.

The other three reports are ordinary `SELECT` statements in `Lib/Queries/Reports.cs`:

- Service filters by status, first name, and last name.
- Low Stock lists products whose stock is less than or equal to the limit.
- Sales Summary groups by brand and product name between two dates. It shows the number of sales, the total quantity, and the sum of quantity times unit price.

The report screen has one tab for each report, with its own filter boxes. A report runs again by itself when a filter changes. "Export to Excel" writes all rows of the report to an `.xlsx` file with ClosedXML, not only the page on the screen. The sheet has the column names and those rows.

## 11. Authorization

Rights are four bits on `Users`: `CanRead`, `CanInsert`, `CanUpdate`, and `CanDelete`. They are not stored in another table.

`Adapter.Auth.Can` returns true for every action when `IsAdmin` is 1. For anyone else it returns the matching bit that was read at login.

The menu shows Dashboard, Sales, Service, Products with Categories, Customers, Reports, and Data transfer when the user can read. Deleted records needs delete permission. Users, Backup, and Database are shown only to an admin. The Handbook is open to everyone.

An action button is hidden or disabled when the right is missing. The adapter that saves the data checks the same right again.

`staff` has read and insert, so there is no way to update or delete, and Deleted records, Users, Backup, and Database are not in the menu. `Admin` has every right.

On the Users screen the Admin account cannot be deleted, and its permission bits cannot be changed. Update does not change the user name. If the password box is empty, the old password stays. If Read is off, Insert, Update, and Delete must also be off. `UserAdapter` rejects any other combination. A repeated user name is rejected. The tab Access shows one switch for each permission. Turning Read off turns the other three off, and turning one of them on turns Read on.

## 12. How delete, import, and backup behave

Customer, product, category, and user Delete runs `DELETE`. If another table still uses that row, SQL Server rejects the delete and the screen shows the error. The Admin account cannot be deleted.

Deleting a sale runs `sp_DeleteSale`. Deleting a service job runs `sp_DeleteService`. Each procedure inserts one row into `DeletedRecords` and then deletes the business row. `DeletedBy` is the login name. A direct `DELETE` of a sale in SSMS does not write that archive row. The delete trigger still returns the stock.

Import works for products, categories, customers, sales, and service jobs. The button opens a side panel with three steps:

1. The user downloads a sample as Excel or CSV. It has the right columns and example lines.
2. The user chooses the filled file. The program checks every line and shows how many are new, how many are already there, and which lines have a mistake, with the reason. Nothing is saved yet.
3. The user clicks Add. Only the new lines are saved.

A bad line does not stop the other lines, and importing the same file again adds nothing twice. A sale in a file names its customer by phone number and its product by name. The price comes from the product, and the trigger lowers the stock as for any other sale. Import needs insert permission, Export needs read permission. Users cannot be imported, because a file with passwords is not safe. `SampleData/customers.csv` has one new valid row, one row with the existing phone `05321110001`, and one row whose phone does not start with 0.

Backup and Restore are for the admin. The program creates `C:\SqlBackup` if it is missing. If the folder cannot be created or SQL Server cannot write the file, the screen shows the error message. The backup command is `BACKUP DATABASE ComputerShopDB TO DISK = @Path WITH INIT, CHECKSUM`. The file name contains the date and time. The database uses the SIMPLE recovery model, so restore does not ask for a log backup.

Restore first checks the file with `RESTORE HEADERONLY` and `RESTORE VERIFYONLY`. A damaged file, or a backup of another database, is refused before anything changes. Then it takes the database offline, so nobody can use it, and runs `RESTORE DATABASE` with `REPLACE` and `MOVE`. `MOVE` puts the content into the database files of this computer, so a backup from another computer works too. If the restore fails, the old database comes back online. After a successful restore the user signs in again.

The pictures are not in the database, so a backup also writes a zip file with the same name that holds the three buckets. A restore brings back the pictures that are missing.

## 13. Screenshots

![Sign in](Docs/Screens/login.png)

![Dashboard of the admin](Docs/Screens/dashboard.png)

![The same page in dark mode](Docs/Screens/dashboard-dark.png)

![The menu of staff, without Deleted records, Users, Backup, and Database](Docs/Screens/staff.png)

![Customers](Docs/Screens/customers.png)

![Products with stock and pictures](Docs/Screens/products.png)

![Categories](Docs/Screens/categories.png)

![A new sale, with the total](Docs/Screens/new-sale.png)

![Choosing a product](Docs/Screens/choose-product.png)

![Service with status and delivery date](Docs/Screens/service.png)

![Deleted records](Docs/Screens/deleted.png)

![Permissions of the users](Docs/Screens/access.png)

![The sales report, with export to Excel](Docs/Screens/report.png)

![Backup and restore](Docs/Screens/backup.png)

![Import, step 1: the sample](Docs/Screens/import-start.png)

![Import, step 2: the check](Docs/Screens/import-check.png)

![The ER diagram inside the program](Docs/Screens/database.png)

![A table with its explanation and its code](Docs/Screens/table-code.png)

## 14. Tests

The tests ran on SQL Server 2022 with their own databases.

| Part | Checks | Failed |
| --- | --- | --- |
| Tables, procedures and triggers, directly in SQL | 32 | 0 |
| Adapters, import, backup and permissions | 167 | 0 |
| Every list, form and details window | 80 | 0 |
| Whole tasks on the screens, for example a sale or an import | 64 | 0 |
| Different window sizes, at two screen scalings | 96 | 0 |
| The real program, used from outside with mouse and keyboard | 107 | 0 |

These are some of the cases:

| Case | Expected and seen |
| --- | --- |
| Sell 2 of 7 pieces | Stock 5 |
| Change this sale to 5 pieces | Stock 2 |
| Delete this sale | Stock 7, one row in `DeletedRecords` |
| Sell 9 of 7 pieces | Refused with a message, nothing saved |
| Phone number that exists | Refused with a message |
| Delete a product with sales | Refused by the foreign key |
| Repair set to Delivered | Delivery date written by the trigger |
| Import the same file twice | Nothing is added the second time |
| Restore a damaged file | Refused, the database keeps working |
| Restore a backup into a database that was made separately | All rows are back |
| Sign in as `staff` | No edit, no delete, no admin pages |

Known limits: passwords are plain text, because this is a course project. A real shop must store them as a hash. One sale has one product.

## 15. Setup

1. Install Visual Studio 2022 with **.NET desktop development**, and SQL Server 2017 or newer.
2. Run `powershell -ExecutionPolicy Bypass -File Database\Install.ps1` in the project folder. It creates `ComputerShopDB` with the seven tables, the indexes, the four procedures, and the three triggers. Each of them has its own file in `Database`.
3. In a new database the same command adds the sample data: `Admin` / `Admin123!`, `staff` / `1234`, 8 customers, 4 categories, 10 products, 8 sales, and 6 service records. The sale inserts reduce stock through the trigger. Running the command again changes no data.
4. The connection string is in `App.config`: `Server=localhost;Database=ComputerShopDB;Integrated Security=True;TrustServerCertificate=True`. Change `Server` if SQL Server has another name.
5. Open `ComputerShop.sln` and press F5.
6. Log in as `Admin` with password `Admin123!`, or as `staff` with password `1234`.

The first two scripts of the project, `01_setup.sql` and `02_seed.sql`, are kept in `Database/Original` to compare. They have six tables, with the category as a text in `Products`.

## 16. Work division

The four members share the project. Each member can still explain the whole application and the database.

| Member | Work |
| --- | --- |
| Member 1 | Written report, ER diagram, scenario, schema, `Customers`, `Categories`, `Products`, `Users`, and their pages, Login |
| Member 2 | `Sales`, `ServiceRecords`, the three triggers, the pages Sales and Service, sample sales and service rows |
| Member 3 | The four procedures, five reports, Excel export, `DeletedRecords`, authorization |
| Member 4 | Import and export, Backup and Restore, setup notes, sample data files |

## Appendix: the ER diagram as Mermaid text

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : groups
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
        string ImageUrl
    }
    CATEGORIES {
        int CategoryID PK
        string CategoryName
    }
    PRODUCTS {
        int ProductID PK
        int CategoryID FK
        string Brand
        string ProductName
        decimal UnitPrice
        int Stock
        string ImageUrl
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
        string ImageUrl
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

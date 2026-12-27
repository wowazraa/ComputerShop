# ComputerShop – Project Report

## 1. Project Overview

ComputerShop is a small management system for a computer shop that also provides technical service. It is used to manage customers, products, sales, repair records and employee accounts.

The project was developed for the Database Management course. It contains a SQL Server database and a C# Windows Forms application.

## 2. Technologies Used

- **Database:** Microsoft SQL Server
- **Application:** C# Windows Forms
- **Framework:** .NET Framework 4.8
- **Database connection:** ADO.NET
- **Report export:** ClosedXML (Excel `.xlsx`)
- **Data transfer:** CSV import and export

## 3. Main Application Features

The application contains the following forms:

- **Login:** Allows users to log in with their accounts.
- **Main Menu:** Shows the functions available to the logged-in user.
- **Customers:** Adds, edits, deletes and searches customer records.
- **Products:** Manages product details, prices and stock quantities.
- **Sales:** Records sales and updates product stock automatically.
- **Service Records:** Manages repair information, warranty status, service fees and job status.
- **Reports:** Displays the five available reports and exports the current report to Excel.
- **Users:** Allows the administrator to manage user accounts and permissions.
- **Deleted Records:** Displays archived deleted sales and service records.
- **Data Transfer:** Imports and exports customer information using CSV files.
- **Backup:** Provides database backup and restore operations for the administrator.

## 4. Database Structure

The database is named **ComputerShopDB** and contains six tables.

| Table | Purpose |
|---|---|
| `Users` | Stores employee and administrator accounts and their permissions. |
| `Customers` | Stores customer contact information. |
| `Products` | Stores product names, categories, brands, prices and stock. |
| `Sales` | Stores sales, including the customer, product, user, quantity and selling price. |
| `ServiceRecords` | Stores customer devices, reported faults, warranty details, service fees and status. |
| `DeletedRecords` | Stores information about deleted sales and service records. |

### Relationships

The database uses these one-to-many relationships:

- One customer can have many sales.
- One product can appear in many sales.
- One user can record many sales.
- One customer can have many service records.
- One user can handle many service records.

`DeletedRecords` does not use foreign keys to the original tables. This allows an archived description to remain after its original record is removed.

### Main database rules

- Primary keys use integer identity columns.
- Foreign keys connect sales and service records to their related customers, products and users.
- Customer phone numbers must be unique and contain 11 digits starting with `0`.
- Product categories are limited to Desktop, Laptop, Component and Peripheral.
- The combination of product brand and product name must be unique.
- Product stock cannot be negative.
- Sale quantity and selling price must be positive.
- Service status is limited to Waiting, In Progress, Completed and Delivered.
- A service record under warranty must have a service fee of zero.
- A delivery date cannot be earlier than the received date.
- User permissions are checked by the application and have related database constraints.
- `DeletedRecords.TableName` accepts `Sales` or `ServiceRecords`.

## 5. Indexes

The database contains six explicitly created indexes:

| Index | Columns | Purpose |
|---|---|---|
| `IX_Customers_Name` | `LastName`, `FirstName` | Helps search customers by name. |
| `IX_Sales_SaleDate` | `SaleDate` | Helps with date-based sales reports. |
| `IX_Sales_CustomerID` | `CustomerID` | Helps find sales for a customer. |
| `IX_Sales_ProductID` | `ProductID` | Helps find sales for a product. |
| `IX_Service_Status` | `Status` | Helps filter service jobs by status. |
| `IX_Service_CustomerID` | `CustomerID` | Helps find service jobs for a customer. |

Primary key and unique constraints also create supporting indexes in SQL Server.

## 6. Triggers

The database contains three triggers:

| Trigger | Type and operation | Purpose |
|---|---|---|
| `trg_Sales_Stock` | `FOR INSERT, UPDATE` on `Sales` | Updates product stock when a sale is added or its quantity or product changes. |
| `trg_Sales_Delete` | `INSTEAD OF DELETE` on `Sales` | Returns the sold quantity to product stock and then deletes the sale. |
| `trg_Service_Status` | `FOR UPDATE` on `ServiceRecords` | Sets `DeliveryDate` when a service becomes Delivered and clears it when the status changes away from Delivered. |

The sales stock trigger handles the rows affected by an insert or update statement. The sales delete trigger restores the stock for deleted sales.

## 7. Stored Procedures

The database contains four stored procedures:

| Procedure | Purpose |
|---|---|
| `sp_SearchCustomers` | Searches customers by first name, last name, or both. The name parameters are optional. |
| `sp_SalesReport` | Returns sales for a selected date range, with optional customer first-name and last-name filters. |
| `sp_DeleteSale` | Saves a sale in `DeletedRecords` and then deletes it. |
| `sp_DeleteService` | Saves a service record in `DeletedRecords` and then deletes it. |

The delete procedures keep a copy of the selected record before it is removed from its original table.

## 8. Reports and Excel Export

The application provides five reports:

1. **Customer Search:** Searches by first name, last name, or both.
2. **Sales:** Shows sales for a selected date range and can filter by customer name.
3. **Service Report:** Filters service records by status and customer name.
4. **Low Stock:** Shows products at or below the selected stock limit.
5. **Sales Summary:** Groups sales by product and shows total quantity and revenue for a date range.

Customer Search and Sales use stored procedures. The current report can be exported to an Excel `.xlsx` file using ClosedXML.

## 9. User Accounts and Permissions

The system has administrator and staff accounts. The administrator has full access, including user management and backup/restore.

The `Users` table contains these permission fields:

- `CanRead`
- `CanInsert`
- `CanUpdate`
- `CanDelete`

The application checks permissions when users open forms or perform actions. A staff account only has the permissions assigned by the administrator. Changes to permissions take effect after the user logs in again.

## 10. Deleted Records

When a sale or service record is deleted through the corresponding stored procedure, its information is saved in `DeletedRecords` before the original record is removed. The archive stores the original record ID, table name, record description, username and deletion date. The Deleted Records form displays the archived records. When a sale is deleted, its quantity is returned to product stock by the sales delete trigger.

## 11. CSV Import and Export

The Data Transfer form imports and exports customer information using a semicolon-separated CSV file.

The expected CSV header is:

```text
FirstName;LastName;Phone;Email;City
```

Valid imported customer rows are inserted into the `Customers` table in SQL Server. Duplicate or invalid rows are skipped, and the form displays the import result. The export function creates a CSV file containing customer data.

## 12. Database Backup and Restore

The Backup form provides separate Backup and Restore buttons. Backup saves the `ComputerShopDB` database as a `.bak` file. Restore allows the administrator to select a backup file and restore the database. These functions are available to the administrator.

## 13. Database Setup

The project includes SQL scripts for creating the `ComputerShopDB` database and inserting its sample data. To prepare the database:

1. Start SQL Server and open SQL Server Management Studio (SSMS).
2. Connect to the SQL Server instance that will be used by the application.
3. Open and execute the database creation/setup script included with the project.
4. If sample data is provided in a separate script, execute it after the setup script.
5. Confirm that `ComputerShopDB` and its tables have been created.

The setup script must be run before the sample-data script. Use the exact script names and locations included in the submitted project.

## 14. Running the Application

1. Make sure SQL Server is running and `ComputerShopDB` has been created.
2. Open the project's solution file (`.sln`) in Visual Studio.
3. Check the database connection settings in the project's database connection class or configuration file. Set the SQL Server instance name for the computer being used.
4. Build the solution and run the application.
5. Log in with an account that exists in the `Users` table.

The application targets .NET Framework 4.8. The computer used to run it must have the required .NET Framework runtime and access to the SQL Server database.

## 15. Testing

The team tested the main functions of the application and database. The tested areas included:

- Application startup and login.
- Customer and product management.
- Sales operations and automatic stock updates.
- Prevention of sales that would make stock negative.
- Service record updates, delivery dates and warranty rules.
- All five reports and Excel export.
- Customer CSV import and export, including importing the same sample file again.
- Staff permissions and restricted access to administrator functions.
- Archiving deleted sales and service records.
- Database backup and restore.
- Foreign key restrictions when deleting referenced customers or products.

During a repeated CSV import test, the same sample file was imported again. No new rows were added and eight rows were skipped because they had already been imported.

## 16. Project Files for Submission

The project submission should include:

- The C# solution and source code files.
- The SQL database creation and seed data scripts.
- The ER diagram and database schema.
- The project report.
- A sample CSV file and an exported Excel report.
- Screenshots of the database objects and application forms.

---

**Project:** ComputerShop – Computer Sales and Technical Service Tracking System  
**Course:** Database Management  
**Database:** ComputerShopDB

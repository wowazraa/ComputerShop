## 1. Introduction
- Introduce the project: **Computer Sales and Technical Service Tracking System (ComputerShop)**.
- Briefly explain that it is a desktop application connected to a SQL Server database.
- State the main purpose: managing customers, products, sales, and technical service records.

## 2. Problem and Project Objectives
- Explain the need to keep computer-shop sales and repair information organized.
- Explain what the system is intended to make easier:
  - Managing customer and product information.
  - Recording sales and keeping product stock updated.
  - Tracking technical service requests.
  - Producing reports and keeping a record of deleted sales and service records.

## 3. Technologies Used
Briefly introduce the technologies and their roles:
- C# Windows Forms – desktop user interface.
- .NET Framework 4.8 – application framework.
- SQL Server – database storage and database logic.
- ADO.NET – communication between the application and database.
- ClosedXML – exporting reports to Excel.

## 4. Database Design
- Show the ER diagram.
- Explain the six tables: Users, Customers, Products, Sales, ServiceRecords, and DeletedRecords.
- Explain the main relationships:
  - Customers can have many sales and service records.
  - Products can appear in many sales.
  - Users can record many sales and service records.
  - DeletedRecords stores archived information about deleted sales and service records.
- Briefly mention important constraints and indexes.

## 5. Database Operations
Explain the main database features and why they are used:
- **Constraints:** help protect the data, such as valid prices, quantities, phone numbers, and service statuses.
- **Triggers:** update product stock when sales are inserted, updated, or deleted; update the delivery date when a service status changes.
- **Stored procedures:** support customer search, sales reports, and the deletion of sales or service records while archiving their information.
- **Indexes:** help improve searches on commonly used columns.

## 6. Application Walkthrough and Live Demonstration
Demonstrate the application in a logical order. Explain each operation briefly while using it.

1. **Login and permissions:** show the login screen and explain the difference between administrator and staff permissions.
2. **Customers:** add, search, update, and show customer information.
3. **Products:** show product details, prices, and stock.
4. **Sales:** create a sale and show that the product stock decreases. If appropriate, explain that deleting a sale restores the stock.
5. **Technical service:** add a service record, change its status, and show how the delivery date is handled.
6. **Reports:** open the available reports and show the Excel export.
7. **CSV transfer:** briefly show customer import/export.
8. **Deleted records:** show that deleted sales and service records are archived and displayed.
9. **Backup and restore:** explain or demonstrate the database backup and restore functions.

Do not spend too much time on every button. Focus on showing how the main parts of the application work together with the database.

## 7. Testing
Summarize the tests performed:
- Application login and form operations.
- Customer and product operations.
- Sales stock reduction, stock restoration, and insufficient-stock validation.
- Service status and delivery-date behavior.
- Reports and Excel export.
- CSV import/export, including handling repeated imported rows.
- User permissions.
- Deleted-record archiving.
- Backup and restore.
- Foreign-key restrictions when deleting records that are still referenced.

Mention the actual results of the tests and avoid claiming tests that were not performed.

## 8. Limitations and Possible Improvements
Briefly acknowledge the current limitations:
- Deleting customers or products may be blocked when related records exist.
- The CSV transfer uses a simple semicolon-separated format.
- Passwords are currently stored as plain text.

Possible future improvements include stronger password protection, more flexible CSV handling, and clearer handling of records that are linked to other records.

## 9. Conclusion
- Summarize what the project achieves.
- Emphasize that the Windows Forms application and SQL Server database work together to manage customers, products, sales, and technical services.
- Finish by inviting the instructor to ask questions.

---

## Suggested Presentation Flow

**Explain the project → show the ER diagram → explain the important database objects → demonstrate the application → summarize testing → mention limitations → conclude.**

Keep the database explanation focused, and use the live demonstration to prove how the main features work. If the instructor has a specific time limit, shorten the walkthrough rather than rushing through every screen.
"""

path = Path("/mnt/data/Presentation.md")
path.write_text(content, encoding="utf-8")
print(f"Created: {path} ({path.stat().st_size} bytes)")

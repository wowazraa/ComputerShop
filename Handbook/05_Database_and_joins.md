<!-- icon: Table -->
# Database and joins

![ER diagram](../Assets/er-diagram.png)

## The folder Database

There is one small file for each thing. The numbers are the order in which they run.

| Folder | What is inside |
|---|---|
| 1_Tables | CREATE TABLE, one file for each of the seven tables, and one for the indexes |
| 2_Procedures | One file for each of the four procedures |
| 3_Triggers | One file for each of the three triggers |
| 4_SampleData | INSERT: two accounts and examples, only for a new database |
| Practice.sql | Examples of INSERT, SELECT, UPDATE and DELETE to try out |
| Original | The first two scripts of the project, kept for comparison |

One command runs everything in the right order. It makes the database when it does not exist. Existing data stays.

```
powershell -ExecutionPolicy Bypass -File Database\Install.ps1
```

Add `-Server "name"` if SQL Server is not on this computer or has another name.

## The seven tables

| Table | One row is | Links to |
|---|---|---|
| Users | One account with its permissions | - |
| Customers | One person who buys or brings a device | - |
| Categories | One group of products | - |
| Products | One thing the shop sells | Categories |
| Sales | One sale of one product | Customers, Products, Users |
| ServiceRecords | One repair | Customers, Users |
| DeletedRecords | A text copy of a deleted sale or repair | - |

A table without links is made first. A table that points to others comes after them, because a foreign key needs a table that is already there.

DeletedRecords has no link. The original row is gone, so there is nothing to link to. It keeps the old number and a short text.

## INNER JOIN or LEFT JOIN?

| Join | Gives | Use it when |
|---|---|---|
| INNER JOIN | Only rows with a partner in both tables | The link can never be empty |
| LEFT JOIN | All rows of the first table, with empty values where there is no partner | The partner may be missing |

Every sale has a customer, a product and a user, so nothing gets lost here:

```
SELECT s.SaleDate, c.LastName, p.ProductName, u.FullName
FROM Sales s
INNER JOIN Customers c ON c.CustomerID = s.CustomerID
INNER JOIN Products p ON p.ProductID = s.ProductID
INNER JOIN Users u ON u.UserID = s.UserID;
```

A category may have no product yet. INNER JOIN would hide it, so this list needs LEFT JOIN:

```
SELECT c.CategoryName, COUNT(p.ProductID) AS Products
FROM Categories c
LEFT JOIN Products p ON p.CategoryID = c.CategoryID
GROUP BY c.CategoryName;
```

## Who checks which rule?

The database keeps the rules short. The program checks the rest before it saves.

| Rule | Where |
|---|---|
| Price above 0, stock not below 0, quantity above 0, fee not below 0 | CHECK in the table |
| Phone: 11 digits, starts with 0 | CHECK in the table, and the form |
| Phone, user name, category name, brand with product name: only once | UNIQUE in the table |
| Only the four words for the status | CHECK in the table |
| A customer, product, category or user that is still used cannot be deleted | FOREIGN KEY |
| Email looks like an email | The form |
| Under warranty the fee is 0 | ServiceAdapter |
| Without View no other permission, an admin has all | UserAdapter |

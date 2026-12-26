<!-- icon: Link -->
# Queries and procedures

## Which file has the SQL of which page?

| Page | File in Lib/Queries | Tables | Join |
|---|---|---|---|
| Sign in, Users, Access | Users.cs | Users | None |
| Dashboard | Dashboard.cs | Sales, Products, Categories, Customers, ServiceRecords | INNER JOIN |
| Sales | Sales.cs | Sales, Customers, Products, Categories, Users | INNER JOIN |
| Service | Services.cs | ServiceRecords, Customers, Users | INNER JOIN |
| Products | Products.cs | Products, Categories | INNER JOIN |
| Categories | Categories.cs | Categories, Products | LEFT JOIN |
| Customers | Customers.cs | Customers, Sales, ServiceRecords | None, counts only |
| Reports | Reports.cs | All except DeletedRecords | INNER JOIN |
| Deleted records | Deleted.cs | DeletedRecords | None |
| Backup | Backup.cs | None | None |
| Database | Schema.cs | Lists of SQL Server | None |

## Two ways to change the stock

| Who | How |
|---|---|
| A sale | The triggers, by themselves |
| Change stock on the page Products | The query ChangeStock in Products.cs |

Both write `Stock = Stock + pieces`, not a finished number. So two people can work at the same time and no piece gets lost.

## Query, procedure, trigger

| Kind | Where it is | Who starts it |
|---|---|---|
| Query | In the program, Lib/Queries | The program |
| Procedure | In the database, Database/2_Procedures | The program calls it by name with EXEC |
| Trigger | In the database, Database/3_Triggers | SQL Server itself, after a change |

## Procedures

| Procedure | What it does | Started by |
|---|---|---|
| sp_SearchCustomers | Finds customers whose names begin with some letters | Report Customer search |
| sp_SalesReport | Sales between two dates, with the total | Report Sales report |
| sp_DeleteSale | Copies a sale to DeletedRecords, then deletes it | Delete on the page Sales |
| sp_DeleteService | Copies a repair to DeletedRecords, then deletes it | Delete on the page Service |

The copy and the delete are in one transaction: both happen, or none.

## Triggers

| Trigger | Starts on | What it does |
|---|---|---|
| trg_Sales_Stock | A new or changed sale | Changes the stock of the old and the new product |
| trg_Sales_Delete | A deleted sale | Returns the pieces to the stock |
| trg_Service_Status | A changed repair | Writes the delivery date for Delivered, clears it for another status |

## The five reports

| Report | SQL | Filters |
|---|---|---|
| Customer search | sp_SearchCustomers | First name, last name |
| Sales report | sp_SalesReport | Two dates, first name, last name |
| Service report | Query in Reports.cs | Status, first name, last name |
| Low stock | Query in Reports.cs | Number of pieces, normally 5 |
| Sales summary | Query in Reports.cs, GROUP BY product | Two dates |

## What happens when a sale is deleted

```
Page Sales, Delete
   Adapter.Sales.Delete(id)
      EXEC sp_DeleteSale
         INSERT INTO DeletedRecords     the copy
         DELETE FROM Sales
            trg_Sales_Delete            the stock goes up again
```

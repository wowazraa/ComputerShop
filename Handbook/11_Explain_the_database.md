<!-- icon: Details -->
# Explain the database

For the presentation. Read it once, then open the page Database in the program and explain it in your own words.

## The whole idea in five sentences

1. The shop has customers, products and users. Each of them has its own table.
2. A sale brings them together: one row in Sales has the number of a customer, of a product and of the user who sold it.
3. A repair is the same with a customer and a user.
4. Every product belongs to one category.
5. When a sale or a repair is deleted, a short copy stays in DeletedRecords.

## The words you need

| Word | Meaning | Example |
|---|---|---|
| PRIMARY KEY | The number of a row. Never twice. | CustomerID |
| IDENTITY(1, 1) | SQL Server counts this number by itself | 1, 2, 3 |
| FOREIGN KEY | The number of a row in another table | Sales.CustomerID |
| NOT NULL | Must be filled in | FirstName |
| UNIQUE | No value twice | Phone |
| CHECK | A rule for the value | UnitPrice > 0 |
| DEFAULT | The value when nothing is given | SaleDate is now |

## How a table is made

```
CREATE TABLE Categories
(
    CategoryID   INT IDENTITY(1, 1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);
```

The other tables are made in the same way. They are in Database/1_Tables, and the page Database shows them under Tables.

## The four commands

```
INSERT INTO Categories (CategoryName) VALUES ('Printer');
SELECT * FROM Categories;
UPDATE Categories SET CategoryName = 'Printers' WHERE CategoryName = 'Printer';
DELETE FROM Categories WHERE CategoryName = 'Printers';
```

More examples to try are in Database/Practice.sql.

## Show it live

1. Open Products and remember the stock of one product.
2. Sell two pieces of it on the page Sales.
3. Open Products again: the stock is two lower. The trigger trg_Sales_Stock did that.
4. Delete the sale. The stock is back, and Deleted records has a copy.
5. Open Database, then Procedures and triggers, and show the code that did it.

## Questions a teacher may ask

| Question | Answer |
|---|---|
| Why is the price in Products and in Sales? | The price of a product can change. The sale keeps the price of its day. |
| Why is there no total in Sales? | It is quantity times price. The query calculates it, so it can never be wrong. |
| Why is Categories its own table? | Each name stands in one place. Renaming it is one UPDATE, not one for each product. |
| Why has DeletedRecords no foreign key? | The row it speaks about is gone. |
| Which normal form is it? | The third. Every column depends only on the key of its table. |
| What is the difference between a procedure and a trigger? | The program calls a procedure. A trigger starts by itself after a change. |
| What happens when two people sell the last piece? | The CHECK Stock >= 0 refuses the second sale, and nothing of it is saved. |
| Why a transaction in sp_DeleteSale? | The copy and the delete belong together: both happen, or none. |
| What is weak in this project? | Passwords are plain text. A real shop must store them as a hash. |

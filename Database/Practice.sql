-- FILE:      Database/Practice.sql
-- PURPOSE:   Learn and show the four commands of this project: INSERT, SELECT,
--            UPDATE and DELETE. Every example uses our own tables.
-- HOW:       Open it in SQL Server Management Studio, choose ComputerShopDB at
--            the top, select one command and press F5. Go from top to bottom.
-- SAFE:      It only changes the rows that it added itself, and deletes them at
--            the end.

-- ---------- 1. INSERT: add a row ----------

INSERT INTO Categories (CategoryName) VALUES ('Practice');

INSERT INTO Customers (FirstName, LastName, Phone, City)
VALUES ('Practice', 'Person', '05000000000', 'Ankara');

-- The number of the category is read from the other table.
INSERT INTO Products (CategoryID, Brand, ProductName, UnitPrice, Stock)
SELECT CategoryID, 'Practice', 'Mouse', 100, 10
FROM Categories WHERE CategoryName = 'Practice';

-- ---------- 2. SELECT: read rows ----------

-- Everything in a table.
SELECT * FROM Customers;

-- Some columns, some rows, in an order.
SELECT Brand, ProductName, Stock
FROM Products
WHERE Stock <= 5
ORDER BY Stock;

-- Names that begin with A.
SELECT FirstName, LastName FROM Customers WHERE FirstName LIKE 'A%';

-- Count and add up.
SELECT COUNT(*) AS Sales, SUM(Quantity * UnitPrice) AS Revenue FROM Sales;

-- Two tables together: each product with the name of its category.
SELECT p.Brand, p.ProductName, c.CategoryName
FROM Products p
INNER JOIN Categories c ON c.CategoryID = p.CategoryID;

-- Four tables together: who bought what, and who sold it.
SELECT s.SaleDate, c.FirstName, c.LastName, p.ProductName, s.Quantity, u.FullName
FROM Sales s
INNER JOIN Customers c ON c.CustomerID = s.CustomerID
INNER JOIN Products p ON p.ProductID = s.ProductID
INNER JOIN Users u ON u.UserID = s.UserID;

-- GROUP BY: one line for each category.
SELECT c.CategoryName, COUNT(*) AS Products, SUM(p.Stock) AS Pieces
FROM Products p
INNER JOIN Categories c ON c.CategoryID = p.CategoryID
GROUP BY c.CategoryName;

-- LEFT JOIN: all customers, also those without a sale.
SELECT c.FirstName, c.LastName, COUNT(s.SaleID) AS Sales
FROM Customers c
LEFT JOIN Sales s ON s.CustomerID = c.CustomerID
GROUP BY c.FirstName, c.LastName;

-- ---------- 3. UPDATE: change a row ----------

-- Always write WHERE. Without it, every row changes.
UPDATE Customers SET City = 'Izmir' WHERE Phone = '05000000000';

UPDATE Products SET UnitPrice = 120 WHERE Brand = 'Practice';

-- ---------- 4. A trigger at work ----------

-- Sell 3 pieces. Nobody writes the stock here, but it goes from 10 to 7.
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice)
SELECT c.CustomerID, p.ProductID, 1, 3, p.UnitPrice
FROM Customers c, Products p
WHERE c.Phone = '05000000000' AND p.Brand = 'Practice';

SELECT ProductName, Stock FROM Products WHERE Brand = 'Practice';

-- ---------- 5. DELETE: remove a row ----------

-- First the sale, then the product and the customer. The other way round is
-- refused, because the sale still uses them (foreign key).
DELETE FROM Sales
WHERE CustomerID IN (SELECT CustomerID FROM Customers WHERE Phone = '05000000000');

-- The pieces came back: 10 again.
SELECT ProductName, Stock FROM Products WHERE Brand = 'Practice';

DELETE FROM Products WHERE Brand = 'Practice';
DELETE FROM Categories WHERE CategoryName = 'Practice';
DELETE FROM Customers WHERE Phone = '05000000000';

-- ---------- 6. Procedures: a saved command with a name ----------

EXEC sp_SearchCustomers @FirstName = 'A';
EXEC sp_SalesReport '2026-06-01', '2026-12-31';

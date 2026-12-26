-- Practice commands for ComputerShopDB.
-- Open this file in SQL Server Management Studio, choose ComputerShopDB,
-- select one command, and press F5. Go from top to bottom.
-- The script only changes the rows that it adds, and deletes them at the end.

USE ComputerShopDB;
GO

-- 1. INSERT: add a row

INSERT INTO dbo.Customers (FirstName, LastName, Phone, City)
VALUES (N'Practice', N'Person', '05000000000', N'Ankara');

INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock)
VALUES (N'Mouse', N'Peripheral', N'Practice', 100.00, 10);
GO

-- 2. SELECT: read rows

SELECT * FROM dbo.Customers;

SELECT Brand, ProductName, Stock
FROM dbo.Products
WHERE Stock <= 5
ORDER BY Stock;

SELECT FirstName, LastName
FROM dbo.Customers
WHERE FirstName LIKE N'A%';

SELECT COUNT(*) AS Sales, SUM(Quantity * UnitPrice) AS Revenue
FROM dbo.Sales;

SELECT s.SaleDate, c.FirstName, c.LastName, p.ProductName, s.Quantity, u.FullName
FROM dbo.Sales s
INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
INNER JOIN dbo.Products p ON p.ProductID = s.ProductID
INNER JOIN dbo.Users u ON u.UserID = s.UserID;

SELECT Category, COUNT(*) AS Products, SUM(Stock) AS Pieces
FROM dbo.Products
GROUP BY Category;

SELECT c.FirstName, c.LastName, COUNT(s.SaleID) AS Sales
FROM dbo.Customers c
LEFT JOIN dbo.Sales s ON s.CustomerID = c.CustomerID
GROUP BY c.FirstName, c.LastName;
GO

-- 3. UPDATE: change a row
-- Always write WHERE. Without it, every row changes.

UPDATE dbo.Customers
SET City = N'Izmir'
WHERE Phone = '05000000000';

UPDATE dbo.Products
SET UnitPrice = 120.00
WHERE Brand = N'Practice';
GO

-- 4. A trigger at work
-- Sell 3 pieces. Nobody writes the stock here, but it goes from 10 to 7.

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice)
SELECT c.CustomerID, p.ProductID, 1, 3, p.UnitPrice
FROM dbo.Customers c
INNER JOIN dbo.Products p ON p.Brand = N'Practice'
WHERE c.Phone = '05000000000';

SELECT ProductName, Stock
FROM dbo.Products
WHERE Brand = N'Practice';
GO

-- 5. DELETE: remove a row
-- First the sale, then the product and the customer.
-- The other way round is refused, because the sale still uses them.

DELETE FROM dbo.Sales
WHERE CustomerID IN (
  SELECT CustomerID FROM dbo.Customers WHERE Phone = '05000000000'
);

-- The pieces came back: 10 again.
SELECT ProductName, Stock
FROM dbo.Products
WHERE Brand = N'Practice';

DELETE FROM dbo.Products WHERE Brand = N'Practice';
DELETE FROM dbo.Customers WHERE Phone = '05000000000';
GO

-- 6. Procedures: a saved command with a name

EXEC dbo.sp_SearchCustomers @FirstName = N'A';
EXEC dbo.sp_SalesReport '2026-06-01', '2026-12-31';
GO

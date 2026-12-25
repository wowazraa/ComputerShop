-- FILE:      Database/4_SampleData/05_Sales.sql
-- PURPOSE:   Eight sales. The trigger takes the pieces out of the stock.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

-- Admin = 1, staff = 2. Customer and product numbers follow the order in 02 and 04.
-- Sales are inserted one by one.
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (1, 1, 2, 1, 18500.00, '2026-06-12 10:30:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (2, 3, 1, 1, 24500.00, '2026-07-03 14:15:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (3, 5, 2, 2,  1350.00, '2026-08-19 11:00:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (4, 7, 2, 3,   399.00, '2026-09-07 16:45:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (5, 2, 1, 1, 32000.00, '2026-10-15 09:20:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (6, 6, 2, 1,  2890.00, '2026-11-02 13:10:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (7, 9, 1, 2,  4590.00, '2026-11-21 15:40:00');
INSERT INTO Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (8, 1, 2, 1, 18500.00, '2026-12-08 10:05:00');
GO

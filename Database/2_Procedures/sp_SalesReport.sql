-- FILE:      Database/2_Procedures/sp_SalesReport.sql
-- PURPOSE:   All sales between two dates. Both days are included. The customer
--            name is optional.
-- TABLES:    Sales, Customers, Products, Users
-- JOINS:     INNER JOIN to all three, because every sale has all of them
-- USED BY:   The report Sales report (Lib/Queries/Reports.cs)
-- TRY IT:    EXEC sp_SalesReport '2026-06-01', '2026-12-31';

CREATE OR ALTER PROCEDURE sp_SalesReport
    @StartDate DATE,
    @EndDate   DATE,
    @FirstName NVARCHAR(50) = '',
    @LastName  NVARCHAR(50) = ''
AS
    SELECT s.SaleID AS [Sale No], s.SaleDate AS [Date],
           c.FirstName + ' ' + c.LastName AS [Customer],
           p.ProductName AS [Product],
           s.Quantity, s.UnitPrice AS [Unit Price],
           s.Quantity * s.UnitPrice AS [Total],
           u.FullName AS [Employee]
    FROM Sales s
    INNER JOIN Customers c ON c.CustomerID = s.CustomerID
    INNER JOIN Products p ON p.ProductID = s.ProductID
    INNER JOIN Users u ON u.UserID = s.UserID
    WHERE CAST(s.SaleDate AS DATE) BETWEEN @StartDate AND @EndDate
      AND c.FirstName LIKE @FirstName + '%'
      AND c.LastName LIKE @LastName + '%'
    ORDER BY s.SaleDate DESC;
GO

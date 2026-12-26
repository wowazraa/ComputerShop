-- FILE:      Database/2_Procedures/sp_SearchCustomers.sql
-- PURPOSE:   Finds customers whose names begin with these letters. Without
--            letters it finds everybody.
-- TABLES:    Customers
-- USED BY:   The report Customer search (Lib/Queries/Reports.cs)
-- TRY IT:    EXEC sp_SearchCustomers @FirstName = 'A';

CREATE OR ALTER PROCEDURE sp_SearchCustomers
    @FirstName NVARCHAR(50) = '',
    @LastName  NVARCHAR(50) = ''
AS
    SELECT CustomerID AS [No], FirstName AS [First Name], LastName AS [Last Name],
           Phone, Email, City
    FROM Customers
    WHERE FirstName LIKE @FirstName + '%'
      AND LastName LIKE @LastName + '%'
    ORDER BY LastName, FirstName;
GO

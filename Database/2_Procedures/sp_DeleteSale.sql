-- FILE:      Database/2_Procedures/sp_DeleteSale.sql
-- PURPOSE:   Deletes a sale in two steps: 1. INSERT a copy, 2. DELETE the sale.
-- TABLES:    Sales, Customers, Products, DeletedRecords
-- STARTS:    3_Triggers/trg_Sales_Delete.sql, which returns the stock
-- USED BY:   The button Delete on the page Sales (Lib/Queries/Sales.cs)

CREATE OR ALTER PROCEDURE sp_DeleteSale
    @SaleID    INT,
    @DeletedBy NVARCHAR(30)
AS
    -- Both steps happen, or none of them.
    BEGIN TRANSACTION;

    INSERT INTO DeletedRecords (TableName, RecordID, RecordText, DeletedBy)
    SELECT 'Sales', s.SaleID,
           CONCAT(c.FirstName, ' ', c.LastName, ', ', p.ProductName,
                  ', Qty ', s.Quantity),
           @DeletedBy
    FROM Sales s
    INNER JOIN Customers c ON c.CustomerID = s.CustomerID
    INNER JOIN Products p ON p.ProductID = s.ProductID
    WHERE s.SaleID = @SaleID;

    DELETE FROM Sales WHERE SaleID = @SaleID;

    COMMIT TRANSACTION;
GO

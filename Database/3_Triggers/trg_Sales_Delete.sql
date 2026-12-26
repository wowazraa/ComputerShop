-- FILE:      Database/3_Triggers/trg_Sales_Delete.sql
-- PURPOSE:   Returns the pieces to the stock when a sale is deleted.
-- RUNS ON:   Sales, after DELETE
-- CHANGES:   Products.Stock
-- deleted:   The sale that was just deleted.

CREATE OR ALTER TRIGGER trg_Sales_Delete ON Sales
AFTER DELETE
AS
    SET NOCOUNT ON;

    UPDATE Products
    SET Stock = Stock + (SELECT SUM(Quantity) FROM deleted
                         WHERE deleted.ProductID = Products.ProductID)
    WHERE ProductID IN (SELECT ProductID FROM deleted);
GO

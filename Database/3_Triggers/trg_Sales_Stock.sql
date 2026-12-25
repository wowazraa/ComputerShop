-- FILE:      Database/3_Triggers/trg_Sales_Stock.sql
-- PURPOSE:   Keeps the stock right when a sale is added or changed.
-- RUNS ON:   Sales, after INSERT and UPDATE
-- CHANGES:   Products.Stock. It cannot go below 0: the CHECK in the table
--            Products refuses it, and then the sale is not saved either.
-- deleted:   The sale as it was before. Empty when a sale is new.
-- inserted:  The sale as it is now.
-- EXAMPLE:   Stock 10, a sale of 2 becomes 5: 10 + 2 - 5 = 7

CREATE OR ALTER TRIGGER trg_Sales_Stock ON Sales
AFTER INSERT, UPDATE
AS
    SET NOCOUNT ON;

    -- 1. The pieces of the old sale go back.
    UPDATE Products
    SET Stock = Stock + (SELECT SUM(Quantity) FROM deleted
                         WHERE deleted.ProductID = Products.ProductID)
    WHERE ProductID IN (SELECT ProductID FROM deleted);

    -- 2. The pieces of the new sale go out.
    UPDATE Products
    SET Stock = Stock - (SELECT SUM(Quantity) FROM inserted
                         WHERE inserted.ProductID = Products.ProductID)
    WHERE ProductID IN (SELECT ProductID FROM inserted);
GO

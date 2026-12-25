-- FILE:      Database/1_Tables/05_Sales.sql
-- PURPOSE:   One row for each sale: who bought what, how many, at which price.
-- LINKS TO:  Customers, Products, Users
-- TRIGGERS:  3_Triggers/trg_Sales_Stock.sql, 3_Triggers/trg_Sales_Delete.sql
-- USED BY:   Lib/Queries/Sales.cs

CREATE TABLE Sales
(
    SaleID     INT IDENTITY(1, 1) PRIMARY KEY,
    CustomerID INT            NOT NULL,          -- who bought it
    ProductID  INT            NOT NULL,          -- what was sold
    UserID     INT            NOT NULL,          -- who sold it
    Quantity   INT            NOT NULL DEFAULT 1 CHECK (Quantity > 0),
    UnitPrice  DECIMAL(10, 2) NOT NULL CHECK (UnitPrice > 0),  -- price on that day
    SaleDate   DATETIME       NOT NULL DEFAULT GETDATE(),      -- now

    CONSTRAINT FK_Sales_Customers
        FOREIGN KEY (CustomerID) REFERENCES Customers (CustomerID),
    CONSTRAINT FK_Sales_Products
        FOREIGN KEY (ProductID) REFERENCES Products (ProductID),
    CONSTRAINT FK_Sales_Users
        FOREIGN KEY (UserID) REFERENCES Users (UserID)
);

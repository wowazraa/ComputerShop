-- FILE:      Database/1_Tables/04_Products.sql
-- PURPOSE:   Everything the shop sells, with price and stock.
-- LINKS TO:  Categories
-- LINKED BY: Sales
-- USED BY:   Lib/Queries/Products.cs

CREATE TABLE Products
(
    ProductID   INT IDENTITY(1, 1) PRIMARY KEY,
    CategoryID  INT            NOT NULL,
    Brand       NVARCHAR(50)   NOT NULL,
    ProductName NVARCHAR(100)  NOT NULL,
    UnitPrice   DECIMAL(10, 2) NOT NULL CHECK (UnitPrice > 0),
    Stock       INT            NOT NULL DEFAULT 0 CHECK (Stock >= 0),
    ImageUrl    NVARCHAR(200)  NULL,

    UNIQUE (Brand, ProductName),                 -- no product twice

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryID) REFERENCES Categories (CategoryID)
);

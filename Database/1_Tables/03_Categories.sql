-- FILE:      Database/1_Tables/03_Categories.sql
-- PURPOSE:   The groups of products, for example Laptop.
-- LINKED BY: Products
-- USED BY:   Lib/Queries/Categories.cs

CREATE TABLE Categories
(
    CategoryID   INT IDENTITY(1, 1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);

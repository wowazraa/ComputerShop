-- FILE:      Database/1_Tables/02_Customers.sql
-- PURPOSE:   People who buy something or bring in a device.
-- LINKED BY: Sales, ServiceRecords
-- USED BY:   Lib/Queries/Customers.cs

CREATE TABLE Customers
(
    CustomerID INT IDENTITY(1, 1) PRIMARY KEY,
    FirstName  NVARCHAR(50)  NOT NULL,
    LastName   NVARCHAR(50)  NOT NULL,
    Phone      VARCHAR(11)   NOT NULL UNIQUE     -- one phone, one customer
        CHECK (Phone LIKE '0%' AND LEN(Phone) = 11),
    Email      NVARCHAR(100) NULL,               -- NULL = may be empty
    City       NVARCHAR(50)  NULL,
    ImageUrl   NVARCHAR(200) NULL                -- address of the picture
);

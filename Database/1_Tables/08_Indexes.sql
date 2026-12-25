-- FILE:      Database/1_Tables/08_Indexes.sql
-- PURPOSE:   Makes searching faster, like the index at the end of a book.
--            Primary keys and UNIQUE columns already have one.
-- TABLES:    Customers, Products, Sales, ServiceRecords

CREATE INDEX IX_Customers_Name ON Customers (LastName, FirstName);
CREATE INDEX IX_Products_CategoryID ON Products (CategoryID);
CREATE INDEX IX_Sales_SaleDate ON Sales (SaleDate);
CREATE INDEX IX_Sales_CustomerID ON Sales (CustomerID);
CREATE INDEX IX_Sales_ProductID ON Sales (ProductID);
CREATE INDEX IX_Service_Status ON ServiceRecords (Status);
CREATE INDEX IX_Service_CustomerID ON ServiceRecords (CustomerID);

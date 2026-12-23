-- Run this script once. If ComputerShopDB already exists, delete it first.
CREATE DATABASE ComputerShopDB;
GO
ALTER DATABASE ComputerShopDB SET RECOVERY SIMPLE;
GO
USE ComputerShopDB;
GO

CREATE TABLE dbo.Users (
  UserID INT IDENTITY(1,1) PRIMARY KEY,
  UserName NVARCHAR(30) NOT NULL UNIQUE CHECK (LEN(UserName) >= 3),
  Password NVARCHAR(50) NOT NULL CHECK (LEN(Password) >= 1),
  FullName NVARCHAR(100) NOT NULL CHECK (LEN(FullName) >= 1),
  IsAdmin BIT NOT NULL DEFAULT 0,
  CanRead BIT NOT NULL DEFAULT 0,
  CanInsert BIT NOT NULL DEFAULT 0,
  CanUpdate BIT NOT NULL DEFAULT 0,
  CanDelete BIT NOT NULL DEFAULT 0,
  CHECK (CanRead = 1 OR (CanInsert = 0 AND CanUpdate = 0 AND CanDelete = 0)),
  CHECK (IsAdmin = 0 OR (CanRead = 1 AND CanInsert = 1 AND CanUpdate = 1 AND CanDelete = 1))
);

CREATE TABLE dbo.Customers (
  CustomerID INT IDENTITY(1,1) PRIMARY KEY,
  FirstName NVARCHAR(50) NOT NULL CHECK (LEN(FirstName) >= 1),
  LastName NVARCHAR(50) NOT NULL CHECK (LEN(LastName) >= 1),
  Phone VARCHAR(11) NOT NULL UNIQUE CHECK (LEN(Phone) = 11 AND LEFT(Phone, 1) = '0'),
  Email NVARCHAR(100) NULL,
  City NVARCHAR(50) NULL
);

CREATE TABLE dbo.Products (
  ProductID INT IDENTITY(1,1) PRIMARY KEY,
  ProductName NVARCHAR(100) NOT NULL CHECK (LEN(ProductName) >= 1),
  Category NVARCHAR(30) NOT NULL
    CHECK (Category IN (N'Desktop', N'Laptop', N'Component', N'Peripheral')),
  Brand NVARCHAR(50) NOT NULL CHECK (LEN(Brand) >= 1),
  UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0),
  Stock INT NOT NULL DEFAULT 0 CHECK (Stock >= 0),
  UNIQUE (Brand, ProductName)
);

CREATE TABLE dbo.Sales (
  SaleID INT IDENTITY(1,1) PRIMARY KEY,
  CustomerID INT NOT NULL REFERENCES dbo.Customers(CustomerID),
  ProductID INT NOT NULL REFERENCES dbo.Products(ProductID),
  UserID INT NOT NULL REFERENCES dbo.Users(UserID),
  Quantity INT NOT NULL DEFAULT 1 CHECK (Quantity > 0),
  UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0),
  SaleDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.ServiceRecords (
  ServiceID INT IDENTITY(1,1) PRIMARY KEY,
  CustomerID INT NOT NULL REFERENCES dbo.Customers(CustomerID),
  UserID INT NOT NULL REFERENCES dbo.Users(UserID),
  DeviceName NVARCHAR(100) NOT NULL CHECK (LEN(DeviceName) >= 1),
  SerialNo NVARCHAR(50) NULL,
  FaultDescription NVARCHAR(500) NOT NULL CHECK (LEN(FaultDescription) >= 1),
  IsUnderWarranty BIT NOT NULL DEFAULT 0,
  Status NVARCHAR(20) NOT NULL DEFAULT N'Waiting'
    CHECK (Status IN (N'Waiting', N'In Progress', N'Completed', N'Delivered')),
  ServiceFee DECIMAL(10,2) NOT NULL DEFAULT 0 CHECK (ServiceFee >= 0),
  ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
  DeliveryDate DATETIME NULL,
  CHECK (DeliveryDate IS NULL OR DeliveryDate >= ReceivedDate),
  CHECK (IsUnderWarranty = 0 OR ServiceFee = 0)
);

CREATE TABLE dbo.DeletedRecords (
  DeletedID INT IDENTITY(1,1) PRIMARY KEY,
  TableName NVARCHAR(30) NOT NULL
    CHECK (TableName IN (N'Sales', N'ServiceRecords')),
  RecordID INT NOT NULL,
  RecordText NVARCHAR(500) NOT NULL,
  DeletedBy NVARCHAR(30) NOT NULL,
  DeletedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE INDEX IX_Customers_Name ON dbo.Customers(LastName, FirstName);
CREATE INDEX IX_Sales_SaleDate ON dbo.Sales(SaleDate);
CREATE INDEX IX_Sales_CustomerID ON dbo.Sales(CustomerID);
CREATE INDEX IX_Sales_ProductID ON dbo.Sales(ProductID);
CREATE INDEX IX_Service_Status ON dbo.ServiceRecords(Status);
CREATE INDEX IX_Service_CustomerID ON dbo.ServiceRecords(CustomerID);
GO

-- After a sale is added or changed, update stock.
-- The form saves one sale at a time.
CREATE TRIGGER dbo.trg_Sales_Stock ON dbo.Sales
FOR INSERT, UPDATE
AS
BEGIN
  DECLARE @OldProductID INT, @OldQty INT;
  DECLARE @NewProductID INT, @NewQty INT;

  SELECT @OldProductID = ProductID, @OldQty = Quantity FROM deleted;
  SELECT @NewProductID = ProductID, @NewQty = Quantity FROM inserted;

  -- On update, give the old quantity back. On insert, deleted is empty.
  IF @OldProductID IS NOT NULL
    UPDATE dbo.Products SET Stock = Stock + @OldQty WHERE ProductID = @OldProductID;

  UPDATE dbo.Products SET Stock = Stock - @NewQty WHERE ProductID = @NewProductID;
END
GO

-- Return stock, then delete the sale.
CREATE TRIGGER dbo.trg_Sales_Delete ON dbo.Sales
INSTEAD OF DELETE
AS
BEGIN
  DECLARE @ProductID INT, @Qty INT, @SaleID INT;

  SELECT @SaleID = SaleID, @ProductID = ProductID, @Qty = Quantity FROM deleted;

  UPDATE dbo.Products SET Stock = Stock + @Qty WHERE ProductID = @ProductID;
  DELETE FROM dbo.Sales WHERE SaleID = @SaleID;
END
GO

-- If status becomes Delivered, write today's date. Otherwise clear the date.
CREATE TRIGGER dbo.trg_Service_Status ON dbo.ServiceRecords
FOR UPDATE
AS
BEGIN
  DECLARE @ServiceID INT, @NewStatus NVARCHAR(20), @OldStatus NVARCHAR(20);

  SELECT @ServiceID = ServiceID, @NewStatus = Status FROM inserted;
  SELECT @OldStatus = Status FROM deleted;

  IF @NewStatus <> @OldStatus
  BEGIN
    IF @NewStatus = N'Delivered'
      UPDATE dbo.ServiceRecords SET DeliveryDate = GETDATE() WHERE ServiceID = @ServiceID;
    ELSE
      UPDATE dbo.ServiceRecords SET DeliveryDate = NULL WHERE ServiceID = @ServiceID;
  END
END
GO

-- Report 1: search customers by first name, last name, or both
CREATE PROCEDURE dbo.sp_SearchCustomers
  @FirstName NVARCHAR(50) = NULL,
  @LastName NVARCHAR(50) = NULL
AS
BEGIN
  IF @FirstName IS NULL SET @FirstName = N'';
  IF @LastName IS NULL SET @LastName = N'';

  SELECT CustomerID AS [No], FirstName AS [First Name], LastName AS [Last Name],
         Phone, Email, City
  FROM dbo.Customers
  WHERE FirstName LIKE @FirstName + N'%'
    AND LastName LIKE @LastName + N'%'
  ORDER BY LastName, FirstName;
END
GO

-- Report 2: sales between two dates, with optional customer name search
CREATE PROCEDURE dbo.sp_SalesReport
  @StartDate DATE,
  @EndDate DATE,
  @FirstName NVARCHAR(50) = NULL,
  @LastName NVARCHAR(50) = NULL
AS
BEGIN
  IF @FirstName IS NULL SET @FirstName = N'';
  IF @LastName IS NULL SET @LastName = N'';

  SELECT s.SaleID AS [Sale No], s.SaleDate AS [Date],
         c.FirstName + N' ' + c.LastName AS [Customer],
         p.ProductName AS [Product],
         s.Quantity, s.UnitPrice AS [Unit Price],
         s.Quantity * s.UnitPrice AS [Total],
         u.FullName AS [Employee]
  FROM dbo.Sales s
  INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
  INNER JOIN dbo.Products p ON p.ProductID = s.ProductID
  INNER JOIN dbo.Users u ON u.UserID = s.UserID
  WHERE CAST(s.SaleDate AS DATE) >= @StartDate
    AND CAST(s.SaleDate AS DATE) <= @EndDate
    AND c.FirstName LIKE @FirstName + N'%'
    AND c.LastName LIKE @LastName + N'%'
  ORDER BY s.SaleDate DESC;
END
GO

-- Copy the sale to DeletedRecords, then delete it. The delete trigger returns stock.
CREATE PROCEDURE dbo.sp_DeleteSale
  @SaleID INT,
  @DeletedBy NVARCHAR(30)
AS
BEGIN
  BEGIN TRANSACTION;

  INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy)
  SELECT N'Sales', s.SaleID,
         c.FirstName + N' ' + c.LastName + N', ' + p.ProductName + N', Qty ' + CAST(s.Quantity AS NVARCHAR(10)),
         @DeletedBy
  FROM dbo.Sales s
  INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
  INNER JOIN dbo.Products p ON p.ProductID = s.ProductID
  WHERE s.SaleID = @SaleID;

  DELETE FROM dbo.Sales WHERE SaleID = @SaleID;

  COMMIT TRANSACTION;
END
GO

-- Copy the service record to DeletedRecords, then delete it.
CREATE PROCEDURE dbo.sp_DeleteService
  @ServiceID INT,
  @DeletedBy NVARCHAR(30)
AS
BEGIN
  BEGIN TRANSACTION;

  INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy)
  SELECT N'ServiceRecords', s.ServiceID,
         c.FirstName + N' ' + c.LastName + N', ' + s.DeviceName + N', ' + s.Status,
         @DeletedBy
  FROM dbo.ServiceRecords s
  INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
  WHERE s.ServiceID = @ServiceID;

  DELETE FROM dbo.ServiceRecords WHERE ServiceID = @ServiceID;

  COMMIT TRANSACTION;
END
GO

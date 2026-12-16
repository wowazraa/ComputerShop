USE ComputerShopDB;
GO

INSERT INTO dbo.Users
  (UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete)
VALUES (N'Admin', N'Admin123!', N'System Administrator', 1, 1, 1, 1, 1);

INSERT INTO dbo.Users
  (UserName, Password, FullName, CanRead, CanInsert)
VALUES (N'staff', N'1234', N'Demo Employee', 1, 1);
GO

INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) VALUES
(N'Ahmet',  N'Yılmaz', N'05321110001', N'ahmet.yilmaz@mail.com', N'İstanbul'),
(N'Ayşe',   N'Demir',  N'05332220002', N'ayse.demir@mail.com',   N'Ankara'),
(N'Mehmet', N'Özkan',  N'05343330003', N'mehmet.ozkan@mail.com', N'İzmir'),
(N'Fatma',  N'Şahin',  N'05354440004', N'fatma.sahin@mail.com',  N'Bursa'),
(N'Ali',    N'Çelik',  N'05365550005', NULL,                     N'Antalya'),
(N'Zeynep', N'Işık',   N'05376660006', N'zeynep.isik@mail.com',  N'Eskişehir'),
(N'İsmail', N'Kaya',   N'05387770007', N'ismail.kaya@mail.com',  N'Konya'),
(N'Elif',   N'Aydın',  N'05398880008', N'elif.aydin@mail.com',   N'Trabzon');
GO

INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock, WarrantyMonths) VALUES
(N'OptiPlex 7090',    N'Desktop',    N'Dell',     18500.00, 15, 36),
(N'ROG Strix GT15',   N'Desktop',    N'Asus',     32000.00,  8, 24),
(N'ThinkPad E14',     N'Laptop',     N'Lenovo',   24500.00, 10, 24),
(N'Pavilion 15',      N'Laptop',     N'HP',       17900.00,  5, 12),
(N'16GB DDR4 RAM',    N'Component',  N'Kingston',  1350.00, 25, 36),
(N'970 EVO 1TB',      N'Component',  N'Samsung',   2890.00, 18, 36),
(N'M185 Mouse',       N'Peripheral', N'Logitech',   399.00, 40, 24),
(N'K380 Keyboard',    N'Peripheral', N'Logitech',   890.00,  3, 12),
(N'24MP60G Monitor',  N'Peripheral', N'LG',        4590.00, 12, 24),
(N'GeForce GTX 1650', N'Component',  N'MSI',       8750.00,  2, 24);
GO

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 1, p.UnitPrice, CAST('2026-06-12T10:30:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Dell' AND p.ProductName = N'OptiPlex 7090'
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05321110001';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 1, p.UnitPrice, CAST('2026-07-03T14:15:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Lenovo' AND p.ProductName = N'ThinkPad E14'
JOIN dbo.Users u ON u.UserName = N'Admin'
WHERE c.Phone = N'05332220002';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 2, p.UnitPrice, CAST('2026-08-19T11:00:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Kingston' AND p.ProductName = N'16GB DDR4 RAM'
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05343330003';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 3, p.UnitPrice, CAST('2026-09-07T16:45:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Logitech' AND p.ProductName = N'M185 Mouse'
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05354440004';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 1, p.UnitPrice, CAST('2026-10-15T09:20:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Asus' AND p.ProductName = N'ROG Strix GT15'
JOIN dbo.Users u ON u.UserName = N'Admin'
WHERE c.Phone = N'05365550005';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 1, p.UnitPrice, CAST('2026-11-02T13:10:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Samsung' AND p.ProductName = N'970 EVO 1TB'
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05376660006';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 2, p.UnitPrice, CAST('2026-11-21T15:40:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'LG' AND p.ProductName = N'24MP60G Monitor'
JOIN dbo.Users u ON u.UserName = N'Admin'
WHERE c.Phone = N'05387770007';

INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
SELECT c.CustomerID, p.ProductID, u.UserID, 1, p.UnitPrice, CAST('2026-12-08T10:05:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Products p ON p.Brand = N'Dell' AND p.ProductName = N'OptiPlex 7090'
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05398880008';
GO

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate)
SELECT c.CustomerID, u.UserID, N'HP Pavilion 15', N'SN-HP-4410', N'Screen flickers after startup',
       0, N'Waiting', 450.00, CAST('2026-11-02T09:00:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05332220002';

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate)
SELECT c.CustomerID, u.UserID, N'Brother HL Printer', NULL, N'Paper jam on every page',
       1, N'Waiting', 0.00, CAST('2026-12-01T11:30:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05398880008';

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate)
SELECT c.CustomerID, u.UserID, N'Custom Desktop PC', NULL, N'Computer does not turn on',
       0, N'In Progress', 750.00, CAST('2026-10-18T14:00:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'Admin'
WHERE c.Phone = N'05343330003';

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate)
SELECT c.CustomerID, u.UserID, N'Lenovo ThinkPad E14', N'SN-LN-2291', N'Keyboard misses some letters',
       1, N'Completed', 0.00, CAST('2026-09-22T10:15:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05354440004';

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate)
SELECT c.CustomerID, u.UserID, N'Dell OptiPlex 7090', N'SN-DL-1008', N'Hard disk makes a grinding noise',
       0, N'Delivered', 600.00,
       CAST('2026-08-10T09:00:00' AS datetime),
       CAST('2026-08-18T15:30:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'Admin'
WHERE c.Phone = N'05365550005';

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate)
SELECT c.CustomerID, u.UserID, N'Acer Aspire Laptop', N'SN-AC-7730', N'Battery drains in under one hour',
       1, N'Delivered', 0.00,
       CAST('2026-07-06T13:45:00' AS datetime),
       CAST('2026-07-20T16:00:00' AS datetime)
FROM dbo.Customers c
JOIN dbo.Users u ON u.UserName = N'staff'
WHERE c.Phone = N'05376660006';
GO

-- Run this file as UTF-8 so Turkish names stay correct.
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

INSERT INTO dbo.Products (ProductName, Category, Brand, UnitPrice, Stock) VALUES
(N'OptiPlex 7090',    N'Desktop',    N'Dell',     18500.00, 15),
(N'ROG Strix GT15',   N'Desktop',    N'Asus',     32000.00,  8),
(N'ThinkPad E14',     N'Laptop',     N'Lenovo',   24500.00, 10),
(N'Pavilion 15',      N'Laptop',     N'HP',       17900.00,  5),
(N'16GB DDR4 RAM',    N'Component',  N'Kingston',  1350.00, 25),
(N'970 EVO 1TB',      N'Component',  N'Samsung',   2890.00, 18),
(N'M185 Mouse',       N'Peripheral', N'Logitech',   399.00, 40),
(N'K380 Keyboard',    N'Peripheral', N'Logitech',   890.00,  3),
(N'24MP60G Monitor',  N'Peripheral', N'LG',        4590.00, 12),
(N'GeForce GTX 1650', N'Component',  N'MSI',       8750.00,  2);
GO

-- Admin = 1, staff = 2. Customer and product IDs follow the insert order above.
-- Sales are inserted one by one. The stock trigger also supports a multi-row insert.
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (1, 1, 2, 1, 18500.00, '2026-06-12 10:30:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (2, 3, 1, 1, 24500.00, '2026-07-03 14:15:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (3, 5, 2, 2,  1350.00, '2026-08-19 11:00:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (4, 7, 2, 3,   399.00, '2026-09-07 16:45:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (5, 2, 1, 1, 32000.00, '2026-10-15 09:20:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (6, 6, 2, 1,  2890.00, '2026-11-02 13:10:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (7, 9, 1, 2,  4590.00, '2026-11-21 15:40:00');
INSERT INTO dbo.Sales (CustomerID, ProductID, UserID, Quantity, UnitPrice, SaleDate)
VALUES (8, 1, 2, 1, 18500.00, '2026-12-08 10:05:00');
GO

INSERT INTO dbo.ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate)
VALUES
(2, 2, N'HP Pavilion 15',       N'SN-HP-4410', N'Screen flickers after startup',     0, N'Waiting',     450.00, '2026-11-02 09:00:00', NULL),
(8, 2, N'Brother HL Printer',   NULL,          N'Paper jam on every page',          1, N'Waiting',       0.00, '2026-12-01 11:30:00', NULL),
(3, 1, N'Custom Desktop PC',    NULL,          N'Computer does not turn on',        0, N'In Progress', 750.00, '2026-10-18 14:00:00', NULL),
(4, 2, N'Lenovo ThinkPad E14',  N'SN-LN-2291', N'Keyboard misses some letters',     1, N'Completed',     0.00, '2026-09-22 10:15:00', NULL),
(5, 1, N'Dell OptiPlex 7090',   N'SN-DL-1008', N'Hard disk makes a grinding noise', 0, N'Delivered',   600.00, '2026-08-10 09:00:00', '2026-08-18 15:30:00'),
(6, 2, N'Acer Aspire Laptop',   N'SN-AC-7730', N'Battery drains in under one hour', 1, N'Delivered',     0.00, '2026-07-06 13:45:00', '2026-07-20 16:00:00');
GO

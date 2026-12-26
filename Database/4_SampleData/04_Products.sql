-- FILE:      Database/4_SampleData/04_Products.sql
-- PURPOSE:   Ten products of all four categories. Their pictures are in
--            Buckets/products.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

INSERT INTO Products
  (ProductName, CategoryID, Brand, UnitPrice, Stock, ImageUrl) VALUES
(N'OptiPlex 7090',    1, N'Dell',     18500.00, 15,
  N'products/dell-optiplex-7090.jpg'),
(N'ROG Strix GT15',   1, N'Asus',     32000.00,  8,
  N'products/asus-rog-strix-gt15.jpg'),
(N'ThinkPad E14',     2, N'Lenovo',   24500.00, 10,
  N'products/lenovo-thinkpad-e14.jpg'),
(N'Pavilion 15',      2, N'HP',       17900.00,  5,
  N'products/hp-pavilion-15.jpg'),
(N'16GB DDR4 RAM',    3, N'Kingston',  1350.00, 25,
  N'products/kingston-16gb-ddr4-ram.jpg'),
(N'970 EVO 1TB',      3, N'Samsung',   2890.00, 18,
  N'products/samsung-970-evo-1tb.jpg'),
(N'M185 Mouse',       4, N'Logitech',   399.00, 40,
  N'products/logitech-m185-mouse.jpg'),
(N'K380 Keyboard',    4, N'Logitech',   890.00,  3,
  N'products/logitech-k380-keyboard.jpg'),
(N'24MP60G Monitor',  4, N'LG',        4590.00, 12,
  N'products/lg-24mp60g-monitor.jpg'),
(N'GeForce GTX 1650', 3, N'MSI',       8750.00,  2,
  N'products/msi-geforce-gtx-1650.jpg');
GO

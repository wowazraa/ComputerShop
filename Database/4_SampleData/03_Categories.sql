-- FILE:      Database/4_SampleData/03_Categories.sql
-- PURPOSE:   Four groups. Their numbers are 1, 2, 3 and 4, in this order.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

INSERT INTO Categories (CategoryName) VALUES
('Desktop'),
('Laptop'),
('Component'),
('Peripheral');
GO

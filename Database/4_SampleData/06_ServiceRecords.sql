-- FILE:      Database/4_SampleData/06_ServiceRecords.sql
-- PURPOSE:   Six repairs, with every status at least once.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

INSERT INTO ServiceRecords
  (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, IsUnderWarranty, Status, ServiceFee, ReceivedDate, DeliveryDate)
VALUES
(2, 2, N'HP Pavilion 15',       N'SN-HP-4410', N'Screen flickers after startup',     0, N'Waiting',     450.00, '2026-11-02 09:00:00', NULL),
(8, 2, N'Brother HL Printer',   NULL,          N'Paper jam on every page',          1, N'Waiting',       0.00, '2026-12-01 11:30:00', NULL),
(3, 1, N'Custom Desktop PC',    NULL,          N'Computer does not turn on',        0, N'In Progress', 750.00, '2026-10-18 14:00:00', NULL),
(4, 2, N'Lenovo ThinkPad E14',  N'SN-LN-2291', N'Keyboard misses some letters',     1, N'Completed',     0.00, '2026-09-22 10:15:00', NULL),
(5, 1, N'Dell OptiPlex 7090',   N'SN-DL-1008', N'Hard disk makes a grinding noise', 0, N'Delivered',   600.00, '2026-08-10 09:00:00', '2026-08-18 15:30:00'),
(6, 2, N'Acer Aspire Laptop',   N'SN-AC-7730', N'Battery drains in under one hour', 1, N'Delivered',     0.00, '2026-07-06 13:45:00', '2026-07-20 16:00:00');
GO

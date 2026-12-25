-- FILE:      Database/4_SampleData/01_Users.sql
-- PURPOSE:   Two accounts: the admin, and a staff account that may view and add.
-- WHEN:      Install.ps1 runs this folder only while the table Users is empty.

INSERT INTO Users
  (UserName, Password, FullName, IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete)
VALUES (N'Admin', N'Admin123!', N'System Administrator', 1, 1, 1, 1, 1);

INSERT INTO Users
  (UserName, Password, FullName, CanRead, CanInsert)
VALUES (N'staff', N'1234', N'Demo Employee', 1, 1);
GO

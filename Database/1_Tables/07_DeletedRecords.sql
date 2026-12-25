-- FILE:      Database/1_Tables/07_DeletedRecords.sql
-- PURPOSE:   A short copy of every deleted sale and repair.
-- LINKS TO:  Nothing. The original row is gone, so there is nothing to link to.
-- FILLED BY: 2_Procedures/sp_DeleteSale.sql, 2_Procedures/sp_DeleteService.sql
-- USED BY:   Lib/Queries/Deleted.cs

CREATE TABLE DeletedRecords
(
    DeletedID  INT IDENTITY(1, 1) PRIMARY KEY,
    TableName  NVARCHAR(30)  NOT NULL,           -- Sales or ServiceRecords
    RecordID   INT           NOT NULL,           -- its old number
    RecordText NVARCHAR(500) NOT NULL,           -- what it was
    DeletedBy  NVARCHAR(30)  NOT NULL,           -- user name
    DeletedAt  DATETIME      NOT NULL DEFAULT GETDATE()
);

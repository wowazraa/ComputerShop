-- FILE:      Database/2_Procedures/sp_DeleteService.sql
-- PURPOSE:   Deletes a repair in two steps: 1. INSERT a copy, 2. DELETE the repair.
-- TABLES:    ServiceRecords, Customers, DeletedRecords
-- USED BY:   The button Delete on the page Service (Lib/Queries/Services.cs)

CREATE OR ALTER PROCEDURE sp_DeleteService
    @ServiceID INT,
    @DeletedBy NVARCHAR(30)
AS
    -- Both steps happen, or none of them.
    BEGIN TRANSACTION;

    INSERT INTO DeletedRecords (TableName, RecordID, RecordText, DeletedBy)
    SELECT 'ServiceRecords', r.ServiceID,
           CONCAT(c.FirstName, ' ', c.LastName, ', ', r.DeviceName, ', ', r.Status),
           @DeletedBy
    FROM ServiceRecords r
    INNER JOIN Customers c ON c.CustomerID = r.CustomerID
    WHERE r.ServiceID = @ServiceID;

    DELETE FROM ServiceRecords WHERE ServiceID = @ServiceID;

    COMMIT TRANSACTION;
GO

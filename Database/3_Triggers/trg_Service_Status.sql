-- FILE:      Database/3_Triggers/trg_Service_Status.sql
-- PURPOSE:   Writes the delivery date when a repair is delivered, and removes it
--            when the status goes back.
-- RUNS ON:   ServiceRecords, after UPDATE
-- CHANGES:   ServiceRecords.DeliveryDate
-- inserted:  The repair as it is now.

CREATE OR ALTER TRIGGER trg_Service_Status ON ServiceRecords
AFTER UPDATE
AS
    SET NOCOUNT ON;

    -- Delivered and no date yet: write the date of today.
    UPDATE ServiceRecords
    SET DeliveryDate = GETDATE()
    WHERE Status = 'Delivered' AND DeliveryDate IS NULL
      AND ServiceID IN (SELECT ServiceID FROM inserted);

    -- Not delivered: there is no date.
    UPDATE ServiceRecords
    SET DeliveryDate = NULL
    WHERE Status <> 'Delivered'
      AND ServiceID IN (SELECT ServiceID FROM inserted);
GO

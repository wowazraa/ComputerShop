-- FILE:      Database/1_Tables/06_ServiceRecords.sql
-- PURPOSE:   One row for each device that a customer brings in for repair.
-- LINKS TO:  Customers, Users. There is no link to Products, because the device
--            may come from another shop. So its name is written as text.
-- TRIGGER:   3_Triggers/trg_Service_Status.sql writes DeliveryDate
-- USED BY:   Lib/Queries/Services.cs

CREATE TABLE ServiceRecords
(
    ServiceID        INT IDENTITY(1, 1) PRIMARY KEY,
    CustomerID       INT            NOT NULL,    -- whose device it is
    UserID           INT            NOT NULL,    -- who received it
    DeviceName       NVARCHAR(100)  NOT NULL,
    SerialNo         NVARCHAR(50)   NULL,
    FaultDescription NVARCHAR(500)  NOT NULL,
    IsUnderWarranty  BIT            NOT NULL DEFAULT 0,
    Status           NVARCHAR(20)   NOT NULL DEFAULT 'Waiting',
    ServiceFee       DECIMAL(10, 2) NOT NULL DEFAULT 0 CHECK (ServiceFee >= 0),
    ReceivedDate     DATETIME       NOT NULL DEFAULT GETDATE(),
    DeliveryDate     DATETIME       NULL,        -- empty until it is delivered

    CHECK (Status IN ('Waiting', 'In Progress', 'Completed', 'Delivered')),

    CONSTRAINT FK_ServiceRecords_Customers
        FOREIGN KEY (CustomerID) REFERENCES Customers (CustomerID),
    CONSTRAINT FK_ServiceRecords_Users
        FOREIGN KEY (UserID) REFERENCES Users (UserID)
);

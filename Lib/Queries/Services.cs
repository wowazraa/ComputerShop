// FILE:     Lib/Queries/Services.cs
// PURPOSE:  The SQL of the repairs.
// TABLES:   ServiceRecords, Customers, Users
// JOINS:    INNER JOIN to both: every repair has a customer and an employee.
// TRIGGER:  trg_Service_Status writes the delivery date when the status
//           becomes Delivered.
// PROCEDURE:sp_DeleteService copies the repair to DeletedRecords and deletes it.
// USED BY:  Lib/Adapters/ServiceAdapter.cs, Lib/Adapters/Adapter.cs,
//           Modules/ImportCatalog.cs

namespace ComputerShop
{
    internal static partial class Queries
    {
        public static readonly Source Services = new Source
        {
            Table = "ServiceRecords", Key = "ServiceID",
            Order = "ReceivedDate DESC, ServiceID DESC",
            Search = "Customer, DeviceName, SerialNo, FaultDescription",
            Write = "CustomerID, UserID, DeviceName, SerialNo, FaultDescription, " +
                    "IsUnderWarranty, ServiceFee, Status",
            Select = @"
                SELECT r.*, c.FirstName + ' ' + c.LastName AS Customer,
                    u.FullName AS Employee
                FROM ServiceRecords r
                INNER JOIN Customers c ON c.CustomerID = r.CustomerID
                INNER JOIN Users u ON u.UserID = r.UserID",
            Filters =
            {
                { "Status", "Status = @Status" },
                { "Warranty", "(@Warranty = 'Yes' AND IsUnderWarranty = 1) " +
                    "OR (@Warranty = 'No' AND IsUnderWarranty = 0)" },
                { "Since", "ReceivedDate >= @Since" }
            },
            Stats = ServiceNumbers,
            DeleteWith = "sp_DeleteService"
        };

        // Stops the same file from being imported twice.
        public const string OpenRepairs = @"
            SELECT CustomerID, DeviceName, FaultDescription
            FROM ServiceRecords WHERE Status <> 'Delivered'";

        // Also shown above the report Service.
        private const string ServiceNumbers = @"
            SELECT
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status = 'Waiting') AS Waiting,
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status = 'In Progress') AS InProgress,
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status = 'Completed') AS Completed,
                (SELECT COUNT(*) FROM ServiceRecords
                 WHERE Status = 'Delivered') AS Delivered";
    }
}

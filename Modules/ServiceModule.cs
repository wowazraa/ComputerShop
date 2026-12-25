// FILE:     Modules/ServiceModule.cs
// PURPOSE:  The Service page: devices that customers bring in for repair.
// CONNECTS: Adapter.Services (Lib/Queries/Services.cs)
// OPENED BY: Modules/ModuleCatalog.cs

namespace ComputerShop
{
    internal static class ServiceModule
    {
        // The table ServiceRecords allows only these four.
        public static readonly string[] States =
            { "Waiting", "In Progress", "Completed", "Delivered" };

        // Also used by the report Service.
        public static readonly string[] Cards =
        {
            "Waiting|Waiting|N0|" + Icons.Calendar,
            "InProgress|In progress|N0|" + Icons.Service,
            "Completed|Ready to collect|N0|" + Icons.CheckCircle,
            "Delivered|Delivered|N0|" + Icons.PackageOut
        };

        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Service", One = "service record", TitleColumn = "DeviceName",
                Note = "Devices in repair, from the first day to the delivery.",
                Data = Adapter.Services, Cards = Cards, Prepare = Prepare,
                Import = ImportCatalog.Service,
                Columns = new[]
                {
                    "ReceivedDate|Received|14|yyyy-MM-dd", "Customer|Customer|18",
                    "DeviceName|Device|23", "Status|Status|15|badge",
                    "ServiceFee|Fee*|12|N2",
                    "DeliveryDate|Delivered**|14|yyyy-MM-dd"
                },
                SearchExample = "Customer, device, serial no or fault",
                Filters = new[]
                {
                    Field.List("Status", "Status", States).WithEmpty("All"),
                    Field.List("Warranty", "Under warranty", "Yes", "No")
                        .WithEmpty("All"),
                    Field.Period("Since", "Received")
                },
                Form = new[] { Repair() },
                MoreDetails = new[]
                {
                    Field.Heading("Dates", ""),
                    Field.Date("ReceivedDate", "Received"),
                    Field.Date("DeliveryDate", "Delivered"),
                    Field.Text("Employee", "Received by", 0)
                }
            };
        }

        private static Section Repair()
        {
            return new Section("Repair", Icons.Service,
                "The device does not have to be from this shop.",
                Field.Heading("Device", "Whose device it is and what is wrong."),
                Field.Pick("CustomerID", "Customer", CustomersModule.Picker).Needed(),
                Field.Text("DeviceName", "Device name", 100).Needed()
                    .WithExample("HP Pavilion 15"),
                Field.Text("SerialNo", "Serial no", 50).WithExample("SN-HP-4410"),
                Field.LongText("FaultDescription", "Fault description", 500).Needed()
                    .WithExample("Screen flickers after startup"),
                Field.Heading("Fee and status",
                    "The delivery date is written by itself."),
                Field.Money("ServiceFee", "Fee").Needed().StartsWith(0)
                    .WithExample("450"),
                Field.List("Status", "Status", States).Needed().StartsWith(States[0]),
                Field.Check("IsUnderWarranty", "Under warranty, no fee"));
        }

        // Called after the form is filled.
        private static void Prepare(EditPage page)
        {
            FieldBox warranty = page.Box("IsUnderWarranty");
            FieldBox status = page.Box("Status");

            if (page.IsNew)
            {
                status.Locked = true;
                status.ShowNote("A new repair starts as Waiting.");
            }

            warranty.Changed += () => LockFee(page, true.Equals(warranty.Value));
            LockFee(page, true.Equals(warranty.Value));
        }

        private static void LockFee(EditPage page, bool free)
        {
            FieldBox fee = page.Box("ServiceFee");
            fee.Locked = free;

            if (free)
                fee.Value = 0m;
        }
    }
}

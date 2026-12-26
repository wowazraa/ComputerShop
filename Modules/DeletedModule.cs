// FILE:     Modules/DeletedModule.cs
// PURPOSE:  The Deleted records page: a short copy of every sale and repair
//           that was deleted, by whom and when. It can only be read.
// CONNECTS: Adapter.Deleted (Lib/Queries/Deleted.cs)
// OPENED BY: Modules/ModuleCatalog.cs

namespace ComputerShop
{
    internal static class DeletedModule
    {
        public static ListModule Create()
        {
            return new ListModule
            {
                Name = "Deleted records", TitleColumn = "Title",
                Note = "A copy of every sale and repair that was deleted.",
                Data = Adapter.Deleted,
                Cards = new[]
                {
                    "Total|Deleted records|N0|" + Icons.Archive,
                    "Sales|Sales|N0|" + Icons.Sales,
                    "Services|Service records|N0|" + Icons.Service,
                    "People|Users who deleted|N0|" + Icons.Users
                },
                Columns = new[]
                {
                    "Title|Record|16", "RecordText|What it was|44",
                    "DeletedBy|Deleted by*|18", "DeletedAt|Deleted on|16|yyyy-MM-dd"
                },
                Document = row => string.Format("{0}\n\n## Deleted\n- By: {1}\n" +
                    "- On: {2:yyyy-MM-dd HH:mm}\n- From the table: {3}",
                    row["RecordText"], row["DeletedBy"], row["DeletedAt"],
                    row["TableName"]),
                SearchExample = "Customer, product, device or user",
                Filters = new[]
                {
                    Field.List("Kind", "Kind", "Sale", "Service").WithEmpty("All"),
                    Field.Period("Since", "Deleted")
                }
            };
        }
    }
}

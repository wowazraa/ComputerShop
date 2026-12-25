// FILE:     Lib/Adapters/CategoryAdapter.cs
// PURPOSE:  Categories, and their names for lists to choose from.
// BASED ON: Lib/Adapters/TableAdapter.cs
// CONNECTS: Lib/Queries/Categories.cs
// USED BY:  Modules/, Components/Pick/, through Adapter.Categories

using System.Data;
using System.Linq;

namespace ComputerShop
{
    internal class CategoryAdapter : TableAdapter
    {
        public CategoryAdapter(Source source) : base(source)
        {
        }

        public string[] Names()
        {
            return Rows().Select(r => (string)r["CategoryName"]).ToArray();
        }

        // Shows the name and saves the number.
        public Choice[] Choices()
        {
            return Rows().Select(r => new Choice
            {
                Text = (string)r["CategoryName"], Value = r["CategoryID"]
            }).ToArray();
        }

        private DataRow[] Rows()
        {
            Check(Permission.Read);
            return DbAdapter.Query(Queries.CategoryNames)
                .Rows.Cast<DataRow>().ToArray();
        }
    }
}

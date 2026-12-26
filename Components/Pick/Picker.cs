// FILE:     Components/Pick/Picker.cs
// PURPOSE:  Describes how a record is chosen from another table: which adapter
//           reads it and which columns are shown. It holds no logic.
// FILLED BY: Modules/CustomersModule.cs, Modules/ProductsModule.cs
// USED BY:  Components/Pick/, Components/Inputs/Field.cs (Field.Pick)

using System;
using System.Data;

namespace ComputerShop
{
    internal class Picker
    {
        public string One;                      // "customer"
        public TableAdapter Data;
        public string Title;                    // column with the name
        public Func<DataRow, string> Below;     // the grey line below the name
        public string SearchExample;
        public bool Person;                     // round picture
        public Lookup FromFile;                 // how an imported file names it

        // Shows price and stock. Without stock it cannot be chosen.
        public bool ForSale;

        // Buttons above the list, for example the categories. Filter is a
        // name from Filters in Lib/Queries/.
        public string Filter;
        public Func<string[]> FilterValues = () => new string[0];

        public bool CanChoose(DataRow row)
        {
            return !ForSale || (int)row["Stock"] > 0;
        }
    }
}

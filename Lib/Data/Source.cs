// FILE:     Lib/Data/Source.cs
// PURPOSE:  Describes one table for the adapter: how to read it, what can be
//           searched, filtered and saved. It holds no logic.
// FILLED BY: The files in Lib/Queries/
// USED BY:  Lib/Adapters/, Lib/Data/Filter.cs

using System.Collections.Generic;

namespace ComputerShop
{
    internal class Source
    {
        public string Table;            // name in the database
        public string Key;              // primary key column

        // The SELECT for the list. The names below use its result columns.
        public string Select;
        public string Order;
        public string Search;           // columns for the search box
        public string Write;            // columns that Insert and Update may save
        public string Bucket;           // where its pictures are, if it has any

        // Filter name -> condition. The value is a parameter with that name.
        public Dictionary<string, string> Filters =
            new Dictionary<string, string>();

        public string Stats;            // one row for the number cards

        // Procedure that deletes a record and keeps a copy. Null = DELETE.
        public string DeleteWith;

        // Only for reports: the parameters that Select needs.
        public string Parameters;
    }
}

// FILE:     Lib/Data/Record.cs
// PURPOSE:  The values of one row, by column name. Forms fill it and the
//           adapters write it to the database.
// EXAMPLE:  new Record { { "City", "Ankara" } }
// USED BY:  Lib/, Pages/EditPage.cs

using System;
using System.Collections.Generic;

namespace ComputerShop
{
    internal class Record : Dictionary<string, object>
    {
        public Record() : base(StringComparer.OrdinalIgnoreCase)
        {
        }

        public Record(Record other)
            : base(other, StringComparer.OrdinalIgnoreCase)
        {
        }

        // The text of a column, or "" when it is missing or empty.
        public string Text(string column)
        {
            object value;
            return TryGetValue(column, out value) && value != null
                ? value.ToString() : "";
        }
    }
}

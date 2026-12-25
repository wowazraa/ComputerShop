// FILE:     Lib/Data/Filter.cs
// PURPOSE:  The one filter system for every list: search text plus any number
//           of named filters. Works the same for all tables.
// EXAMPLE:  new Filter { Search = "hp" }.With("Category", "Laptop")
// CONNECTS: Lib/Data/Source.cs (which filters a table knows)
// USED BY:  Components/Inputs/FilterBar.cs makes it, Lib/Adapters/TableAdapter.cs uses it

using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerShop
{
    internal class Filter
    {
        private readonly Record values = new Record();

        public string Search;

        // Empty values are ignored, so an unused filter changes nothing.
        public Filter With(string name, object value)
        {
            if (value != null && value.ToString() != "")
                values[name] = value;

            return this;
        }

        // The value of one filter, or null. Reports use this.
        public object Value(string name)
        {
            object value;
            return values.TryGetValue(name, out value) ? value : null;
        }

        // Builds the WHERE part and adds its values to the parameters.
        public string ToSql(Source source, Record parameters)
        {
            List<string> conditions = new List<string>();
            string search = (Search ?? "").Trim();

            if (search != "")
            {
                parameters["Search"] = "%" + Escape(search) + "%";
                conditions.Add("(" + string.Join(" OR ",
                    Columns(source.Search).Select(c => c + " LIKE @Search")) + ")");
            }

            foreach (KeyValuePair<string, object> value in values)
            {
                string condition;
                if (!source.Filters.TryGetValue(value.Key, out condition))
                    throw new ArgumentException(source.Table +
                        " has no filter called " + value.Key + ".");

                parameters[value.Key] = value.Value;
                conditions.Add(condition);
            }

            return conditions.Count == 0
                ? "" : " WHERE " + string.Join(" AND ", conditions);
        }

        public static string[] Columns(string list)
        {
            return list.Split(',').Select(c => c.Trim()).ToArray();
        }

        // Typed characters such as % must be found as normal text.
        private static string Escape(string text)
        {
            return text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }
    }
}

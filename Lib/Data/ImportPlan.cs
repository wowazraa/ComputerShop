// FILE:     Lib/Data/ImportPlan.cs
// PURPOSE:  Describes one kind of file that can be imported: its columns, two
//           or more example lines, and how a record is recognised that is
//           already there. It holds no SQL and no screen.
// FILLED BY: Modules/ImportCatalog.cs
// USED BY:  Lib/Adapters/ImportAdapter.cs, Lib/Tools/ImportReader.cs,
//           Lib/Tools/SampleFile.cs, Pages/ImportDialog.cs, Pages/TransferPage.cs

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ComputerShop
{
    // Checks one line together with the lines before it. It gets the values and
    // the records they point to, and returns what is wrong, or null.
    internal delegate string LineRule(Record values, Dictionary<string, DataRow> found);

    // A record of another table that a file names by a text, for example the
    // customer of a sale by the phone number. The SELECT gives the id, then
    // this text, then more columns that help to find it.
    internal class Lookup
    {
        public string Label;            // heading in the file: "Customer phone"
        public string Many;             // "customers"
        public string Hint;
        public string Sql;
        public bool IsPhone;
    }

    internal class ImportPlan
    {
        public string Name;             // "Products"
        public string One, Many;        // "product", "products"
        public string Glyph, Note;
        public TableAdapter Data;       // saves the records
        public Field[] Columns;         // the same fields as in the form

        // Values divided by |. An empty value of a lookup takes a real record.
        public string[] Examples;

        // Two records with the same values here are the same record. Existing
        // is the SELECT of the records that are already there.
        // Its columns stand in the same order when CanExport is true.
        public string KeyColumns, Existing;
        public string SameText;         // "This phone number is already in the list."

        // Existing has all columns, so it can also be written to a file.
        public bool CanExport;

        // Makes the rule for one file, for example "enough in stock".
        public Func<LineRule> NewRule;

        // "1 product", "8 products"
        public string Count(int number)
        {
            return number.ToString("N0") + " " + (number == 1 ? One : Many);
        }

        // The heading of a column in the file.
        public static string HeadOf(Field field)
        {
            return field.Kind == FieldKind.Pick
                ? field.Picker.FromFile.Label : field.Label.Split(',')[0];
        }

        // What an empty cell means, or null. The same as in an empty form.
        public static object EmptyMeans(Field field)
        {
            string[] options = OptionsOf(field);

            return field.Kind == FieldKind.Number || field.Kind == FieldKind.Money ||
                   field.Kind == FieldKind.Check ? field.Start
                : options.Length == 1 ? field.Choices().First().Value : null;
        }

        public static bool MustBeFilled(Field field)
        {
            return field.Required && EmptyMeans(field) == null;
        }

        // The words that are allowed, or none when every text is.
        public static string[] OptionsOf(Field field)
        {
            return field.Kind == FieldKind.Check ? new[] { "Yes", "No" }
                : field.Kind == FieldKind.Choice
                    ? field.Choices().Select(c => c.Text).ToArray() : new string[0];
        }

        // "Desktop, Laptop" and at most eight of them.
        public static string ListOf(string[] options)
        {
            return string.Join(", ", options.Take(8)) +
                (options.Length > 8 ? " ..." : "");
        }

        // One sentence for the person who fills in the file.
        public static string HelpFor(Field field)
        {
            object empty = EmptyMeans(field);
            string[] options = OptionsOf(field);

            if (field.Kind == FieldKind.Check)
                return "Yes or No. Empty means No.";

            if (options.Length == 1)
                return "Always " + options[0] + ". May be empty.";

            return (MustBeFilled(field) ? "Needed. "
                : empty != null ? "Empty means " + empty + ". "
                : "May be empty. ") +
                (field.Kind == FieldKind.Pick ? field.Picker.FromFile.Hint
                : options.Length > 0 ? "One of: " + ListOf(options) + "."
                : field.Hint.Replace("e.g.", "For example"));
        }
    }
}

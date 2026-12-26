// FILE:     Lib/Tools/ImportReader.cs
// PURPOSE:  Turns the lines of a file into records. It finds the columns by
//           their names, in any order, and checks every value with the same
//           rules as the form.
// CONNECTS: Lib/Data/ImportPlan.cs (the columns), Components/Inputs/FieldRules.cs
// USED BY:  Lib/Adapters/ImportAdapter.cs

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace ComputerShop
{
    internal class ImportReader
    {
        private static readonly string[] Yes = { "Yes", "True", "1", "x" };
        private static readonly string[] No = { "No", "False", "0" };

        private readonly Field[] columns;
        private readonly int[] places;      // where each column is, -1 = missing

        // Column -> text in the file -> record. Null when a text is not unique.
        private readonly Dictionary<string, Dictionary<string, DataRow>> lookups =
            new Dictionary<string, Dictionary<string, DataRow>>();

        public readonly string[] Ignored;

        // heads = the first line. load reads the records of a lookup.
        public ImportReader(
            ImportPlan plan, string[] heads, Func<string, DataTable> load)
        {
            columns = plan.Columns;
            places = columns.Select(c => Array.FindIndex(heads, h => IsHead(c, h)))
                .ToArray();
            Ignored = heads.Where((h, i) => h != "" && !places.Contains(i)).ToArray();

            string[] missing = columns.Where((c, i) => places[i] < 0 &&
                ImportPlan.MustBeFilled(c)).Select(ImportPlan.HeadOf).ToArray();

            if (missing.Length > 0)
                throw new InvalidOperationException("This file does not fit. " +
                    "The first line must have the column names. Missing: " +
                    string.Join(", ", missing) + ".");

            foreach (Field field in columns.Where(c => c.Kind == FieldKind.Pick))
                lookups[field.Column] = Index(load(field.Picker.FromFile.Sql));
        }

        private static Dictionary<string, DataRow> Index(DataTable rows)
        {
            Dictionary<string, DataRow> index =
                new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in rows.Rows)
            {
                string text = row[1].ToString();
                index[text] = index.ContainsKey(text) ? null : row;
            }

            return index;
        }

        // "First name", "firstname" and "FirstName" are the same column.
        private static bool IsHead(Field field, string head)
        {
            string name = Letters(head);
            return name != "" && new[] { ImportPlan.HeadOf(field), field.Column }
                .Any(n => Same(Letters(n), name));
        }

        private static string Letters(string text)
        {
            return new string(text.Where(char.IsLetter).ToArray());
        }

        private static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        // problem = everything that is wrong in this line, or null.
        public Record Read(string[] cells, Dictionary<string, DataRow> found,
            out string problem)
        {
            Record values = new Record();
            List<string> problems = new List<string>();

            for (int i = 0; i < columns.Length; i++)
            {
                string text = places[i] < 0 || places[i] >= cells.Length
                    ? "" : cells[places[i]].Trim();
                string wrong;
                values[columns[i].Column] = ReadCell(columns[i], text, found, out wrong);

                if (wrong != null)
                    problems.Add(ImportPlan.HeadOf(columns[i]) + ": " + wrong);
            }

            problem = problems.Count == 0 ? null : string.Join(" ", problems);
            return values;
        }

        private object ReadCell(Field field, string text,
            Dictionary<string, DataRow> found, out string problem)
        {
            problem = null;

            if (text == "" && ImportPlan.EmptyMeans(field) != null)
                return ImportPlan.EmptyMeans(field);

            if (field.Kind == FieldKind.Pick && text != "")
                return FindRecord(field, text, found, out problem);

            if (field.Kind == FieldKind.Check || field.Kind == FieldKind.Choice)
                return ReadWord(field, text, out problem);

            if (field.Kind == FieldKind.Money)
                text = CleanMoney(text);
            else if (field.Rule == FieldRules.Phone)
                text = CleanPhone(text);

            return FieldRules.Read(field, text, out problem);
        }

        private object FindRecord(Field field, string text,
            Dictionary<string, DataRow> found, out string problem)
        {
            Lookup lookup = field.Picker.FromFile;
            DataRow row;
            bool known = lookups[field.Column].TryGetValue(
                lookup.IsPhone ? CleanPhone(text) : text, out row);

            problem = row != null ? null : "\"" + text + "\" " + (known
                ? "is there more than once." : "is not one of your " + lookup.Many + ".");
            found[field.Column] = row;
            return row == null ? null : row[0];
        }

        private static object ReadWord(Field field, string text, out string problem)
        {
            string[] options = ImportPlan.OptionsOf(field);
            problem = null;

            if (field.Kind == FieldKind.Check &&
                (Yes.Any(w => Same(w, text)) || No.Any(w => Same(w, text))))
                return Yes.Any(w => Same(w, text));

            // The file has the name of a category, the table needs its number.
            Choice chosen = field.Kind == FieldKind.Check ? null
                : field.Choices().FirstOrDefault(c => Same(c.Text, text));

            if (chosen != null)
                return chosen.Value;

            problem = (text == "" ? "Empty" : "\"" + text + "\" is not known") +
                ". Use " + ImportPlan.ListOf(options) + ".";
            return null;
        }

        // Excel removes the 0 at the start of a phone number.
        private static string CleanPhone(string text)
        {
            text = Regex.Replace(text, @"[\s()\-]", "");
            return Regex.IsMatch(text, "^[1-9][0-9]{9}$") ? "0" + text : text;
        }

        // Files use 24500.50 and 24500,50, and also 24.500,50 and 24,500.50.
        // An amount that could be read in two ways is refused.
        private static string CleanMoney(string text)
        {
            bool simple = Regex.IsMatch(text, @"^[0-9]+([.,][0-9]{1,2})?$");
            bool grouped = Regex.IsMatch(text,
                @"^[1-9][0-9]{0,2}(\.[0-9]{3})+(,[0-9]{1,2})?$|" +
                @"^[1-9][0-9]{0,2}(,[0-9]{3})+(\.[0-9]{1,2})?$");

            if (!simple && !grouped)
                return text == "" ? "" : "?";

            Match cents = Regex.Match(text, @"[.,]([0-9]{1,2})$");
            string whole = cents.Success ? text.Substring(0, cents.Index) : text;

            return Regex.Replace(whole, "[.,]", "") + (cents.Success
                ? CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator +
                  cents.Groups[1].Value : "");
        }
    }
}

// FILE:     Lib/Adapters/ImportAdapter.cs
// PURPOSE:  Imports records from an Excel or CSV file, and writes sample files
//           and exports. Check only looks, Save adds. A line with a mistake
//           never stops the others, and nothing that is there already changes.
// CONNECTS: Lib/Data/ImportPlan.cs (what a file looks like), Lib/Tools/
//           ImportReader.cs, CsvFile.cs, ExcelFile.cs and SampleFile.cs
// USED BY:  Pages/ImportDialog.cs, Pages/TransferPage.cs through Adapter.Import

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;

namespace ComputerShop
{
    internal class ImportAdapter
    {
        private const int MostLines = 5000;

        // Reads the file and sorts its lines. Nothing is saved.
        public ImportCheck Check(ImportPlan plan, string path)
        {
            Adapter.Auth.Demand(Permission.Insert);
            string[][] lines = ReadLines(path);

            if (lines.Skip(1).Count(IsFilled) > MostLines)
                throw new InvalidOperationException("Use at most " +
                    MostLines.ToString("N0") + " lines in one file.");

            ImportReader reader = new ImportReader(plan, lines[0], Load);
            ImportCheck check = new ImportCheck { Ignored = reader.Ignored };
            LineRule rule = plan.NewRule == null ? null : plan.NewRule();
            string[] keys = Filter.Columns(plan.KeyColumns);
            HashSet<string> there = new HashSet<string>(
                Load(plan.Existing).Rows.Cast<DataRow>().Select(
                    row => KeyOf(keys, k => row[k])), StringComparer.OrdinalIgnoreCase);
            HashSet<string> inFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 1; i < lines.Length; i++)
            {
                if (!IsFilled(lines[i]))
                    continue;

                Dictionary<string, DataRow> found = new Dictionary<string, DataRow>();
                string problem;
                Record values = reader.Read(lines[i], found, out problem);
                string key = KeyOf(keys, k => values[k]);

                if (problem == null && there.Contains(key))
                    Add(check.Same, i + 1, plan.SameText);
                else if (problem == null && inFile.Contains(key))
                    Add(check.Same, i + 1, "The same as a line above it.");
                else if (problem != null ||
                    (rule != null && (problem = rule(values, found)) != null))
                    Add(check.Wrong, i + 1, problem);
                else
                {
                    inFile.Add(key);
                    check.Fresh.Add(new ImportLine { Number = i + 1, Values = values });
                }
            }

            return check;
        }

        // Adds the new records. progress gets the number of finished lines.
        // When it stops in the middle, check.Added says how many are saved.
        public void Save(ImportPlan plan, ImportCheck check, Action<int> progress)
        {
            Adapter.Auth.Demand(Permission.Insert);

            for (int i = 0; i < check.Fresh.Count; i++)
            {
                try
                {
                    plan.Data.Insert(check.Fresh[i].Values);
                    check.Added++;
                }
                catch (SqlException ex) when (DbErrors.IsRule(ex))
                {
                    // Somebody else changed something since the check.
                    Add(check.Wrong, check.Fresh[i].Number, DbErrors.Describe(ex));
                }

                progress(i + 1);
            }
        }

        // The file to fill in. It can be imported as it is.
        public void SaveSample(ImportPlan plan, string path)
        {
            Adapter.Auth.Demand(Permission.Insert);
            Write(plan, path, plan.Examples.Select((line, number) =>
                line.Split('|').Select((value, column) =>
                    value == "" && plan.Columns[column].Kind == FieldKind.Pick
                        ? RealExample(plan.Columns[column], number) : value)
                    .ToArray()).ToArray());
        }

        // Returns how many records were written.
        public int Export(ImportPlan plan, string path)
        {
            Adapter.Auth.Demand(Permission.Read);
            string[][] lines = Load(plan.Existing).Rows.Cast<DataRow>()
                .Select(row => row.ItemArray.Select(value => Convert.ToString(
                    value, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            Write(plan, path, lines);
            return lines.Length;
        }

        // ---------- Helpers ----------

        private static void Write(ImportPlan plan, string path, string[][] lines)
        {
            if (IsExcel(path))
                SampleFile.Write(path, plan, lines, Load);
            else
                CsvFile.Write(path, new[] { plan.Columns.Select(
                    ImportPlan.HeadOf).ToArray() }.Concat(lines));
        }

        private static string RealExample(Field field, int number)
        {
            DataRowCollection rows = Load(field.Picker.FromFile.Sql).Rows;
            return rows.Count == 0 ? "" : rows[number % rows.Count][1].ToString();
        }

        private static string[][] ReadLines(string path)
        {
            string kind = Path.GetExtension(path).ToLowerInvariant();

            if (!IsExcel(path) && kind != ".csv" && kind != ".txt")
                throw new InvalidOperationException(
                    "Choose an Excel file (.xlsx) or a CSV file.");

            string[][] lines = IsExcel(path) ? ExcelFile.Read(path) : CsvFile.Read(path);

            if (lines.Skip(1).Any(IsFilled))
                return lines;

            throw new InvalidOperationException("There are no lines in this file. " +
                "Write your data below the column names.");
        }

        private static bool IsExcel(string path)
        {
            return Path.GetExtension(path).ToLowerInvariant() == ".xlsx";
        }

        private static bool IsFilled(string[] line)
        {
            return line.Any(cell => cell.Trim() != "");
        }

        private static string KeyOf(string[] keys, Func<string, object> value)
        {
            return string.Join("|", keys.Select(k => Convert.ToString(value(k)).Trim()));
        }

        private static DataTable Load(string sql)
        {
            return DbAdapter.Query(sql);
        }

        private static void Add(List<ImportProblem> list, int line, string text)
        {
            list.Add(new ImportProblem { Line = line, Text = text });
        }
    }
}

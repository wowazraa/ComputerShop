// FILE:     Lib/Tools/SampleFile.cs
// PURPOSE:  Writes an Excel file that fits an import: the right headings, lists
//           to choose from in the cells, a sheet that explains the columns, and
//           a sheet for each lookup, for example all products.
// CONNECTS: Lib/Data/ImportPlan.cs (the columns), ClosedXML
// USED BY:  Lib/Adapters/ImportAdapter.cs, for samples and for exports

using System;
using System.Data;
using System.Globalization;
using System.Linq;
using ClosedXML.Excel;

namespace ComputerShop
{
    internal static class SampleFile
    {
        // The lists in the cells work down to this line.
        private const int LastLine = 1000;

        public static void Write(string path, ImportPlan plan, string[][] lines,
            Func<string, DataTable> load)
        {
            using (XLWorkbook book = new XLWorkbook())
            {
                IXLWorksheet sheet = book.Worksheets.Add(plan.Name);

                for (int i = 0; i < plan.Columns.Length; i++)
                    WriteColumn(sheet, i + 1, plan.Columns[i],
                        lines.Select(l => l[i]).ToArray());

                Finish(sheet);
                WriteHelp(book.Worksheets.Add("Help"), plan);

                for (int i = 0; i < plan.Columns.Length; i++)
                {
                    if (plan.Columns[i].Kind == FieldKind.Pick)
                        WriteLookup(book, sheet.Column(i + 1),
                            plan.Columns[i].Picker.FromFile, load);
                }

                book.SaveAs(path);
            }
        }

        private static void WriteColumn(
            IXLWorksheet sheet, int number, Field field, string[] values)
        {
            bool isNumber = field.Kind == FieldKind.Money ||
                            field.Kind == FieldKind.Number;

            // As text, Excel keeps the 0 at the start of a phone number.
            if (!isNumber)
                sheet.Column(number).Style.NumberFormat.Format = "@";

            sheet.Cell(1, number).Value = ImportPlan.HeadOf(field);

            for (int i = 0; i < values.Length; i++)
            {
                if (isNumber && values[i] != "")
                    sheet.Cell(i + 2, number).Value = decimal.Parse(
                        values[i], CultureInfo.InvariantCulture);
                else
                    sheet.Cell(i + 2, number).Value = values[i];
            }

            string[] options = ImportPlan.OptionsOf(field);

            // Excel allows 255 characters for such a list.
            if (options.Length > 0 && string.Join(",", options).Length < 250 &&
                !options.Any(o => o.Contains(",")))
                sheet.Range(2, number, LastLine, number).CreateDataValidation()
                    .List("\"" + string.Join(",", options) + "\"", true);
        }

        private static void WriteHelp(IXLWorksheet sheet, ImportPlan plan)
        {
            sheet.Cell(1, 1).Value = "Column";
            sheet.Cell(1, 2).Value = "What to write";

            for (int i = 0; i < plan.Columns.Length; i++)
            {
                sheet.Cell(i + 2, 1).Value = ImportPlan.HeadOf(plan.Columns[i]);
                sheet.Cell(i + 2, 2).Value = ImportPlan.HelpFor(plan.Columns[i]);
            }

            Finish(sheet);
        }

        // The records to choose from, without their numbers in the database.
        private static void WriteLookup(XLWorkbook book, IXLColumn column,
            Lookup lookup, Func<string, DataTable> load)
        {
            DataTable rows = load(lookup.Sql);
            IXLWorksheet sheet = book.Worksheets.Add(
                char.ToUpperInvariant(lookup.Many[0]) + lookup.Many.Substring(1));

            for (int c = 1; c < rows.Columns.Count; c++)
            {
                sheet.Cell(1, c).Value = c == 1
                    ? lookup.Label : rows.Columns[c].ColumnName;

                for (int r = 0; r < rows.Rows.Count; r++)
                    sheet.Cell(r + 2, c).Value = ExcelFile.ToCell(rows.Rows[r][c]);
            }

            Finish(sheet);

            if (rows.Rows.Count > 0)
                column.Worksheet.Range(2, column.ColumnNumber(), LastLine,
                    column.ColumnNumber()).CreateDataValidation()
                    .List(sheet.Range(2, 1, rows.Rows.Count + 1, 1), true);
        }

        private static void Finish(IXLWorksheet sheet)
        {
            sheet.Row(1).Style.Font.Bold = true;
            sheet.SheetView.FreezeRows(1);
            sheet.Columns().AdjustToContents();
        }
    }
}

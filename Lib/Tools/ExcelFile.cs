// FILE:     Lib/Tools/ExcelFile.cs
// PURPOSE:  Writes a table to an Excel file (.xlsx) with the ClosedXML library,
//           and reads the first sheet of one. Numbers and dates stay numbers
//           and dates, so Excel can count them.
// USED BY:  Pages/ListPage.Actions.cs (the reports), Pages/ImportDialog.cs,
//           Lib/Adapters/ImportAdapter.cs, Lib/Tools/SampleFile.cs

using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace ComputerShop
{
    internal static class ExcelFile
    {
        // The library needs some seconds the first time. This loads it while the
        // user still chooses the name of the file, so the program does not stop.
        public static void Prepare()
        {
            Task.Run(() => Write(new MemoryStream(), "Prepare", new DataTable()));
        }

        public static void Save(string path, string title, DataTable rows)
        {
            using (FileStream file = File.Create(path))
                Write(file, title, rows);
        }

        // The texts of the first sheet, line by line. Empty lines stay, so the
        // line numbers are right.
        public static string[][] Read(string path)
        {
            // The file may still be open in Excel.
            using (FileStream file = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (XLWorkbook book = Open(file))
            {
                IXLWorksheet sheet = book.Worksheets.First();
                IXLRow last = sheet.LastRowUsed();
                int rows = last == null ? 1 : last.RowNumber();
                int columns = last == null ? 1 : sheet.LastColumnUsed().ColumnNumber();

                return Enumerable.Range(1, rows).Select(r =>
                    Enumerable.Range(1, columns).Select(c =>
                        ToText(sheet.Cell(r, c))).ToArray()).ToArray();
            }
        }

        private static XLWorkbook Open(Stream file)
        {
            try
            {
                return new XLWorkbook(file);
            }
            catch (Exception)
            {
                throw new InvalidOperationException("This is not a readable Excel " +
                    "file. Open it in Excel and save it again as .xlsx.");
            }
        }

        // Numbers always with a point, whatever the language of Windows is.
        private static string ToText(IXLCell cell)
        {
            XLCellValue value = cell.HasFormula ? cell.CachedValue : cell.Value;

            return value.IsNumber
                    ? value.GetNumber().ToString("0.##", CultureInfo.InvariantCulture)
                : value.IsBoolean ? (value.GetBoolean() ? "Yes" : "No")
                : value.IsText ? value.GetText().Trim() : "";
        }

        private static void Write(Stream target, string title, DataTable rows)
        {
            using (XLWorkbook book = new XLWorkbook())
            {
                IXLWorksheet sheet = book.Worksheets.Add(title);

                for (int column = 0; column < rows.Columns.Count; column++)
                {
                    sheet.Cell(1, column + 1).Value = rows.Columns[column].ColumnName;

                    for (int row = 0; row < rows.Rows.Count; row++)
                        sheet.Cell(row + 2, column + 1).Value =
                            ToCell(rows.Rows[row][column]);
                }

                sheet.Row(1).Style.Font.Bold = true;
                sheet.SheetView.FreezeRows(1);
                sheet.Columns().AdjustToContents();
                book.SaveAs(target);
            }
        }

        public static XLCellValue ToCell(object value)
        {
            if (value == DBNull.Value)
                return "";

            if (value is int)
                return (int)value;

            if (value is decimal)
                return (decimal)value;

            return value is DateTime ? (XLCellValue)(DateTime)value : value.ToString();
        }
    }
}

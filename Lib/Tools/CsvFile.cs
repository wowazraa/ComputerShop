// FILE:     Lib/Tools/CsvFile.cs
// PURPOSE:  Reads and writes CSV files. It finds out by itself if the values
//           are divided by a semicolon, a comma or a tab, and reads files that
//           Excel saved with Turkish letters.
// USED BY:  Lib/Adapters/ImportAdapter.cs

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ComputerShop
{
    internal static class CsvFile
    {
        private const char Quote = '"';

        // Every line with its values. Empty lines stay, so the line numbers
        // are right.
        public static string[][] Read(string path)
        {
            string text = ReadText(path);
            string first = text.Split('\n')[0];
            char divider = new[] { ';', ',', '\t' }
                .OrderByDescending(d => first.Count(c => c == d)).First();

            List<string[]> lines = new List<string[]>();
            List<string> cells = new List<string>();
            StringBuilder cell = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (quoted && c == Quote && i + 1 < text.Length && text[i + 1] == Quote)
                    cell.Append(text[++i]);         // "" means one "
                else if (c == Quote && (quoted || cell.Length == 0))
                    quoted = !quoted;
                else if (quoted || (c != divider && c != '\n'))
                    cell.Append(c);
                else
                {
                    cells.Add(cell.ToString().Trim());
                    cell.Clear();

                    if (c != '\n')
                        continue;

                    lines.Add(cells.ToArray());
                    cells.Clear();
                }
            }

            cells.Add(cell.ToString().Trim());
            lines.Add(cells.ToArray());
            return lines.ToArray();
        }

        public static void Write(string path, IEnumerable<string[]> lines)
        {
            // The sign at the start tells Excel how to read the letters.
            File.WriteAllLines(path, lines.Select(l =>
                string.Join(";", l.Select(Protect))), new UTF8Encoding(true));
        }

        private static string Protect(string value)
        {
            return value.IndexOfAny(new[] { ';', Quote, '\n', '\r' }) < 0 ? value
                : Quote + value.Replace("\"", "\"\"") + Quote;
        }

        // Excel saves CSV files in the old Windows letters, others in UTF-8.
        private static string ReadText(string path)
        {
            byte[] bytes;

            // The file may still be open in Excel.
            using (FileStream file = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (MemoryStream copy = new MemoryStream())
            {
                file.CopyTo(copy);
                bytes = copy.ToArray();
            }

            string text;

            try
            {
                text = new UTF8Encoding(false, true).GetString(bytes);
            }
            catch (DecoderFallbackException)
            {
                text = Encoding.Default.GetString(bytes);
            }

            return text.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
        }
    }
}

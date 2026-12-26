// FILE:     Lib/Tools/SqlText.cs
// PURPOSE:  Prepares SQL for reading. Every SQL file begins with a comment such
//           as "-- PURPOSE: ..."; this turns it into sentences and keeps the
//           code below it. It also finds the file that creates a table.
// CONNECTS: Database/ (its .sql files are copied next to the program)
// USED BY:  Modules/DatabaseModule.cs

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ComputerShop
{
    internal static class SqlText
    {
        private static readonly Regex Line = new Regex(@"^-- ([\w ]+?): +(.+)$");

        // The text for Components/Docs/Article.cs: words first, then the code.
        public static string Explain(string sql)
        {
            string[] lines = sql.TrimStart('\uFEFF').Replace("\r", "").Trim().Split('\n');
            string[] head = lines.TakeWhile(l => l.StartsWith("--")).ToArray();
            List<string> points = new List<string>();

            foreach (string line in head)
            {
                Match match = Line.Match(line);

                if (match.Success)
                    points.Add("- " + Words(match.Groups[1].Value) + ": " +
                        match.Groups[2].Value);
                else if (points.Count > 0)
                    points[points.Count - 1] += " " + line.Substring(2).Trim();
            }

            return "## In words\n" + string.Join("\n", points) +
                "\n\n## The SQL code\n```\n" + string.Join("\n", lines
                    .Skip(head.Length)).Replace("\nGO", "")
                    // SQL Server leaves out these two words when it saves the code.
                    .Replace("CREATE   ", "CREATE OR ALTER ").Trim() + "\n```";
        }

        // "USED BY" becomes "Used by". Names such as "inserted" stay.
        private static string Words(string text)
        {
            return text.Substring(0, 1) + (text.Any(char.IsLower)
                ? text.Substring(1) : text.Substring(1).ToLowerInvariant());
        }

        // The file Database/1_Tables/05_Sales.sql for the table Sales, or "".
        public static string OfTable(string table)
        {
            string folder = Path.Combine(
                Application.StartupPath, "Database", "1_Tables");
            string path = !Directory.Exists(folder) ? null : Directory
                .GetFiles(folder, "*_" + table + ".sql").FirstOrDefault();
            return path == null ? "" : File.ReadAllText(path);
        }
    }
}

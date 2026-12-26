// FILE:     Components/Docs/Article.cs
// PURPOSE:  Turns simple text into cards that are easy to read.
//           These signs are known:
//             ## Heading      starts a new card
//             - point         list, also "1. first step"
//             | a | b |       table, the first line is the heading
//             ```             code until the next ```
//             ![name](file)   picture from the folder Assets
//           Everything else is normal text. An empty line ends a paragraph.
// CONNECTS: DocText.cs, DocCode.cs, DocTable.cs, DocImage.cs, Components/Cards/FormPanel.cs
// USED BY:  Pages/HandbookPage.cs, Pages/DetailsDialog.cs

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ComputerShop
{
    internal class Article : Stack
    {
        private static readonly Regex Point = new Regex(@"^(-|\d+\.) +(.+)$");
        private static readonly Regex Link = new Regex(@"\[([^\]]+)\]\([^)]+\)");

        private static readonly Regex Picture =
            new Regex(@"^!\[([^\]]*)\]\((?:.*/)?([^/)]+)\)");

        private readonly string[] lines;
        private int next;
        private Stack card;

        public Article(string text) : base(Sizes.Gap)
        {
            lines = (text ?? "").Replace("\r", "").Split('\n');

            while (next < lines.Length)
                ReadBlock();
        }

        private void ReadBlock()
        {
            string line = lines[next];
            Match point = Point.Match(line), picture = Picture.Match(line);

            // The title is shown by the page, a comment by nobody.
            if (line.Trim() == "" || line.StartsWith("# ") || line.StartsWith("<!--"))
                next++;
            else if (line.StartsWith("## "))
            {
                next++;
                card = NewCard(Plain(line.Substring(3)));
            }
            else if (line.StartsWith("```"))
            {
                next++;
                Card.Add(new DocCode(ReadWhile(l => !l.StartsWith("```"))));
                next++;
            }
            else if (line.StartsWith("|"))
                Card.Add(new DocTable(ReadWhile(l => l.StartsWith("|"))
                    .Where(l => l.Trim('|', '-', ' ', ':') != "")
                    .Select(l => l.Trim().Trim('|').Split('|')
                        .Select(c => Plain(c.Trim())).ToArray()).ToArray()));
            else if (picture.Success)
            {
                next++;
                Card.Add(new DocImage(
                    picture.Groups[2].Value, picture.Groups[1].Value));
            }
            else if (point.Success)
            {
                next++;
                string marker = point.Groups[1].Value;
                Card.Add(new DocText(Join(point.Groups[2].Value),
                    marker == "-" ? "•" : marker));
            }
            else
            {
                next++;
                Card.Add(new DocText(Join(line)));
            }
        }

        // Text before the first heading gets a card without a title.
        private Stack Card
        {
            get { return card ?? (card = NewCard(null)); }
        }

        private Stack NewCard(string title)
        {
            Stack content = new Stack(Sizes.Px(8));
            Add(new FormPanel(title, null, content, 900));
            return content;
        }

        private string[] ReadWhile(System.Func<string, bool> fits)
        {
            List<string> found = new List<string>();

            while (next < lines.Length && fits(lines[next]))
                found.Add(lines[next++]);

            return found.ToArray();
        }

        // A sentence may continue on the next lines.
        private string Join(string first)
        {
            string[] rest = ReadWhile(l => l.Trim() != "" && !Point.IsMatch(l) &&
                !l.StartsWith("|") && !l.StartsWith("#") && !l.StartsWith("```"));

            return Plain(string.Join(" ",
                new[] { first }.Concat(rest).Select(l => l.Trim())));
        }

        // Removes the signs that only a web page needs.
        private static string Plain(string text)
        {
            return Link.Replace(text, "$1").Replace("`", "").Replace("**", "");
        }
    }
}

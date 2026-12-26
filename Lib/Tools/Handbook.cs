// FILE:     Lib/Tools/Handbook.cs
// PURPOSE:  Reads the articles of the handbook. They are normal text files in
//           the folder Handbook/ and are copied next to the program. The help
//           of each page is in Handbook/Pages/.
// NEW ARTICLE: Add a file such as 10_Printing.md there. The first line can
//           name an icon from Components/Theme/Icons.cs, the second line is
//           "# " and the title. Components/Docs/Article.cs lists the signs.
// USED BY:  Pages/HandbookPage.cs, Components/Buttons/InfoButton.cs

using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class HandbookArticle
    {
        public string Title, IconName, Text;
    }

    internal static class Handbook
    {
        private static readonly string Folder =
            Path.Combine(Application.StartupPath, "Handbook");

        // The help of one page, for example "Products", or null.
        public static HandbookArticle Page(string name)
        {
            string path = Path.Combine(Folder, "Pages", name + ".md");
            return File.Exists(path) ? ReadFile(path) : null;
        }

        // In the order of the numbers in the file names.
        public static HandbookArticle[] Read()
        {
            return !Directory.Exists(Folder) ? new HandbookArticle[0]
                : Directory.GetFiles(Folder, "*.md").OrderBy(f => f)
                    .Select(f => ReadFile(f)).ToArray();
        }

        private static HandbookArticle ReadFile(string path)
        {
            string text = File.ReadAllText(path);
            Match title = Regex.Match(text, @"^# (.+?)\s*$", RegexOptions.Multiline);

            return new HandbookArticle
            {
                Title = title.Success ? title.Groups[1].Value
                    : Path.GetFileNameWithoutExtension(path),
                IconName = Regex.Match(text, @"<!-- icon: (\w+) -->").Groups[1].Value,
                Text = text
            };
        }
    }
}

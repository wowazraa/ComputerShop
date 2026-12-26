// FILE:     Components/Theme/FontLoader.cs
// PURPOSE:  Loads the fonts that ship with the program, so nobody has to
//           install them. Uses Segoe UI when a file is missing.
// USED BY:  Components/Theme/Theme.cs
// CONNECTS: Assets/*.ttf

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ComputerShop
{
    internal static class FontLoader
    {
        // Must stay alive as long as the fonts are used.
        private static readonly PrivateFontCollection Files =
            new PrivateFontCollection();

        private static readonly Dictionary<string, FontFamily> Families =
            new Dictionary<string, FontFamily>();

        // size is in points.
        public static Font Load(string fileName, float size)
        {
            FontFamily family;
            if (!Families.TryGetValue(fileName, out family))
                Families[fileName] = family = LoadFamily(fileName);

            if (family == null)
                return new Font(fileName.Contains("Regular")
                    ? "Segoe UI" : "Segoe UI Semibold", size);

            // A file with only a bold version has no regular style.
            return new Font(family, size,
                family.IsStyleAvailable(FontStyle.Regular)
                    ? FontStyle.Regular : FontStyle.Bold);
        }

        public static string AssetPath(string fileName)
        {
            return Path.Combine(
                Path.GetDirectoryName(typeof(FontLoader).Assembly.Location),
                "Assets", fileName);
        }

        private static FontFamily LoadFamily(string fileName)
        {
            string path = AssetPath(fileName);
            if (!File.Exists(path))
                return null;

            try
            {
                // Windows needs the font twice: once for text boxes and
                // labels, and once for the .NET Font class.
                AddFontResourceEx(path, 0x10, IntPtr.Zero);

                string[] before = Files.Families.Select(f => f.Name).ToArray();
                Files.AddFontFile(path);
                return Files.Families.FirstOrDefault(
                    f => !before.Contains(f.Name));
            }
            catch (Exception)
            {
                // A damaged font file must not stop the application.
                return null;
            }
        }

        [DllImport("gdi32.dll", CharSet = CharSet.Unicode)]
        private static extern int AddFontResourceEx(
            string file, uint flags, IntPtr reserved);
    }
}

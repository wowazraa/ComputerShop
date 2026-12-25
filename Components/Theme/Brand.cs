// FILE:     Components/Theme/Brand.cs
// PURPOSE:  The name of the shop and the line below it. Change them here and
//           the whole program shows the new text.
// USED BY:  LogoMark.cs, page headers, Forms/

namespace ComputerShop
{
    internal static class Brand
    {
        public const string Name = "Computer Shop";
        public const string Slogan = "Sales and technical service";

        // Capital letters that stay the same on a Turkish Windows, where a
        // normal ToUpper turns "i" into another letter.
        public static string Upper(string text)
        {
            return text.ToUpperInvariant();
        }
    }
}

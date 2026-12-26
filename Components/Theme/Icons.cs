// FILE:     Components/Theme/Icons.cs
// PURPOSE:  Names for the icons. They come from Lucide, the same icon set that
//           the Medora admin panel uses (Assets/lucide.ttf, free licence).
// ADD MORE: Find an icon on lucide.dev and copy its code from the font.
// CONNECTS: Handbook articles name their icon, for example "Home".
// USED BY:  Buttons, menu, tables, cards and messages

using System.Reflection;

namespace ComputerShop
{
    internal static class Icons
    {
        public const string Home = "\uE1C1";
        public const string Products = "\uE129";
        public const string Customers = "\uE1A4";
        public const string Sales = "\uE15C";
        public const string Service = "\uE1B1";
        public const string Users = "\uE342";
        public const string Reports = "\uE2A3";
        public const string Search = "\uE151";
        public const string Add = "\uE13D";
        public const string Edit = "\uE1F9";
        public const string Delete = "\uE18E";
        public const string Close = "\uE1B2";
        public const string Check = "\uE06C";
        public const string CheckCircle = "\uE226";
        public const string Alert = "\uE077";
        public const string Reset = "\uE148";
        public const string Filter = "\uE29A";
        public const string Next = "\uE049";
        public const string PackageOut = "\uE26A";
        public const string PackageAdd = "\uE268";
        public const string Picture = "\uE0F6";
        public const string PictureAdd = "\uE1F7";
        public const string MenuClose = "\uE21C";
        public const string MenuOpen = "\uE21D";
        public const string Sun = "\uE178";
        public const string Moon = "\uE11E";
        public const string SignOut = "\uE10E";
        public const string Back = "\uE048";
        public const string Left = "\uE06E";
        public const string Right = "\uE06F";
        public const string UpDown = "\uE211";
        public const string SortUp = "\uE04A";
        public const string SortDown = "\uE042";
        public const string Sort = "\uE37D";
        public const string Wallet = "\uE204";
        public const string Details = "\uE0CC";
        public const string Lock = "\uE10B";
        public const string Shield = "\uE158";
        public const string Calendar = "\uE2B9";
        public const string UserCheck = "\uE1A0";
        public const string User = "\uE19F";
        public const string Missing = "\uE4B0";
        public const string Handbook = "\uE05F";
        public const string Database = "\uE0AD";
        public const string Table = "\uE2F9";
        public const string Link = "\uE102";
        public const string Flow = "\uE425";
        public const string Info = "\uE0F9";
        public const string Copy = "\uE3FB";
        public const string Files = "\uE0CF";
        public const string Computer = "\uE446";
        public const string Archive = "\uE041";
        public const string Backup = "\uE3AB";
        public const string Restore = "\uE1F5";
        public const string FileIn = "\uE32A";
        public const string FileOut = "\uE318";
        public const string Map = "\uE110";
        public const string Excel = "\uE326";

        // Icons.ByName("Home"). An unknown name gives the icon of a document.
        public static string ByName(string name)
        {
            FieldInfo field = typeof(Icons).GetField(name);
            return field == null ? Details : (string)field.GetValue(null);
        }
    }
}

// FILE:     Components/Theme/Palette.cs
// PURPOSE:  The colours of light mode and dark mode. To change a colour in the
//           whole program, change it here.
// RULES:    Three colours: navy (rail), blue (actions), white/grey (the rest).
//           Green, orange and red are only for status. "Charts" is only for
//           parts of one chart that must be told apart.
// BASED ON: The Medora admin panel by Zairalx
// USED BY:  Components/Theme/Theme.cs

using System.Drawing;

namespace ComputerShop
{
    internal class Palette
    {
        public bool IsDark;

        // Navy rail
        public Color Rail, RailText;

        // Blue: button, link or icon, soft background, chart and logo
        public Color Primary, PrimaryHover, PrimaryText, PrimarySoft, Accent;

        // White and grey
        public Color Canvas, Sidebar, Surface, SurfaceMuted, Border, InputBorder;
        public Color Ink, NavText, NavHover, NavActiveText, Muted, Disabled;

        // Status: strong colour for text, soft colour behind it
        public Color Success, SuccessSoft, Warning, WarningSoft, Danger, DangerSoft;

        public Color[] Charts;

        public static readonly Palette Light = new Palette
        {
            Rail = Hex("0B1B33"), RailText = Hex("B8C4D6"),
            Primary = Hex("0A66C2"), PrimaryHover = Hex("0957A5"),
            PrimaryText = Hex("0A66C2"), PrimarySoft = Hex("E7F0FB"),
            Accent = Hex("0A66C2"),
            Canvas = Hex("EEF3F9"), Sidebar = Hex("FFFFFF"),
            Surface = Hex("FFFFFF"), SurfaceMuted = Hex("F0F5FB"),
            Border = Hex("E1E9F2"), InputBorder = Hex("CFDBE8"),
            Ink = Hex("14202E"), NavText = Hex("3B4859"),
            NavHover = Hex("F3F7FB"), NavActiveText = Hex("0A66C2"),
            Muted = Hex("5B6676"), Disabled = Hex("8A95A3"),
            Success = Hex("0E6B4C"), SuccessSoft = Hex("E3F3EC"),
            Warning = Hex("93400A"), WarningSoft = Hex("FBEDDD"),
            Danger = Hex("B82318"), DangerSoft = Hex("FCE8E6"),
            Charts = new[]
            {
                Hex("0A66C2"), Hex("E08A1E"), Hex("0F9D76"),
                Hex("8B5CF6"), Hex("D6455D")
            }
        };

        public static readonly Palette Dark = new Palette
        {
            IsDark = true,
            Rail = Hex("060D18"), RailText = Hex("A9B7CB"),
            Primary = Hex("1F6FD1"), PrimaryHover = Hex("1A5FB4"),
            PrimaryText = Hex("6FB1FF"), PrimarySoft = Hex("16304F"),
            Accent = Hex("2F8CFF"),
            Canvas = Hex("0A1220"), Sidebar = Hex("0D1726"),
            Surface = Hex("111B2C"), SurfaceMuted = Hex("16233A"),
            Border = Hex("1B293F"), InputBorder = Hex("2F4260"),
            Ink = Hex("E6EDF7"), NavText = Hex("C9D4E3"),
            NavHover = Hex("132036"), NavActiveText = Hex("FFFFFF"),
            Muted = Hex("94A3B8"), Disabled = Hex("64738A"),
            Success = Hex("3CCB8F"), SuccessSoft = Hex("12332F"),
            Warning = Hex("F7B04E"), WarningSoft = Hex("37291A"),
            Danger = Hex("FF8A80"), DangerSoft = Hex("3A1F2A"),
            Charts = new[]
            {
                Hex("3B8EEA"), Hex("D97706"), Hex("10A37F"),
                Hex("9B7BF0"), Hex("E0607E")
            }
        };

        private static Color Hex(string value)
        {
            return ColorTranslator.FromHtml("#" + value);
        }
    }
}

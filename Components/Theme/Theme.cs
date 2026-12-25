// FILE:     Components/Theme/Theme.cs
// PURPOSE:  The one place where components read colours and fonts.
// FONTS:    Inter for all text, Montserrat for titles, Lucide for icons
// USED BY:  Every component, page and form
// CONNECTS: Components/Theme/Palette.cs (colours), FontLoader.cs (fonts),
//           ThemeSwitcher.cs (changes light and dark)

using System.Drawing;

namespace ComputerShop
{
    internal static class Theme
    {
        public static Palette Current = Palette.Light;

        public static bool IsDark { get { return Current.IsDark; } }
        public static Color Rail { get { return Current.Rail; } }
        public static Color RailText { get { return Current.RailText; } }
        public static Color Primary { get { return Current.Primary; } }
        public static Color PrimaryHover { get { return Current.PrimaryHover; } }
        public static Color PrimaryText { get { return Current.PrimaryText; } }
        public static Color PrimarySoft { get { return Current.PrimarySoft; } }
        public static Color Accent { get { return Current.Accent; } }
        public static Color Canvas { get { return Current.Canvas; } }
        public static Color Sidebar { get { return Current.Sidebar; } }
        public static Color Surface { get { return Current.Surface; } }
        public static Color SurfaceMuted { get { return Current.SurfaceMuted; } }
        public static Color Border { get { return Current.Border; } }
        public static Color InputBorder { get { return Current.InputBorder; } }
        public static Color Ink { get { return Current.Ink; } }
        public static Color Muted { get { return Current.Muted; } }
        public static Color Disabled { get { return Current.Disabled; } }
        public static Color Success { get { return Current.Success; } }
        public static Color Danger { get { return Current.Danger; } }
        public static Color DangerSoft { get { return Current.DangerSoft; } }

        // Font sizes in points. 9.75 points is 13 pixels.
        public static readonly Font Tiny = FontLoader.Load("Inter-Regular.ttf", 7.5f);
        public static readonly Font Small = FontLoader.Load("Inter-Regular.ttf", 9);
        public static readonly Font SmallMedium = FontLoader.Load("Inter-Medium.ttf", 9);
        public static readonly Font SmallBold = FontLoader.Load("Inter-SemiBold.ttf", 9);
        public static readonly Font Eyebrow = FontLoader.Load("Inter-SemiBold.ttf", 8.25f);
        public static readonly Font Body = FontLoader.Load("Inter-Regular.ttf", 9.75f);
        public static readonly Font BodyMedium = FontLoader.Load("Inter-Medium.ttf", 9.75f);
        public static readonly Font BodyBold = FontLoader.Load("Inter-SemiBold.ttf", 9.75f);
        public static readonly Font Number = FontLoader.Load("Inter-SemiBold.ttf", 16.5f);
        public static readonly Font Heading = FontLoader.Load("Montserrat-Bold.ttf", 9.75f);
        public static readonly Font Subtitle = FontLoader.Load("Montserrat-Bold.ttf", 12);
        public static readonly Font Title = FontLoader.Load("Montserrat-Bold.ttf", 15);
        public static readonly Font Code = new Font("Consolas", 9.75f);

        public static readonly Font Icon = FontLoader.Load("lucide.ttf", 12);
        public static readonly Font IconLarge = FontLoader.Load("lucide.ttf", 14.25f);
        public static readonly Font IconSmall = FontLoader.Load("lucide.ttf", 10.5f);
    }
}

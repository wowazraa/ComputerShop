// FILE:     Components/Theme/LogoMark.cs
// PURPOSE:  The logo: a white computer on a blue square, with or without the
//           name next to it. It is drawn, so it is sharp at every size.
// USED BY:  Forms/LoginForm.Layout.cs, Forms/MainForm.Layout.cs, Forms/AppForm.cs
// CONNECTS: Components/Theme/Brand.cs (the name), Icons.cs (the computer)

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class LogoMark : Area
    {
        private readonly bool withName;
        private readonly Font font;

        public LogoMark(int size, bool withName)
        {
            this.withName = withName;
            font = SymbolFont(size);
            AccessibleName = Brand.Name;
            Size = new Size(size + (withName ? Px(220) : 0), size);
        }

        // height is in pixels, a font size in points. The symbol fills a bit
        // more than half of the height.
        public static Font SymbolFont(int height)
        {
            return FontLoader.Load("lucide.ttf", height * 450f / Px(1000));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            PaintSquare(e.Graphics, new Rectangle(0, 0, Height, Height), Radius, font);

            if (withName)
                Draw.Text(e.Graphics, Brand.Name, Theme.Subtitle,
                    new Rectangle(Height + Px(12), 0, Width - Height - Px(12), Height),
                    Theme.Ink);
        }

        private static void PaintSquare(Graphics g, Rectangle area, int round, Font font)
        {
            Color blue = Palette.Light.Accent;
            Draw.Box(g, area, round, blue, blue);
            Draw.Text(g, Icons.Computer, font, area, Color.White, Align.Center);
        }

        // ---------- Title bar and taskbar ----------

        // One icon for all windows. Windows does not free it by itself, so it
        // must not be made again for every window.
        private static Icon icon;

        public static void SetIcon(Form form)
        {
            icon = icon ?? MakeIcon();
            form.Icon = icon;
        }

        private static Icon MakeIcon()
        {
            using (Bitmap picture = new Bitmap(64, 64))
            using (Font large = SymbolFont(64))
            {
                using (Graphics g = Graphics.FromImage(picture))
                    PaintSquare(g, new Rectangle(0, 0, 64, 64), 12, large);

                return Icon.FromHandle(picture.GetHicon());
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                font.Dispose();

            base.Dispose(disposing);
        }
    }
}

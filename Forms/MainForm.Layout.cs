// FILE:     Forms/MainForm.Layout.cs
// PURPOSE:  Draws the main window: navy icon rail, menu panel and the place
//           for the page. The sizes follow the Medora admin panel.
// PART OF:  Forms/MainForm.cs (the behaviour is there)
// CONNECTS: Components/Buttons, Components/Layout, Modules/ModuleCatalog.cs

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class MainForm
    {
        // One module has a button in the rail and one in the menu.
        private class NavLink
        {
            public string Name;
            public IconButton Rail;
            public NavButton Menu;
            public bool IsOpen;

            public void Select(bool on)
            {
                IsOpen = on;
                Rail.Selected = on;
                Menu.Selected = on;
            }
        }

        private readonly List<NavLink> links = new List<NavLink>();
        private readonly Area pageHost =
            new Area(() => Theme.Canvas) { Dock = DockStyle.Fill };
        private Area menu;
        private IconButton menuSwitch;
        private IconButton railSignOut;
        private bool menuOpen = true;

        private void BuildLayout()
        {
            ClientSize = new Size(Px(1280), Px(760));
            MinimumSize = new Size(Px(640), Px(600));
            WindowState = FormWindowState.Maximized;

            foreach (AppModule module in modules)
            {
                string name = module.Name;
                NavLink link = new NavLink
                {
                    Name = name,
                    Rail = new IconButton(module.Glyph, name, true),
                    Menu = new NavButton(name, module.Glyph)
                };
                link.Rail.Click += (s, e) => OpenModule(name);
                link.Menu.Click += (s, e) => OpenModule(name);
                links.Add(link);
            }

            // Docked controls added last are placed first.
            Controls.Add(pageHost);
            Controls.Add(BuildMenu());
            Controls.Add(BuildRail());
        }

        private void ShowMenu(bool open)
        {
            menuOpen = open;
            menu.Visible = open;
            railSignOut.Visible = !open;
            menuSwitch.SetIcon(open ? Icons.MenuClose : Icons.MenuOpen,
                open ? "Hide the menu" : "Show the menu");
        }

        // ---------- Navy rail ----------

        private Control BuildRail()
        {
            Area rail = new Area(() => Theme.Rail)
            {
                Dock = DockStyle.Left,
                Width = RailWidth
            };

            rail.Controls.Add(new LogoMark(Px(32), false)
                { Location = new Point(Px(12), Px(12)) });

            foreach (NavLink link in links)
                rail.Controls.Add(link.Rail);

            railSignOut = new IconButton(Icons.SignOut, "Sign out", true)
            {
                Visible = false
            };
            railSignOut.Click += (s, e) => SignOut();
            menuSwitch = new IconButton(Icons.MenuClose, "Hide the menu", true);
            menuSwitch.Click += (s, e) => ToggleMenu();
            ThemeToggle theme = new ThemeToggle(true);
            rail.Controls.AddRange(new Control[] { railSignOut, menuSwitch, theme });

            rail.Layout += (s, e) =>
            {
                // The icons move closer together when the window is low.
                int first = Px(60);
                int room = rail.Height - first - Px(120);
                int pitch = Math.Min(Px(44), Math.Max(Px(28), room / links.Count));
                int size = Math.Min(Px(40), pitch - Px(2));

                for (int i = 0; i < links.Count; i++)
                    links[i].Rail.SetBounds((rail.Width - size) / 2,
                        first + i * pitch, size, size);

                int bottom = rail.Height - Px(43);
                foreach (Control button in new Control[]
                    { theme, menuSwitch, railSignOut })
                {
                    button.SetBounds(Px(10), bottom, Px(36), Px(36));
                    bottom -= Px(37);
                }
            };

            return rail;
        }

        // ---------- Menu panel ----------

        private Control BuildMenu()
        {
            menu = new Area(() => Theme.Sidebar)
            {
                Dock = DockStyle.Left,
                Width = MenuWidth,
                Padding = new Padding(0, 0, 1, 0)
            };
            menu.Paint += (s, e) => Draw.Fill(e.Graphics,
                new Rectangle(menu.Width - 1, 0, 1, menu.Height), Theme.Border);

            menu.Controls.Add(new ScrollArea(BuildNavigation()));
            menu.Controls.Add(new AccountBar(SignOut));
            menu.Controls.Add(BuildBrand());
            return menu;
        }

        private static Control BuildBrand()
        {
            // Only the name: the logo is already in the rail next to it.
            Area brand = new Area { Dock = DockStyle.Top, Height = Px(44) };
            brand.Paint += (s, e) => Draw.Text(e.Graphics, Brand.Name,
                Theme.Subtitle, new Rectangle(Px(22), Px(10), Px(220), Px(32)),
                Theme.Ink);
            return brand;
        }

        private Control BuildNavigation()
        {
            Stack navigation = new Stack(Px(4)) { Padding = Space(10, 0, 9, 10) };
            string group = null;

            for (int i = 0; i < links.Count; i++)
            {
                if (modules[i].Group != group)
                {
                    group = modules[i].Group;
                    navigation.Add(new TextLabel(group, TextRole.Group)
                    {
                        Height = Px(30),
                        Padding = Space(12, 10, 0, 0)
                    });
                }

                navigation.Add(links[i].Menu);
            }

            return navigation;
        }
    }
}

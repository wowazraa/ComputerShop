// FILE:     Components/Layout/AccountBar.cs
// PURPOSE:  Bottom of the menu: picture and name of the signed-in user, Admin or
//           Staff, and "Sign out". It changes at once when the account is edited.
// CONNECTS: Adapter.Auth, Components/Pictures/PictureArt.cs
// USED BY:  Forms/MainForm.Layout.cs

using System;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class AccountBar : Area
    {
        private AuthenticatedUser user;
        private Image photo;

        public AccountBar(Action signOut)
        {
            ShowUser();
            Adapter.Auth.Changed += ShowUser;
            Dock = DockStyle.Bottom;
            Height = Px(60);

            IconButton button = new IconButton(Icons.SignOut, "Sign out", false)
            {
                Location = new Point(MenuWidth - Px(48), Px(14))
            };
            button.Click += (s, e) => signOut();
            Controls.Add(button);
        }

        private void ShowUser()
        {
            DisposePhoto();
            user = Adapter.Auth.User;
            photo = PhotoCache.Load(user.ImageUrl, true);
            Invalidate();
        }

        private void DisposePhoto()
        {
            if (photo != null)
                photo.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Adapter.Auth.Changed -= ShowUser;
                DisposePhoto();
            }

            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle circle = new Rectangle(Px(16), Px(14), Px(32), Px(32));

            Draw.Fill(g, new Rectangle(0, 0, Width, 1), Theme.Border);
            PictureArt.Paint(g, photo, user.FullName, circle, true);
            Draw.Text(g, user.FullName, Theme.BodyMedium,
                new Rectangle(Px(58), Px(12), Px(150), Px(18)), Theme.Ink);
            Draw.Text(g, user.IsAdmin ? "Admin" : "Staff", Theme.Small,
                new Rectangle(Px(58), Px(30), Px(150), Px(18)), Theme.Muted);
        }
    }
}

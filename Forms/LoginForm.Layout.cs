// FILE:     Forms/LoginForm.Layout.cs
// PURPOSE:  Draws the login window: the form on the left and a large
//           computer on the right. A narrow window shows only the form.
// PART OF:  Forms/LoginForm.cs (the behaviour is there)
// CONNECTS: Components/Inputs/FieldBox.cs, Components/Buttons,
//           Components/Feedback/MessageBar.cs, Components/Theme/LogoMark.cs

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class LoginForm
    {
        private TextBox userNameBox;
        private TextBox passwordBox;
        private CheckBox showPassword;
        private MessageBar messages;

        private void BuildLayout()
        {
            Text = Brand.Name + " | Sign in";
            ClientSize = new Size(Px(960), Px(580));
            MinimumSize = new Size(Px(420), Px(520));

            Area area = new Area { Dock = DockStyle.Fill };
            Stack form = BuildForm();
            ThemeToggle theme = new ThemeToggle(false)
            {
                Location = new Point(Px(16), Px(16))
            };
            area.Controls.Add(form);
            area.Controls.Add(theme);

            // Keep the form in the middle at any window size.
            area.Layout += (s, e) =>
            {
                int width = Math.Min(Px(320), area.Width - Px(48));
                int height = form.HeightFor(width);
                form.SetBounds((area.Width - width) / 2,
                    Math.Max(Px(56), (area.Height - height) * 45 / 100),
                    width, height);
            };

            Control art = BuildArt();
            Resize += (s, e) => SizeArt(art);
            SizeArt(art);

            Controls.Add(area);
            Controls.Add(art);
        }

        private void SizeArt(Control art)
        {
            art.Visible = ClientSize.Width >= Px(760);
            art.Width = ClientSize.Width * 52 / 100;
        }

        private static Control BuildArt()
        {
            Area art = new Area(() => Theme.Rail) { Dock = DockStyle.Right };
            art.Paint += (s, e) => DrawComputer(
                e.Graphics, art.Width / 4, art.Height / 2 - Px(270));
            return art;
        }

        // The computer of the logo. It is larger than the panel, so it runs
        // off the edge.
        private static void DrawComputer(Graphics g, int left, int top)
        {
            int round = Px(120);
            int right = left + Px(420), bottom = top + Px(540);

            using (Pen pen = new Pen(Palette.Light.Accent, Px(44)))
            using (GraphicsPath box = new GraphicsPath())
            {
                box.AddArc(left, top, round, round, 180, 90);
                box.AddArc(right - round, top, round, round, 270, 90);
                box.AddArc(right - round, bottom - round, round, round, 0, 90);
                box.AddArc(left, bottom - round, round, round, 90, 90);
                box.CloseFigure();

                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawPath(pen, box);

                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLine(pen, left + Px(110), top + Px(130), right - Px(110), top + Px(130));
                g.DrawLine(pen, left + Px(110), top + Px(220), right - Px(110), top + Px(220));
                g.DrawLine(pen, right - Px(111), top + Px(330), right - Px(110), top + Px(330));
            }
        }

        private Stack BuildForm()
        {
            FieldBox userName = new FieldBox(Field.Text("UserName", "User name", 30)
                .WithHint("Your user name"));
            FieldBox password = new FieldBox(Field.Password("Password", "Password")
                .WithHint("Your password"));
            FieldBox show = new FieldBox(Field.Check("Show", "Show password"));
            userNameBox = (TextBox)userName.Input;
            passwordBox = (TextBox)password.Input;
            showPassword = (CheckBox)show.Input;
            showPassword.CheckedChanged += (s, e) =>
                passwordBox.UseSystemPasswordChar = !showPassword.Checked;

            AppButton signIn = new AppButton("Sign in", ButtonKind.Primary)
            {
                Height = Px(38)
            };
            signIn.Click += (s, e) => SignIn();
            AcceptButton = signIn;

            Area top = new Area { Height = Px(60) };
            top.Controls.Add(new LogoMark(Px(36), true));
            messages = new MessageBar(false);

            Stack form = new Stack(Px(10));
            form.Add(top);
            form.Add(new TextLabel("Sign in", TextRole.Title));
            form.Add(new TextLabel(Brand.Slogan, TextRole.Hint));
            form.Add(messages);
            form.Add(userName);
            form.Add(password);
            form.Add(show);
            form.Add(signIn);
            return form;
        }
    }
}

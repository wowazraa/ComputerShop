// FILE:     Components/Layout/SidePanel.cs
// PURPOSE:  Panel that opens on the right side of the main window and is as high
//           as the window. Its content can change step by step.
// BASED ON: Components/Layout/ContentDialog.cs (title and buttons)
// EXTENDED: Pages/ImportDialog.cs
// CONNECTS: Components/Layout/ScrollArea.cs, Components/Theme/Motion.cs

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class SidePanel : ContentDialog
    {
        private readonly Area host = new Area();
        private ScrollArea scroll;

        protected SidePanel(Form owner, string window, string title, string note)
            : base(window, title, note)
        {
            Rectangle area = owner.RectangleToScreen(owner.ClientRectangle);
            int width = Math.Min(area.Width, Px(560));

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = new Rectangle(area.Right - width, area.Top, width, area.Height);

            IconButton close = new IconButton(Icons.Close, "Close this panel", false)
            {
                Location = new Point(width - ControlHeight - Px(16), Px(16)),
                DialogResult = DialogResult.Cancel
            };
            host.SetBounds(Px(24), TopHeight - Px(8), width - Px(32),
                area.Height - TopHeight - FootHeight + Px(8));
            Controls.AddRange(new Control[] { close, host });
        }

        // Replaces everything between the title and the buttons.
        protected void ShowContent(Stack content, Slide slide)
        {
            Transition.Run(host, () =>
            {
                foreach (Control old in host.Controls.Cast<Control>().ToArray())
                    old.Dispose();

                content.Padding = Space(0, 0, 16, 0);
                scroll = new ScrollArea(content);
                host.Controls.Add(scroll);
            }, slide);
        }

        // Where the messages are.
        protected void ScrollToTop()
        {
            scroll.ScrollBy(-scroll.Controls[1].Height);
        }

        // Comes in from the right.
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            int place = Left;

            Motion.Run(this, Motion.Slide, t =>
            {
                Left = place + (int)(Px(48) * (1 - t));
                Opacity = t;
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw.Fill(e.Graphics, new Rectangle(0, 0, 1, Height), Theme.InputBorder);
            Draw.Fill(e.Graphics, new Rectangle(0, Height - FootHeight,
                Width, 1), Theme.Border);
        }
    }
}

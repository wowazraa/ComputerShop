// FILE:     Components/Inputs/HintTextBox.cs
// PURPOSE:  Text box that shows a hint while it is empty. The hint uses the
//           theme colours, so it is readable in light and dark mode.
// USED BY:  Components/Inputs/FieldFrame.cs

using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class HintTextBox : TextBox, IThemed
    {
        private const int WmPaint = 0x000F;
        private const int WmPrintClient = 0x0318;

        private readonly string hint;

        public HintTextBox(string hint)
        {
            this.hint = hint;
            BorderStyle = BorderStyle.None;
            Font = Theme.Body;
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            ForeColor = Theme.Ink;
            BackColor = Theme.Surface;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // Check the message first: reading TextLength sends a message too.
            if (hint == null ||
                (m.Msg != WmPaint && m.Msg != WmPrintClient) || TextLength > 0)
                return;

            if (m.Msg == WmPaint)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                    DrawHint(g);
            }
            else if (m.Msg == WmPrintClient && m.WParam != IntPtr.Zero)
            {
                using (Graphics g = Graphics.FromHdc(m.WParam))
                    DrawHint(g);
            }
        }

        private void DrawHint(Graphics g)
        {
            // In a large box the hint starts where the typed text will start.
            if (Multiline)
                Draw.Lines(g, hint, Font, ClientRectangle, Theme.Muted);
            else
                Draw.Text(g, hint, Font, ClientRectangle, Theme.Muted);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }
    }
}

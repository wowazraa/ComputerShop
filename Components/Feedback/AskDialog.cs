// FILE:     Components/Feedback/AskDialog.cs
// PURPOSE:  Small window that asks a question or tells something important.
//           Replaces the grey Windows message box.
// EXAMPLE:  if (AskDialog.Ask(this, "Sign out?", "...", "Sign out", false))
// USED BY:  Pages/, Forms/
// BASED ON: Forms/AppForm.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class AskDialog : AppForm
    {
        private AskDialog(string title, string text, string yes, string no,
            bool danger) : base(Brand.Name)
        {
            ClientSize = new Size(Px(420), Px(172));
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = ShowInTaskbar = false;

            TextLabel heading = new TextLabel(title, TextRole.Subtitle);
            heading.SetBounds(Px(24), Px(20), Px(372), Px(24));
            TextLabel body = new TextLabel(text, TextRole.Hint, true);
            body.SetBounds(Px(24), Px(50), Px(372), Px(56));

            AppButton confirm = new AppButton(
                yes, danger ? ButtonKind.Danger : ButtonKind.Primary)
            {
                DialogResult = DialogResult.OK
            };
            confirm.Location = new Point(Px(396) - confirm.Width, Px(118));

            Controls.AddRange(new Control[] { heading, body, confirm });

            if (no != null)
            {
                AppButton cancel = new AppButton(no, ButtonKind.Secondary)
                {
                    DialogResult = DialogResult.Cancel
                };
                cancel.Location = new Point(
                    confirm.Left - cancel.Width - Px(8), Px(118));
                Controls.Add(cancel);

                // For a dangerous action the safe button is chosen first.
                CancelButton = cancel;
                ActiveControl = danger ? cancel : confirm;
            }

            AcceptButton = danger ? null : confirm;
        }

        // True when the user agrees.
        public static bool Ask(
            Control owner, string title, string text, string yes, bool danger)
        {
            using (AskDialog dialog = new AskDialog(title, text, yes, "Cancel", danger))
                return dialog.ShowDialog(owner.FindForm()) == DialogResult.OK;
        }

        public static void Tell(Control owner, string title, string text)
        {
            using (AskDialog dialog = new AskDialog(title, text, "OK", null, false))
                dialog.ShowDialog(owner.FindForm());
        }
    }
}

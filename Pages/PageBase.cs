// FILE:     Pages/PageBase.cs
// PURPOSE:  Parent of every page shown in the main window: background colour,
//           message bar, and errors shown as a message instead of a crash.
// EXTENDED: The other files in Pages/, except DetailsDialog.cs
// OPENED BY: Forms/MainForm.cs

using System;
using System.Windows.Forms;

namespace ComputerShop
{
    internal abstract class PageBase : Area
    {
        protected readonly MessageBar Messages = new MessageBar(true);

        protected PageBase() : base(() => Theme.Canvas)
        {
            Dock = DockStyle.Fill;
            Resize += (s, e) => Messages.Place();
        }

        // Builds the screen and loads its data, called once. The page joins
        // the window when it is complete: adding the parts one by one to an
        // open window takes about three times as long.
        public void OpenIn(Control host)
        {
            Size = host.ClientSize;
            SuspendLayout();
            Build();
            Controls.Add(Messages);
            Messages.BringToFront();
            Try(LoadData);
            ResumeLayout(true);
            host.Controls.Add(this);
            BringToFront();
        }

        protected abstract void Build();

        protected virtual void LoadData()
        {
        }

        // False keeps the page open, for example because of unsaved changes.
        public virtual bool CanLeave()
        {
            return true;
        }

        // The usual page: header, then parts below each other, scrolling.
        protected Stack NewStack(PageHeader header)
        {
            Stack stack = new Stack(Sizes.Gap)
            {
                Padding = new Padding(Sizes.PagePadding),
                StretchLast = true
            };

            stack.Add(header);
            Controls.Add(new ScrollArea(stack));
            return stack;
        }

        // Runs an action and shows any problem in the message bar.
        protected bool Try(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                Messages.ShowError(DbErrors.Describe(ex));
                return false;
            }
        }
    }
}

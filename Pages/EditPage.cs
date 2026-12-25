// FILE:     Pages/EditPage.cs
// PURPOSE:  Full page to add or change one record. Checks the input, shows
//           mistakes at the field, and saves through the adapter.
// OPENED BY: Pages/ListPage.cs
// LAYOUT:   Pages/EditPage.Layout.cs
// CONNECTS: Modules/ListModule.cs (fields and adapter)

using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class EditPage : PageBase
    {
        private readonly ListModule module;
        private readonly DataRow row;       // null = a new record
        private readonly bool canSave;

        // One list of inputs for each section. A heading has no input (null).
        private readonly FieldBox[][] boxes;
        private Record before;

        // Raised when the page wants to close, with the message to show.
        public event Action<string> Closed;

        public EditPage(ListModule module, DataRow row)
        {
            this.module = module;
            this.row = row;
            canSave = Adapter.Auth.Can(
                row == null ? Permission.Insert : Permission.Update);

            boxes = module.Form.Select(section => section.Fields.Select(f =>
                f.Kind == FieldKind.Heading ? null : new FieldBox(f)).ToArray())
                .ToArray();
        }

        private FieldBox[] AllBoxes
        {
            get { return boxes.SelectMany(b => b).Where(b => b != null).ToArray(); }
        }

        // Used by modules with extra rules, for example Users.
        public FieldBox Box(string column)
        {
            return AllBoxes.First(b => b.Field.Column == column);
        }

        public bool IsNew
        {
            get { return row == null; }
        }

        // A value that is in the record, but not in the form.
        public object Saved(string column)
        {
            return row == null ? null : row[column];
        }

        protected override void LoadData()
        {
            foreach (FieldBox box in AllBoxes)
            {
                box.LoadChoices();
                box.Value = row == null ? box.Field.Start
                    : row.Table.Columns.Contains(box.Field.Column)
                        ? row[box.Field.Column] : null;
                box.Locked = !canSave;
                box.Changed += ShowProgress;
            }

            if (module.Prepare != null)
                module.Prepare(this);

            before = ReadValues();
            ShowProgress();
        }

        private Record ReadValues()
        {
            Record values = new Record();

            foreach (FieldBox box in AllBoxes)
                values[box.Field.Column] = box.Value;

            return values;
        }

        private void Save()
        {
            if (!canSave || !CheckInput())
                return;

            Record values = ReadValues();

            if (Try(() => Store(values)))
                Closed("The " + module.One + " was " + (IsNew ? "added." : "saved."));
        }

        private void Store(Record values)
        {
            if (IsNew)
                module.Data.Insert(values);
            else
                module.Data.Update((int)row[module.Data.Key], values);
        }

        // Marks every wrong field and opens the section of the first one.
        private bool CheckInput()
        {
            int firstSection = -1;
            FieldBox first = null;

            for (int i = 0; i < boxes.Length; i++)
            {
                foreach (FieldBox box in boxes[i].Where(b => b != null))
                {
                    box.Problem = box.FindProblem();

                    if (box.Problem != null && first == null)
                    {
                        first = box;
                        firstSection = i;
                    }
                }
            }

            if (first == null)
                return true;

            ShowSection(firstSection);
            first.Input.Focus();
            return false;
        }

        // ---------- Leaving ----------

        private bool HasChanges
        {
            get
            {
                Record now = ReadValues();
                return canSave && before != null &&
                       before.Keys.Any(c => before.Text(c) != now.Text(c));
            }
        }

        public override bool CanLeave()
        {
            return !HasChanges || AskDialog.Ask(this, "Leave without saving?",
                "Your changes to this " + module.One + " will be lost.",
                "Leave", true);
        }

        private void Cancel()
        {
            if (CanLeave())
                Closed(null);
        }

        protected override bool ProcessCmdKey(ref Message message, Keys key)
        {
            if (key == Keys.Escape)
                Cancel();
            else if (key == (Keys.Control | Keys.S))
                Save();
            else
                return base.ProcessCmdKey(ref message, key);

            return true;
        }
    }
}

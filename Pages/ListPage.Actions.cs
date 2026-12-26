// FILE:     Pages/ListPage.Actions.cs
// PURPOSE:  What happens after a click in the list: details, new, edit,
//           delete, the switches of the page Access, the import, and the Excel
//           file of a report.
// PART OF:  Pages/ListPage.cs
// CONNECTS: Pages/DetailsDialog.cs, Pages/EditPage.cs,
//           Pages/ImportDialog.cs, Components/Feedback/AskDialog.cs,
//           Lib/Tools/ExcelFile.cs

using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class ListPage
    {
        // The buttons at the end of a row, as far as they are allowed.
        private IEnumerable<RowAction> RowActions()
        {
            if (module.Extra != null && Adapter.Auth.Can(module.ExtraNeeds))
                yield return new RowAction(
                    module.ExtraGlyph, module.ExtraName, false, RunExtra);

            if (CanEdit)
                yield return new RowAction(Icons.Edit, "Edit", false, OpenEditor);

            if (module.Form != null && module.CanDelete &&
                Adapter.Auth.Can(Permission.Delete))
                yield return new RowAction(Icons.Delete, "Delete", true, Delete);
        }

        private void RunExtra(DataRow row)
        {
            ShowDone(module.Extra(this, row));
        }

        private void Import()
        {
            ShowDone(ImportDialog.Show(this, module.Import()));
        }

        // message = what was saved, or null when nothing changed.
        private void ShowDone(string message)
        {
            if (message != null && Try(Reload))
                Messages.ShowSuccess(message);
        }

        private void ShowDetails(DataRow row)
        {
            bool edit = false;
            Try(() => edit = DetailsDialog.Show(this, module, row, CanEdit));

            if (edit)
                OpenEditor(row);
        }

        // row = null opens an empty form.
        private void OpenEditor(DataRow row)
        {
            Transition.Run(Parent, () =>
            {
                EditPage editor = new EditPage(module, row);
                editor.Closed += message => CloseEditor(editor, message);
                editor.OpenIn(Parent);
                Visible = false;
                editor.FocusFirst();
            }, Slide.Left);
        }

        private void CloseEditor(EditPage editor, string message)
        {
            Transition.Run(Parent, () =>
            {
                Visible = true;
                editor.Dispose();
                list.Table.Grid.Focus();
                ShowDone(message);
            }, Slide.Right);
        }

        private void Delete(DataRow row)
        {
            bool sure = AskDialog.Ask(this, "Delete this " + module.One + "?",
                "\"" + row[module.TitleColumn] + "\" disappears from the list. " +
                "You cannot undo this here.", "Delete " + module.One, true);

            if (sure && Try(() => module.Data.Delete((int)row[module.Data.Key])) &&
                Try(Reload))
                Messages.ShowSuccess("The " + module.One + " was deleted.");
        }

        private void Switch(DataRow row, string column)
        {
            Try(() => module.Switch(row, column));
            Try(LoadRows);
        }

        // Writes all rows of the report, not only the open page.
        private void Export()
        {
            ExcelFile.Prepare();

            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Excel workbook (*.xlsx)|*.xlsx",
                FileName = module.Name + ".xlsx"
            })
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK &&
                    Try(() => ExcelFile.Save(dialog.FileName, module.Name,
                        ((ReportAdapter)module.Data).All(filters.Read(), list.Request))))
                    Messages.ShowSuccess("The Excel file was saved.");
            }
        }
    }
}

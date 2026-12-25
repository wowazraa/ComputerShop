// FILE:     Pages/TransferPage.cs
// PURPOSE:  One card for everything that can be imported from a file. Products
//           and customers can also be written to a file.
// OPENED BY: Modules/ModuleCatalog.cs -> "Data transfer"
// CONNECTS: Modules/ImportCatalog.cs, Pages/ImportDialog.cs,
//           Adapter.Import (Lib/Adapters/ImportAdapter.cs)

using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class TransferPage : PageBase
    {
        private const string Advice = "## Good to know\n" +
            "- Every import has its own sample file. Download it, replace the " +
            "examples with your lines, then choose the file.\n" +
            "- You see what is new, what is already there and what is wrong before " +
            "anything is saved. Importing only adds, it never changes a record.\n" +
            "- A file from Export can be imported again.\n" +
            "- Sales and repairs are in Reports, where you can save them as an " +
            "Excel file.";

        protected override void Build()
        {
            Stack stack = NewStack(new PageHeader("Data transfer",
                "Bring records in from an Excel or CSV file, or save them to one."));
            stack.StretchLast = false;
            stack.Add(new CardGrid(3, 270, ActionCard.CardHeight)).Controls.AddRange(
                ImportCatalog.All().Select(p => (Control)NewCard(p)).ToArray());
            stack.Add(new Article(Advice));
        }

        private ActionCard NewCard(ImportPlan plan)
        {
            string name = plan.Name.ToLowerInvariant();
            AppButton import = new AppButton("Import", ButtonKind.Primary, Icons.FileIn)
            {
                AccessibleName = "Import " + name,
                Enabled = Adapter.Auth.Can(Permission.Insert)
            };
            AppButton export = new AppButton(
                "Export", ButtonKind.Secondary, Icons.FileOut)
            {
                AccessibleName = "Export " + name
            };
            import.Click += (s, e) => Import(plan);
            export.Click += (s, e) => Export(plan);

            return new ActionCard(plan.Glyph, plan.Name, plan.Note,
                plan.CanExport ? new[] { import, export } : new[] { import });
        }

        private void Import(ImportPlan plan)
        {
            string message = ImportDialog.Show(this, plan);

            if (message != null)
                Messages.ShowSuccess(message);
        }

        private void Export(ImportPlan plan)
        {
            ExcelFile.Prepare();

            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "Excel workbook (*.xlsx)|*.xlsx|CSV file (*.csv)|*.csv",
                FileName = plan.Name + ".xlsx"
            })
            {
                int count = 0;

                if (dialog.ShowDialog(FindForm()) == DialogResult.OK &&
                    Try(() => count = Adapter.Import.Export(plan, dialog.FileName)))
                    Messages.ShowSuccess(plan.Count(count) + " exported.");
            }
        }
    }
}

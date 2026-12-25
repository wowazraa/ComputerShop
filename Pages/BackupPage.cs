// FILE:     Pages/BackupPage.cs
// PURPOSE:  Saves the whole database to a file, or replaces it by a file.
// OPENED BY: Modules/ModuleCatalog.cs -> "Backup", only for admins
// CONNECTS: Adapter.Backup (Lib/Adapters/BackupAdapter.cs),
//           Components/Cards/ActionCard.cs

using System.IO;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class BackupPage : PageBase
    {
        private const string Advice = "## Good to know\n" +
            "- Backups are saved in " + BackupAdapter.Folder +
            ". The name has the date and the time. The pictures are in a zip " +
            "file with the same name.\n" +
            "- Copy both files to another disk too. A backup on the same computer " +
            "does not help when that computer breaks.\n" +
            "- Restoring replaces everything: all sales, repairs, customers and " +
            "accounts since that backup are gone.\n" +
            "- After restoring you sign in again.";

        protected override void Build()
        {
            AppButton save = new AppButton(
                "Back up now", ButtonKind.Primary, Icons.Backup);
            AppButton restore = new AppButton(
                "Choose a backup", ButtonKind.Secondary, Icons.Restore);
            save.Click += (s, e) => Save();
            restore.Click += (s, e) => Restore();

            Stack stack = NewStack(new PageHeader("Backup",
                "Keep a safe copy of the database and the pictures."));
            stack.StretchLast = false;
            stack.Add(new CardGrid(2, 320, ActionCard.CardHeight)).Controls.AddRange(
                new Control[]
                {
                    new ActionCard(Icons.Backup, "Back up",
                        "Writes all tables and pictures to files. The program can be used " +
                        "in the meantime.", save),
                    new ActionCard(Icons.Restore, "Restore",
                        "Brings back an older state from a file. Make a new " +
                        "backup first.", restore)
                });
            stack.Add(new Article(Advice));
        }

        private void Save()
        {
            string path = null;

            if (Try(() => path = Adapter.Backup.Save()))
                Messages.ShowSuccess("Saved as " + path);
        }

        private void Restore()
        {
            using (OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Backup file (*.bak)|*.bak",
                InitialDirectory = Directory.Exists(BackupAdapter.Folder)
                    ? BackupAdapter.Folder : ""
            })
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK ||
                    !AskDialog.Ask(this, "Replace the whole database?",
                        "Everything since this backup will be lost: " +
                        Path.GetFileName(dialog.FileName), "Restore", true) ||
                    !Try(() => Adapter.Backup.Restore(dialog.FileName)))
                    return;
            }

            // The accounts may be different now, so sign in again.
            AskDialog.Tell(this, "The backup was restored", "Please sign in again.");
            FindForm().DialogResult = DialogResult.OK;
        }
    }
}

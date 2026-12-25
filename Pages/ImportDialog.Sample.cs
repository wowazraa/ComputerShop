// FILE:     Pages/ImportDialog.Sample.cs
// PURPOSE:  First step of the import panel: download the sample, read what goes
//           into each column, choose the filled file.
// PART OF:  Pages/ImportDialog.cs
// CONNECTS: Adapter.Import (Lib/Adapters/ImportAdapter.cs)

using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class ImportDialog
    {
        private const string Files =
            "Excel or CSV file (*.xlsx, *.csv)|*.xlsx;*.csv|All files (*.*)|*.*";

        private void ShowStart(string problem)
        {
            AppButton excel = new AppButton(
                "Sample for Excel", ButtonKind.Secondary, Icons.Excel);
            AppButton csv = new AppButton(
                "Sample as CSV", ButtonKind.Secondary, Icons.FileOut);
            excel.Click += (s, e) => SaveSample("xlsx");
            csv.Click += (s, e) => SaveSample("csv");

            Stack sample = new Stack(Sizes.Px(12));
            sample.Add(new DocText("It has the right columns and a few example " +
                "lines. Replace the examples with your own lines and keep the first line."));
            sample.Add(new ButtonRow(excel, csv));

            Stack content = NewContent(problem, true);
            content.Add(new FormPanel("1. Download the sample", null, sample));
            content.Add(new Article("## 2. Fill it in\n| Column | What to write |\n" +
                string.Join("\n", plan.Columns.Select(c => "| " +
                    ImportPlan.HeadOf(c) + " | " + ImportPlan.HelpFor(c) + " |"))));
            content.Add(new Article("## 3. Choose your file\nClick Choose a file, or " +
                "drop the file here. You see what is in it before anything is saved."));
            Go(note, content, "Choose a file", ChooseFile);
        }

        private void SaveSample(string kind)
        {
            using (SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = kind == "xlsx" ? "Excel workbook (*.xlsx)|*.xlsx"
                    : "CSV file (*.csv)|*.csv",
                FileName = plan.Name + " sample." + kind
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                ScrollToTop();

                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    Adapter.Import.SaveSample(plan, dialog.FileName);
                    messages.ShowSuccess("The sample was saved as " +
                        Path.GetFileName(dialog.FileName) + ".");
                }
                catch (Exception ex)
                {
                    messages.ShowError(DbErrors.Describe(ex));
                }
            }
        }

        private void ChooseFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = Files })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    Look(dialog.FileName);
            }
        }
    }
}

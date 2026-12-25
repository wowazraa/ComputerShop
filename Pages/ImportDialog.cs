// FILE:     Pages/ImportDialog.cs
// PURPOSE:  Side panel to import a file in three steps: get the sample and choose
//           a file, see what is in it, see what was added. Nothing is saved
//           before the user has seen the second step.
// PARTS:    ImportDialog.Sample.cs has the first step.
// OPENED BY: Pages/TransferPage.cs, Pages/ListPage.cs (button Import),
//           Modules/CategoriesModule.cs
// BASED ON: Components/Layout/SidePanel.cs
// CONNECTS: Adapter.Import (Lib/Adapters/ImportAdapter.cs)

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class ImportDialog : SidePanel
    {
        private const int MostShown = 50;       // lines in one list of problems

        private readonly ImportPlan plan;
        private readonly AppButton main =
            new AppButton("Choose a file", ButtonKind.Primary, Icons.FileIn);
        private readonly string note;
        private Action next;                    // what the main button does
        private ImportCheck check;
        private MessageBar messages;            // at the top of the content
        private int added;

        private ImportDialog(Form owner, ImportPlan plan) : base(owner, "Import",
            "Import " + plan.Name.ToLowerInvariant(), plan.Note)
        {
            this.plan = plan;
            note = plan.Note;
            ExcelFile.Prepare();
            AddButtons(main);
            main.Click += (s, e) => next();
            ShowStart(null);

            AllowDrop = true;
            DragEnter += (s, e) => e.Effect = e.Data.GetDataPresent(
                DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            DragDrop += (s, e) =>
                Look(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
        }

        // The message for the page, or null when nothing was added.
        public static string Show(Control owner, ImportPlan plan)
        {
            using (ImportDialog dialog = new ImportDialog(owner.FindForm(), plan))
            {
                dialog.ShowDialog(owner.FindForm());
                return dialog.added == 0 ? null : dialog.AddedText;
            }
        }

        private string AddedText
        {
            get
            {
                return plan.Count(added) + (added == 1 ? " was added." : " were added.");
            }
        }

        // ---------- Step 2: what is in the file ----------

        private void Look(string path)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                check = Adapter.Import.Check(plan, path);
            }
            catch (Exception ex)
            {
                ShowStart(DbErrors.Describe(ex));
                return;
            }

            AppButton other = new AppButton(
                "Choose another file", ButtonKind.Secondary, Icons.FileIn);
            other.Click += (s, e) => ChooseFile();

            int fresh = check.Fresh.Count;
            Stack content = NewContent(fresh > 0 ? null
                : "There is nothing new to add in this file.", true);
            content.Add(new CardGrid(3, 120, 74)).Controls.AddRange(new Control[]
            {
                new StatCard("New", Icons.Add) { Value = fresh.ToString("N0") },
                new StatCard("Already there", Icons.Copy) { Value = check.Same.Count.ToString("N0") },
                new StatCard("With a mistake", Icons.Alert) { Value = check.Wrong.Count.ToString("N0") }
            });

            if (check.Ignored.Length > 0)
                content.Add(new Article("These columns are not used: " +
                    string.Join(", ", check.Ignored) + "."));

            AddProblems(content);

            if (fresh > 0)
                content.Add(new ButtonRow(other));

            Go(Path.GetFileName(path), content, fresh > 0
                ? "Add " + plan.Count(fresh) : "Choose another file",
                fresh > 0 ? (Action)Save : ChooseFile);
        }

        private void AddProblems(Stack content)
        {
            AddList(content, "Lines with a mistake", check.Wrong);
            AddList(content, "Already there, left out", check.Same);
        }

        private static void AddList(
            Stack content, string title, List<ImportProblem> problems)
        {
            if (problems.Count == 0)
                return;

            content.Add(new Article("## " + title + "\n| Line | Why |\n" +
                string.Join("\n", problems.OrderBy(p => p.Line).Take(MostShown)
                    .Select(p => "| " + p.Line + " | " +
                        p.Text.Replace("|", "/").Replace("\n", " ") + " |")) +
                (problems.Count <= MostShown ? "" : "\n\nAnd " +
                    (problems.Count - MostShown).ToString("N0") + " more.")));
        }

        // ---------- Step 3: what was added ----------

        private void Save()
        {
            string problem = null;
            main.Enabled = false;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Adapter.Import.Save(plan, check, ShowProgress);
            }
            catch (Exception ex)
            {
                problem = " Then it stopped: " + DbErrors.Describe(ex) +
                    " Import the file again to add the rest.";
            }

            added += check.Added;
            main.Enabled = true;
            Stack content = NewContent((check.Added == 0 ? "Nothing was added."
                : AddedText) + problem, problem != null || check.Added == 0);
            AddProblems(content);

            if (check.Wrong.Count > 0)
                content.Add(new Article("Correct these lines in your file and import " +
                    "it again. What was added is not added twice."));

            Go(Note, content, "Done", Close, Icons.Check);
        }

        private void ShowProgress(int done)
        {
            if (done % 25 != 0)
                return;

            SetMain("Added " + done + " of " + check.Fresh.Count);
            main.Update();
        }

        // ---------- Helpers ----------

        private Stack NewContent(string message, bool isProblem)
        {
            Stack content = new Stack(Sizes.Gap);
            messages = content.Add(new MessageBar(false) { Stays = true });

            if (message != null)
                messages.Show(message, isProblem);

            return content;
        }

        private void Go(string below, Stack content, string button, Action action,
            string glyph = Icons.FileIn)
        {
            next = action;
            Note = below;
            main.Glyph = glyph;
            SetMain(button);
            ShowContent(content, Visible ? Slide.Left : Slide.None);
            Invalidate();
        }

        private void SetMain(string text)
        {
            main.SetText(text);
            PlaceButtons();
        }
    }
}

// FILE:     Components/Pick/PickDialog.cs
// PURPOSE:  Window to choose a customer or a product: search box, category
//           buttons, cards with pictures, and page numbers. Only the open page
//           is read from the database.
// KEYS:     Type to search, arrow down goes to the cards, Enter chooses.
// BASED ON: Components/Layout/ContentDialog.cs
// CONNECTS: Components/Pick/PickCard.cs, Components/Tables/Pager.cs,
//           Components/Layout/TabRow.cs, Lib/Adapters/TableAdapter.cs
// USED BY:  Components/Pick/PickField.cs

using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class PickDialog : ContentDialog
    {
        private const int Columns = 3;

        private readonly Picker picker;
        private readonly object current;
        private readonly int rows;
        private readonly HintTextBox search;
        private readonly TabRow categories;
        private readonly string[] names;        // of the categories
        private readonly Area cards = new Area();
        private readonly Pager pager = new Pager();
        private readonly PhotoCache photos = new PhotoCache();
        private readonly Timer timer = new Timer { Interval = 200 };
        private int category;           // 0 = all
        private DataRow chosen;

        private PickDialog(Rectangle screen, Picker picker, object current)
            : base("Choose", "Choose a " + picker.One, "")
        {
            this.picker = picker;
            this.current = current;
            int width = Px(860), top = TopHeight - Px(12);

            search = new HintTextBox(picker.SearchExample) { AccessibleName = "Find" };
            FieldFrame frame = new FieldFrame(search, Icons.Search);
            frame.SetBounds(Px(24), top, width, ControlHeight);
            top = frame.Bottom + Px(10);

            names = picker.FilterValues();
            categories = new TabRow(new[] { "All" }.Concat(names)
                .ToArray(), 0, ChooseCategory);
            categories.SetBounds(Px(24), top, width,
                System.Math.Min(categories.HeightFor(width) + Px(8), Px(80)));
            categories.Visible = names.Length > 0;
            top = categories.Visible ? categories.Bottom + Px(2) : top + Px(4);

            // As many lines as fit on the screen, at most four.
            int line = PickCard.HeightFor(picker) + Gap;
            int bottom = pager.Height + Px(50) + Px(64);
            rows = System.Math.Max(2, System.Math.Min(4,
                (screen.Height - Px(60) - top - bottom) / line));
            cards.SetBounds(Px(24), top, width, rows * line);
            pager.SetBounds(Px(24) - CardPadding, cards.Bottom,
                width + CardPadding * 2, Px(50));

            ClientSize = new Size(width + Px(48), cards.Bottom + bottom);
            Controls.AddRange(new Control[] { frame, categories, cards, pager });
            AddButtons(null);
            ActiveControl = search;

            timer.Tick += (s, e) => LoadCards(0);
            search.TextChanged += (s, e) => { timer.Stop(); timer.Start(); };
            pager.Chosen += LoadCards;
            LoadCards(0);
        }

        // The chosen record, or null when the window was closed.
        public static DataRow Show(Control owner, Picker picker, object current)
        {
            using (PickDialog dialog = new PickDialog(
                Screen.FromControl(owner).WorkingArea, picker, current))
                return dialog.ShowDialog(owner.FindForm()) == DialogResult.OK
                    ? dialog.chosen : null;
        }

        private void ChooseCategory(int number)
        {
            category = number;
            categories.Open = number;
            LoadCards(0);
        }

        private void LoadCards(int page)
        {
            timer.Stop();
            Filter filter = new Filter { Search = search.Text };

            if (category > 0)
                filter.With(picker.Filter, names[category - 1]);

            PageResult found = picker.Data.List(filter,
                new PageRequest { Number = page, Size = Columns * rows });

            Transition.Quietly(cards, () =>
            {
                foreach (Control old in cards.Controls.Cast<Control>().ToArray())
                    old.Dispose();

                photos.Clear();
                foreach (DataRow row in found.Rows.Rows)
                    AddCard(row, cards.Controls.Count);

                if (found.Total == 0)
                    cards.Controls.Add(new TextLabel(
                        "Nothing found. Try another word.", TextRole.Hint)
                        { Width = cards.Width });
            });

            Note = found.Total + " found";
            pager.Show(found.Number, found.Size, found.Total);
            Invalidate();
        }

        private void AddCard(DataRow row, int place)
        {
            int width = (cards.Width - Gap * (Columns - 1)) / Columns;
            int height = PickCard.HeightFor(picker);
            PickCard card = new PickCard(picker, row,
                photos.Get(row[PictureAdapter.Column]),
                Equals(row[picker.Data.Key], current));

            card.SetBounds(place % Columns * (width + Gap),
                place / Columns * (height + Gap), width, height);
            card.Click += (s, e) => Choose(row);
            cards.Controls.Add(card);
        }

        private void Choose(DataRow row)
        {
            chosen = row;
            DialogResult = DialogResult.OK;
        }

        protected override bool ProcessCmdKey(ref Message message, Keys key)
        {
            PickCard first = cards.Controls.OfType<PickCard>()
                .FirstOrDefault(c => c.Enabled);

            if (!search.Focused || first == null ||
                (key != Keys.Down && key != Keys.Enter))
                return base.ProcessCmdKey(ref message, key);

            // Enter takes the only card that is left.
            if (key == Keys.Down)
                first.Focus();
            else if (cards.Controls.Count == 1 && !timer.Enabled)
                Choose(first.Row);

            return true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                photos.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

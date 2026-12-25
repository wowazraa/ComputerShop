// FILE:     Components/Tables/TableView.cs
// PURPOSE:  The table for all lists and reports: headings that sort, rows
//           that react to the mouse, and status badges. It only holds the
//           rows of the open page.
// EXAMPLE:  new TableView("Name|Product|30", "Price|Price|15|N2")
// COLUMNS:  "DatabaseColumn|Heading|Width|Format"
//           Width is relative. Formats: N2 money, N0 whole number, code,
//           yyyy-MM-dd date, badge = status, stock = number in colour,
//           switch = on/off that can be clicked,
//           photo:Brand = picture, name, and the column Brand below it,
//           person:Email = the same with a round picture.
//           A heading that ends with * hides in a narrow window, ** earlier.
// PAINTING: TableView.Painting.cs, TableView.Photos.cs, TableView.Switches.cs,
//           TableView.Actions.cs (buttons at the end of a row)
// USED BY:  Components/Tables/TableCard.cs, Pages/HomePage.cs

using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class TableView : Area, IThemed
    {
        public readonly DataGridView Grid;
        public string EmptyText = "Nothing to show";

        // The user clicked a row.
        public event Action<DataRow> Opened;

        // A switch was clicked: the row and the column.
        public event Action<DataRow, string> Switched;

        // The user wants another order. Without a listener nothing sorts.
        public event Action Sorted;

        public string SortColumn { get; private set; }
        public bool SortDown { get; private set; }

        public TableView(params string[] columns)
        {
            Dock = DockStyle.Fill;
            Grid = NewGrid();

            // Lets the table fill its rows before it is part of a window.
            Grid.BindingContext = new BindingContext();
            Grid.HandleCreated += (s, e) => Grid.ClearSelection();

            foreach (string column in columns)
                Grid.Columns.Add(NewColumn(column.Split('|')));

            Controls.Add(Grid);
            ConnectEvents();
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            Grid.BackgroundColor = Theme.Surface;
        }

        // ---------- Rows and sorting ----------

        public void Show(DataTable rows)
        {
            photos.Clear();
            Grid.DataSource = rows;
            Grid.ClearSelection();
        }

        // First click sorts up, the second down, the third as at the start.
        private void SortBy(DataGridViewColumn column)
        {
            if (Sorted == null)
                return;

            bool same = SortColumn == column.Name;
            SortColumn = same && SortDown ? null : column.Name;
            SortDown = same && !SortDown;
            Sorted();
        }

        // Height that shows every row of the page without a scroll bar.
        public int NeededHeight
        {
            get
            {
                return HeadHeight + (Grid.RowCount == 0
                    ? Px(120) : Grid.RowCount * RowHeight) + 1;
            }
        }

        // ---------- Mouse and keyboard ----------

        private void ConnectEvents()
        {
            Grid.CellPainting += PaintCell;
            Grid.Paint += PaintEmptyText;
            Grid.CellMouseMove += (s, e) => SetHover(
                e.RowIndex, e.ColumnIndex, ActionAt(e.ColumnIndex, e.X));
            Grid.CellMouseLeave += (s, e) => SetHover(-1, -1, -1);
            Grid.ColumnHeaderMouseClick += (s, e) =>
            {
                if (FormatOf(e.ColumnIndex) != Actions)
                    SortBy(Grid.Columns[e.ColumnIndex]);
            };

            Grid.CellMouseClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.Button != MouseButtons.Left)
                    return;

                if (FormatOf(e.ColumnIndex) == SwitchFormat)
                {
                    Turn(e.RowIndex, e.ColumnIndex);
                    return;
                }

                int action = ActionAt(e.ColumnIndex, e.X);
                Raise(action < 0 ? Opened : actions[action].Run, e.RowIndex);
            };

            // Enter opens a row, Delete removes it.
            Grid.KeyDown += (s, e) =>
            {
                if (Grid.CurrentRow == null || (e.KeyCode != Keys.Enter &&
                    (e.KeyCode != Keys.Delete || DangerAction == null)))
                    return;

                e.Handled = true;
                Raise(e.KeyCode == Keys.Enter ? Opened : DangerAction.Run,
                    Grid.CurrentRow.Index);
            };
        }

        private void Raise(Action<DataRow> happened, int index)
        {
            DataRowView view = Grid.Rows[index].DataBoundItem as DataRowView;
            if (happened != null && view != null)
                happened(view.Row);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (Grid != null)
                ChooseColumns();
        }
    }
}

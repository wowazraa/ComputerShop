// FILE:     Components/Tables/TableView.Actions.cs
// PURPOSE:  The small buttons at the end of a row, for example the pencil and
//           the bin. Each one has a tooltip.
// PART OF:  Components/Tables/TableView.cs
// USED BY:  Pages/ListPage.cs (AddActions)

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    // One button at the end of every row.
    internal class RowAction
    {
        public readonly string Glyph, Name;
        public readonly bool Danger;                // red, and the key Delete
        public readonly Action<DataRow> Run;

        public RowAction(string glyph, string name, bool danger, Action<DataRow> run)
        {
            Glyph = glyph;
            Name = name;
            Danger = danger;
            Run = run;
        }
    }

    internal partial class TableView
    {
        // Format of the last column, with these buttons.
        private const string Actions = "actions";

        private RowAction[] actions = new RowAction[0];
        private int hoverRow = -1;
        private int hoverAction = -1;

        public void AddActions(params RowAction[] wanted)
        {
            actions = wanted;
            Grid.Cursor = Cursors.Hand;

            if (actions.Length == 0)
                return;

            DataGridViewColumn column = NewColumn(new[] { "", "", "1", Actions });
            // The smallest width first: a column cannot be narrower than that.
            column.MinimumWidth = Px(16 + 34 * actions.Length);
            column.Width = column.MinimumWidth;
            Grid.Columns.Add(column);
        }

        private void PaintActions(Graphics g, Rectangle cell, bool hoverHere)
        {
            for (int i = 0; i < actions.Length; i++)
            {
                Rectangle box = new Rectangle(cell.Left + Px(8 + i * 34),
                    cell.Top + (cell.Height - Px(30)) / 2, Px(32), Px(30));
                bool hover = hoverHere && hoverAction == i, red = actions[i].Danger;

                if (hover)
                    Draw.Box(g, box, Radius,
                        red ? Theme.DangerSoft : Theme.PrimarySoft, Theme.Surface);

                Draw.Text(g, actions[i].Glyph, Theme.Icon, box, !hover ? Theme.Muted
                    : red ? Theme.Danger : Theme.PrimaryText, Align.Center);
            }
        }

        // x is measured from the left of the cell. -1 = another column.
        private int ActionAt(int column, int x)
        {
            return column < 0 || FormatOf(column) != Actions ? -1
                : Math.Max(0, Math.Min(actions.Length - 1, (x - Px(8)) / Px(34)));
        }

        private void SetHover(int row, int column, int action)
        {
            if (row == hoverRow && action == hoverAction)
                return;

            int old = hoverRow;
            hoverRow = row;
            hoverAction = action;

            if (row >= 0 && action >= 0)
                Grid[column, row].ToolTipText = actions[action].Name;

            foreach (int changed in new[] { old, row })
            {
                if (changed >= 0 && changed < Grid.RowCount)
                    Grid.InvalidateRow(changed);
            }
        }

        // The key Delete does the same as the bin.
        private RowAction DangerAction
        {
            get { return actions.FirstOrDefault(a => a.Danger); }
        }
    }
}

// FILE:     Components/Tables/TableView.Painting.cs
// PURPOSE:  Draws headings, rows, badges and the text for an empty table.
// PART OF:  Components/Tables/TableView.cs
// CONNECTS: Components/Tables/Badge.cs, Components/Theme/Draw.cs

using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class TableView
    {
        private void PaintCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0)
                return;

            string format = FormatOf(e.ColumnIndex);
            Rectangle inside = Rectangle.Inflate(e.CellBounds, -CellPadding, 0);

            if (e.RowIndex < 0)
                PaintHeading(e.Graphics, e.CellBounds, inside,
                    Grid.Columns[e.ColumnIndex], format);
            else
                PaintValue(e, inside, format);

            e.Handled = true;
        }

        private void PaintHeading(Graphics g, Rectangle cell, Rectangle inside,
            DataGridViewColumn column, string format)
        {
            Draw.Fill(g, cell, Theme.SurfaceMuted);

            if (format == Actions)
                return;

            bool sorted = column.Name == SortColumn;
            bool right = IsNumber(format);
            Color color = sorted ? Theme.Ink : Theme.Muted;
            int text = Draw.TextWidth(column.HeaderText, Theme.SmallBold);
            int left = right ? inside.Right - text - Px(18) : inside.Left;

            Draw.Text(g, column.HeaderText, Theme.SmallBold, new Rectangle(
                left, cell.Top, inside.Right - left, cell.Height), color);
            Draw.Text(g, !sorted ? Icons.Sort : SortDown ? Icons.SortDown : Icons.SortUp,
                Theme.IconSmall, new Rectangle(left + text + Px(4), cell.Top,
                    Px(16), cell.Height), sorted ? Theme.Ink : Theme.Disabled);
        }

        private void PaintValue(
            DataGridViewCellPaintingEventArgs e, Rectangle inside, string format)
        {
            Graphics g = e.Graphics;
            string text = System.Convert.ToString(e.FormattedValue);
            bool active = e.RowIndex == hoverRow || (Grid.Focused &&
                (e.State & DataGridViewElementStates.Selected) != 0);

            Draw.Fill(g, e.CellBounds,
                active ? Theme.Current.NavHover : Theme.Surface);
            Draw.Fill(g, new Rectangle(e.CellBounds.Left,
                e.CellBounds.Bottom - 1, e.CellBounds.Width, 1), Theme.Border);

            if (format == Actions)
                PaintActions(g, e.CellBounds, e.RowIndex == hoverRow);
            else if (format == SwitchFormat)
                PaintSwitch(g, inside, e.RowIndex, e.ColumnIndex, true.Equals(e.Value));
            else if (HasPhoto(format))
                PaintPhoto(g, inside, text, e.RowIndex, format);
            else if (format == "badge")
                Badge.Paint(g, inside, text, Badge.ToneOf(text), true, false);
            else if (format == "stock")
                Badge.Paint(g, inside, text + " in stock",
                    Badge.ToneOf(LevelOf(e.RowIndex)), false, true);
            else if (text == "")
                Draw.Text(g, "-", Theme.Body, inside, Theme.Disabled,
                    IsNumber(format) ? Align.Right : Align.Left);
            else
                Draw.Text(g, text, format == "code" ? Theme.Code
                        : format == "N2" ? Theme.BodyBold : Theme.Body,
                    inside, Theme.Ink, IsNumber(format) ? Align.Right : Align.Left);
        }

        // "Low stock" and so on, from the column StockLevel of the query.
        private string LevelOf(int row)
        {
            DataRowView view = (DataRowView)Grid.Rows[row].DataBoundItem;
            return view["StockLevel"].ToString();
        }

        private static bool IsNumber(string format)
        {
            return format.StartsWith("N") || format == "stock";
        }

        private void PaintEmptyText(object sender, PaintEventArgs e)
        {
            if (Grid.RowCount == 0)
                Draw.Text(e.Graphics, EmptyText, Theme.Body,
                    new Rectangle(0, HeadHeight, Grid.Width, Px(120)),
                    Theme.Muted, Align.Center);
        }
    }
}

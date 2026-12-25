// FILE:     Components/Tables/TableView.Columns.cs
// PURPOSE:  Creates the grid and its columns from the column texts.
// PART OF:  Components/Tables/TableView.cs

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class TableView
    {
        private class ColumnInfo
        {
            public string Format;
            public int Stars;       // hidden first when there is no room
        }

        private static DataGridView NewGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToResizeColumns = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = HeadHeight,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.None,
                Font = Theme.Body
            };

            grid.RowTemplate.Height = RowHeight;

            // Stops the table flickering while scrolling.
            typeof(DataGridView).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(grid, true, null);

            return grid;
        }

        private static DataGridViewColumn NewColumn(string[] parts)
        {
            string format = parts.Length > 3 ? parts[3] : "";
            string heading = parts[1].TrimEnd('*');
            int stars = parts[1].Length - heading.Length;

            DataGridViewColumn column = new DataGridViewTextBoxColumn
            {
                Name = parts[0],
                DataPropertyName = parts[0],
                HeaderText = heading,
                FillWeight = int.Parse(parts[2]),
                MinimumWidth = System.Math.Max(Px(SmallestWidth(format)),
                    Draw.TextWidth(heading, Theme.SmallBold) + Px(48)),
                SortMode = DataGridViewColumnSortMode.Programmatic,
                Tag = new ColumnInfo
                {
                    Format = format,
                    Stars = stars
                }
            };

            if (format.StartsWith("N") || format == "yyyy-MM-dd")
                column.DefaultCellStyle.Format = format;

            return column;
        }

        // Numbers, dates and badges always get enough room to be read.
        private static int SmallestWidth(string format)
        {
            if (HasPhoto(format))
                return 200;

            switch (format)
            {
                case "badge": return 118;
                case "yyyy-MM-dd":
                case "stock":
                case "N2":
                case "code": return 104;
                case "N0": return 60;
                case SwitchFormat: return 76;
                default: return 116;
            }
        }

        private string FormatOf(int column)
        {
            return ((ColumnInfo)Grid.Columns[column].Tag).Format;
        }

        // Shows every column that has enough room. Columns with ** are
        // hidden first, then those with *, from right to left.
        private void ChooseColumns()
        {
            DataGridViewColumn[] all =
                Grid.Columns.Cast<DataGridViewColumn>().ToArray();
            int needed = all.Sum(c => c.MinimumWidth);

            foreach (DataGridViewColumn column in all.Reverse()
                .Where(c => ((ColumnInfo)c.Tag).Stars > 0)
                .OrderByDescending(c => ((ColumnInfo)c.Tag).Stars).ToArray())
            {
                column.Visible = needed <= Width;

                if (!column.Visible)
                    needed -= column.MinimumWidth;
            }

            ShareWidth(all.Where(c => c.Visible).ToList());
        }

        // Every column gets its share, but never less than it needs. Together
        // they are exactly as wide as the table.
        private void ShareWidth(List<DataGridViewColumn> open)
        {
            int room = Width;
            DataGridViewColumn small;

            do
            {
                float weights = open.Sum(c => c.FillWeight);
                small = open.FirstOrDefault(c => FormatOf(c.Index) == Actions ||
                    room * c.FillWeight / weights < c.MinimumWidth);

                if (small != null)
                {
                    small.Width = small.MinimumWidth;
                    room -= small.Width;
                    open.Remove(small);
                }
            }
            while (small != null);

            for (int i = open.Count; i > 0; i--)
            {
                DataGridViewColumn column = open[i - 1];
                float weights = open.Take(i).Sum(c => c.FillWeight);
                column.Width = (int)(room * column.FillWeight / weights);
                room -= column.Width;
            }
        }
    }
}

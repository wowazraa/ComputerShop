// FILE:     Components/Cards/DetailList.cs
// PURPOSE:  Names and values in groups, in one column or in two that are about
//           equally high. A value that was not filled in is shown as
//           "Not added", so it is easy to find.
// EXAMPLE:  list.AddGroup("Price"); list.Add("Price", "2,500.00");
// USED BY:  Pages/DetailsDialog.cs

using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DetailList : Area, IFitHeight
    {
        private class Line
        {
            public string Name, Value;
            public bool IsGroup;
        }

        private readonly List<Line> lines = new List<Line>();

        // Groups stay together, so this needs at least two of them.
        public bool TwoColumns;

        public void AddGroup(string name)
        {
            lines.Add(new Line { Name = name, IsGroup = true });
        }

        // value = null or "" when it was not filled in.
        public void Add(string name, string value)
        {
            lines.Add(new Line { Name = name, Value = value ?? "" });
        }

        public int Groups
        {
            get { return lines.Count(l => l.IsGroup); }
        }

        public int Count
        {
            get { return lines.Count(l => !l.IsGroup); }
        }

        public int Filled
        {
            get { return lines.Count(l => !l.IsGroup && l.Value != ""); }
        }

        private static int NameWidth
        {
            get { return Px(144); }
        }

        public static int ColumnGap
        {
            get { return Px(32); }
        }

        public int HeightFor(int width)
        {
            int column = ColumnWidth(width);
            return Columns(column).Max(c => ColumnHeight(c, column));
        }

        private int ColumnWidth(int width)
        {
            return TwoColumns ? (width - ColumnGap) / 2 : width;
        }

        // Two columns: the second starts at the group that keeps both short.
        private Line[][] Columns(int width)
        {
            if (!TwoColumns || Groups < 2)
                return new[] { lines.ToArray() };

            return Enumerable.Range(1, lines.Count - 1)
                .Where(i => lines[i].IsGroup)
                .Select(i => new[]
                    { lines.Take(i).ToArray(), lines.Skip(i).ToArray() })
                .OrderBy(pair => pair.Max(c => ColumnHeight(c, width))).First();
        }

        private static int ColumnHeight(Line[] column, int width)
        {
            return column.Sum(l => LineHeight(l, l == column[0], width));
        }

        private static int LineHeight(Line line, bool first, int width)
        {
            if (line.IsGroup)
                return first ? Px(28) : Px(44);

            int text = Draw.LinesHeight(line.Value, Theme.Body, width - NameWidth);
            return System.Math.Max(Px(34), text + Px(16));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int width = ColumnWidth(Width);
            int left = 0;

            foreach (Line[] column in Columns(width))
            {
                int top = 0;

                foreach (Line line in column)
                {
                    int height = LineHeight(line, top == 0, width);
                    PaintLine(e.Graphics, line,
                        new Rectangle(left, top, width, height));
                    top += height;
                }

                left += width + ColumnGap;
            }
        }

        private static void PaintLine(Graphics g, Line line, Rectangle area)
        {
            if (line.IsGroup)
            {
                Draw.Text(g, line.Name, Theme.Heading, new Rectangle(area.Left,
                    area.Bottom - Px(26), area.Width, Px(22)), Theme.Ink);
                return;
            }

            Rectangle value = new Rectangle(area.Left + NameWidth, area.Top + Px(8),
                area.Width - NameWidth, area.Height - Px(9));

            Draw.Fill(g, new Rectangle(area.Left, area.Top, area.Width, 1),
                Theme.Border);
            Draw.Text(g, line.Name, Theme.Body, new Rectangle(area.Left,
                value.Top, NameWidth - Px(8), Px(18)), Theme.Muted);

            if (line.Value != "")
            {
                Draw.Lines(g, line.Value, Theme.Body, value, Theme.Ink);
                return;
            }

            Color color = Theme.Current.Warning;
            Draw.Text(g, Icons.Missing, Theme.IconSmall, new Rectangle(
                value.Left, value.Top, Px(18), Px(18)), color);
            Draw.Text(g, "Not added", Theme.Body, new Rectangle(
                value.Left + Px(20), value.Top, value.Width, Px(18)), color);
        }
    }
}

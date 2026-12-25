// FILE:     Components/Docs/DocTable.cs
// PURPOSE:  Table inside a text. It looks like Components/Tables, but its rows
//           grow with their text, so nothing is cut off. It cannot be sorted.
// USED BY:  Components/Docs/Article.cs

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DocTable : Area, IFitHeight
    {
        private readonly string[][] rows;
        private readonly int[] wanted;      // width of the longest text
        private readonly int[] least;       // width of the longest word

        // The first row is the heading.
        public DocTable(string[][] rows)
        {
            int count = rows.Length == 0 ? 0 : rows.Max(r => r.Length);
            this.rows = rows.Select(r => r.Concat(
                Enumerable.Repeat("", count - r.Length)).ToArray()).ToArray();
            wanted = Widest(count, text => new[] { text });
            least = Widest(count, text => text.Split(' '));
        }

        private int[] Widest(int count, Func<string, string[]> parts)
        {
            return Enumerable.Range(0, count).Select(c => rows.Max(r =>
                parts(r[c]).Max(p => Draw.TextWidth(p, Theme.BodyBold))) +
                Px(24)).ToArray();
        }

        // Every column gets room for its longest word. What is left goes to
        // the columns with long texts.
        private int[] ColumnWidths(int width)
        {
            double need = Math.Max(1, wanted.Sum() - least.Sum());
            double share = Math.Max(0, Math.Min(1, (width - least.Sum()) / need));
            int[] result = least.Select((l, c) =>
                l + (int)((wanted[c] - l) * share)).ToArray();

            // The last column goes up to the edge.
            if (result.Length > 0)
                result[result.Length - 1] = Math.Max(Px(40), width -
                    result.Take(result.Length - 1).Sum());

            return result;
        }

        private int RowHeightFor(int row, int[] widths)
        {
            return row == 0 ? Px(30) : Px(14) + rows[row].Select((text, c) =>
                Draw.LinesHeight(text == "" ? " " : text, Theme.Body,
                    widths[c] - Px(24))).Max();
        }

        public int HeightFor(int width)
        {
            int[] widths = ColumnWidths(width);
            return rows.Select((r, i) => RowHeightFor(i, widths)).Sum() + 1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int[] widths = ColumnWidths(Width);
            int top = 0;

            for (int row = 0; row < rows.Length; row++)
            {
                int height = RowHeightFor(row, widths);
                int left = 0;

                if (row == 0)
                    Draw.Fill(g, new Rectangle(0, 0, Width, height),
                        Theme.SurfaceMuted);

                for (int c = 0; c < widths.Length; c++)
                {
                    Rectangle cell = new Rectangle(left + Px(12), top,
                        widths[c] - Px(24), height);

                    if (row == 0)
                        Draw.Text(g, rows[0][c], Theme.SmallBold, cell, Theme.Muted);
                    else
                        Draw.Lines(g, rows[row][c], Theme.Body, new Rectangle(
                            cell.X, top + Px(7), cell.Width, height), Theme.Ink);

                    left += widths[c];
                }

                top += height;
                Draw.Fill(g, new Rectangle(0, top - 1, Width, 1), Theme.Border);
            }
        }
    }
}

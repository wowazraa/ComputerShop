// FILE:     Components/Charts/Chart.cs
// PURPOSE:  Parent of all charts: holds the data and shows the exact value
//           when the mouse is over a part of the chart.
// EXTENDED: BarChart.cs, AreaChart.cs, RankChart.cs, DonutChart.cs
// USED BY:  The other charts in this folder (they extend it)

using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal abstract class Chart : Area
    {
        private readonly ToolTip tip = new ToolTip { InitialDelay = 100, ReshowDelay = 50 };

        protected string[] Names = new string[0];
        protected decimal[] Values = new decimal[0];
        protected int Hover = -1;

        public string EmptyText = "Nothing to show yet";
        public string Unit = "";        // for example " pieces"

        // Reads the columns Name and Value.
        public void Show(DataTable table)
        {
            Names = table.Rows.Cast<DataRow>()
                .Select(r => NameOf(r)).ToArray();
            Values = table.Rows.Cast<DataRow>()
                .Select(r => System.Convert.ToDecimal(r["Value"])).ToArray();
            Hover = -1;
            Invalidate();
        }

        protected virtual string NameOf(DataRow row)
        {
            return row["Name"].ToString();
        }

        protected abstract void DrawChart(Graphics g);

        // Which value belongs to this point, or -1.
        protected abstract int Find(Point mouse);

        protected decimal Most
        {
            get { return System.Math.Max(1, Values.DefaultIfEmpty(0).Max()); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Values.Sum() == 0)
                Draw.Text(e.Graphics, EmptyText, Theme.Body,
                    ClientRectangle, Theme.Muted, Align.Center);
            else
                DrawChart(e.Graphics);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            SetHover(Values.Sum() == 0 ? -1 : Find(e.Location));
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHover(-1);
        }

        private void SetHover(int index)
        {
            if (index >= Values.Length)
                index = -1;

            if (index == Hover)
                return;

            Hover = index;
            tip.SetToolTip(this, index < 0 ? null
                : Names[index] + ": " + Values[index].ToString("N0") + Unit);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                tip.Dispose();

            base.Dispose(disposing);
        }
    }
}

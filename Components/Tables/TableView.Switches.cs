// FILE:     Components/Tables/TableView.Switches.cs
// PURPOSE:  Switches inside a table, for columns with the format "switch".
//           The knob glides to the other side after the change was saved.
// PART OF:  Components/Tables/TableView.cs
// USED BY:  Modules/UsersModule.cs (the page Access)

using System.Data;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class TableView
    {
        private const string SwitchFormat = "switch";

        // The switch that moves now.
        private int turnRow = -1, turnColumn;
        private Fade turn;

        private void Turn(int row, int column)
        {
            DataRowView view = Grid.Rows[row].DataBoundItem as DataRowView;
            if (view == null || Switched == null)
                return;

            object before = Grid[column, row].Value;
            turn = new Fade(Grid, Motion.Page);
            turnRow = row;
            turnColumn = column;
            Switched(view.Row, Grid.Columns[column].Name);

            // Nothing moves when the change was refused.
            if (row >= Grid.RowCount || Equals(before, Grid[column, row].Value))
                turnRow = -1;
            else
                turn.To(true);

            Grid.Invalidate();
        }

        private void PaintSwitch(
            Graphics g, Rectangle cell, int row, int column, bool on)
        {
            float place = row != turnRow || column != turnColumn ? (on ? 1 : 0)
                : on ? turn.Value : 1 - turn.Value;
            Rectangle track = new Rectangle(cell.Left,
                cell.Top + (cell.Height - Px(20)) / 2, Px(36), Px(20));
            Color color = Draw.Mix(Theme.InputBorder, Theme.Primary, place);
            Rectangle knob = new Rectangle(
                track.Left + Px(3) + (int)(Px(16) * place),
                track.Top + Px(3), Px(14), Px(14));

            Draw.Box(g, track, Px(10), color, color);
            Draw.Box(g, knob, Px(7), Color.White, Color.White);
        }
    }
}

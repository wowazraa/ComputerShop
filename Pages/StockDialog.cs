// FILE:     Pages/StockDialog.cs
// PURPOSE:  Small window to change the stock of a product: add the pieces that
//           arrived, or take out broken ones. It shows the new stock before
//           anything is saved.
// OPENED BY: Modules/ProductsModule.cs, by the box with a plus in a row
// BASED ON: Components/Layout/ContentDialog.cs
// CONNECTS: Adapter.Products.ChangeStock (Lib/Adapters/ProductAdapter.cs)

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class StockDialog : ContentDialog
    {
        private const int MostPieces = 100000;

        private readonly DataRow row;
        private readonly TabRow direction;
        private readonly FieldBox pieces;
        private string message;

        private StockDialog(DataRow row)
            : base("Stock", "Change stock", row["FullName"].ToString())
        {
            this.row = row;
            ClientSize = new Size(Px(440), Px(336));

            PictureBoard board = new PictureBoard(false);
            board.SetBounds(Px(24), TopHeight - Px(8), Px(72), Px(72));
            board.Show(PhotoCache.Load(
                row[PictureAdapter.Column] as string, false), null);

            direction = new TabRow(new[] { "Add pieces", "Take out" }, 0, Turn);
            direction.SetBounds(Px(24), Px(162), Px(392), Px(40));

            pieces = new FieldBox(Field.Number("Pieces", "Pieces").Needed()
                .WithExample("10").WithRule(CheckPieces));
            pieces.SetBounds(Px(24), Px(204), Px(392), Px(72));
            pieces.Changed += ShowResult;
            ShowResult();

            AppButton save = new AppButton(
                "Save stock", ButtonKind.Primary, Icons.Check);
            save.Click += (s, e) => Save();
            Controls.AddRange(new Control[] { board, direction, pieces });
            AddButtons(save);
            ActiveControl = pieces.Input;
        }

        // The message for the list, or null when nothing was changed.
        public static string Show(Control owner, DataRow row)
        {
            using (StockDialog dialog = new StockDialog(row))
                return dialog.ShowDialog(owner.FindForm()) == DialogResult.OK
                    ? dialog.message : null;
        }

        private int Stock
        {
            get { return (int)row["Stock"]; }
        }

        private void Turn(int tab)
        {
            direction.Open = tab;
            pieces.Problem = null;
            ShowResult();
        }

        // 10 or -10, as chosen above.
        private int Change
        {
            get
            {
                int count = pieces.Value is int ? (int)pieces.Value : 0;
                return direction.Open == 0 ? count : -count;
            }
        }

        private string CheckPieces(string text)
        {
            int count = int.Parse(text);
            return count == 0 ? "Use a number above 0."
                : count > MostPieces ? "Use at most " + MostPieces + " at once."
                : direction.Open == 1 && count > Stock
                    ? "There are only " + Stock + "." : null;
        }

        private void ShowResult()
        {
            pieces.ShowNote(pieces.FindProblem() != null
                ? "How many pieces?" : "New stock: " + (Stock + Change));
        }

        private void Save()
        {
            pieces.Problem = pieces.FindProblem();
            if (pieces.Problem != null)
                return;

            try
            {
                int stock = Adapter.Products.ChangeStock(
                    (int)row[Adapter.Products.Key], Change);
                message = row["FullName"] + " now has " + stock + " in stock.";
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                pieces.Problem = DbErrors.Describe(ex);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle line = new Rectangle(
                Px(112), TopHeight + Px(4), Px(304), Px(24));
            Draw.Text(e.Graphics, "In stock now", Theme.Body, line, Theme.Muted);
            line.Offset(0, Px(24));
            Draw.Text(e.Graphics, Stock.ToString("N0"), Theme.Number, line, Theme.Ink);
        }
    }
}

// FILE:     Components/Tables/TableCard.cs
// PURPOSE:  Card around a table: title, "10 found", the rows and, when there
//           are more than 20, the pager.
// USED BY:  Pages/ListPage.cs
// CONNECTS: Components/Tables/TableView.cs, Pager.cs, Lib/Data/Paging.cs
// BASED ON: Components/Cards/Card.cs

using System;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class TableCard : Card, IFitHeight
    {
        public readonly TableView Table;

        // Another page or another order is needed. Read it with Request and
        // give it to Show.
        public event Action Wanted;

        private readonly Pager pager = new Pager();
        private int page;

        public TableCard(string title, TableView table) : base(title, "")
        {
            Table = table;
            table.Dock = DockStyle.None;
            table.Sorted += () => GoTo(0);
            pager.Chosen += GoTo;
            Controls.AddRange(new Control[] { table, pager });
        }

        public PageRequest Request
        {
            get
            {
                return new PageRequest
                {
                    Number = page, SortColumn = Table.SortColumn,
                    SortDown = Table.SortDown
                };
            }
        }

        public void GoTo(int number)
        {
            page = number;

            if (Wanted != null)
                Wanted();
        }

        public void Show(PageResult result)
        {
            page = result.Number;
            Note = result.Total + " found";
            Table.Show(result.Rows);
            pager.Show(page, result.Size, result.Total);
            Refit(this);
            PerformLayout();
        }

        public int HeightFor(int width)
        {
            return Px(63) + Table.NeededHeight + pager.Height + CardRadius;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (Table == null)
                return;

            Table.SetBounds(1, Px(63), Width - 2, Table.NeededHeight);
            pager.SetBounds(1, Table.Bottom, Width - 2, pager.Height);
        }
    }
}

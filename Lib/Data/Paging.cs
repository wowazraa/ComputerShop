// FILE:     Lib/Data/Paging.cs
// PURPOSE:  Lists are read page by page, so the program never holds more rows
//           than it shows. PageRequest says which rows are wanted, PageResult
//           holds these rows and how many there are in total.
// EXAMPLE:  Adapter.Products.List(filter, new PageRequest { Number = 2 }).Rows
// USED BY:  Lib/Adapters/TableAdapter.cs, Components/Tables/TableCard.cs, Pages/

using System.Data;

namespace ComputerShop
{
    internal class PageRequest
    {
        public int Number;              // 0 = first page
        public int Size = 20;           // rows on one page
        public string SortColumn;       // null = the usual order of the table
        public bool SortDown;
    }

    internal class PageResult
    {
        public DataTable Rows;
        public int Total;               // rows on all pages
        public int Number, Size;        // the page that was read
    }
}

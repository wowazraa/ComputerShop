// FILE:     Modules/ListModule.cs
// PURPOSE:  Describes one list page: texts, columns, filters, form fields and
//           the adapter that reads and saves the data. It holds no logic.
// FILLED BY: The other files in Modules/
// USED BY:  Pages/ListPage.cs, Pages/EditPage.cs, Pages/DetailsDialog.cs

using System;
using System.Data;
using System.Windows.Forms;

namespace ComputerShop
{
    internal class ListModule
    {
        public string Name;             // "Products"
        public string One;              // "product"
        public string Note;             // line below the title
        public TableAdapter Data;       // where the rows come from
        public string TitleColumn;      // names a record, "ProductName"

        // Four numbers above the list: "Column|Label|Format|Icon".
        // The columns come from Stats in Lib/Queries/.
        public string[] Cards;

        // "Column|Heading|Width|Format", see TableView.cs
        public string[] Columns;

        public string SearchExample;
        public Field[] Filters;

        // The edit page. Without it the list can only be read.
        public Section[] Form;
        public bool CanDelete = true;

        // More to read in the details window, for example the total of a sale.
        // These fields are below those of the form.
        public Field[] MoreDetails = new Field[0];

        // The records have a picture, of a thing or of a person.
        public bool HasPicture, IsPerson;

        // One more button in every row, for example to change the stock. It
        // returns what was done, or null.
        public string ExtraGlyph, ExtraName;
        public Func<Control, DataRow, string> Extra;
        public Permission ExtraNeeds = Permission.Update;

        // What a file for the button Import looks like.
        public Func<ImportPlan> Import;

        // A report can be saved as an Excel file.
        public bool CanExport;

        // Text for the details window instead of the fields of the form, for
        // example a document. Components/Docs/Article.cs shows it.
        public Func<DataRow, string> Document;

        // The page is only this text, without a list.
        public string Text;

        // Called with the row and the column of a switch that was clicked.
        public Action<DataRow, string> Switch;

        // Extra rules between fields, for example role and permissions.
        public Action<EditPage> Prepare;
    }
}

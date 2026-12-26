// FILE:     Lib/Adapters/Adapter.cs
// PURPOSE:  The one door to the database. Pages and forms use only this class
//           and never write SQL or open a connection themselves.
// EXAMPLES: Adapter.Products.List(new Filter { Search = "laptop" }).Rows;
//           Adapter.Customers.Insert(values);
//           Adapter.Auth.SignIn("Admin", password);
// NEW TABLE: 1. write its queries in Lib/Queries/   2. add one line here
// THIS FOLDER, one adapter for each job:
//           TableAdapter     list, add, change, delete for any table
//           PictureAdapter   the same, for records with a picture
//           CategoryAdapter  categories: their names for lists
//           ProductAdapter   products: changes the stock
//           SaleAdapter      sales: takes the price of the product
//           ServiceAdapter   repairs: warranty, first status
//           UserAdapter      accounts and permissions
//           AuthAdapter      sign in, sign out, permission check
//           ReportAdapter    the five reports
//           ArchiveAdapter   records that were deleted
//           DashboardAdapter numbers and charts of the dashboard
//           ImportAdapter    records from and to Excel and CSV files
//           BucketAdapter    the picture files, in three buckets
//           BackupAdapter    backup and restore of database and pictures
//           SchemaAdapter    tables, links and procedures as they are now
//           DbAdapter        the only file that talks to SQL Server
// CONNECTS: Lib/Queries/ (the SQL), Lib/Data/ (what the adapters work with)
// USED BY:  Modules/, Pages/ and Forms/

namespace ComputerShop
{
    internal static class Adapter
    {
        // Who is signed in, sign in, sign out
        public static readonly AuthAdapter Auth = new AuthAdapter();

        // Every table has List, Find, Stats, Insert, Update and Delete
        public static readonly PictureAdapter Customers =
            new PictureAdapter(Queries.Customers);

        public static readonly CategoryAdapter Categories =
            new CategoryAdapter(Queries.Categories);

        public static readonly ProductAdapter Products =
            new ProductAdapter(Queries.Products);

        public static readonly SaleAdapter Sales =
            new SaleAdapter(Queries.Sales);

        public static readonly ServiceAdapter Services =
            new ServiceAdapter(Queries.Services);

        public static readonly UserAdapter Users =
            new UserAdapter(Queries.Users);

        // Read only
        public static readonly ArchiveAdapter Deleted =
            new ArchiveAdapter(Queries.Deleted);

        public static readonly DashboardAdapter Dashboard =
            new DashboardAdapter();

        // The five reports
        public static readonly ReportAdapter CustomerSearch =
            new ReportAdapter(Queries.CustomerSearch);

        public static readonly ReportAdapter SalesReport =
            new ReportAdapter(Queries.SalesReport);

        public static readonly ReportAdapter ServiceReport =
            new ReportAdapter(Queries.ServiceReport);

        public static readonly ReportAdapter LowStock =
            new ReportAdapter(Queries.LowStockReport);

        public static readonly ReportAdapter SalesSummary =
            new ReportAdapter(Queries.SalesSummary);

        // Files
        public static readonly BucketAdapter Buckets = new BucketAdapter();
        public static readonly ImportAdapter Import = new ImportAdapter();
        public static readonly BackupAdapter Backup = new BackupAdapter();

        // The database as it is now, admins only
        public static readonly SchemaAdapter Tables =
            new SchemaAdapter(Queries.Tables);

        public static readonly SchemaAdapter Links =
            new SchemaAdapter(Queries.Links);

        public static readonly SchemaAdapter Code =
            new SchemaAdapter(Queries.Code);
    }
}

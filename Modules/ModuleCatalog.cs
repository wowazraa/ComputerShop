// FILE:     Modules/ModuleCatalog.cs
// PURPOSE:  The menu of the program, the page each item opens, and who may see
//           it. To connect a new module, add one entry here.
// USED BY:  Forms/MainForm.cs
// CONNECTS: The other files in Modules/, Pages/

using System;

namespace ComputerShop
{
    internal class AppModule
    {
        public readonly string Name, Group, Glyph;
        public readonly Func<PageBase> Create;
        public Permission? Needs = Permission.Read;     // null = everybody
        public bool AdminOnly;

        public AppModule(string group, string name, string glyph, Func<PageBase> create)
        {
            Group = group;
            Name = name;
            Glyph = glyph;
            Create = create;
        }

        public bool IsFor(AuthenticatedUser user)
        {
            return AdminOnly ? user.IsAdmin
                : Needs == null || user.Has(Needs.Value);
        }
    }

    internal static class ModuleCatalog
    {
        public static readonly AppModule[] All =
        {
            new AppModule("SHOP", "Dashboard", Icons.Home,
                () => new HomePage()),
            new AppModule("SHOP", "Sales", Icons.Sales,
                () => new ListPage(SalesModule.Create())),
            new AppModule("SHOP", "Service", Icons.Service,
                () => new ListPage(ServiceModule.Create())),
            new AppModule("SHOP", "Products", Icons.Products,
                () => new ListPage(ProductsModule.Create(), CategoriesModule.Create())),
            new AppModule("SHOP", "Customers", Icons.Customers,
                () => new ListPage(CustomersModule.Create())),
            new AppModule("RECORDS", "Reports", Icons.Reports,
                () => new ListPage(ReportsModule.All())),
            new AppModule("RECORDS", "Data transfer", Icons.FileIn,
                () => new TransferPage()),
            new AppModule("RECORDS", "Deleted records", Icons.Archive,
                () => new ListPage(DeletedModule.Create()))
                { Needs = Permission.Delete },
            new AppModule("ADMIN", "Users", Icons.Users,
                () => new ListPage(UsersModule.Accounts(), UsersModule.Access()))
                { AdminOnly = true },
            new AppModule("ADMIN", "Backup", Icons.Backup,
                () => new BackupPage()) { AdminOnly = true },
            new AppModule("ADMIN", "Database", Icons.Database,
                () => new ListPage(DatabaseModule.All())) { AdminOnly = true },
            new AppModule("HELP", "Handbook", Icons.Handbook,
                () => new HandbookPage()) { Needs = null }
        };
    }
}

// FILE:     Lib/Adapters/ArchiveAdapter.cs
// PURPOSE:  The copies of deleted sales and repairs. Only users who may delete
//           can see them, and nobody can change them.
// BASED ON: Lib/Adapters/TableAdapter.cs
// CONNECTS: Lib/Queries/Deleted.cs
// USED BY:  Modules/DeletedModule.cs through Adapter.Deleted

namespace ComputerShop
{
    internal class ArchiveAdapter : TableAdapter
    {
        public ArchiveAdapter(Source source) : base(source)
        {
        }

        protected override void Check(Permission permission)
        {
            Adapter.Auth.Demand(Permission.Delete);
        }
    }
}

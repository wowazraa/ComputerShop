// FILE:     Lib/Adapters/SaleAdapter.cs
// PURPOSE:  Sales. The price comes from the product and the seller is the
//           signed-in user. The stock is changed by the trigger
//           trg_Sales_Stock, not here.
// BASED ON: Lib/Adapters/TableAdapter.cs (list and delete)
// CONNECTS: Lib/Queries/Sales.cs
// USED BY:  Modules/SalesModule.cs through Adapter.Sales

using System.Data;

namespace ComputerShop
{
    internal class SaleAdapter : TableAdapter
    {
        public SaleAdapter(Source source) : base(source)
        {
        }

        public override int Insert(Record values)
        {
            Check(Permission.Insert);
            return (int)DbAdapter.Scalar(Queries.AddSale, new Record(values)
            {
                ["UserID"] = Adapter.Auth.User.UserID
            });
        }

        // The old price stays, unless another product was sold.
        public override void Update(int id, Record values)
        {
            Check(Permission.Update);
            DataRow sale = Find(id);
            CheckSaved(sale == null ? 0 : 1);

            object price = sale["ProductID"].Equals(values["ProductID"])
                ? sale["UnitPrice"]
                : Adapter.Products.Find((int)values["ProductID"])["UnitPrice"];

            CheckSaved(DbAdapter.Execute(Queries.ChangeSale,
                new Record(values) { ["Id"] = id, ["UnitPrice"] = price }));
        }
    }
}

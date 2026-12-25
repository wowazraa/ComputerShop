// FILE:     Lib/Adapters/ProductAdapter.cs
// PURPOSE:  Products. The stock is only changed by a sale or by ChangeStock,
//           never by the form. So a sale that was made while the form was open
//           is not lost.
// BASED ON: Lib/Adapters/PictureAdapter.cs
// CONNECTS: Lib/Queries/Products.cs
// USED BY:  Modules/ProductsModule.cs, Pages/StockDialog.cs, through
//           Adapter.Products

using System;

namespace ComputerShop
{
    internal class ProductAdapter : PictureAdapter
    {
        public ProductAdapter(Source source) : base(source)
        {
        }

        public override void Update(int id, Record values)
        {
            Record result = new Record(values);
            result.Remove("Stock");
            base.Update(id, result);
        }

        // pieces = 10 adds ten, -2 takes two out. Returns the new stock.
        public int ChangeStock(int id, int pieces)
        {
            Check(Permission.Update);
            object stock = DbAdapter.Scalar(Queries.ChangeStock,
                new Record { { "Id", id }, { "Pieces", pieces } });
            CheckSaved(stock == null ? 0 : 1);
            return Convert.ToInt32(stock);
        }
    }
}

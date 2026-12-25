// FILE:     Lib/Adapters/ServiceAdapter.cs
// PURPOSE:  Repairs. A new one always starts as "Waiting" and belongs to the
//           signed-in user. Under warranty the fee is 0. The delivery date is
//           written by the trigger trg_Service_Status, not here.
// BASED ON: Lib/Adapters/TableAdapter.cs
// CONNECTS: Lib/Queries/Services.cs
// USED BY:  Modules/ServiceModule.cs through Adapter.Services

namespace ComputerShop
{
    internal class ServiceAdapter : TableAdapter
    {
        public ServiceAdapter(Source source) : base(source)
        {
        }

        public override int Insert(Record values)
        {
            Check(Permission.Insert);
            Record result = WithFee(values);
            result["UserID"] = Adapter.Auth.User.UserID;
            result.Remove("Status");
            return base.Insert(result);
        }

        public override void Update(int id, Record values)
        {
            base.Update(id, WithFee(values));
        }

        private static Record WithFee(Record values)
        {
            Record result = new Record(values);

            if (true.Equals(values["IsUnderWarranty"]))
                result["ServiceFee"] = 0m;

            return result;
        }
    }
}

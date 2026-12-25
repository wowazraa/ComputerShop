// FILE:     Lib/Adapters/PictureAdapter.cs
// PURPOSE:  A table whose records have a picture. The picture goes into the
//           bucket, its address into the column ImageUrl. A picture that is
//           replaced or belongs to a deleted record is removed.
// BASED ON: Lib/Adapters/TableAdapter.cs
// EXTENDED: ProductAdapter.cs, UserAdapter.cs
// CONNECTS: Lib/Adapters/BucketAdapter.cs, Lib/Tools/Picture.cs
// USED BY:  Adapter.Customers, Adapter.Products, Adapter.Users

using System;

namespace ComputerShop
{
    internal class PictureAdapter : TableAdapter
    {
        public const string Column = "ImageUrl";

        public PictureAdapter(Source source) : base(source)
        {
        }

        public override int Insert(Record values)
        {
            Check(Permission.Insert);
            return Save(values, "", v => base.Insert(v));
        }

        public override void Update(int id, Record values)
        {
            Check(Permission.Update);
            Save(values, AddressOf(id), v =>
            {
                base.Update(id, v);
                return id;
            });
        }

        public override void Delete(int id)
        {
            Check(Permission.Delete);
            string before = AddressOf(id);
            base.Delete(id);
            Adapter.Buckets.Remove(before);
        }

        // The form gives a new picture, null for none, or the old address
        // when nothing changed. Then the column is not touched.
        private int Save(Record values, string before, Func<Record, int> save)
        {
            Record result = new Record(values);
            Picture added = null;

            if (values.ContainsKey(Column) && values[Column] != null)
            {
                added = values[Column] as Picture;
                result.Remove(Column);
            }

            if (added != null)
                result[Column] = Adapter.Buckets.Add(source.Bucket, added);

            int id;

            try
            {
                id = save(result);
            }
            catch
            {
                // Not saved, so nobody needs the new file.
                if (added != null)
                    Adapter.Buckets.Remove(result.Text(Column));

                throw;
            }

            if (result.ContainsKey(Column))
                Adapter.Buckets.Remove(before);

            return id;
        }

        private string AddressOf(int id)
        {
            return DbAdapter.Scalar("SELECT " + Column + " FROM " +
                source.Table + " WHERE " + source.Key + " = @Id",
                new Record { { "Id", id } }) as string;
        }
    }
}

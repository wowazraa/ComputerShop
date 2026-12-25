// FILE:     Components/Pick/PickField.cs
// PURPOSE:  Input that holds a customer or a product. It shows the chosen one
//           with its picture; a click opens the window to choose another.
// CONNECTS: Components/Pick/PickDialog.cs (the window), PickArt.cs
// USED BY:  Components/Inputs/FieldBox.cs, Modules/SalesModule.cs (reads Row)
// BASED ON: Components/Buttons/PaintedButton.cs

using System;
using System.Data;
using System.Drawing;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class PickField : PaintedButton, IFieldInput
    {
        private readonly Picker picker;
        private Image photo;

        public event Action Changed;
        public event Action<string> Failed;

        public PickField(Picker picker)
        {
            this.picker = picker;
        }

        // The chosen record with all its columns, or null.
        public DataRow Row { get; private set; }

        // The number of the record, for example the CustomerID.
        public object Value
        {
            get { return Row == null ? null : Row[picker.Data.Key]; }
            set { Use(value is int ? picker.Data.Find((int)value) : null); }
        }

        public bool Locked
        {
            set { Enabled = !value; }
        }

        private void Use(DataRow row)
        {
            Row = row;
            DisposePhoto();

            if (row != null)
                photo = PhotoCache.Load(row[PictureAdapter.Column] as string, true);

            AccessibleDescription = row == null ? "" : row[picker.Title].ToString();
            Invalidate();

            if (Changed != null)
                Changed();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            try
            {
                DataRow chosen = PickDialog.Show(this, picker, Value);
                if (chosen != null)
                    Use(chosen);
            }
            catch (Exception ex)
            {
                Failed(DbErrors.Describe(ex));
            }
        }

        // ---------- Look ----------

        protected override void DrawButton(Graphics g)
        {
            Draw.Field(g, ClientRectangle, Math.Max(Hover.Value * 0.4f,
                ShowFocusLine ? 1 : 0), false);

            string action = Row == null ? "Choose" : "Change";
            int right = Width - Px(14);

            if (Enabled)
            {
                Draw.Text(g, action, Theme.BodyMedium, new Rectangle(
                    right - Px(80), 0, Px(60), Height), Theme.PrimaryText, Align.Right);
                Draw.Text(g, Icons.Right, Theme.Icon, new Rectangle(
                    right - Px(16), 0, Px(16), Height), Theme.PrimaryText);
                right -= Px(96);
            }

            if (Row == null)
            {
                Draw.Text(g, picker.Person ? Icons.User : Icons.Products, Theme.Icon,
                    new Rectangle(Px(14), 0, Px(22), Height), Theme.Muted);
                Draw.Text(g, "No " + picker.One + " chosen yet", Theme.Body,
                    new Rectangle(Px(42), 0, right - Px(42), Height), Theme.Muted);
                return;
            }

            // Price and stock only when there is enough room.
            if (picker.ForSale && Width > Px(460))
            {
                Rectangle price = new Rectangle(
                    right - Px(190), Height / 2 - Px(12), Px(186), Px(24));
                PickArt.PaintPrice(g, Row, price);
                right = price.Left - Px(10);
            }

            PickArt.PaintName(g, picker, Row, photo, ClientRectangle, Px(44), right);
        }

        private void DisposePhoto()
        {
            if (photo != null)
                photo.Dispose();

            photo = null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                DisposePhoto();

            base.Dispose(disposing);
        }
    }
}

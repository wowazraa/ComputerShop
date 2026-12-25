// FILE:     Pages/DetailsDialog.cs
// PURPOSE:  Window that shows one record: its picture, everything that was
//           filled in, and what is still missing. A module with documents shows the text
//           instead. Works for every module.
// OPENED BY: Pages/ListPage.Actions.cs, by a click on a row
// BASED ON: Components/Layout/ContentDialog.cs
// CONNECTS: Modules/ListModule.cs (the fields), Components/Cards/DetailList.cs,
//           Components/Pictures/PictureBoard.cs, Components/Docs/Article.cs

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class DetailsDialog : ContentDialog
    {
        private readonly DetailList list = new DetailList();

        private DetailsDialog(
            Rectangle screen, ListModule module, DataRow row, bool canEdit)
            : base("Details", row[module.TitleColumn].ToString(), module.Name)
        {
            if (module.Document != null)
                Fill(new Article(module.Document(row)), Px(760), Px(500));
            else
                FillRecord(screen, module, row);

            AddButtons(!canEdit ? null : new AppButton(
                "Edit " + module.One, ButtonKind.Primary, Icons.Edit)
                { DialogResult = DialogResult.OK });
        }

        // True when the user wants to edit the record.
        public static bool Show(
            Control owner, ListModule module, DataRow row, bool canEdit)
        {
            Rectangle screen = Screen.FromControl(owner).WorkingArea;

            using (DetailsDialog dialog = new DetailsDialog(
                screen, module, row, canEdit))
                return dialog.ShowDialog(owner.FindForm()) == DialogResult.OK;
        }

        // ---------- Content ----------

        private void FillRecord(Rectangle screen, ListModule module, DataRow row)
        {
            FillList(module, row);
            Note = list.Filled == list.Count ? "Everything is filled in"
                : list.Filled + " of " + list.Count + " details filled in";

            int side = module.HasPicture ? Px(304) : 0;     // with its margin
            list.TwoColumns = list.Groups > 1 &&
                screen.Width > Px(48) + side + Px(720);

            Stack content = new Stack(0);
            content.Add(list);
            Fill(content, Px(list.TwoColumns ? 712 : 520), MostHeight(screen), side);

            if (!module.HasPicture)
                return;

            PictureBoard board = new PictureBoard(module.IsPerson);
            board.SetBounds(Px(24), TopHeight, side - Px(24), side - Px(24));
            board.Show(PhotoCache.Load(row[PictureAdapter.Column] as string, false),
                row[module.TitleColumn].ToString());
            Controls.Add(board);
        }

        private void FillList(ListModule module, DataRow row)
        {
            foreach (Field field in module.Form
                .SelectMany(s => s.Fields).Concat(module.MoreDetails))
            {
                if (field.Kind == FieldKind.Heading)
                    list.AddGroup(field.Label);
                else if (row.Table.Columns.Contains(field.Column))
                    list.Add(field.Kind == FieldKind.Check
                        ? field.Label.Split(',')[0] : field.Label,
                        TextOf(field, row[field.Column]));
            }
        }

        private static string TextOf(Field field, object value)
        {
            if (value == DBNull.Value)
                return "";

            if (field.Kind == FieldKind.Check)
                return (bool)value ? "Yes" : "No";

            if (value is DateTime)
                return FieldRules.Write(value);

            if (field.Kind == FieldKind.Money)
                return ((decimal)value).ToString("N2");

            // The row has the number of a customer, the user needs its name.
            if (field.Kind == FieldKind.Pick)
                return field.Picker.Data.Find((int)value)[field.Picker.Title]
                    .ToString();

            // The same for a list with numbers, such as the categories.
            if (field.Kind == FieldKind.Choice)
                return field.Choices().Where(c => value.Equals(c.Value))
                    .Select(c => c.Text).FirstOrDefault() ?? value.ToString();

            return value.ToString();
        }

        // A line below the title: how much is filled in.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (list.Count == 0)
                return;

            Rectangle line = new Rectangle(
                Px(24), Px(64), ClientSize.Width - Px(48), Px(4));
            Draw.Fill(e.Graphics, line, Theme.SurfaceMuted);
            line.Width = line.Width * list.Filled / list.Count;
            Draw.Fill(e.Graphics, line,
                list.Filled == list.Count ? Theme.Success : Theme.Accent);
        }
    }
}

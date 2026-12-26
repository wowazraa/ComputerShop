// FILE:     Components/Pictures/PictureField.cs
// PURPOSE:  Input for one picture: choose a file or drop it here, see it at
//           once, or remove it. The value is the address of the saved picture,
//           a new Picture, or null.
// CONNECTS: Lib/Tools/Picture.cs (reads the file), PictureBoard.cs
// USED BY:  Components/Inputs/FieldBox.cs

using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class PictureField : Area, IFieldInput
    {
        private readonly PictureBoard board;
        private readonly AppButton choose =
            new AppButton("Choose picture", ButtonKind.Secondary, Icons.PictureAdd);
        private readonly AppButton remove =
            new AppButton("Remove", ButtonKind.Ghost, Icons.Delete);
        private object value;
        private bool locked;

        public event Action Changed;
        public event Action<string> Failed;

        public PictureField(bool person)
        {
            board = new PictureBoard(person);
            AllowDrop = true;
            choose.Click += (s, e) => ChooseFile();
            remove.Click += (s, e) => Value = null;
            Controls.AddRange(new Control[] { board, choose, remove });
        }

        public object Value
        {
            get { return value; }
            set
            {
                this.value = value;
                Picture added = value as Picture;
                board.Show(added != null ? PictureArt.Decode(added.Large)
                    : PhotoCache.Load(value as string, false), null);
                ShowButtons();

                if (Changed != null)
                    Changed();
            }
        }

        public bool Locked
        {
            set
            {
                locked = value;
                ShowButtons();
            }
        }

        private void ShowButtons()
        {
            choose.Visible = !locked;
            choose.SetText(value == null ? "Choose picture" : "Change picture");
            remove.Visible = !locked && value != null;
            PerformLayout();
            Invalidate();
        }

        private void ChooseFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Choose a picture", Filter = "Pictures|" + Picture.Types
            })
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    Use(dialog.FileName);
            }
        }

        public void Use(string path)
        {
            try
            {
                Value = Picture.Read(path);
            }
            catch (Exception ex) when (ex is IOException ||
                ex is UnauthorizedAccessException || ex is InvalidOperationException)
            {
                Failed(ex.Message);
            }
        }

        // ---------- Look ----------

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (remove == null)
                return;

            int left = Height + Px(16);
            board.SetBounds(0, 0, Height, Height);
            choose.Location = new Point(left, Height / 2 - Px(34));
            remove.Location = new Point(choose.Right + Px(8), choose.Top);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            string text = locked ? (value == null ? "No picture" : "")
                : "JPG, PNG, BMP or GIF. You can also drop a file here.";
            Draw.Text(e.Graphics, text, Theme.Small, new Rectangle(
                Height + Px(16), Height / 2 + Px(6), Width - Height - Px(16),
                Px(18)), Theme.Muted);
        }

        // ---------- Files dropped from the Explorer ----------

        protected override void OnDragEnter(DragEventArgs e)
        {
            e.Effect = !locked && e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy : DragDropEffects.None;
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            Use(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
        }
    }
}

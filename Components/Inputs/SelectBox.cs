// FILE:     Components/Inputs/SelectBox.cs
// PURPOSE:  Drop-down list in the style of the other inputs. The
//           entries come from Fill; Value is the chosen one.
// USED BY:  Components/Inputs/FieldBox.cs

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class SelectBox : ComboBox, IThemed
    {
        private readonly Fade focus;
        private bool wrong;

        public SelectBox()
        {
            focus = new Fade(this);
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            Font = Theme.Body;

            // Before DrawMode: afterwards Windows builds the list at once,
            // and a page with many lists opens slowly.
            ItemHeight = ControlHeight - 6;     // Windows adds 6 pixels
            DrawMode = DrawMode.OwnerDrawFixed;
            MaxDropDownItems = 8;
            Cursor = Cursors.Hand;

            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            ApplyTheme();
        }

        public void ApplyTheme()
        {
            BackColor = Theme.Surface;
            ForeColor = Theme.Ink;
        }

        // A red border, set by FieldBox.
        public bool Wrong
        {
            set { wrong = value; Invalidate(); }
        }

        // emptyText = first entry that means "nothing chosen", or null.
        public void Fill(IEnumerable<Choice> choices, string emptyText)
        {
            object old = Value;
            BeginUpdate();
            Items.Clear();

            if (emptyText != null)
                Items.Add(new Choice { Text = emptyText });

            foreach (Choice choice in choices)
                Items.Add(choice);

            EndUpdate();
            Value = old;
        }

        public object Value
        {
            get
            {
                Choice chosen = SelectedItem as Choice;
                return chosen == null ? null : chosen.Value;
            }
            set
            {
                if (value == DBNull.Value)
                    value = null;

                foreach (Choice choice in Items)
                {
                    if (Equals(choice.Value, value))
                    {
                        SelectedItem = choice;
                        return;
                    }
                }

                // A saved text that is no longer in the list is kept.
                if (value is string)
                    SelectedIndex = Items.Add(
                        new Choice { Value = value, Text = (string)value });
                else
                    SelectedIndex = -1;
            }
        }

        // The closed box.
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent == null ? Theme.Surface : Parent.BackColor);
            Draw.Field(g, ClientRectangle, focus.Value, wrong);

            string text = SelectedIndex < 0 ? "Choose" : GetItemText(SelectedItem);
            Color color = !Enabled ? Theme.Disabled
                : SelectedIndex < 0 ? Theme.Muted : Theme.Ink;

            Draw.Text(g, text, Theme.Body,
                new Rectangle(Px(10), 0, Width - Px(38), Height), color);
            Draw.Text(g, Icons.UpDown, Theme.IconSmall,
                new Rectangle(Width - Px(26), 0, Px(16), Height),
                Theme.Muted, Align.Center);
        }

        // One line of the open list.
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool active = (e.State & DrawItemState.Selected) != 0;

            Draw.Fill(e.Graphics, e.Bounds,
                active ? Theme.PrimarySoft : Theme.Surface);
            Draw.Text(e.Graphics, GetItemText(Items[e.Index]), Theme.Body,
                new Rectangle(e.Bounds.X + Px(10), e.Bounds.Y,
                    e.Bounds.Width - Px(14), e.Bounds.Height),
                active ? Theme.PrimaryText : Theme.Ink);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            focus.To(true);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            focus.To(false);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        // Scrolling the form must not change the chosen value by accident.
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (DroppedDown)
            {
                base.OnMouseWheel(e);
                return;
            }

            ((HandledMouseEventArgs)e).Handled = true;

            for (Control parent = Parent; parent != null; parent = parent.Parent)
            {
                ScrollArea area = parent as ScrollArea;

                if (area != null)
                {
                    area.ScrollBy(-e.Delta * Px(80) / 120);
                    return;
                }
            }
        }
    }
}

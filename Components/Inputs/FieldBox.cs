// FILE:     Components/Inputs/FieldBox.cs
// PURPOSE:  One complete input: label, text box or list, and below it a note
//           or, in red, what is wrong.
// EXAMPLE:  FieldBox name = new FieldBox(Field.Text("Name", "Name", 80));
//           name.Value = "Laptops";
// CONNECTS: Field.cs (description), FieldRules.cs (checks),
//           FieldFrame.cs, SelectBox.cs, CheckField.cs (the inputs),
//           IFieldInput.cs (pictures, customers and products)
// LOOK:     FieldBox.Layout.cs
// USED BY:  FormCard.cs, FilterBar.cs, Forms/

using System;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class FieldBox : Area, IFitHeight
    {
        public readonly Field Field;

        // The control itself: a TextBox, SelectBox, CheckField or IFieldInput.
        public readonly Control Input;

        private readonly TextBox text;
        private readonly SelectBox list;
        private readonly CheckField check;
        private readonly IFieldInput other;
        private readonly FieldFrame frame;
        private string problem;

        public event Action Changed;

        public FieldBox(Field field)
        {
            Field = field;

            if (field.Kind == FieldKind.Check)
            {
                Input = check = new CheckField(field.Label);
                check.CheckedChanged += (s, e) => OnChanged();
            }
            else if (field.Kind == FieldKind.Choice)
            {
                Input = list = new SelectBox();
                list.SelectedIndexChanged += (s, e) => OnChanged();
            }
            else if (field.Kind == FieldKind.Picture || field.Kind == FieldKind.Pick)
            {
                Input = field.Kind == FieldKind.Pick
                    ? new PickField(field.Picker)
                    : (Control)new PictureField(field.Person);
                other = (IFieldInput)Input;
                other.Changed += OnChanged;
                other.Failed += sentence => Problem = sentence;
            }
            else
            {
                Input = text = new HintTextBox(field.Hint)
                {
                    UseSystemPasswordChar = field.Kind == FieldKind.Password,
                    Multiline = field.Kind == FieldKind.LongText
                };
                frame = new FieldFrame(text, field.Glyph);
                text.TextChanged += (s, e) => OnChanged();
            }

            Input.AccessibleName = field.Label;
            Input.Enter += (s, e) => ScrollArea.Reveal(this);
            Controls.Add(frame ?? Input);
            Height = HeightFor(0);
            Clear();
        }

        // ---------- Value ----------

        public object Value
        {
            get
            {
                string ignored;
                if (check != null)
                    return check.Checked;

                return other != null ? other.Value
                    : list != null ? list.Value
                    : FieldRules.Read(Field, text.Text, out ignored);
            }
            set
            {
                if (check != null)
                    check.Checked = value is bool && (bool)value;
                else if (other != null)
                    other.Value = value == DBNull.Value ? null : value;
                else if (list != null)
                    list.Value = value;
                else
                    text.Text = FieldRules.Write(value);
            }
        }

        // False for an empty input. Check boxes always have a value.
        public bool HasValue
        {
            get
            {
                return check == null && Value != null;
            }
        }

        // Shows the start value again.
        public void Clear()
        {
            Value = Field.Start;
            Problem = null;
        }

        public void LoadChoices()
        {
            if (list != null)
                list.Fill(Field.Choices(), Field.EmptyText);
        }

        // The value can be read but not changed.
        public bool Locked
        {
            set
            {
                if (text != null)
                    text.ReadOnly = value;
                else if (other != null)
                    other.Locked = value;
                else
                    Input.Enabled = !value;
            }
        }

        // What is wrong now, or null. Does not change the screen.
        public string FindProblem()
        {
            string found = null;

            if (text != null)
                FieldRules.Read(Field, text.Text, out found);
            else if (Field.Required && check == null && Value == null)
                found = "Choose the " + Field.LabelInText + ".";

            return found;
        }

        // The red text below the input.
        public string Problem
        {
            get { return problem; }
            set
            {
                if (problem == value)
                    return;

                problem = value;
                if (frame != null) frame.Wrong = value != null;
                if (list != null) list.Wrong = value != null;
                Refit(this);
                Invalidate();
            }
        }

        private void OnChanged()
        {
            Problem = null;
            if (Changed != null)
                Changed();
        }

        // Changes the grey text below the input.
        public void ShowNote(string note)
        {
            Field.Note = note;
            Invalidate();
        }
    }
}

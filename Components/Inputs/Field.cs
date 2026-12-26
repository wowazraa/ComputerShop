// FILE:     Components/Inputs/Field.cs
// PURPOSE:  Describes one input: which column it belongs to, its label and
//           its rules. FieldBox.cs turns it into an input on the screen.
// MORE:     Field.Options.cs (Needed, WithExample and so on)
// EXAMPLE:  Field.Text("ProductName", "Product name", 120).Needed()
// USED BY:  Modules/ (forms and filters), Forms/LoginForm.Layout.cs

using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerShop
{
    internal enum FieldKind
    {
        Text, LongText, Email, Password, Number, Money, Date, Choice, Check,
        Picture, Pick, Heading
    }

    // One line of a drop-down list.
    internal class Choice
    {
        public object Value;
        public string Text;

        public override string ToString()
        {
            return Text;
        }
    }

    internal partial class Field
    {
        public string Column, Label, Note, Glyph;
        public string Hint;         // grey text in the empty input
        public FieldKind Kind;
        public int Min, Max;        // shortest and longest text, 0 = no limit
        public bool Required;
        public bool Wide;           // uses both columns of the form
        public object Start;        // value in a new record
        public string EmptyText;    // list entry for "nothing chosen"
        public Func<IEnumerable<Choice>> Choices;
        public Picker Picker;       // the window to choose a record
        public bool Person;         // a picture of somebody, not of a thing
        public Func<string, string> Rule;   // text -> what is wrong, or null

        private static Field New(FieldKind kind, string column, string label)
        {
            return new Field { Kind = kind, Column = column, Label = label };
        }

        public static Field Text(string column, string label, int max)
        {
            Field field = New(FieldKind.Text, column, label);
            field.Max = max;
            return field;
        }

        public static Field LongText(string column, string label, int max)
        {
            Field field = New(FieldKind.LongText, column, label);
            field.Max = max;
            field.Wide = true;
            return field;
        }

        public static Field Email(string column, string label)
        {
            Field field = New(FieldKind.Email, column, label);
            field.Max = 100;
            return field.WithExample("name@example.com");
        }

        public static Field Password(string column, string label)
        {
            return New(FieldKind.Password, column, label);
        }

        public static Field Money(string column, string label)
        {
            return New(FieldKind.Money, column, label);
        }

        public static Field Number(string column, string label)
        {
            return New(FieldKind.Number, column, label);
        }

        public static Field Date(string column, string label)
        {
            return New(FieldKind.Date, column, label)
                .WithExample(DateTime.Today.ToString(FieldRules.DateFormat));
        }

        public static Field Check(string column, string label, bool start = false)
        {
            Field field = New(FieldKind.Check, column, label);
            field.Start = start;
            return field;
        }

        // Fixed list, for example Active and Inactive.
        public static Field List(string column, string label, params string[] items)
        {
            Field field = New(FieldKind.Choice, column, label);
            field.Choices = () =>
                items.Select(i => new Choice { Value = i, Text = i });
            return field;
        }

        // A list that is read again each time, for example the categories.
        public static Field From(
            string column, string label, Func<IEnumerable<Choice>> choices)
        {
            Field field = New(FieldKind.Choice, column, label);
            field.Choices = choices;
            return field;
        }

        // A record from another table, chosen in a window with pictures:
        // Field.Pick("CustomerID", "Customer", CustomersModule.Picker)
        public static Field Pick(string column, string label, Picker picker)
        {
            Field field = New(FieldKind.Pick, column, label);
            field.Picker = picker;
            field.Wide = true;
            return field;
        }

        // The picture goes into a bucket, its address into this column.
        public static Field Picture(string label, bool person)
        {
            Field field = New(FieldKind.Picture, PictureAdapter.Column, label);
            field.Person = person;
            field.Wide = true;
            return field;
        }

        // Title above a group of fields.
        public static Field Heading(string label, string note)
        {
            Field field = New(FieldKind.Heading, null, label);
            field.Note = note;
            field.Wide = true;
            return field;
        }

        // The label inside a sentence: "product name", but "PC" stays.
        public string LabelInText
        {
            get
            {
                return Label.Length > 1 && char.IsUpper(Label[1])
                    ? Label : char.ToLower(Label[0]) + Label.Substring(1);
            }
        }
    }
}

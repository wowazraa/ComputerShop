// FILE:     Components/Inputs/Field.Options.cs
// PURPOSE:  Small additions to a field that can be chained, and the filter
//           for a date.
// EXAMPLE:  Field.Text("City", "City", 60).WithExample("Lahore").Needed()
// PART OF:  Components/Inputs/Field.cs

using System;

namespace ComputerShop
{
    internal partial class Field
    {
        public Field Needed()
        {
            Required = true;
            return this;
        }

        public Field AsWide()
        {
            Wide = true;
            return this;
        }

        // The value in a new record.
        public Field StartsWith(object value)
        {
            Start = value;
            return this;
        }

        // The rule gets the text and returns what is wrong, or null.
        public Field WithRule(Func<string, string> rule)
        {
            Rule = rule;
            return this;
        }

        // The grey text inside the empty input: "e.g. Ankara".
        public Field WithExample(string example)
        {
            return WithHint("e.g. " + example);
        }

        public Field WithHint(string hint)
        {
            Hint = hint;
            return this;
        }

        // The first line of a list: nothing is chosen.
        public Field WithEmpty(string text)
        {
            EmptyText = text;
            return this;
        }

        // Filter for a date: everything since the chosen day.
        public static Field Period(string column, string label)
        {
            Field field = New(FieldKind.Choice, column, label).WithEmpty("Any time");
            DateTime today = DateTime.Today;
            field.Choices = () => new[]
            {
                new Choice { Text = "Today", Value = today },
                new Choice { Text = "Last 7 days", Value = today.AddDays(-6) },
                new Choice { Text = "Last 30 days", Value = today.AddDays(-29) },
                new Choice { Text = "Last 12 months", Value = today.AddYears(-1) }
            };
            return field;
        }
    }
}

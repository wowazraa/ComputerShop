// FILE:     Components/Inputs/FieldRules.cs
// PURPOSE:  Turns typed text into a value and checks it. The same rules apply
//           to every form and filter.
// USED BY:  Components/Inputs/FieldBox.cs, Modules/, Lib/Tools/ImportReader.cs

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ComputerShop
{
    internal static class FieldRules
    {
        public const string DateFormat = "yyyy-MM-dd";

        // A saved value as text for the box.
        public static string Write(object value)
        {
            return value is DateTime
                ? ((DateTime)value).ToString(DateFormat) : Convert.ToString(value);
        }

        // Returns the value, or null when the box is empty. "problem" is a
        // sentence for the user, or null when all is well.
        public static object Read(Field field, string text, out string problem)
        {
            text = field.Kind == FieldKind.Password ? text : text.Trim();
            problem = null;

            if (text == "")
            {
                if (field.Required)
                    problem = "Enter the " + field.LabelInText + ".";

                return null;
            }

            object value = text;

            switch (field.Kind)
            {
                case FieldKind.Money: value = ReadMoney(text, out problem); break;
                case FieldKind.Number: value = ReadNumber(text, out problem); break;
                case FieldKind.Date: value = ReadDate(text, out problem); break;
                default: problem = CheckText(field, text); break;
            }

            if (problem == null && field.Rule != null)
                problem = field.Rule(text);

            return value;
        }

        private static string CheckText(Field field, string text)
        {
            if (field.Kind == FieldKind.Email && !Regex.IsMatch(text, @"^.+@.+\..+$"))
                return "Enter a valid email, or leave it empty.";

            if (text.Length < field.Min)
                return "Use at least " + field.Min + " characters.";

            return field.Max > 0 && text.Length > field.Max
                ? "Use at most " + field.Max + " characters." : null;
        }

        private static object ReadDate(string text, out string problem)
        {
            DateTime value;
            bool good = DateTime.TryParseExact(text, DateFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out value) &&
                value.Year >= 1900;
            problem = good ? null : "Enter a date as year-month-day, for example " +
                DateTime.Today.ToString(DateFormat) + ".";
            return good ? (object)value : null;
        }

        // The same rule as in the table Customers.
        public static string Phone(string text)
        {
            return Regex.IsMatch(text, "^0[0-9]{10}$")
                ? null : "Use 11 digits, starting with 0.";
        }

        // For a price or a number of pieces.
        public static string AboveZero(string text)
        {
            return decimal.Parse(text) > 0 ? null : "Use a number above 0.";
        }

        // Money columns hold up to 99,999,999.99.
        private static object ReadMoney(string text, out string problem)
        {
            decimal value;
            bool good = decimal.TryParse(text, out value) &&
                        value >= 0 && value < 100000000;
            problem = good ? null : "Enter an amount, for example 2500.";
            return good ? (object)Math.Round(value, 2) : null;
        }

        private static object ReadNumber(string text, out string problem)
        {
            int value;
            bool good = int.TryParse(text, out value) && value >= 0;
            problem = good ? null : "Enter a whole number, for example 15.";
            return good ? (object)value : null;
        }
    }
}

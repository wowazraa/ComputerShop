// FILE:     Modules/UsersModule.cs
// PURPOSE:  User management, the page Users with two tabs. Accounts: people
//           and passwords. Access: a switch for every permission. Only an
//           admin can open it.
// ALL OF IT: This file (screen), Lib/Adapters/UserAdapter.cs (rules) and
//           Lib/Queries/Users.cs (SQL).
// OPENED BY: Modules/ModuleCatalog.cs

namespace ComputerShop
{
    internal static class UsersModule
    {
        public static ListModule Accounts()
        {
            ListModule module = Create("Users", "Everyone who can sign in.",
                "FullName|Name|36|person:UserName",
                "Kind|Kind|16|badge", "Access|Permissions*|34");
            module.Form = new[] { Account() };
            module.Prepare = Prepare;
            return module;
        }

        // Every click on a switch is saved at once.
        public static ListModule Access()
        {
            ListModule module = Create("Access", "Click a switch to allow or stop something.",
                "FullName|Name|36|person:UserName",
                "CanRead|View|14|switch", "CanInsert|Add|14|switch",
                "CanUpdate|Edit|14|switch", "CanDelete|Delete|14|switch");
            module.Switch = Adapter.Users.Switch;
            return module;
        }

        private static ListModule Create(
            string name, string note, params string[] columns)
        {
            return new ListModule
            {
                Name = name, One = "user", TitleColumn = "FullName",
                Note = note, Columns = columns, Data = Adapter.Users,
                HasPicture = true, IsPerson = true,
                Cards = new[]
                {
                    "Total|Accounts|N0|" + Icons.Users,
                    "Admins|Admins|N0|" + Icons.Shield,
                    "Editors|Can edit or delete|N0|" + Icons.UserCheck,
                    "Viewers|Can only view|N0|" + Icons.Lock
                },
                SearchExample = "Name or user name",
                Filters = new[]
                {
                    Field.List("Kind", "Kind", "Admin", "Staff").WithEmpty("All"),
                    Field.List("May", "Allowed to", "View", "Add", "Edit", "Delete")
                        .WithEmpty("Anything")
                }
            };
        }

        private static Section Account()
        {
            return new Section("Account", Icons.User,
                "The name and password, and what this person may do.",
                Field.Heading("Person", "The full name is shown on sales and repairs."),
                Field.Text("FullName", "Full name", 100).Needed()
                    .WithExample("Elif Kaya").AsWide(),
                Field.Text("UserName", "User name", 30).Needed().WithExample("elif"),
                Field.Password("Password", "Password").WithHint("Type a new password"),
                Field.Heading("Permissions", "Without \"View\" the others cannot be used."),
                Field.Check("CanRead", "View records", true),
                Field.Check("CanInsert", "Add records"),
                Field.Check("CanUpdate", "Edit records"),
                Field.Check("CanDelete", "Delete records"),
                Field.Heading("Picture", "Shown in the menu after sign in."),
                Field.Picture("Picture", true));
        }

        // Called after the form is filled.
        private static void Prepare(EditPage page)
        {
            FieldBox name = page.Box("UserName");
            FieldBox password = page.Box("Password");
            name.Field.Min = UserAdapter.ShortestName;
            name.Locked = !page.IsNew;
            name.ShowNote(page.IsNew ? "At least " + UserAdapter.ShortestName + " characters."
                : "The user name cannot be changed.");
            password.Field.Required = page.IsNew;
            password.Field.Max = 50;
            password.ShowNote(page.IsNew ? "Up to 50 characters."
                : "Leave empty to keep the current password.");

            foreach (string permission in UserAdapter.Permissions)
                page.Box(permission).Locked = true.Equals(page.Saved("IsAdmin"));
        }
    }
}

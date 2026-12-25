// FILE:     Pages/ListPage.cs
// PURPOSE:  The page for every list: number cards, filters and the table, with
//           New, Edit and Delete. What it shows comes from a ListModule.
// OPENED BY: Modules/ModuleCatalog.cs
// ACTIONS:  Pages/ListPage.Actions.cs
// CONNECTS: Modules/ListModule.cs, Components/
//           The data comes from module.Data, which is an adapter (Lib/).

using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace ComputerShop
{
    internal partial class ListPage : PageBase
    {
        // More than one module gives tabs, for example on the Reports page.
        private readonly ListModule[] modules;
        private readonly ListModule module;

        private StatCard[] cards;
        private FilterBar filters;
        private TableCard list;

        public ListPage(params ListModule[] modules) : this(0, modules)
        {
        }

        private ListPage(int tab, ListModule[] modules)
        {
            this.modules = modules;
            module = modules[tab];
        }

        // ---------- Screen ----------

        protected override void Build()
        {
            bool canAdd = module.Form != null && Adapter.Auth.Can(Permission.Insert);
            Stack stack = NewStack(new PageHeader(
                module.Name, module.Note, canAdd ? NewButtons()
                    : module.CanExport ? ExportButton() : null));

            if (modules.Length > 1)
                stack.Add(new TabRow(modules.Select(m => m.Name).ToArray(),
                    System.Array.IndexOf(modules, module), SwitchTab));

            if (module.Text != null)
            {
                stack.StretchLast = false;
                stack.Add(new Article(module.Text));
                return;
            }

            cards = module.Cards.Select(c => c.Split('|'))
                .Select(c => new StatCard(c[1], c[3])).ToArray();
            CardGrid grid = stack.Add(new CardGrid(4, 190, 74));
            grid.Controls.AddRange(cards);

            filters = stack.Add(new FilterBar(module.SearchExample, module.Filters));
            filters.Changed += () =>
            {
                // The last problem may be solved by this change.
                Messages.Clear();
                list.GoTo(0);
            };

            list = stack.Add(new TableCard(module.Name, BuildTable()));
            list.Wanted += () => Try(LoadRows);
        }

        private bool CanEdit
        {
            get { return module.Form != null && Adapter.Auth.Can(Permission.Update); }
        }

        private Control NewButtons()
        {
            AppButton add = new AppButton(
                "New " + module.One, ButtonKind.Primary, Icons.Add);
            add.Click += (s, e) => OpenEditor(null);

            if (module.Import == null)
                return add;

            AppButton import = new AppButton(
                "Import", ButtonKind.Secondary, Icons.FileIn);
            import.Click += (s, e) => Import();
            return new ButtonRow(import, add);
        }

        private Control ExportButton()
        {
            AppButton button = new AppButton(
                "Export to Excel", ButtonKind.Primary, Icons.Excel);
            button.Click += (s, e) => Export();
            return button;
        }

        private TableView BuildTable()
        {
            TableView table = new TableView(module.Columns);
            table.Switched += Switch;

            if (module.Form == null && module.Document == null)
                return table;

            table.AddActions(RowActions().ToArray());
            table.Opened += ShowDetails;
            return table;
        }

        private void SwitchTab(int tab)
        {
            Control host = Parent;
            Transition.Run(host, () =>
            {
                new ListPage(tab, modules).OpenIn(host);
                Dispose();
            }, Transition.Along(System.Array.IndexOf(modules, module), tab, false));
        }

        // ---------- Data ----------

        protected override void LoadData()
        {
            if (module.Text != null)
                return;

            filters.LoadChoices();
            Reload();
        }

        private void Reload()
        {
            DataRow numbers = module.Data.Stats();

            for (int i = 0; i < cards.Length; i++)
            {
                string[] parts = module.Cards[i].Split('|');
                cards[i].Value = string.Format(CultureInfo.CurrentCulture,
                    "{0:" + parts[2] + "}", numbers[parts[0]]);
                cards[i].Invalidate();
            }

            LoadRows();
        }

        private void LoadRows()
        {
            PageResult result = module.Data.List(filters.Read(), list.Request);
            list.Table.EmptyText = filters.IsEmpty
                ? "There are no " + module.Name.ToLowerInvariant() + " yet"
                : "Nothing matches these filters";

            Transition.Quietly(list, () => list.Show(result));
        }
    }
}

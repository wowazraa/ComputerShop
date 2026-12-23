using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop.Helpers
{
    public static class UiHelper
    {
        public static void StyleForm(Form form, string title, int width, int height)
        {
            form.Text = title;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.ClientSize = new Size(width, height);
        }

        public static Button CreateButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Height = 32;
            button.Width = 160;
            return button;
        }

        public static Label CreateLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            return label;
        }

        public static DataGridView CreateGrid()
        {
            DataGridView grid = new DataGridView();
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.Dock = DockStyle.Fill;
            return grid;
        }

        public static bool Allow(string action)
        {
            if (Session.Can(action))
                return true;
            ShowWarning("You do not have permission for this action.");
            return false;
        }

        public static bool NeedRow(int id)
        {
            if (id != 0)
                return true;
            ShowWarning("Select a record first.");
            return false;
        }

        public static TextBox AddText(Panel panel, string labelText, int maxLength, ref int y)
        {
            return AddText(panel, labelText, maxLength, 23, ref y);
        }

        public static TextBox AddText(Panel panel, string labelText, int maxLength, int height, ref int y)
        {
            AddCaption(panel, labelText, ref y);
            TextBox box = new TextBox();
            box.Location = new Point(16, y);
            box.Width = 320;
            box.Height = height;
            box.MaxLength = maxLength;
            if (height > 28)
            {
                box.Multiline = true;
                box.ScrollBars = ScrollBars.Vertical;
            }
            panel.Controls.Add(box);
            y += height + 12;
            return box;
        }

        public static ComboBox AddList(Panel panel, string labelText, ref int y, params string[] items)
        {
            AddCaption(panel, labelText, ref y);
            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Location = new Point(16, y);
            box.Width = 320;
            if (items != null)
            {
                for (int i = 0; i < items.Length; i++)
                    box.Items.Add(items[i]);
                if (box.Items.Count > 0)
                    box.SelectedIndex = 0;
            }
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        public static DateTimePicker AddDate(Panel panel, string labelText, ref int y)
        {
            AddCaption(panel, labelText, ref y);
            DateTimePicker picker = new DateTimePicker();
            picker.Location = new Point(16, y);
            picker.Width = 320;
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd";
            panel.Controls.Add(picker);
            y += 36;
            return picker;
        }

        public static NumericUpDown AddNumber(Panel panel, string labelText, decimal minimum, decimal maximum, int decimals, ref int y)
        {
            AddCaption(panel, labelText, ref y);
            NumericUpDown box = new NumericUpDown();
            box.Location = new Point(16, y);
            box.Width = 320;
            box.Minimum = minimum;
            box.Maximum = maximum;
            box.DecimalPlaces = decimals;
            box.Increment = 1;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        public static Button AddButton(Panel panel, string text, int x, int y, EventHandler click)
        {
            Button button = CreateButton(text);
            button.Location = new Point(x, y);
            button.Width = 150;
            button.Click += click;
            panel.Controls.Add(button);
            return button;
        }

        public static CheckBox AddCheck(Panel panel, string text, int x, int y)
        {
            CheckBox box = new CheckBox();
            box.Text = text;
            box.Location = new Point(x, y);
            box.AutoSize = true;
            panel.Controls.Add(box);
            return box;
        }

        public static void FillGrid(DataGridView grid, DataTable table, params string[] hide)
        {
            grid.DataSource = table;
            HideColumns(grid, hide);
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;
        }

        private static void AddCaption(Panel panel, string labelText, ref int y)
        {
            Label label = CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;
        }

        public static void HideColumns(DataGridView grid, params string[] columnNames)
        {
            if (grid == null || columnNames == null)
                return;

            for (int i = 0; i < columnNames.Length; i++)
            {
                if (grid.Columns.Contains(columnNames[i]))
                    grid.Columns[columnNames[i]].Visible = false;
            }
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Computer Shop", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Computer Shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Computer Shop", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

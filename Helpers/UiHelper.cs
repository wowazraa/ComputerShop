using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop.Helpers
{
    public static class UiHelper
    {
        public static readonly Font AppFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Color Navy = Color.FromArgb(20, 40, 80);
        public static readonly Color PageBack = Color.FromArgb(245, 247, 250);

        public static void StyleForm(Form form, string title, int width, int height)
        {
            form.Text = title;
            form.Font = AppFont;
            form.BackColor = PageBack;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.AutoScaleMode = AutoScaleMode.None;
            form.ClientSize = new Size(width, height);
            form.MinimumSize = form.Size;
        }

        public static Panel CreateTitleBar(string text)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Top;
            panel.Height = 56;
            panel.BackColor = Navy;

            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.ForeColor = Color.White;
            label.BackColor = Navy;
            label.Font = TitleFont;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Padding = new Padding(16, 0, 0, 0);
            panel.Controls.Add(label);
            return panel;
        }

        public static Button CreateButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = AppFont;
            button.Height = 36;
            button.Width = 180;
            button.UseVisualStyleBackColor = true;
            return button;
        }

        public static Label CreateLabel(string text)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.Font = AppFont;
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
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.Dock = DockStyle.Fill;
            grid.Font = AppFont;
            return grid;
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

        public static bool Confirm(string message)
        {
            DialogResult result = MessageBox.Show(
                message,
                "Computer Shop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }

        public static void ShowError(Exception ex)
        {
            SqlException sqlEx = ex as SqlException;
            if (sqlEx == null && ex.InnerException != null)
                sqlEx = ex.InnerException as SqlException;

            string message = ex.Message;
            if (sqlEx != null)
            {
                int number = sqlEx.Number;
                if (number == 2627 || number == 2601)
                    message = "This record already exists.";
                else if (number == 547)
                    message = "The value breaks a rule or the record is in use.";
                else if (number == 3154)
                    message = "This backup belongs to another database.";
                else if (number == -1 || number == 2 || number == 53 || number == 4060)
                    message = "Cannot connect to the database.";
                else
                    message = sqlEx.Message;
            }

            MessageBox.Show(message, "Computer Shop", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

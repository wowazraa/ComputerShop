using System;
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

        public static bool Confirm(string message)
        {
            DialogResult answer = MessageBox.Show(
                message,
                "Computer Shop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return answer == DialogResult.Yes;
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

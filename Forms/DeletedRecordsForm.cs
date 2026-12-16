using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class DeletedRecordsForm : Form
    {
        private DataGridView grid;

        public DeletedRecordsForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Deleted Records", 980, 520);
            this.MinimumSize = new Size(760, 400);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(12);
            panel.BackColor = UiHelper.PageBack;

            grid = UiHelper.CreateGrid();
            panel.Controls.Add(grid);

            this.Controls.Add(panel);
            this.Controls.Add(UiHelper.CreateTitleBar("Deleted Records"));
            this.Load += DeletedRecordsForm_Load;
        }

        private void DeletedRecordsForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                DataTable table = Db.GetTable(
                    "SELECT DeletedID, TableName AS [Table Name], RecordText AS [Record Text], " +
                    "DeletedBy AS [Deleted By], DeletedAt AS [Deleted At] " +
                    "FROM dbo.DeletedRecords ORDER BY DeletedAt DESC");
                grid.DataSource = table;
                UiHelper.HideColumns(grid, "DeletedID");
                grid.ClearSelection();
                if (grid.Rows.Count > 0)
                    grid.CurrentCell = null;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }
    }
}

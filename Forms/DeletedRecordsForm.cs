using System;
using System.Data;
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

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(12);

            grid = UiHelper.CreateGrid();
            panel.Controls.Add(grid);

            this.Controls.Add(panel);
            this.Load += DeletedRecordsForm_Load;
        }

        private void DeletedRecordsForm_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable table = Db.GetTable(
                    "SELECT DeletedID, TableName AS [Table Name], RecordText AS [Record Text], " +
                    "DeletedBy AS [Deleted By], DeletedAt AS [Deleted At] " +
                    "FROM dbo.DeletedRecords ORDER BY DeletedAt DESC");
                grid.DataSource = table;
                grid.Columns["DeletedID"].Visible = false;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DeletedRecordsForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "DeletedRecordsForm";
            this.Load += new System.EventHandler(this.DeletedRecordsForm_Load_1);
            this.ResumeLayout(false);

        }

        private void DeletedRecordsForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

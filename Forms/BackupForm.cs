using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class BackupForm : Form
    {
        private const string BackupFolder = @"C:\SqlBackup";
        private const string MasterConnection =
            "Server=localhost;Database=master;Integrated Security=True;TrustServerCertificate=True";

        public BackupForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Backup", 520, 220);

            Button backupButton = new Button();
            backupButton.Text = "Backup";
            backupButton.Location = new Point(40, 70);
            backupButton.Size = new Size(200, 32);
            backupButton.Click += BackupButton_Click;

            Button restoreButton = new Button();
            restoreButton.Text = "Restore";
            restoreButton.Location = new Point(270, 70);
            restoreButton.Size = new Size(200, 32);
            restoreButton.Click += RestoreButton_Click;

            this.Controls.Add(backupButton);
            this.Controls.Add(restoreButton);
        }

        private void BackupButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            try
            {
                if (!Directory.Exists(BackupFolder))
                    Directory.CreateDirectory(BackupFolder);

                string path = Path.Combine(
                    BackupFolder,
                    "ComputerShopDB_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");

                using (SqlConnection connection = new SqlConnection(MasterConnection))
                using (SqlCommand command = new SqlCommand(
                    "BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT", connection))
                {
                    command.Parameters.AddWithValue("@path", path);
                    connection.Open();
                    command.ExecuteNonQuery();
                }

                UiHelper.ShowInfo("Backup saved." + Environment.NewLine + path);
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void RestoreButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Backup file (*.bak)|*.bak";
            if (Directory.Exists(BackupFolder))
                dialog.InitialDirectory = BackupFolder;
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (!UiHelper.Confirm("Restore will replace the current database. Continue?"))
                return;

            try
            {
                RestoreDatabase(dialog.FileName);
                UiHelper.ShowInfo("Restore completed. Restart the application.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void RestoreDatabase(string path)
        {
            // Close open connections so restore can use the database alone.
            SqlConnection.ClearAllPools();

            using (SqlConnection connection = new SqlConnection(MasterConnection))
            {
                connection.Open();

                SqlCommand singleUser = new SqlCommand(
                    "ALTER DATABASE ComputerShopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE", connection);
                singleUser.ExecuteNonQuery();

                try
                {
                    SqlCommand restore = new SqlCommand(
                        "RESTORE DATABASE ComputerShopDB FROM DISK = @path", connection);
                    restore.Parameters.AddWithValue("@path", path);
                    restore.ExecuteNonQuery();
                }
                finally
                {
                    SqlCommand multiUser = new SqlCommand(
                        "ALTER DATABASE ComputerShopDB SET MULTI_USER", connection);
                    multiUser.ExecuteNonQuery();
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BackupForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "BackupForm";
            this.Load += new System.EventHandler(this.BackupForm_Load);
            this.ResumeLayout(false);

        }

        private void BackupForm_Load(object sender, EventArgs e)
        {

        }
    }
}

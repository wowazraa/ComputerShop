using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class BackupForm : Form
    {
        private const string BackupFolder = @"C:\SqlBackup";

        public BackupForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Backup", 520, 220);

            Button backupButton = UiHelper.CreateButton("Backup");
            backupButton.Location = new Point(40, 70);
            backupButton.Width = 200;
            backupButton.Click += BackupButton_Click;

            Button restoreButton = UiHelper.CreateButton("Restore");
            restoreButton.Location = new Point(270, 70);
            restoreButton.Width = 200;
            restoreButton.Click += RestoreButton_Click;

            this.Controls.Add(backupButton);
            this.Controls.Add(restoreButton);
        }

        private void BackupButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(BackupFolder))
                    Directory.CreateDirectory(BackupFolder);

                string path = Path.Combine(
                    BackupFolder,
                    "ComputerShopDB_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
                SqlParameter pathParameter = new SqlParameter("@path", SqlDbType.NVarChar, 400);
                pathParameter.Value = path;

                using (SqlConnection connection = Db.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    "BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT", connection))
                {
                    command.CommandTimeout = 0;
                    command.Parameters.Add(pathParameter);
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
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Backup file (*.bak)|*.bak";
            if (Directory.Exists(BackupFolder))
                dialog.InitialDirectory = BackupFolder;
            if (dialog.ShowDialog(this) != DialogResult.OK)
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
            SqlConnection.ClearAllPools();

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(
                Db.GetConnection().ConnectionString);
            builder.InitialCatalog = "master";

            using (SqlConnection connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                ExecuteNonQuery(connection, "ALTER DATABASE ComputerShopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE");

                SqlParameter pathParameter = new SqlParameter("@path", SqlDbType.NVarChar, 400);
                pathParameter.Value = path;
                try
                {
                    ExecuteNonQuery(connection, "RESTORE DATABASE ComputerShopDB FROM DISK = @path", pathParameter);
                }
                finally
                {
                    ExecuteNonQuery(connection, "ALTER DATABASE ComputerShopDB SET MULTI_USER");
                }
            }
        }

        private void ExecuteNonQuery(SqlConnection connection, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.CommandTimeout = 0;
                if (parameters != null)
                {
                    for (int i = 0; i < parameters.Length; i++)
                        command.Parameters.Add(parameters[i]);
                }
                command.ExecuteNonQuery();
            }
        }
    }
}

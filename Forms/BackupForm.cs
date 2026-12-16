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
        private Button backupButton;
        private Button restoreButton;

        public BackupForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Backup", 640, 360);

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;

            Label folderLabel = UiHelper.CreateLabel("Folder: " + BackupFolder);
            folderLabel.Location = new Point(24, 24);
            panel.Controls.Add(folderLabel);

            Label noteLabel = UiHelper.CreateLabel("Restart the application after a successful restore.");
            noteLabel.Location = new Point(24, 56);
            panel.Controls.Add(noteLabel);

            backupButton = UiHelper.CreateButton("Backup");
            backupButton.Location = new Point(24, 110);
            backupButton.Width = 220;
            backupButton.Click += BackupButton_Click;
            panel.Controls.Add(backupButton);

            restoreButton = UiHelper.CreateButton("Restore");
            restoreButton.Location = new Point(260, 110);
            restoreButton.Width = 220;
            restoreButton.Click += RestoreButton_Click;
            panel.Controls.Add(restoreButton);

            this.Controls.Add(panel);
            this.Load += BackupForm_Load;
        }

        private void BackupForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                if (!Session.IsAdmin)
                {
                    UiHelper.ShowWarning("You do not have permission for this module.");
                    this.Close();
                    return;
                }

                backupButton.Enabled = true;
                restoreButton.Enabled = true;
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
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
                if (!EnsureBackupFolder())
                    return;

                string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string path = Path.Combine(BackupFolder, "ComputerShopDB_" + stamp + ".bak");
                SqlParameter pathParameter = new SqlParameter("@path", SqlDbType.NVarChar, 400);
                pathParameter.Value = path;

                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();
                    ExecuteNonQuery(
                        connection,
                        "BACKUP DATABASE ComputerShopDB TO DISK = @path WITH INIT",
                        pathParameter);
                }

                UiHelper.ShowInfo("Backup saved." + Environment.NewLine + path);
            }
            catch (Exception ex)
            {
                if (IsAccessDenied(ex))
                    UiHelper.ShowWarning("NT Service\\MSSQLSERVER cannot write to C:\\SqlBackup.");
                else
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
            dialog.Title = "Restore database";
            if (Directory.Exists(BackupFolder))
                dialog.InitialDirectory = BackupFolder;
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (!UiHelper.Confirm("Do you want to restore the database from this backup?"))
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
            using (SqlConnection connection = new SqlConnection(MasterConnectionString()))
            {
                connection.Open();
                Exception failure = null;
                try
                {
                    ExecuteNonQuery(
                        connection,
                        "ALTER DATABASE ComputerShopDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE");

                    SqlParameter pathParameter = new SqlParameter("@path", SqlDbType.NVarChar, 400);
                    pathParameter.Value = path;
                    ExecuteNonQuery(
                        connection,
                        "RESTORE DATABASE ComputerShopDB FROM DISK = @path",
                        pathParameter);
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    try
                    {
                        if (connection.State == System.Data.ConnectionState.Open)
                        {
                            ExecuteNonQuery(
                                connection,
                                "ALTER DATABASE ComputerShopDB SET MULTI_USER");
                        }
                    }
                    catch (Exception multiEx)
                    {
                        if (failure == null)
                            failure = multiEx;
                    }
                }

                if (failure != null)
                    throw failure;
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

        private string MasterConnectionString()
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connection.ConnectionString);
                builder.InitialCatalog = "master";
                return builder.ConnectionString;
            }
        }

        private bool EnsureBackupFolder()
        {
            try
            {
                if (!Directory.Exists(BackupFolder))
                    Directory.CreateDirectory(BackupFolder);
                return true;
            }
            catch (Exception ex)
            {
                if (IsAccessDenied(ex))
                {
                    UiHelper.ShowWarning("NT Service\\MSSQLSERVER cannot write to C:\\SqlBackup.");
                    return false;
                }
                throw;
            }
        }

        private bool IsAccessDenied(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                if (current is UnauthorizedAccessException)
                    return true;

                SqlException sqlEx = current as SqlException;
                if (sqlEx != null)
                {
                    if (sqlEx.Number == 3201)
                        return true;
                    if (sqlEx.Message.IndexOf("Access is denied") >= 0)
                        return true;
                    if (sqlEx.Message.IndexOf("Operating system error 5") >= 0)
                        return true;
                    for (int i = 0; i < sqlEx.Errors.Count; i++)
                    {
                        if (sqlEx.Errors[i].Number == 3201)
                            return true;
                        if (sqlEx.Errors[i].Message.IndexOf("Access is denied") >= 0)
                            return true;
                    }
                }

                current = current.InnerException;
            }
            return false;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class DataTransferForm : Form
    {
        private Button importButton;
        private Button exportButton;
        private TextBox resultTextBox;

        public DataTransferForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Data Transfer", 900, 560);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 340;

            Label formatLabel = UiHelper.CreateLabel("CSV header");
            formatLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(formatLabel);

            Label headerLabel = UiHelper.CreateLabel("FirstName;LastName;Phone;Email;City");
            headerLabel.Location = new Point(16, 42);
            leftPanel.Controls.Add(headerLabel);

            importButton = UiHelper.CreateButton("Import");
            importButton.Location = new Point(16, 90);
            importButton.Width = 280;
            importButton.Click += ImportButton_Click;
            leftPanel.Controls.Add(importButton);

            exportButton = UiHelper.CreateButton("Export");
            exportButton.Location = new Point(16, 138);
            exportButton.Width = 280;
            exportButton.Click += ExportButton_Click;
            leftPanel.Controls.Add(exportButton);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);

            resultTextBox = new TextBox();
            resultTextBox.Multiline = true;
            resultTextBox.ReadOnly = true;
            resultTextBox.ScrollBars = ScrollBars.Vertical;
            resultTextBox.Dock = DockStyle.Fill;
            rightPanel.Controls.Add(resultTextBox);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Load += DataTransferForm_Load;
        }

        private void DataTransferForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                if (!Session.Can("Read"))
                {
                    UiHelper.ShowWarning("You do not have permission for this module.");
                    this.Close();
                    return;
                }

                importButton.Enabled = Session.Can("Insert");
                exportButton.Enabled = Session.Can("Read");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.Title = "Import customers";
            dialog.InitialDirectory = SampleFolder();
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string summary = ImportCustomers(dialog.FileName);
                resultTextBox.Text = summary;
                if (summary == "The file header is not valid.")
                    UiHelper.ShowWarning(summary);
                else
                    UiHelper.ShowInfo(summary);
            }
            catch (Exception ex)
            {
                if (IsFileLocked(ex))
                    UiHelper.ShowWarning("The file is open. Close it and try again.");
                else
                    UiHelper.ShowError(ex);
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Read"))
                return;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.Title = "Export customers";
            dialog.FileName = "customers-export.csv";
            dialog.InitialDirectory = SampleFolder();
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                int count = ExportCustomers(dialog.FileName);
                string summary = count + " customers exported.";
                resultTextBox.Text = summary;
                UiHelper.ShowInfo(summary);
            }
            catch (Exception ex)
            {
                if (IsFileLocked(ex))
                    UiHelper.ShowWarning("The file is open. Close it and try again.");
                else
                    UiHelper.ShowError(ex);
            }
        }

        private string ImportCustomers(string path)
        {
            int added = 0;
            int skipped = 0;
            List<string> reasons = new List<string>();

            using (StreamReader reader = new StreamReader(path, new UTF8Encoding(true), true))
            {
                string header = reader.ReadLine();
                if (header == null || CleanHeader(header) != "FirstName;LastName;Phone;Email;City")
                    return "The file header is not valid.";

                int lineNumber = 1;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;
                    if (line.Trim() == "")
                        continue;

                    string reason = ImportRow(line);
                    if (reason == "")
                        added++;
                    else
                    {
                        skipped++;
                        reasons.Add("Line " + lineNumber + ": " + reason);
                    }
                }
            }

            string summary = added + " added, " + skipped + " skipped.";
            for (int i = 0; i < reasons.Count; i++)
                summary = summary + Environment.NewLine + reasons[i];
            return summary;
        }

        private string ImportRow(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 5)
                return "The row does not have 5 values.";

            string firstName = parts[0].Trim();
            string lastName = parts[1].Trim();
            string phone = parts[2].Trim();
            string email = parts[3].Trim();
            string city = parts[4].Trim();

            if (firstName == "")
                return "First name is required.";
            if (lastName == "")
                return "Last name is required.";
            if (firstName.Length > 50)
                return "First name is too long.";
            if (lastName.Length > 50)
                return "Last name is too long.";
            if (email.Length > 100)
                return "Email is too long.";
            if (city.Length > 50)
                return "City is too long.";
            if (!IsValidPhone(phone))
                return "Phone must be 11 digits and start with 0.";
            if (!IsValidEmail(email))
                return "Email is not valid.";
            if (PhoneExists(phone))
                return "This phone already exists.";

            try
            {
                SqlParameter firstNameParameter = new SqlParameter("@FirstName", SqlDbType.NVarChar, 50);
                firstNameParameter.Value = firstName;
                SqlParameter lastNameParameter = new SqlParameter("@LastName", SqlDbType.NVarChar, 50);
                lastNameParameter.Value = lastName;
                SqlParameter phoneParameter = new SqlParameter("@Phone", SqlDbType.VarChar, 11);
                phoneParameter.Value = phone;
                SqlParameter emailParameter = new SqlParameter("@Email", SqlDbType.NVarChar, 100);
                emailParameter.Value = email == "" ? (object)DBNull.Value : email;
                SqlParameter cityParameter = new SqlParameter("@City", SqlDbType.NVarChar, 50);
                cityParameter.Value = city == "" ? (object)DBNull.Value : city;

                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    firstNameParameter, lastNameParameter, phoneParameter, emailParameter, cityParameter);
                return "";
            }
            catch (Exception ex)
            {
                if (IsConnectionError(ex))
                    throw;
                return RowError(ex);
            }
        }

        private int ExportCustomers(string path)
        {
            DataTable table = Db.GetTable(
                "SELECT FirstName, LastName, Phone, Email, City " +
                "FROM dbo.Customers WHERE IsActive = 1 " +
                "ORDER BY LastName, FirstName");

            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("FirstName;LastName;Phone;Email;City");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    DataRow row = table.Rows[i];
                    writer.WriteLine(
                        Csv(row["FirstName"]) + ";" +
                        Csv(row["LastName"]) + ";" +
                        Csv(row["Phone"]) + ";" +
                        Csv(row["Email"]) + ";" +
                        Csv(row["City"]));
                }
            }

            return table.Rows.Count;
        }

        private bool PhoneExists(string phone)
        {
            SqlParameter phoneParameter = new SqlParameter("@Phone", SqlDbType.VarChar, 11);
            phoneParameter.Value = phone;
            object value = Db.ExecuteScalar(
                "SELECT COUNT(*) FROM dbo.Customers WHERE Phone = @Phone",
                phoneParameter);
            return Convert.ToInt32(value) > 0;
        }

        private string CleanHeader(string header)
        {
            return header.Trim().TrimStart('\uFEFF');
        }

        private string Csv(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";
            return value.ToString();
        }

        private bool IsValidPhone(string phone)
        {
            if (phone.Length != 11)
                return false;
            if (phone[0] != '0')
                return false;
            for (int i = 0; i < phone.Length; i++)
            {
                if (phone[i] < '0' || phone[i] > '9')
                    return false;
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            if (email == "")
                return true;

            int at = email.IndexOf('@');
            if (at <= 0)
                return false;
            int dot = email.LastIndexOf('.');
            if (dot < at + 2)
                return false;
            if (dot >= email.Length - 1)
                return false;
            return true;
        }

        private string RowError(Exception ex)
        {
            SqlException sqlEx = ex as SqlException;
            if (sqlEx == null && ex.InnerException != null)
                sqlEx = ex.InnerException as SqlException;
            if (sqlEx == null)
                return ex.Message;
            if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                return "This record already exists.";
            if (sqlEx.Number == 547)
                return "The value breaks a rule or the record is in use.";
            return sqlEx.Message;
        }

        private bool IsConnectionError(Exception ex)
        {
            SqlException sqlEx = ex as SqlException;
            if (sqlEx == null && ex.InnerException != null)
                sqlEx = ex.InnerException as SqlException;
            if (sqlEx == null)
                return false;
            return sqlEx.Number == -1 || sqlEx.Number == 2 || sqlEx.Number == 53 || sqlEx.Number == 4060;
        }

        private bool IsFileLocked(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                if (current is FileNotFoundException || current is DirectoryNotFoundException)
                    return false;
                if (current is IOException || current is UnauthorizedAccessException)
                    return true;
                current = current.InnerException;
            }
            return false;
        }

        private string SampleFolder()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SampleData");
            if (Directory.Exists(folder))
                return folder;
            return AppDomain.CurrentDomain.BaseDirectory;
        }
    }
}

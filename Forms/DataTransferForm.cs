using System;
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

        public DataTransferForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Data Transfer", 360, 220);

            Label headerLabel = new Label();
            headerLabel.Text = "FirstName;LastName;Phone;Email;City";
            headerLabel.AutoSize = true;
            headerLabel.Location = new Point(24, 24);
            this.Controls.Add(headerLabel);

            importButton = new Button();
            importButton.Text = "Import";
            importButton.Location = new Point(24, 70);
            importButton.Size = new Size(300, 32);
            importButton.Click += ImportButton_Click;
            this.Controls.Add(importButton);

            exportButton = new Button();
            exportButton.Text = "Export";
            exportButton.Location = new Point(24, 118);
            exportButton.Size = new Size(300, 32);
            exportButton.Click += ExportButton_Click;
            this.Controls.Add(exportButton);

            this.Load += DataTransferForm_Load;
        }

        private void DataTransferForm_Load(object sender, EventArgs e)
        {
            importButton.Enabled = Session.Can("Insert");
            exportButton.Enabled = Session.Can("Read");
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                UiHelper.ShowInfo(ImportCustomers(dialog.FileName));
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Read"))
                return;

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "CSV file (*.csv)|*.csv";
            dialog.FileName = "customers.csv";
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                int count = ExportCustomers(dialog.FileName);
                UiHelper.ShowInfo(count + " customers exported.");
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private string ImportCustomers(string path)
        {
            int added = 0;
            int skipped = 0;

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string header = reader.ReadLine();
                if (header == null || header.Trim() != "FirstName;LastName;Phone;Email;City")
                    return "The file header is not valid.";

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim() == "")
                        continue;

                    if (ImportRow(line))
                        added++;
                    else
                        skipped++;
                }
            }

            return added + " added, " + skipped + " skipped.";
        }

        private bool ImportRow(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 5)
                return false;

            string firstName = parts[0].Trim();
            string lastName = parts[1].Trim();
            string phone = parts[2].Trim();
            string email = parts[3].Trim();
            string city = parts[4].Trim();
            long phoneNumber;

            if (firstName == "" || lastName == "")
                return false;
            if (phone.Length != 11 || phone[0] != '0' || !long.TryParse(phone, out phoneNumber))
                return false;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    Db.P("@FirstName", firstName),
                    Db.P("@LastName", lastName),
                    Db.P("@Phone", phone),
                    Db.P("@Email", email == "" ? (object)DBNull.Value : email),
                    Db.P("@City", city == "" ? (object)DBNull.Value : city));
                return true;
            }
            catch (SqlException ex)
            {
                // Same phone already exists, or the row broke a table rule.
                if (ex.Message.Contains("UNIQUE") || ex.Message.Contains("duplicate") || ex.Message.Contains("CHECK"))
                    return false;
                throw;
            }
        }

        private int ExportCustomers(string path)
        {
            DataTable table = Db.GetTable(
                "SELECT FirstName, LastName, Phone, Email, City FROM dbo.Customers ORDER BY LastName, FirstName");

            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("FirstName;LastName;Phone;Email;City");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    DataRow row = table.Rows[i];
                    writer.WriteLine(
                        TextValue(row["FirstName"]) + ";" +
                        TextValue(row["LastName"]) + ";" +
                        TextValue(row["Phone"]) + ";" +
                        TextValue(row["Email"]) + ";" +
                        TextValue(row["City"]));
                }
            }

            return table.Rows.Count;
        }

        private string TextValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";
            return value.ToString();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DataTransferForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "DataTransferForm";
            this.Load += new System.EventHandler(this.DataTransferForm_Load_1);
            this.ResumeLayout(false);

        }

        private void DataTransferForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

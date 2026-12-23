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

            Label headerLabel = UiHelper.CreateLabel("FirstName;LastName;Phone;Email;City");
            headerLabel.Location = new Point(24, 24);
            this.Controls.Add(headerLabel);

            importButton = UiHelper.CreateButton("Import");
            importButton.Location = new Point(24, 70);
            importButton.Width = 300;
            importButton.Click += ImportButton_Click;
            this.Controls.Add(importButton);

            exportButton = UiHelper.CreateButton("Export");
            exportButton.Location = new Point(24, 118);
            exportButton.Width = 300;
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

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
            {
                string header = reader.ReadLine();
                if (header == null || header.Trim().TrimStart('\uFEFF') != "FirstName;LastName;Phone;Email;City")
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

            try
            {
                SqlParameter firstName = new SqlParameter("@FirstName", SqlDbType.NVarChar, 50);
                firstName.Value = parts[0].Trim();
                SqlParameter lastName = new SqlParameter("@LastName", SqlDbType.NVarChar, 50);
                lastName.Value = parts[1].Trim();
                SqlParameter phone = new SqlParameter("@Phone", SqlDbType.VarChar, 11);
                phone.Value = parts[2].Trim();
                SqlParameter email = new SqlParameter("@Email", SqlDbType.NVarChar, 100);
                email.Value = parts[3].Trim() == "" ? (object)DBNull.Value : parts[3].Trim();
                SqlParameter city = new SqlParameter("@City", SqlDbType.NVarChar, 50);
                city.Value = parts[4].Trim() == "" ? (object)DBNull.Value : parts[4].Trim();

                Db.Execute(
                    "INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City) " +
                    "VALUES (@FirstName, @LastName, @Phone, @Email, @City)",
                    firstName, lastName, phone, email, city);
                return true;
            }
            catch (SqlException)
            {
                return false;
            }
        }

        private int ExportCustomers(string path)
        {
            DataTable table = Db.GetTable(
                "SELECT FirstName, LastName, Phone, Email, City FROM dbo.Customers ORDER BY LastName, FirstName");

            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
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
    }
}

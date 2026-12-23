using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Data;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class ServiceForm : Form
    {
        private ComboBox customerCombo;
        private TextBox deviceTextBox;
        private TextBox serialTextBox;
        private TextBox faultTextBox;
        private CheckBox warrantyCheckBox;
        private NumericUpDown feeUpDown;
        private ComboBox statusCombo;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private DataGridView grid;
        private int selectedId;

        public ServiceForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Service", 1100, 680);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;

            Label customerLabel = new Label();
            customerLabel.Text = "Customer";
            customerLabel.AutoSize = true;
            customerLabel.Location = new Point(16, 16);
            leftPanel.Controls.Add(customerLabel);

            customerCombo = new ComboBox();
            customerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            customerCombo.Location = new Point(16, 38);
            customerCombo.Width = 320;
            leftPanel.Controls.Add(customerCombo);

            Label deviceLabel = new Label();
            deviceLabel.Text = "Device name";
            deviceLabel.AutoSize = true;
            deviceLabel.Location = new Point(16, 70);
            leftPanel.Controls.Add(deviceLabel);

            deviceTextBox = new TextBox();
            deviceTextBox.Location = new Point(16, 92);
            deviceTextBox.Width = 320;
            deviceTextBox.MaxLength = 100;
            leftPanel.Controls.Add(deviceTextBox);

            Label serialLabel = new Label();
            serialLabel.Text = "Serial no";
            serialLabel.AutoSize = true;
            serialLabel.Location = new Point(16, 124);
            leftPanel.Controls.Add(serialLabel);

            serialTextBox = new TextBox();
            serialTextBox.Location = new Point(16, 146);
            serialTextBox.Width = 320;
            serialTextBox.MaxLength = 50;
            leftPanel.Controls.Add(serialTextBox);

            Label faultLabel = new Label();
            faultLabel.Text = "Fault description";
            faultLabel.AutoSize = true;
            faultLabel.Location = new Point(16, 178);
            leftPanel.Controls.Add(faultLabel);

            faultTextBox = new TextBox();
            faultTextBox.Location = new Point(16, 200);
            faultTextBox.Width = 320;
            faultTextBox.Height = 60;
            faultTextBox.MaxLength = 500;
            faultTextBox.Multiline = true;
            faultTextBox.ScrollBars = ScrollBars.Vertical;
            leftPanel.Controls.Add(faultTextBox);

            warrantyCheckBox = new CheckBox();
            warrantyCheckBox.Text = "Under warranty";
            warrantyCheckBox.AutoSize = true;
            warrantyCheckBox.Location = new Point(16, 270);
            warrantyCheckBox.CheckedChanged += WarrantyCheckBox_CheckedChanged;
            leftPanel.Controls.Add(warrantyCheckBox);

            Label feeLabel = new Label();
            feeLabel.Text = "Fee";
            feeLabel.AutoSize = true;
            feeLabel.Location = new Point(16, 300);
            leftPanel.Controls.Add(feeLabel);

            feeUpDown = new NumericUpDown();
            feeUpDown.Location = new Point(16, 322);
            feeUpDown.Width = 320;
            feeUpDown.Minimum = 0;
            feeUpDown.Maximum = 99999999.99m;
            feeUpDown.DecimalPlaces = 2;
            leftPanel.Controls.Add(feeUpDown);

            Label statusLabel = new Label();
            statusLabel.Text = "Status";
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(16, 354);
            leftPanel.Controls.Add(statusLabel);

            statusCombo = new ComboBox();
            statusCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            statusCombo.Location = new Point(16, 376);
            statusCombo.Width = 320;
            statusCombo.Items.Add("Waiting");
            statusCombo.Items.Add("In Progress");
            statusCombo.Items.Add("Completed");
            statusCombo.Items.Add("Delivered");
            statusCombo.SelectedIndex = 0;
            leftPanel.Controls.Add(statusCombo);

            addButton = new Button();
            addButton.Text = "Add";
            addButton.Location = new Point(16, 420);
            addButton.Size = new Size(150, 32);
            addButton.Click += AddButton_Click;
            leftPanel.Controls.Add(addButton);

            updateButton = new Button();
            updateButton.Text = "Update";
            updateButton.Location = new Point(178, 420);
            updateButton.Size = new Size(150, 32);
            updateButton.Click += UpdateButton_Click;
            leftPanel.Controls.Add(updateButton);

            deleteButton = new Button();
            deleteButton.Text = "Delete";
            deleteButton.Location = new Point(16, 464);
            deleteButton.Size = new Size(150, 32);
            deleteButton.Click += DeleteButton_Click;
            leftPanel.Controls.Add(deleteButton);

            Button clearButton = new Button();
            clearButton.Text = "Clear";
            clearButton.Location = new Point(178, 464);
            clearButton.Size = new Size(150, 32);
            clearButton.Click += ClearButton_Click;
            leftPanel.Controls.Add(clearButton);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Load += ServiceForm_Load;
        }

        private void ServiceForm_Load(object sender, EventArgs e)
        {
            try
            {
                addButton.Enabled = Session.Can("Insert");
                updateButton.Enabled = Session.Can("Update");
                deleteButton.Enabled = Session.Can("Delete");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void LoadGrid()
        {
            DataTable customers = Db.GetTable(
                "SELECT CustomerID, FirstName + N' ' + LastName AS FullName " +
                "FROM dbo.Customers ORDER BY LastName, FirstName");
            customerCombo.DataSource = customers;
            customerCombo.DisplayMember = "FullName";
            customerCombo.ValueMember = "CustomerID";

            DataTable table = Db.GetTable(
                "SELECT s.ServiceID, s.ReceivedDate, c.FirstName + N' ' + c.LastName AS Customer, " +
                "s.DeviceName, s.SerialNo, s.FaultDescription, s.Status, s.ServiceFee, " +
                "s.IsUnderWarranty, s.DeliveryDate, s.CustomerID " +
                "FROM dbo.ServiceRecords s " +
                "INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "ORDER BY s.ReceivedDate DESC");

            grid.DataSource = table;
            grid.Columns["ServiceID"].Visible = false;
            grid.Columns["CustomerID"].Visible = false;
            grid.Columns["SerialNo"].Visible = false;
            grid.Columns["FaultDescription"].Visible = false;
            grid.Columns["IsUnderWarranty"].Visible = false;
            selectedId = 0;
            ClearFields();
        }

        private void ClearFields()
        {
            deviceTextBox.Clear();
            serialTextBox.Clear();
            faultTextBox.Clear();
            warrantyCheckBox.Checked = false;
            feeUpDown.Enabled = true;
            feeUpDown.Value = 0;
            statusCombo.SelectedItem = "Waiting";
            statusCombo.Enabled = false;
            if (customerCombo.Items.Count > 0)
                customerCombo.SelectedIndex = 0;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            selectedId = 0;
            ClearFields();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView view = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            selectedId = Convert.ToInt32(row["ServiceID"]);
            customerCombo.SelectedValue = Convert.ToInt32(row["CustomerID"]);
            deviceTextBox.Text = row["DeviceName"].ToString();
            serialTextBox.Text = row["SerialNo"] == DBNull.Value ? "" : row["SerialNo"].ToString();
            faultTextBox.Text = row["FaultDescription"].ToString();
            warrantyCheckBox.Checked = Convert.ToBoolean(row["IsUnderWarranty"]);
            feeUpDown.Value = Convert.ToDecimal(row["ServiceFee"]);
            WarrantyCheckBox_CheckedChanged(warrantyCheckBox, EventArgs.Empty);
            statusCombo.SelectedItem = row["Status"].ToString();
            statusCombo.Enabled = true;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert") || !CheckService())
                return;

            try
            {
                // New jobs always start as Waiting.
                Db.Execute(
                    "INSERT INTO dbo.ServiceRecords (UserID, CustomerID, DeviceName, SerialNo, FaultDescription, " +
                    "IsUnderWarranty, ServiceFee) " +
                    "VALUES (@UserID, @CustomerID, @DeviceName, @SerialNo, @FaultDescription, " +
                    "@IsUnderWarranty, @ServiceFee)",
                    Db.P("@UserID", Session.UserID),
                    Db.P("@CustomerID", Convert.ToInt32(customerCombo.SelectedValue)),
                    Db.P("@DeviceName", deviceTextBox.Text.Trim()),
                    Db.P("@SerialNo", EmptyToNull(serialTextBox.Text)),
                    Db.P("@FaultDescription", faultTextBox.Text.Trim()),
                    Db.P("@IsUnderWarranty", warrantyCheckBox.Checked),
                    Db.P("@ServiceFee", warrantyCheckBox.Checked ? 0 : feeUpDown.Value));
                UiHelper.ShowInfo("Service record added.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId) || !CheckService())
                return;

            try
            {
                Db.Execute(
                    "UPDATE dbo.ServiceRecords SET CustomerID = @CustomerID, DeviceName = @DeviceName, " +
                    "SerialNo = @SerialNo, FaultDescription = @FaultDescription, IsUnderWarranty = @IsUnderWarranty, " +
                    "ServiceFee = @ServiceFee, Status = @Status WHERE ServiceID = @ServiceID",
                    Db.P("@CustomerID", Convert.ToInt32(customerCombo.SelectedValue)),
                    Db.P("@DeviceName", deviceTextBox.Text.Trim()),
                    Db.P("@SerialNo", EmptyToNull(serialTextBox.Text)),
                    Db.P("@FaultDescription", faultTextBox.Text.Trim()),
                    Db.P("@IsUnderWarranty", warrantyCheckBox.Checked),
                    Db.P("@ServiceFee", warrantyCheckBox.Checked ? 0 : feeUpDown.Value),
                    Db.P("@Status", statusCombo.SelectedItem.ToString()),
                    Db.P("@ServiceID", selectedId));
                UiHelper.ShowInfo("Service record updated.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Delete") || !UiHelper.NeedRow(selectedId))
                return;

            if (!UiHelper.Confirm("Delete this service record?"))
                return;

            try
            {
                Db.Execute(
                    "EXEC dbo.sp_DeleteService @ServiceID, @DeletedBy",
                    Db.P("@ServiceID", selectedId),
                    Db.P("@DeletedBy", Session.UserName));
                UiHelper.ShowInfo("Service record deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void WarrantyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (warrantyCheckBox.Checked)
                feeUpDown.Value = 0;
            feeUpDown.Enabled = !warrantyCheckBox.Checked;
        }

        private bool CheckService()
        {
            if (deviceTextBox.Text.Trim() == "" || faultTextBox.Text.Trim() == "")
            {
                UiHelper.ShowWarning("Please fill in device name and fault description.");
                return false;
            }

            return true;
        }

        private object EmptyToNull(string text)
        {
            if (text.Trim() == "")
                return DBNull.Value;
            return text.Trim();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ServiceForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ServiceForm";
            this.Load += new System.EventHandler(this.ServiceForm_Load_1);
            this.ResumeLayout(false);

        }

        private void ServiceForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}

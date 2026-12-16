using System;
using System.Data;
using System.Data.SqlClient;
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
        private DateTimePicker receivedDatePicker;
        private TextBox deliveryTextBox;
        private TextBox employeeTextBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private DataGridView grid;
        private int selectedId;
        private bool loading;

        public ServiceForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Service", 1100, 760);
            this.MinimumSize = new Size(900, 480);

            Panel leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 380;
            leftPanel.AutoScroll = true;
            leftPanel.BackColor = UiHelper.PageBack;

            int y = 16;
            customerCombo = AddCombo(leftPanel, "Customer", ref y);
            deviceTextBox = AddTextBox(leftPanel, "Device name", 100, 28, ref y);
            serialTextBox = AddTextBox(leftPanel, "Serial no", 50, 28, ref y);
            faultTextBox = AddTextBox(leftPanel, "Fault description", 500, 60, ref y);

            warrantyCheckBox = new CheckBox();
            warrantyCheckBox.Text = "Under warranty";
            warrantyCheckBox.Location = new Point(16, y);
            warrantyCheckBox.AutoSize = true;
            warrantyCheckBox.CheckedChanged += WarrantyCheckBox_CheckedChanged;
            leftPanel.Controls.Add(warrantyCheckBox);
            y += 32;

            feeUpDown = AddFeeBox(leftPanel, ref y);
            statusCombo = AddStatusCombo(leftPanel, ref y);
            receivedDatePicker = AddDatePicker(leftPanel, "Received date", ref y);
            deliveryTextBox = AddReadOnlyBox(leftPanel, "Delivery date", ref y);
            employeeTextBox = AddReadOnlyBox(leftPanel, "Employee", ref y);

            addButton = AddActionButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = AddActionButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = AddActionButton(leftPanel, "Delete", 16, y, DeleteButton_Click);
            clearButton = AddActionButton(leftPanel, "Clear", 178, y, ClearButton_Click);

            Panel rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(8, 12, 12, 12);
            rightPanel.BackColor = UiHelper.PageBack;

            grid = UiHelper.CreateGrid();
            grid.CellClick += Grid_CellClick;
            rightPanel.Controls.Add(grid);

            this.Controls.Add(rightPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(UiHelper.CreateTitleBar("Service"));
            this.Load += ServiceForm_Load;
        }

        private ComboBox AddCombo(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private TextBox AddTextBox(Panel panel, string labelText, int maxLength, int height, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            TextBox box = new TextBox();
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Height = height;
            box.MaxLength = maxLength;
            if (height > 28)
            {
                box.Multiline = true;
                box.ScrollBars = ScrollBars.Vertical;
            }
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += height + 10;
            return box;
        }

        private TextBox AddReadOnlyBox(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            TextBox box = new TextBox();
            box.Location = new Point(16, y);
            box.Width = 330;
            box.ReadOnly = true;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private NumericUpDown AddFeeBox(Panel panel, ref int y)
        {
            Label label = UiHelper.CreateLabel("Fee");
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            NumericUpDown box = new NumericUpDown();
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Minimum = 0;
            box.Maximum = 99999999.99m;
            box.DecimalPlaces = 2;
            box.Increment = 1;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private ComboBox AddStatusCombo(Panel panel, ref int y)
        {
            Label label = UiHelper.CreateLabel("Status");
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            ComboBox box = new ComboBox();
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            box.Location = new Point(16, y);
            box.Width = 330;
            box.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            box.Items.Add("Waiting");
            box.Items.Add("In Progress");
            box.Items.Add("Completed");
            box.Items.Add("Delivered");
            box.SelectedIndex = 0;
            box.Enabled = false;
            panel.Controls.Add(box);
            y += 36;
            return box;
        }

        private DateTimePicker AddDatePicker(Panel panel, string labelText, ref int y)
        {
            Label label = UiHelper.CreateLabel(labelText);
            label.Location = new Point(16, y);
            panel.Controls.Add(label);
            y += 22;

            DateTimePicker picker = new DateTimePicker();
            picker.Location = new Point(16, y);
            picker.Width = 330;
            picker.Format = DateTimePickerFormat.Custom;
            picker.CustomFormat = "yyyy-MM-dd HH:mm";
            picker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(picker);
            y += 36;
            return picker;
        }

        private Button AddActionButton(Panel panel, string text, int x, int y, EventHandler click)
        {
            Button button = UiHelper.CreateButton(text);
            button.Location = new Point(x, y);
            button.Width = 150;
            button.Click += click;
            panel.Controls.Add(button);
            return button;
        }

        private void ServiceForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                ApplyPermissions();
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ApplyPermissions()
        {
            addButton.Enabled = Session.Can("Insert");
            updateButton.Enabled = Session.Can("Update");
            deleteButton.Enabled = Session.Can("Delete");
        }

        private void LoadGrid()
        {
            loading = true;
            LoadCustomers(0);

            DataTable table = Db.GetTable(
                "SELECT s.ServiceID, s.ReceivedDate, c.FirstName + N' ' + c.LastName AS Customer, " +
                "s.DeviceName, s.SerialNo, s.FaultDescription, s.Status, s.ServiceFee, " +
                "s.IsUnderWarranty, s.DeliveryDate, u.FullName AS Employee, s.CustomerID " +
                "FROM dbo.ServiceRecords s " +
                "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "JOIN dbo.Users u ON u.UserID = s.UserID " +
                "ORDER BY s.ReceivedDate DESC");

            grid.DataSource = table;
            UiHelper.HideColumns(grid, "ServiceID", "CustomerID", "SerialNo", "FaultDescription", "IsUnderWarranty");
            grid.ClearSelection();
            if (grid.Rows.Count > 0)
                grid.CurrentCell = null;
            ClearInputs();
            loading = false;
        }

        private void LoadCustomers(int customerId)
        {
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
            customerParameter.Value = customerId;
            DataTable customers = Db.GetTable(
                "SELECT CustomerID, FirstName + N' ' + LastName + " +
                "CASE WHEN IsActive = 0 THEN N' (inactive)' ELSE N'' END AS FullName " +
                "FROM dbo.Customers WHERE IsActive = 1 OR CustomerID = @CustomerID " +
                "ORDER BY LastName, FirstName",
                customerParameter);
            DataRow blank = customers.NewRow();
            blank["CustomerID"] = 0;
            blank["FullName"] = "";
            customers.Rows.InsertAt(blank, 0);

            customerCombo.DataSource = null;
            customerCombo.DisplayMember = "FullName";
            customerCombo.ValueMember = "CustomerID";
            customerCombo.DataSource = customers;
            customerCombo.SelectedIndex = 0;
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            FillFromRow(grid.Rows[e.RowIndex]);
        }

        private void FillFromRow(DataGridViewRow gridRow)
        {
            DataRowView view = gridRow.DataBoundItem as DataRowView;
            if (view == null)
                return;

            DataRow row = view.Row;
            int customerId = Convert.ToInt32(row["CustomerID"]);

            loading = true;
            LoadCustomers(customerId);
            selectedId = Convert.ToInt32(row["ServiceID"]);
            customerCombo.SelectedValue = customerId;
            deviceTextBox.Text = row["DeviceName"].ToString();
            serialTextBox.Text = row["SerialNo"] == DBNull.Value ? "" : row["SerialNo"].ToString();
            faultTextBox.Text = row["FaultDescription"].ToString();
            warrantyCheckBox.Checked = Convert.ToBoolean(row["IsUnderWarranty"]);
            feeUpDown.Value = Clamp(Convert.ToDecimal(row["ServiceFee"]), feeUpDown.Minimum, feeUpDown.Maximum);
            if (warrantyCheckBox.Checked)
            {
                feeUpDown.Value = 0;
                feeUpDown.Enabled = false;
            }
            else
                feeUpDown.Enabled = true;
            statusCombo.Enabled = true;
            statusCombo.SelectedItem = row["Status"].ToString();
            receivedDatePicker.Value = Convert.ToDateTime(row["ReceivedDate"]);
            if (row["DeliveryDate"] == DBNull.Value)
                deliveryTextBox.Text = "";
            else
                deliveryTextBox.Text = Convert.ToDateTime(row["DeliveryDate"]).ToString("yyyy-MM-dd HH:mm");
            employeeTextBox.Text = row["Employee"].ToString();
            loading = false;
        }

        private void WarrantyCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (warrantyCheckBox.Checked)
            {
                feeUpDown.Value = 0;
                feeUpDown.Enabled = false;
            }
            else if (!loading)
                feeUpDown.Enabled = true;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Insert"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (!TryReadInputs())
                return;

            try
            {
                Db.Execute(
                    "INSERT INTO dbo.ServiceRecords (CustomerID, UserID, DeviceName, SerialNo, FaultDescription, " +
                    "IsUnderWarranty, Status, ServiceFee, ReceivedDate) " +
                    "VALUES (@CustomerID, @UserID, @DeviceName, @SerialNo, @FaultDescription, " +
                    "@IsUnderWarranty, N'Waiting', @ServiceFee, @ReceivedDate)",
                    CreateParameters(true));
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
            if (!Session.Can("Update"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (statusCombo.SelectedIndex < 0)
            {
                UiHelper.ShowWarning("Select a status.");
                return;
            }

            if (!TryReadInputs())
                return;

            try
            {
                SqlParameter[] values = CreateParameters(false);
                SqlParameter idParameter = new SqlParameter("@ServiceID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] allParameters = new SqlParameter[values.Length + 1];
                for (int i = 0; i < values.Length; i++)
                    allParameters[i] = values[i];
                allParameters[values.Length] = idParameter;

                Db.Execute(
                    "UPDATE dbo.ServiceRecords SET CustomerID = @CustomerID, DeviceName = @DeviceName, " +
                    "SerialNo = @SerialNo, FaultDescription = @FaultDescription, IsUnderWarranty = @IsUnderWarranty, " +
                    "Status = @Status, ServiceFee = @ServiceFee, ReceivedDate = @ReceivedDate " +
                    "WHERE ServiceID = @ServiceID",
                    allParameters);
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
            if (!Session.Can("Delete"))
            {
                UiHelper.ShowWarning("You do not have permission for this action.");
                return;
            }

            if (selectedId == 0 || grid.SelectedRows.Count == 0)
            {
                UiHelper.ShowWarning("Select a record first.");
                return;
            }

            if (!UiHelper.Confirm("Do you want to delete this service record?"))
                return;

            try
            {
                DataRow row = ((DataRowView)grid.SelectedRows[0].DataBoundItem).Row;
                string recordText = row["Customer"] + ", " + row["DeviceName"] + ", " + row["Status"]
                    + ", Fee " + Convert.ToDecimal(row["ServiceFee"]).ToString("0.00")
                    + ", " + row["FaultDescription"];
                DeleteService(selectedId, LimitText(recordText));
                UiHelper.ShowInfo("Service record deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            try
            {
                loading = true;
                LoadCustomers(0);
                grid.ClearSelection();
                if (grid.Rows.Count > 0)
                    grid.CurrentCell = null;
                ClearInputs();
                loading = false;
            }
            catch (Exception ex)
            {
                loading = false;
                UiHelper.ShowError(ex);
            }
        }

        private bool TryReadInputs()
        {
            deviceTextBox.Text = deviceTextBox.Text.Trim();
            serialTextBox.Text = serialTextBox.Text.Trim();
            faultTextBox.Text = faultTextBox.Text.Trim();

            if (SelectedComboId(customerCombo) == 0)
            {
                UiHelper.ShowWarning("Select a customer.");
                return false;
            }

            if (deviceTextBox.Text == "")
            {
                UiHelper.ShowWarning("Device name is required.");
                return false;
            }

            if (faultTextBox.Text == "")
            {
                UiHelper.ShowWarning("Fault description is required.");
                return false;
            }

            return true;
        }

        private SqlParameter[] CreateParameters(bool forInsert)
        {
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
            customerParameter.Value = SelectedComboId(customerCombo);
            SqlParameter deviceParameter = new SqlParameter("@DeviceName", SqlDbType.NVarChar, 100);
            deviceParameter.Value = deviceTextBox.Text;
            SqlParameter serialParameter = new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50);
            serialParameter.Value = serialTextBox.Text == "" ? (object)DBNull.Value : serialTextBox.Text;
            SqlParameter faultParameter = new SqlParameter("@FaultDescription", SqlDbType.NVarChar, 500);
            faultParameter.Value = faultTextBox.Text;
            SqlParameter warrantyParameter = new SqlParameter("@IsUnderWarranty", SqlDbType.Bit);
            warrantyParameter.Value = warrantyCheckBox.Checked;
            decimal fee = warrantyCheckBox.Checked ? 0 : feeUpDown.Value;
            SqlParameter feeParameter = DecimalParameter("@ServiceFee", fee);
            SqlParameter dateParameter = new SqlParameter("@ReceivedDate", SqlDbType.DateTime);
            dateParameter.Value = receivedDatePicker.Value;

            if (forInsert)
            {
                SqlParameter userParameter = new SqlParameter("@UserID", SqlDbType.Int);
                userParameter.Value = Session.UserID;
                return new SqlParameter[]
                {
                    customerParameter, userParameter, deviceParameter, serialParameter, faultParameter,
                    warrantyParameter, feeParameter, dateParameter
                };
            }

            SqlParameter statusParameter = new SqlParameter("@Status", SqlDbType.NVarChar, 20);
            statusParameter.Value = statusCombo.SelectedItem.ToString();
            return new SqlParameter[]
            {
                customerParameter, deviceParameter, serialParameter, faultParameter,
                warrantyParameter, statusParameter, feeParameter, dateParameter
            };
        }

        private void DeleteService(int serviceId, string recordText)
        {
            SqlParameter recordId = new SqlParameter("@RecordID", SqlDbType.Int);
            recordId.Value = serviceId;
            SqlParameter textParameter = new SqlParameter("@RecordText", SqlDbType.NVarChar, 500);
            textParameter.Value = recordText;
            SqlParameter userParameter = new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 30);
            userParameter.Value = Session.UserName;
            Db.Execute(
                "INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy) " +
                "VALUES (N'ServiceRecords', @RecordID, @RecordText, @DeletedBy)",
                recordId, textParameter, userParameter);

            SqlParameter serviceParameter = new SqlParameter("@ServiceID", SqlDbType.Int);
            serviceParameter.Value = serviceId;
            Db.Execute("DELETE FROM dbo.ServiceRecords WHERE ServiceID = @ServiceID", serviceParameter);
        }

        private void ClearInputs()
        {
            selectedId = 0;
            if (customerCombo.Items.Count > 0)
                customerCombo.SelectedIndex = 0;
            deviceTextBox.Clear();
            serialTextBox.Clear();
            faultTextBox.Clear();
            warrantyCheckBox.Checked = false;
            feeUpDown.Value = 0;
            feeUpDown.Enabled = true;
            statusCombo.SelectedIndex = 0;
            statusCombo.Enabled = false;
            receivedDatePicker.Value = DateTime.Now;
            deliveryTextBox.Text = "";
            employeeTextBox.Text = Session.FullName;
        }

        private int SelectedComboId(ComboBox box)
        {
            if (box.SelectedValue == null || box.SelectedValue == DBNull.Value)
                return 0;
            return Convert.ToInt32(box.SelectedValue);
        }

        private SqlParameter DecimalParameter(string name, decimal value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Decimal);
            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = value;
            return parameter;
        }

        private decimal Clamp(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
                return minimum;
            if (value > maximum)
                return maximum;
            return value;
        }

        private string LimitText(string text)
        {
            if (text.Length <= 500)
                return text;
            return text.Substring(0, 500);
        }
    }
}

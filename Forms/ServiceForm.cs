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

            int y = 16;
            customerCombo = UiHelper.AddList(leftPanel, "Customer", ref y);
            deviceTextBox = UiHelper.AddText(leftPanel, "Device name", 100, ref y);
            serialTextBox = UiHelper.AddText(leftPanel, "Serial no", 50, ref y);
            faultTextBox = UiHelper.AddText(leftPanel, "Fault description", 500, 60, ref y);
            warrantyCheckBox = UiHelper.AddCheck(leftPanel, "Under warranty", 16, y);
            y += 32;
            feeUpDown = UiHelper.AddNumber(leftPanel, "Fee", 0, 99999999.99m, 2, ref y);
            statusCombo = UiHelper.AddList(leftPanel, "Status", ref y, "Waiting", "In Progress", "Completed", "Delivered");

            addButton = UiHelper.AddButton(leftPanel, "Add", 16, y, AddButton_Click);
            updateButton = UiHelper.AddButton(leftPanel, "Update", 178, y, UpdateButton_Click);
            y += 44;
            deleteButton = UiHelper.AddButton(leftPanel, "Delete", 16, y, DeleteButton_Click);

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
                "JOIN dbo.Customers c ON c.CustomerID = s.CustomerID " +
                "ORDER BY s.ReceivedDate DESC");

            UiHelper.FillGrid(grid, table, "ServiceID", "CustomerID", "SerialNo", "FaultDescription", "IsUnderWarranty");
            selectedId = 0;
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
            statusCombo.SelectedItem = row["Status"].ToString();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Allow("Insert"))
                return;

            try
            {
                SqlParameter userParameter = new SqlParameter("@UserID", SqlDbType.Int);
                userParameter.Value = Session.UserID;
                SqlParameter[] values = CreateParameters();
                SqlParameter[] allParameters = new SqlParameter[values.Length + 1];
                allParameters[0] = userParameter;
                for (int i = 0; i < values.Length; i++)
                    allParameters[i + 1] = values[i];

                Db.Execute(
                    "INSERT INTO dbo.ServiceRecords (UserID, CustomerID, DeviceName, SerialNo, FaultDescription, " +
                    "IsUnderWarranty, ServiceFee) " +
                    "VALUES (@UserID, @CustomerID, @DeviceName, @SerialNo, @FaultDescription, " +
                    "@IsUnderWarranty, @ServiceFee)",
                    allParameters);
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
            if (!UiHelper.Allow("Update") || !UiHelper.NeedRow(selectedId))
                return;

            try
            {
                SqlParameter[] values = CreateParameters();
                SqlParameter statusParameter = new SqlParameter("@Status", SqlDbType.NVarChar, 20);
                statusParameter.Value = statusCombo.SelectedItem.ToString();
                SqlParameter idParameter = new SqlParameter("@ServiceID", SqlDbType.Int);
                idParameter.Value = selectedId;
                SqlParameter[] allParameters = new SqlParameter[values.Length + 2];
                for (int i = 0; i < values.Length; i++)
                    allParameters[i] = values[i];
                allParameters[values.Length] = statusParameter;
                allParameters[values.Length + 1] = idParameter;

                Db.Execute(
                    "UPDATE dbo.ServiceRecords SET CustomerID = @CustomerID, DeviceName = @DeviceName, " +
                    "SerialNo = @SerialNo, FaultDescription = @FaultDescription, IsUnderWarranty = @IsUnderWarranty, " +
                    "ServiceFee = @ServiceFee, Status = @Status WHERE ServiceID = @ServiceID",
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
            if (!UiHelper.Allow("Delete") || !UiHelper.NeedRow(selectedId))
                return;

            try
            {
                DataRow row = ((DataRowView)grid.SelectedRows[0].DataBoundItem).Row;
                string recordText = row["Customer"] + ", " + row["DeviceName"] + ", " + row["Status"];

                SqlParameter recordId = new SqlParameter("@RecordID", SqlDbType.Int);
                recordId.Value = selectedId;
                SqlParameter textParameter = new SqlParameter("@RecordText", SqlDbType.NVarChar, 500);
                textParameter.Value = recordText;
                SqlParameter userParameter = new SqlParameter("@DeletedBy", SqlDbType.NVarChar, 30);
                userParameter.Value = Session.UserName;
                Db.Execute(
                    "INSERT INTO dbo.DeletedRecords (TableName, RecordID, RecordText, DeletedBy) " +
                    "VALUES (N'ServiceRecords', @RecordID, @RecordText, @DeletedBy)",
                    recordId, textParameter, userParameter);

                SqlParameter serviceParameter = new SqlParameter("@ServiceID", SqlDbType.Int);
                serviceParameter.Value = selectedId;
                Db.Execute("DELETE FROM dbo.ServiceRecords WHERE ServiceID = @ServiceID", serviceParameter);
                UiHelper.ShowInfo("Service record deleted.");
                LoadGrid();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private SqlParameter[] CreateParameters()
        {
            SqlParameter customerParameter = new SqlParameter("@CustomerID", SqlDbType.Int);
            customerParameter.Value = Convert.ToInt32(customerCombo.SelectedValue);
            SqlParameter deviceParameter = new SqlParameter("@DeviceName", SqlDbType.NVarChar, 100);
            deviceParameter.Value = deviceTextBox.Text.Trim();
            SqlParameter serialParameter = new SqlParameter("@SerialNo", SqlDbType.NVarChar, 50);
            serialParameter.Value = serialTextBox.Text.Trim() == "" ? (object)DBNull.Value : serialTextBox.Text.Trim();
            SqlParameter faultParameter = new SqlParameter("@FaultDescription", SqlDbType.NVarChar, 500);
            faultParameter.Value = faultTextBox.Text.Trim();
            SqlParameter warrantyParameter = new SqlParameter("@IsUnderWarranty", SqlDbType.Bit);
            warrantyParameter.Value = warrantyCheckBox.Checked;
            SqlParameter feeParameter = new SqlParameter("@ServiceFee", SqlDbType.Decimal);
            feeParameter.Precision = 10;
            feeParameter.Scale = 2;
            feeParameter.Value = warrantyCheckBox.Checked ? 0 : feeUpDown.Value;
            return new SqlParameter[]
            {
                customerParameter, deviceParameter, serialParameter, faultParameter,
                warrantyParameter, feeParameter
            };
        }
    }
}

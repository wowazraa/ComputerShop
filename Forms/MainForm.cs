using System;
using System.Drawing;
using System.Windows.Forms;
using ComputerShop.Helpers;

namespace ComputerShop.Forms
{
    public class MainForm : Form
    {
        private Label fullNameLabel;
        private Button customersButton;
        private Button productsButton;
        private Button salesButton;
        private Button serviceButton;
        private Button reportsButton;
        private Button deletedButton;
        private Button dataButton;
        private Button usersButton;
        private Button backupButton;

        public MainForm()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UiHelper.StyleForm(this, "Main Menu", 780, 520);

            fullNameLabel = new Label();
            fullNameLabel.Dock = DockStyle.Top;
            fullNameLabel.Height = 40;
            fullNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            fullNameLabel.Padding = new Padding(16, 0, 0, 0);
            fullNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            fullNameLabel.BackColor = UiHelper.PageBack;
            fullNameLabel.Text = Session.FullName;

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.BackColor = UiHelper.PageBack;
            table.ColumnCount = 3;
            table.RowCount = 3;
            table.Padding = new Padding(16);
            for (int i = 0; i < 3; i++)
            {
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            }

            customersButton = MakeMenuButton("Customers", 0, 0, table, CustomersButton_Click);
            productsButton = MakeMenuButton("Products", 1, 0, table, ProductsButton_Click);
            salesButton = MakeMenuButton("Sales", 2, 0, table, SalesButton_Click);
            serviceButton = MakeMenuButton("Service", 0, 1, table, ServiceButton_Click);
            reportsButton = MakeMenuButton("Reports", 1, 1, table, ReportsButton_Click);
            deletedButton = MakeMenuButton("Deleted Records", 2, 1, table, DeletedButton_Click);
            dataButton = MakeMenuButton("Data Transfer", 0, 2, table, DataButton_Click);
            usersButton = MakeMenuButton("Users", 1, 2, table, UsersButton_Click);
            backupButton = MakeMenuButton("Backup", 2, 2, table, BackupButton_Click);

            Panel bottomPanel = new Panel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 64;
            bottomPanel.BackColor = UiHelper.PageBack;

            Button logOutButton = UiHelper.CreateButton("Log Out");
            logOutButton.Location = new Point(24, 14);
            logOutButton.Click += LogOutButton_Click;
            bottomPanel.Controls.Add(logOutButton);

            this.Controls.Add(table);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(fullNameLabel);
            this.Controls.Add(UiHelper.CreateTitleBar("Main Menu"));
            this.Load += MainForm_Load;
        }

        private Button MakeMenuButton(string text, int column, int row, TableLayoutPanel table, EventHandler click)
        {
            Button button = UiHelper.CreateButton(text);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(8);
            button.Click += click;
            table.Controls.Add(button, column, row);
            return button;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                Session.LoadPermissions();
                fullNameLabel.Text = Session.FullName;
                ApplyPermissions();
            }
            catch (Exception ex)
            {
                UiHelper.ShowError(ex);
            }
        }

        private void ApplyPermissions()
        {
            customersButton.Enabled = Session.Can("Read");
            productsButton.Enabled = Session.Can("Read");
            salesButton.Enabled = Session.Can("Read");
            serviceButton.Enabled = Session.Can("Read");
            reportsButton.Enabled = Session.Can("Read");
            deletedButton.Enabled = Session.Can("Delete");
            dataButton.Enabled = Session.Can("Read");
            usersButton.Enabled = Session.IsAdmin;
            backupButton.Enabled = Session.IsAdmin;
        }

        private void CustomersButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (CustomersForm form = new CustomersForm())
            {
                form.ShowDialog(this);
            }
        }

        private void ProductsButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (ProductsForm form = new ProductsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void SalesButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (SalesForm form = new SalesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void ServiceButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (ServiceForm form = new ServiceForm())
            {
                form.ShowDialog(this);
            }
        }

        private void ReportsButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (ReportsForm form = new ReportsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void DeletedButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Delete"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (DeletedRecordsForm form = new DeletedRecordsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void DataButton_Click(object sender, EventArgs e)
        {
            if (!Session.Can("Read"))
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            UiHelper.ShowInfo("This screen will be added in a later stage.");
        }

        private void UsersButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            using (UsersForm form = new UsersForm())
            {
                form.ShowDialog(this);
            }
        }

        private void BackupButton_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                UiHelper.ShowWarning("You do not have permission for this module.");
                return;
            }

            UiHelper.ShowInfo("This screen will be added in a later stage.");
        }

        private void LogOutButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
        }
    }
}

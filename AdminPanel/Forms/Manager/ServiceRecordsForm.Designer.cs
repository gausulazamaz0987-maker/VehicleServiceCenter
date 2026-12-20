namespace VehicleServiceCenter.Forms.Manager
{
    partial class ServiceRecordsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnManageServices;
        private System.Windows.Forms.Button btnManagePayments;
        private System.Windows.Forms.Button btnServiceRecords;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;

        private System.Windows.Forms.GroupBox grpSearchRecords;
        private System.Windows.Forms.Label lblBookingID;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblVehicleNumber;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtBookingID;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtVehicleNumber;
        private System.Windows.Forms.ComboBox cmbStatus;

        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvServiceRecords;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnServiceRecords = new System.Windows.Forms.Button();
            this.btnManagePayments = new System.Windows.Forms.Button();
            this.btnManageServices = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.grpSearchRecords = new System.Windows.Forms.GroupBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtVehicleNumber = new System.Windows.Forms.TextBox();
            this.lblVehicleNumber = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtBookingID = new System.Windows.Forms.TextBox();
            this.lblBookingID = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvServiceRecords = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.grpSearchRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServiceRecords)).BeginInit();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnServiceRecords);
            this.pnlSidebar.Controls.Add(this.btnManagePayments);
            this.pnlSidebar.Controls.Add(this.btnManageServices);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblPanelTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(205, 561);
            this.pnlSidebar.TabIndex = 0;

            this.lblPanelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPanelTitle.ForeColor = System.Drawing.Color.White;
            this.lblPanelTitle.Location = new System.Drawing.Point(10, 22);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(185, 30);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Manager Panel";
            this.lblPanelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(205, 42);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);

            this.btnManageServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnManageServices.FlatAppearance.BorderSize = 0;
            this.btnManageServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageServices.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageServices.ForeColor = System.Drawing.Color.White;
            this.btnManageServices.Location = new System.Drawing.Point(0, 146);
            this.btnManageServices.Name = "btnManageServices";
            this.btnManageServices.Size = new System.Drawing.Size(205, 42);
            this.btnManageServices.TabIndex = 2;
            this.btnManageServices.Text = "   Manage Services";
            this.btnManageServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageServices.UseVisualStyleBackColor = false;
            this.btnManageServices.Click += new System.EventHandler(this.btnManageServices_Click);

            this.btnManagePayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnManagePayments.FlatAppearance.BorderSize = 0;
            this.btnManagePayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManagePayments.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManagePayments.ForeColor = System.Drawing.Color.White;
            this.btnManagePayments.Location = new System.Drawing.Point(0, 192);
            this.btnManagePayments.Name = "btnManagePayments";
            this.btnManagePayments.Size = new System.Drawing.Size(205, 42);
            this.btnManagePayments.TabIndex = 3;
            this.btnManagePayments.Text = "   Manage Payments";
            this.btnManagePayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManagePayments.UseVisualStyleBackColor = false;
            this.btnManagePayments.Click += new System.EventHandler(this.btnManagePayments_Click);

            this.btnServiceRecords.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnServiceRecords.FlatAppearance.BorderSize = 0;
            this.btnServiceRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnServiceRecords.ForeColor = System.Drawing.Color.White;
            this.btnServiceRecords.Location = new System.Drawing.Point(0, 238);
            this.btnServiceRecords.Name = "btnServiceRecords";
            this.btnServiceRecords.Size = new System.Drawing.Size(205, 42);
            this.btnServiceRecords.TabIndex = 4;
            this.btnServiceRecords.Text = "   Service Records";
            this.btnServiceRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServiceRecords.UseVisualStyleBackColor = false;

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(15, 505);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(175, 36);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.pnlTopbar.BackColor = System.Drawing.Color.White;
            this.pnlTopbar.Controls.Add(this.lblUser);
            this.pnlTopbar.Controls.Add(this.lblPageTitle);
            this.pnlTopbar.Location = new System.Drawing.Point(205, 0);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(739, 50);
            this.pnlTopbar.TabIndex = 1;

            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPageTitle.Location = new System.Drawing.Point(18, 10);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(260, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Service Records";

            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblUser.Location = new System.Drawing.Point(450, 14);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(270, 22);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Logged in: Manager (Manager)";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.grpSearchRecords.BackColor = System.Drawing.Color.White;
            this.grpSearchRecords.Controls.Add(this.cmbStatus);
            this.grpSearchRecords.Controls.Add(this.lblStatus);
            this.grpSearchRecords.Controls.Add(this.txtVehicleNumber);
            this.grpSearchRecords.Controls.Add(this.lblVehicleNumber);
            this.grpSearchRecords.Controls.Add(this.txtCustomerName);
            this.grpSearchRecords.Controls.Add(this.lblCustomerName);
            this.grpSearchRecords.Controls.Add(this.txtBookingID);
            this.grpSearchRecords.Controls.Add(this.lblBookingID);
            this.grpSearchRecords.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSearchRecords.Location = new System.Drawing.Point(223, 64);
            this.grpSearchRecords.Name = "grpSearchRecords";
            this.grpSearchRecords.Size = new System.Drawing.Size(706, 110);
            this.grpSearchRecords.TabIndex = 2;
            this.grpSearchRecords.TabStop = false;
            this.grpSearchRecords.Text = "Search Service Records";

            this.lblBookingID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBookingID.Location = new System.Drawing.Point(16, 31);
            this.lblBookingID.Name = "lblBookingID";
            this.lblBookingID.Size = new System.Drawing.Size(110, 22);
            this.lblBookingID.TabIndex = 0;
            this.lblBookingID.Text = "Booking ID:";

            this.txtBookingID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBookingID.Location = new System.Drawing.Point(130, 28);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(200, 26);
            this.txtBookingID.TabIndex = 1;

            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustomerName.Location = new System.Drawing.Point(355, 31);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(115, 22);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Customer Name:";

            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustomerName.Location = new System.Drawing.Point(475, 28);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(205, 26);
            this.txtCustomerName.TabIndex = 3;

            this.lblVehicleNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVehicleNumber.Location = new System.Drawing.Point(16, 69);
            this.lblVehicleNumber.Name = "lblVehicleNumber";
            this.lblVehicleNumber.Size = new System.Drawing.Size(110, 22);
            this.lblVehicleNumber.TabIndex = 4;
            this.lblVehicleNumber.Text = "Vehicle Number:";

            this.txtVehicleNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVehicleNumber.Location = new System.Drawing.Point(130, 66);
            this.txtVehicleNumber.Name = "txtVehicleNumber";
            this.txtVehicleNumber.Size = new System.Drawing.Size(200, 26);
            this.txtVehicleNumber.TabIndex = 5;

            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.Location = new System.Drawing.Point(355, 69);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(115, 22);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Service Status:";

            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "All",
            "Pending",
            "In Progress",
            "Completed"});
            this.cmbStatus.Location = new System.Drawing.Point(475, 66);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(205, 26);
            this.cmbStatus.TabIndex = 7;

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(223, 188);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(321, 188);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(419, 188);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.dgvServiceRecords.AllowUserToAddRows = false;
            this.dgvServiceRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServiceRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvServiceRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServiceRecords.Location = new System.Drawing.Point(223, 234);
            this.dgvServiceRecords.MultiSelect = false;
            this.dgvServiceRecords.Name = "dgvServiceRecords";
            this.dgvServiceRecords.ReadOnly = true;
            this.dgvServiceRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServiceRecords.Size = new System.Drawing.Size(706, 309);
            this.dgvServiceRecords.TabIndex = 6;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.dgvServiceRecords);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.grpSearchRecords);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ServiceRecordsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Service Records - Vehicle Service Center";
            this.Load += new System.EventHandler(this.ServiceRecordsForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.grpSearchRecords.ResumeLayout(false);
            this.grpSearchRecords.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServiceRecords)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

namespace VehicleServiceCenter.Forms.Receptionist
{
    partial class ReceptionistDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomerRegistration;
        private System.Windows.Forms.Button btnVehicleRegistration;
        private System.Windows.Forms.Button btnServiceBooking;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblPageTitle;

        private System.Windows.Forms.Panel pnlCardCustomers;
        private System.Windows.Forms.Label lblCustTitle;
        private System.Windows.Forms.Label lblCustCount;

        private System.Windows.Forms.Panel pnlCardVehicles;
        private System.Windows.Forms.Label lblVehTitle;
        private System.Windows.Forms.Label lblVehCount;

        private System.Windows.Forms.Panel pnlCardToday;
        private System.Windows.Forms.Label lblTodayTitle;
        private System.Windows.Forms.Label lblTodayCount;

        private System.Windows.Forms.Panel pnlCardPending;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Label lblPendingCount;

        private System.Windows.Forms.GroupBox grpRecentBookings;
        private System.Windows.Forms.DataGridView dgvRecentBookings;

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
            this.btnServiceBooking = new System.Windows.Forms.Button();
            this.btnVehicleRegistration = new System.Windows.Forms.Button();
            this.btnCustomerRegistration = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlCardCustomers = new System.Windows.Forms.Panel();
            this.lblCustCount = new System.Windows.Forms.Label();
            this.lblCustTitle = new System.Windows.Forms.Label();
            this.pnlCardVehicles = new System.Windows.Forms.Panel();
            this.lblVehCount = new System.Windows.Forms.Label();
            this.lblVehTitle = new System.Windows.Forms.Label();
            this.pnlCardToday = new System.Windows.Forms.Panel();
            this.lblTodayCount = new System.Windows.Forms.Label();
            this.lblTodayTitle = new System.Windows.Forms.Label();
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.grpRecentBookings = new System.Windows.Forms.GroupBox();
            this.dgvRecentBookings = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.pnlCardCustomers.SuspendLayout();
            this.pnlCardVehicles.SuspendLayout();
            this.pnlCardToday.SuspendLayout();
            this.pnlCardPending.SuspendLayout();
            this.grpRecentBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentBookings)).BeginInit();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnServiceBooking);
            this.pnlSidebar.Controls.Add(this.btnVehicleRegistration);
            this.pnlSidebar.Controls.Add(this.btnCustomerRegistration);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblPanelTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(205, 561);
            this.pnlSidebar.TabIndex = 0;

            this.lblPanelTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPanelTitle.ForeColor = System.Drawing.Color.White;
            this.lblPanelTitle.Location = new System.Drawing.Point(5, 22);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(195, 30);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Receptionist Panel";
            this.lblPanelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(205, 42);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;

            this.btnCustomerRegistration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnCustomerRegistration.FlatAppearance.BorderSize = 0;
            this.btnCustomerRegistration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomerRegistration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomerRegistration.ForeColor = System.Drawing.Color.White;
            this.btnCustomerRegistration.Location = new System.Drawing.Point(0, 146);
            this.btnCustomerRegistration.Name = "btnCustomerRegistration";
            this.btnCustomerRegistration.Size = new System.Drawing.Size(205, 42);
            this.btnCustomerRegistration.TabIndex = 2;
            this.btnCustomerRegistration.Text = "   Customer Registration";
            this.btnCustomerRegistration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomerRegistration.UseVisualStyleBackColor = false;
            this.btnCustomerRegistration.Click += new System.EventHandler(this.btnCustomerRegistration_Click);

            this.btnVehicleRegistration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnVehicleRegistration.FlatAppearance.BorderSize = 0;
            this.btnVehicleRegistration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVehicleRegistration.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnVehicleRegistration.ForeColor = System.Drawing.Color.White;
            this.btnVehicleRegistration.Location = new System.Drawing.Point(0, 192);
            this.btnVehicleRegistration.Name = "btnVehicleRegistration";
            this.btnVehicleRegistration.Size = new System.Drawing.Size(205, 42);
            this.btnVehicleRegistration.TabIndex = 3;
            this.btnVehicleRegistration.Text = "   Vehicle Registration";
            this.btnVehicleRegistration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVehicleRegistration.UseVisualStyleBackColor = false;
            this.btnVehicleRegistration.Click += new System.EventHandler(this.btnVehicleRegistration_Click);

            this.btnServiceBooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnServiceBooking.FlatAppearance.BorderSize = 0;
            this.btnServiceBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceBooking.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnServiceBooking.ForeColor = System.Drawing.Color.White;
            this.btnServiceBooking.Location = new System.Drawing.Point(0, 238);
            this.btnServiceBooking.Name = "btnServiceBooking";
            this.btnServiceBooking.Size = new System.Drawing.Size(205, 42);
            this.btnServiceBooking.TabIndex = 4;
            this.btnServiceBooking.Text = "   Service Booking";
            this.btnServiceBooking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServiceBooking.UseVisualStyleBackColor = false;
            this.btnServiceBooking.Click += new System.EventHandler(this.btnServiceBooking_Click);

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
            this.pnlTopbar.Controls.Add(this.lblPageTitle);
            this.pnlTopbar.Location = new System.Drawing.Point(205, 0);
            this.pnlTopbar.Name = "pnlTopbar";
            this.pnlTopbar.Size = new System.Drawing.Size(739, 50);
            this.pnlTopbar.TabIndex = 1;

            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPageTitle.Location = new System.Drawing.Point(18, 10);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(320, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Receptionist Dashboard";

            this.pnlCardCustomers.BackColor = System.Drawing.Color.White;
            this.pnlCardCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCustomers.Controls.Add(this.lblCustCount);
            this.pnlCardCustomers.Controls.Add(this.lblCustTitle);
            this.pnlCardCustomers.Location = new System.Drawing.Point(223, 68);
            this.pnlCardCustomers.Name = "pnlCardCustomers";
            this.pnlCardCustomers.Size = new System.Drawing.Size(168, 105);
            this.pnlCardCustomers.TabIndex = 2;

            this.lblCustTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblCustTitle.Location = new System.Drawing.Point(5, 16);
            this.lblCustTitle.Name = "lblCustTitle";
            this.lblCustTitle.Size = new System.Drawing.Size(156, 24);
            this.lblCustTitle.TabIndex = 0;
            this.lblCustTitle.Text = "Total Customers";
            this.lblCustTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCustCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCustCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCustCount.Location = new System.Drawing.Point(5, 45);
            this.lblCustCount.Name = "lblCustCount";
            this.lblCustCount.Size = new System.Drawing.Size(156, 42);
            this.lblCustCount.TabIndex = 1;
            this.lblCustCount.Text = "0";
            this.lblCustCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardVehicles.BackColor = System.Drawing.Color.White;
            this.pnlCardVehicles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardVehicles.Controls.Add(this.lblVehCount);
            this.pnlCardVehicles.Controls.Add(this.lblVehTitle);
            this.pnlCardVehicles.Location = new System.Drawing.Point(403, 68);
            this.pnlCardVehicles.Name = "pnlCardVehicles";
            this.pnlCardVehicles.Size = new System.Drawing.Size(168, 105);
            this.pnlCardVehicles.TabIndex = 3;

            this.lblVehTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblVehTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblVehTitle.Location = new System.Drawing.Point(5, 16);
            this.lblVehTitle.Name = "lblVehTitle";
            this.lblVehTitle.Size = new System.Drawing.Size(156, 24);
            this.lblVehTitle.TabIndex = 0;
            this.lblVehTitle.Text = "Registered Vehicles";
            this.lblVehTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblVehCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblVehCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblVehCount.Location = new System.Drawing.Point(5, 45);
            this.lblVehCount.Name = "lblVehCount";
            this.lblVehCount.Size = new System.Drawing.Size(156, 42);
            this.lblVehCount.TabIndex = 1;
            this.lblVehCount.Text = "0";
            this.lblVehCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardToday.BackColor = System.Drawing.Color.White;
            this.pnlCardToday.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardToday.Controls.Add(this.lblTodayCount);
            this.pnlCardToday.Controls.Add(this.lblTodayTitle);
            this.pnlCardToday.Location = new System.Drawing.Point(583, 68);
            this.pnlCardToday.Name = "pnlCardToday";
            this.pnlCardToday.Size = new System.Drawing.Size(168, 105);
            this.pnlCardToday.TabIndex = 4;

            this.lblTodayTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTodayTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblTodayTitle.Location = new System.Drawing.Point(5, 16);
            this.lblTodayTitle.Name = "lblTodayTitle";
            this.lblTodayTitle.Size = new System.Drawing.Size(156, 24);
            this.lblTodayTitle.TabIndex = 0;
            this.lblTodayTitle.Text = "Today's Bookings";
            this.lblTodayTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTodayCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTodayCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTodayCount.Location = new System.Drawing.Point(5, 45);
            this.lblTodayCount.Name = "lblTodayCount";
            this.lblTodayCount.Size = new System.Drawing.Size(156, 42);
            this.lblTodayCount.TabIndex = 1;
            this.lblTodayCount.Text = "0";
            this.lblTodayCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardPending.BackColor = System.Drawing.Color.White;
            this.pnlCardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardPending.Controls.Add(this.lblPendingCount);
            this.pnlCardPending.Controls.Add(this.lblPendingTitle);
            this.pnlCardPending.Location = new System.Drawing.Point(763, 68);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Size = new System.Drawing.Size(168, 105);
            this.pnlCardPending.TabIndex = 5;

            this.lblPendingTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblPendingTitle.Location = new System.Drawing.Point(5, 16);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(156, 24);
            this.lblPendingTitle.TabIndex = 0;
            this.lblPendingTitle.Text = "Pending Bookings";
            this.lblPendingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblPendingCount.Location = new System.Drawing.Point(5, 45);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(156, 42);
            this.lblPendingCount.TabIndex = 1;
            this.lblPendingCount.Text = "0";
            this.lblPendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.grpRecentBookings.BackColor = System.Drawing.Color.White;
            this.grpRecentBookings.Controls.Add(this.dgvRecentBookings);
            this.grpRecentBookings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecentBookings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpRecentBookings.Location = new System.Drawing.Point(223, 192);
            this.grpRecentBookings.Name = "grpRecentBookings";
            this.grpRecentBookings.Size = new System.Drawing.Size(708, 348);
            this.grpRecentBookings.TabIndex = 6;
            this.grpRecentBookings.TabStop = false;
            this.grpRecentBookings.Text = "Recent Service Bookings";

            this.dgvRecentBookings.AllowUserToAddRows = false;
            this.dgvRecentBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentBookings.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentBookings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRecentBookings.Location = new System.Drawing.Point(14, 28);
            this.dgvRecentBookings.MultiSelect = false;
            this.dgvRecentBookings.Name = "dgvRecentBookings";
            this.dgvRecentBookings.ReadOnly = true;
            this.dgvRecentBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentBookings.Size = new System.Drawing.Size(680, 306);
            this.dgvRecentBookings.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.grpRecentBookings);
            this.Controls.Add(this.pnlCardPending);
            this.Controls.Add(this.pnlCardToday);
            this.Controls.Add(this.pnlCardVehicles);
            this.Controls.Add(this.pnlCardCustomers);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ReceptionistDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Receptionist Dashboard - Vehicle Service Center";
            this.Load += new System.EventHandler(this.ReceptionistDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.pnlCardCustomers.ResumeLayout(false);
            this.pnlCardVehicles.ResumeLayout(false);
            this.pnlCardToday.ResumeLayout(false);
            this.pnlCardPending.ResumeLayout(false);
            this.grpRecentBookings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentBookings)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

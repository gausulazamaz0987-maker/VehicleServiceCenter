namespace VehicleServiceCenter.Forms.Manager
{
    partial class ManagerDashboardForm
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

        private System.Windows.Forms.Panel pnlCardPending;
        private System.Windows.Forms.Label lblPendingTitle;
        private System.Windows.Forms.Label lblPendingCount;

        private System.Windows.Forms.Panel pnlCardCompleted;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Label lblCompletedCount;

        private System.Windows.Forms.Panel pnlCardPayments;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private System.Windows.Forms.Label lblPaymentsCount;

        private System.Windows.Forms.Panel pnlCardMechanics;
        private System.Windows.Forms.Label lblMechanicsTitle;
        private System.Windows.Forms.Label lblMechanicsCount;

        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblRevTitle;
        private System.Windows.Forms.Label lblRevenueAmount;

        private System.Windows.Forms.GroupBox grpRecentServices;
        private System.Windows.Forms.DataGridView dgvRecentServices;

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
            this.pnlCardPending = new System.Windows.Forms.Panel();
            this.lblPendingCount = new System.Windows.Forms.Label();
            this.lblPendingTitle = new System.Windows.Forms.Label();
            this.pnlCardCompleted = new System.Windows.Forms.Panel();
            this.lblCompletedCount = new System.Windows.Forms.Label();
            this.lblCompletedTitle = new System.Windows.Forms.Label();
            this.pnlCardPayments = new System.Windows.Forms.Panel();
            this.lblPaymentsCount = new System.Windows.Forms.Label();
            this.lblPaymentsTitle = new System.Windows.Forms.Label();
            this.pnlCardMechanics = new System.Windows.Forms.Panel();
            this.lblMechanicsCount = new System.Windows.Forms.Label();
            this.lblMechanicsTitle = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueAmount = new System.Windows.Forms.Label();
            this.lblRevTitle = new System.Windows.Forms.Label();
            this.grpRecentServices = new System.Windows.Forms.GroupBox();
            this.dgvRecentServices = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.pnlCardPending.SuspendLayout();
            this.pnlCardCompleted.SuspendLayout();
            this.pnlCardPayments.SuspendLayout();
            this.pnlCardMechanics.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.grpRecentServices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentServices)).BeginInit();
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

            this.btnServiceRecords.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnServiceRecords.FlatAppearance.BorderSize = 0;
            this.btnServiceRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceRecords.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnServiceRecords.ForeColor = System.Drawing.Color.White;
            this.btnServiceRecords.Location = new System.Drawing.Point(0, 238);
            this.btnServiceRecords.Name = "btnServiceRecords";
            this.btnServiceRecords.Size = new System.Drawing.Size(205, 42);
            this.btnServiceRecords.TabIndex = 4;
            this.btnServiceRecords.Text = "   Service Records";
            this.btnServiceRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServiceRecords.UseVisualStyleBackColor = false;
            this.btnServiceRecords.Click += new System.EventHandler(this.btnServiceRecords_Click);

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
            this.lblPageTitle.Size = new System.Drawing.Size(280, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Manager Dashboard";

            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblUser.Location = new System.Drawing.Point(450, 14);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(270, 22);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Logged in: Manager (Manager)";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlCardPending.BackColor = System.Drawing.Color.White;
            this.pnlCardPending.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardPending.Controls.Add(this.lblPendingCount);
            this.pnlCardPending.Controls.Add(this.lblPendingTitle);
            this.pnlCardPending.Location = new System.Drawing.Point(223, 68);
            this.pnlCardPending.Name = "pnlCardPending";
            this.pnlCardPending.Size = new System.Drawing.Size(168, 105);
            this.pnlCardPending.TabIndex = 2;

            this.lblPendingTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPendingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblPendingTitle.Location = new System.Drawing.Point(5, 16);
            this.lblPendingTitle.Name = "lblPendingTitle";
            this.lblPendingTitle.Size = new System.Drawing.Size(156, 24);
            this.lblPendingTitle.TabIndex = 0;
            this.lblPendingTitle.Text = "Pending Services";
            this.lblPendingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblPendingCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.lblPendingCount.Location = new System.Drawing.Point(5, 45);
            this.lblPendingCount.Name = "lblPendingCount";
            this.lblPendingCount.Size = new System.Drawing.Size(156, 42);
            this.lblPendingCount.TabIndex = 1;
            this.lblPendingCount.Text = "0";
            this.lblPendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardCompleted.BackColor = System.Drawing.Color.White;
            this.pnlCardCompleted.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCompleted.Controls.Add(this.lblCompletedCount);
            this.pnlCardCompleted.Controls.Add(this.lblCompletedTitle);
            this.pnlCardCompleted.Location = new System.Drawing.Point(403, 68);
            this.pnlCardCompleted.Name = "pnlCardCompleted";
            this.pnlCardCompleted.Size = new System.Drawing.Size(168, 105);
            this.pnlCardCompleted.TabIndex = 3;

            this.lblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblCompletedTitle.Location = new System.Drawing.Point(5, 16);
            this.lblCompletedTitle.Name = "lblCompletedTitle";
            this.lblCompletedTitle.Size = new System.Drawing.Size(156, 24);
            this.lblCompletedTitle.TabIndex = 0;
            this.lblCompletedTitle.Text = "Completed Services";
            this.lblCompletedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCompletedCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblCompletedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblCompletedCount.Location = new System.Drawing.Point(5, 45);
            this.lblCompletedCount.Name = "lblCompletedCount";
            this.lblCompletedCount.Size = new System.Drawing.Size(156, 42);
            this.lblCompletedCount.TabIndex = 1;
            this.lblCompletedCount.Text = "0";
            this.lblCompletedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardPayments.BackColor = System.Drawing.Color.White;
            this.pnlCardPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardPayments.Controls.Add(this.lblPaymentsCount);
            this.pnlCardPayments.Controls.Add(this.lblPaymentsTitle);
            this.pnlCardPayments.Location = new System.Drawing.Point(583, 68);
            this.pnlCardPayments.Name = "pnlCardPayments";
            this.pnlCardPayments.Size = new System.Drawing.Size(168, 105);
            this.pnlCardPayments.TabIndex = 4;

            this.lblPaymentsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblPaymentsTitle.Location = new System.Drawing.Point(5, 16);
            this.lblPaymentsTitle.Name = "lblPaymentsTitle";
            this.lblPaymentsTitle.Size = new System.Drawing.Size(156, 24);
            this.lblPaymentsTitle.TabIndex = 0;
            this.lblPaymentsTitle.Text = "Total Payments";
            this.lblPaymentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblPaymentsCount.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPaymentsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblPaymentsCount.Location = new System.Drawing.Point(5, 45);
            this.lblPaymentsCount.Name = "lblPaymentsCount";
            this.lblPaymentsCount.Size = new System.Drawing.Size(156, 42);
            this.lblPaymentsCount.TabIndex = 1;
            this.lblPaymentsCount.Text = "$0.00";
            this.lblPaymentsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCardMechanics.BackColor = System.Drawing.Color.White;
            this.pnlCardMechanics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardMechanics.Controls.Add(this.lblMechanicsCount);
            this.pnlCardMechanics.Controls.Add(this.lblMechanicsTitle);
            this.pnlCardMechanics.Location = new System.Drawing.Point(763, 68);
            this.pnlCardMechanics.Name = "pnlCardMechanics";
            this.pnlCardMechanics.Size = new System.Drawing.Size(168, 105);
            this.pnlCardMechanics.TabIndex = 5;

            this.lblMechanicsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMechanicsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblMechanicsTitle.Location = new System.Drawing.Point(5, 16);
            this.lblMechanicsTitle.Name = "lblMechanicsTitle";
            this.lblMechanicsTitle.Size = new System.Drawing.Size(156, 24);
            this.lblMechanicsTitle.TabIndex = 0;
            this.lblMechanicsTitle.Text = "Mechanics Available";
            this.lblMechanicsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblMechanicsCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMechanicsCount.ForeColor = System.Drawing.Color.Teal;
            this.lblMechanicsCount.Location = new System.Drawing.Point(5, 45);
            this.lblMechanicsCount.Name = "lblMechanicsCount";
            this.lblMechanicsCount.Size = new System.Drawing.Size(156, 42);
            this.lblMechanicsCount.TabIndex = 1;
            this.lblMechanicsCount.Text = "0";
            this.lblMechanicsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlRevenue.BackColor = System.Drawing.Color.White;
            this.pnlRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRevenue.Controls.Add(this.lblRevenueAmount);
            this.pnlRevenue.Controls.Add(this.lblRevTitle);
            this.pnlRevenue.Location = new System.Drawing.Point(223, 192);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.Size = new System.Drawing.Size(245, 348);
            this.pnlRevenue.TabIndex = 6;

            this.lblRevTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblRevTitle.Location = new System.Drawing.Point(10, 115);
            this.lblRevTitle.Name = "lblRevTitle";
            this.lblRevTitle.Size = new System.Drawing.Size(223, 30);
            this.lblRevTitle.TabIndex = 0;
            this.lblRevTitle.Text = "Total Revenue";
            this.lblRevTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblRevenueAmount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblRevenueAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblRevenueAmount.Location = new System.Drawing.Point(10, 155);
            this.lblRevenueAmount.Name = "lblRevenueAmount";
            this.lblRevenueAmount.Size = new System.Drawing.Size(223, 45);
            this.lblRevenueAmount.TabIndex = 1;
            this.lblRevenueAmount.Text = "$0.00";
            this.lblRevenueAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.grpRecentServices.BackColor = System.Drawing.Color.White;
            this.grpRecentServices.Controls.Add(this.dgvRecentServices);
            this.grpRecentServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecentServices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.grpRecentServices.Location = new System.Drawing.Point(480, 192);
            this.grpRecentServices.Name = "grpRecentServices";
            this.grpRecentServices.Size = new System.Drawing.Size(451, 348);
            this.grpRecentServices.TabIndex = 7;
            this.grpRecentServices.TabStop = false;
            this.grpRecentServices.Text = "Recent Service Overview";

            this.dgvRecentServices.AllowUserToAddRows = false;
            this.dgvRecentServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentServices.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentServices.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRecentServices.Location = new System.Drawing.Point(12, 28);
            this.dgvRecentServices.MultiSelect = false;
            this.dgvRecentServices.Name = "dgvRecentServices";
            this.dgvRecentServices.ReadOnly = true;
            this.dgvRecentServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentServices.Size = new System.Drawing.Size(427, 306);
            this.dgvRecentServices.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.grpRecentServices);
            this.Controls.Add(this.pnlRevenue);
            this.Controls.Add(this.pnlCardMechanics);
            this.Controls.Add(this.pnlCardPayments);
            this.Controls.Add(this.pnlCardCompleted);
            this.Controls.Add(this.pnlCardPending);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManagerDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manager Dashboard - Vehicle Service Center";
            this.Load += new System.EventHandler(this.ManagerDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.pnlCardPending.ResumeLayout(false);
            this.pnlCardCompleted.ResumeLayout(false);
            this.pnlCardPayments.ResumeLayout(false);
            this.pnlCardMechanics.ResumeLayout(false);
            this.pnlRevenue.ResumeLayout(false);
            this.grpRecentServices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentServices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}

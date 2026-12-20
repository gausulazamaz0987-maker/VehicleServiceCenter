namespace VehicleServiceCenter.Forms.Manager
{
    partial class ManageServicesForm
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

        private System.Windows.Forms.GroupBox grpServiceInfo;
        private System.Windows.Forms.Label lblServiceID;
        private System.Windows.Forms.Label lblServiceName;
        private System.Windows.Forms.Label lblServicePrice;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtServiceID;
        private System.Windows.Forms.TextBox txtServiceName;
        private System.Windows.Forms.TextBox txtServicePrice;
        private System.Windows.Forms.TextBox txtDuration;
        private System.Windows.Forms.TextBox txtDescription;

        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvServices;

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
            this.grpServiceInfo = new System.Windows.Forms.GroupBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.txtServicePrice = new System.Windows.Forms.TextBox();
            this.lblServicePrice = new System.Windows.Forms.Label();
            this.txtServiceName = new System.Windows.Forms.TextBox();
            this.lblServiceName = new System.Windows.Forms.Label();
            this.txtServiceID = new System.Windows.Forms.TextBox();
            this.lblServiceID = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.grpServiceInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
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

            this.btnManageServices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnManageServices.FlatAppearance.BorderSize = 0;
            this.btnManageServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageServices.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnManageServices.ForeColor = System.Drawing.Color.White;
            this.btnManageServices.Location = new System.Drawing.Point(0, 146);
            this.btnManageServices.Name = "btnManageServices";
            this.btnManageServices.Size = new System.Drawing.Size(205, 42);
            this.btnManageServices.TabIndex = 2;
            this.btnManageServices.Text = "   Manage Services";
            this.btnManageServices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageServices.UseVisualStyleBackColor = false;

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
            this.lblPageTitle.Size = new System.Drawing.Size(260, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Manage Services";

            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblUser.Location = new System.Drawing.Point(450, 14);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(270, 22);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Logged in: Manager (Manager)";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.grpServiceInfo.BackColor = System.Drawing.Color.White;
            this.grpServiceInfo.Controls.Add(this.txtDescription);
            this.grpServiceInfo.Controls.Add(this.lblDescription);
            this.grpServiceInfo.Controls.Add(this.txtDuration);
            this.grpServiceInfo.Controls.Add(this.lblDuration);
            this.grpServiceInfo.Controls.Add(this.txtServicePrice);
            this.grpServiceInfo.Controls.Add(this.lblServicePrice);
            this.grpServiceInfo.Controls.Add(this.txtServiceName);
            this.grpServiceInfo.Controls.Add(this.lblServiceName);
            this.grpServiceInfo.Controls.Add(this.txtServiceID);
            this.grpServiceInfo.Controls.Add(this.lblServiceID);
            this.grpServiceInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpServiceInfo.Location = new System.Drawing.Point(223, 64);
            this.grpServiceInfo.Name = "grpServiceInfo";
            this.grpServiceInfo.Size = new System.Drawing.Size(706, 145);
            this.grpServiceInfo.TabIndex = 2;
            this.grpServiceInfo.TabStop = false;
            this.grpServiceInfo.Text = "Service Information";

            this.lblServiceID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServiceID.Location = new System.Drawing.Point(16, 31);
            this.lblServiceID.Name = "lblServiceID";
            this.lblServiceID.Size = new System.Drawing.Size(100, 22);
            this.lblServiceID.TabIndex = 0;
            this.lblServiceID.Text = "Service ID:";

            this.txtServiceID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtServiceID.Location = new System.Drawing.Point(124, 28);
            this.txtServiceID.Name = "txtServiceID";
            this.txtServiceID.Size = new System.Drawing.Size(200, 26);
            this.txtServiceID.TabIndex = 1;

            this.lblServiceName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServiceName.Location = new System.Drawing.Point(355, 31);
            this.lblServiceName.Name = "lblServiceName";
            this.lblServiceName.Size = new System.Drawing.Size(105, 22);
            this.lblServiceName.TabIndex = 2;
            this.lblServiceName.Text = "Service Name:";

            this.txtServiceName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtServiceName.Location = new System.Drawing.Point(470, 28);
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Size = new System.Drawing.Size(210, 26);
            this.txtServiceName.TabIndex = 3;

            this.lblServicePrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServicePrice.Location = new System.Drawing.Point(16, 69);
            this.lblServicePrice.Name = "lblServicePrice";
            this.lblServicePrice.Size = new System.Drawing.Size(100, 22);
            this.lblServicePrice.TabIndex = 4;
            this.lblServicePrice.Text = "Service Price:";

            this.txtServicePrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtServicePrice.Location = new System.Drawing.Point(124, 66);
            this.txtServicePrice.Name = "txtServicePrice";
            this.txtServicePrice.Size = new System.Drawing.Size(200, 26);
            this.txtServicePrice.TabIndex = 5;

            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDuration.Location = new System.Drawing.Point(355, 69);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(105, 22);
            this.lblDuration.TabIndex = 6;
            this.lblDuration.Text = "Duration:";

            this.txtDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDuration.Location = new System.Drawing.Point(470, 66);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(210, 26);
            this.txtDuration.TabIndex = 7;

            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.Location = new System.Drawing.Point(16, 107);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(100, 22);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "Description:";

            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDescription.Location = new System.Drawing.Point(124, 104);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(556, 26);
            this.txtDescription.TabIndex = 9;

            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.White;
            this.btnInsert.Location = new System.Drawing.Point(223, 222);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(90, 32);
            this.btnInsert.TabIndex = 3;
            this.btnInsert.Text = "Insert";
            this.btnInsert.UseVisualStyleBackColor = false;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);

            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(321, 222);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(90, 32);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(419, 222);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(517, 222);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(645, 224);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(186, 26);
            this.txtSearch.TabIndex = 7;

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(839, 222);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvServices.AllowUserToAddRows = false;
            this.dgvServices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvServices.BackgroundColor = System.Drawing.Color.White;
            this.dgvServices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvServices.Location = new System.Drawing.Point(223, 268);
            this.dgvServices.MultiSelect = false;
            this.dgvServices.Name = "dgvServices";
            this.dgvServices.ReadOnly = true;
            this.dgvServices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvServices.Size = new System.Drawing.Size(706, 275);
            this.dgvServices.TabIndex = 9;
            this.dgvServices.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvServices_CellClick);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.dgvServices);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.grpServiceInfo);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ManageServicesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Services - Vehicle Service Center";
            this.Load += new System.EventHandler(this.ManageServicesForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.grpServiceInfo.ResumeLayout(false);
            this.grpServiceInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

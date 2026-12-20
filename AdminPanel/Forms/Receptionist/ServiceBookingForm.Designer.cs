namespace VehicleServiceCenter.Forms.Receptionist
{
    partial class ServiceBookingForm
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

        private System.Windows.Forms.GroupBox grpBookingInfo;
        private System.Windows.Forms.Label lblBookingID;
        private System.Windows.Forms.Label lblCustomerID;
        private System.Windows.Forms.Label lblVehicleNumber;
        private System.Windows.Forms.Label lblServiceType;
        private System.Windows.Forms.Label lblBookingDate;
        private System.Windows.Forms.Label lblMechanic;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.TextBox txtBookingID;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.TextBox txtVehicleNumber;
        private System.Windows.Forms.ComboBox cmbServiceType;
        private System.Windows.Forms.DateTimePicker dtpBookingDate;
        private System.Windows.Forms.ComboBox cmbMechanic;
        private System.Windows.Forms.TextBox txtProblem;

        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvBookings;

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
            this.grpBookingInfo = new System.Windows.Forms.GroupBox();
            this.txtProblem = new System.Windows.Forms.TextBox();
            this.lblProblem = new System.Windows.Forms.Label();
            this.cmbMechanic = new System.Windows.Forms.ComboBox();
            this.lblMechanic = new System.Windows.Forms.Label();
            this.dtpBookingDate = new System.Windows.Forms.DateTimePicker();
            this.lblBookingDate = new System.Windows.Forms.Label();
            this.cmbServiceType = new System.Windows.Forms.ComboBox();
            this.lblServiceType = new System.Windows.Forms.Label();
            this.txtVehicleNumber = new System.Windows.Forms.TextBox();
            this.lblVehicleNumber = new System.Windows.Forms.Label();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.lblCustomerID = new System.Windows.Forms.Label();
            this.txtBookingID = new System.Windows.Forms.TextBox();
            this.lblBookingID = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.grpBookingInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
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

            this.btnServiceBooking.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnServiceBooking.FlatAppearance.BorderSize = 0;
            this.btnServiceBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnServiceBooking.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnServiceBooking.ForeColor = System.Drawing.Color.White;
            this.btnServiceBooking.Location = new System.Drawing.Point(0, 238);
            this.btnServiceBooking.Name = "btnServiceBooking";
            this.btnServiceBooking.Size = new System.Drawing.Size(205, 42);
            this.btnServiceBooking.TabIndex = 4;
            this.btnServiceBooking.Text = "   Service Booking";
            this.btnServiceBooking.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnServiceBooking.UseVisualStyleBackColor = false;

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
            this.lblPageTitle.Text = "Service Booking";

            this.grpBookingInfo.BackColor = System.Drawing.Color.White;
            this.grpBookingInfo.Controls.Add(this.txtProblem);
            this.grpBookingInfo.Controls.Add(this.lblProblem);
            this.grpBookingInfo.Controls.Add(this.cmbMechanic);
            this.grpBookingInfo.Controls.Add(this.lblMechanic);
            this.grpBookingInfo.Controls.Add(this.dtpBookingDate);
            this.grpBookingInfo.Controls.Add(this.lblBookingDate);
            this.grpBookingInfo.Controls.Add(this.cmbServiceType);
            this.grpBookingInfo.Controls.Add(this.lblServiceType);
            this.grpBookingInfo.Controls.Add(this.txtVehicleNumber);
            this.grpBookingInfo.Controls.Add(this.lblVehicleNumber);
            this.grpBookingInfo.Controls.Add(this.txtCustomerID);
            this.grpBookingInfo.Controls.Add(this.lblCustomerID);
            this.grpBookingInfo.Controls.Add(this.txtBookingID);
            this.grpBookingInfo.Controls.Add(this.lblBookingID);
            this.grpBookingInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBookingInfo.Location = new System.Drawing.Point(223, 62);
            this.grpBookingInfo.Name = "grpBookingInfo";
            this.grpBookingInfo.Size = new System.Drawing.Size(706, 178);
            this.grpBookingInfo.TabIndex = 2;
            this.grpBookingInfo.TabStop = false;
            this.grpBookingInfo.Text = "Service Booking Details";

            this.lblBookingID.AutoSize = true;
            this.lblBookingID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBookingID.Location = new System.Drawing.Point(16, 29);
            this.lblBookingID.Name = "lblBookingID";
            this.lblBookingID.TabIndex = 0;
            this.lblBookingID.Text = "Booking ID:";

            this.txtBookingID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBookingID.Location = new System.Drawing.Point(130, 26);
            this.txtBookingID.Name = "txtBookingID";
            this.txtBookingID.Size = new System.Drawing.Size(195, 24);
            this.txtBookingID.TabIndex = 1;

            this.lblCustomerID.AutoSize = true;
            this.lblCustomerID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustomerID.Location = new System.Drawing.Point(355, 29);
            this.lblCustomerID.Name = "lblCustomerID";
            this.lblCustomerID.TabIndex = 2;
            this.lblCustomerID.Text = "Customer ID:";

            this.txtCustomerID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCustomerID.Location = new System.Drawing.Point(475, 26);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(210, 24);
            this.txtCustomerID.TabIndex = 3;

            this.lblVehicleNumber.AutoSize = true;
            this.lblVehicleNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVehicleNumber.Location = new System.Drawing.Point(16, 65);
            this.lblVehicleNumber.Name = "lblVehicleNumber";
            this.lblVehicleNumber.TabIndex = 4;
            this.lblVehicleNumber.Text = "Vehicle No:";

            this.txtVehicleNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVehicleNumber.Location = new System.Drawing.Point(130, 62);
            this.txtVehicleNumber.Name = "txtVehicleNumber";
            this.txtVehicleNumber.Size = new System.Drawing.Size(195, 24);
            this.txtVehicleNumber.TabIndex = 5;

            this.lblServiceType.AutoSize = true;
            this.lblServiceType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServiceType.Location = new System.Drawing.Point(355, 65);
            this.lblServiceType.Name = "lblServiceType";
            this.lblServiceType.TabIndex = 6;
            this.lblServiceType.Text = "Service:";

            this.cmbServiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServiceType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbServiceType.FormattingEnabled = true;
            this.cmbServiceType.Items.AddRange(new object[] { "General Service", "Engine Oil Change", "Brake Service", "Car Wash", "AC Repair" });
            this.cmbServiceType.Location = new System.Drawing.Point(475, 62);
            this.cmbServiceType.Name = "cmbServiceType";
            this.cmbServiceType.Size = new System.Drawing.Size(210, 24);
            this.cmbServiceType.TabIndex = 7;

            this.lblBookingDate.AutoSize = true;
            this.lblBookingDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBookingDate.Location = new System.Drawing.Point(16, 101);
            this.lblBookingDate.Name = "lblBookingDate";
            this.lblBookingDate.TabIndex = 8;
            this.lblBookingDate.Text = "Date:";

            this.dtpBookingDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpBookingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBookingDate.Location = new System.Drawing.Point(130, 98);
            this.dtpBookingDate.Name = "dtpBookingDate";
            this.dtpBookingDate.Size = new System.Drawing.Size(195, 24);
            this.dtpBookingDate.TabIndex = 9;

            this.lblMechanic.AutoSize = true;
            this.lblMechanic.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMechanic.Location = new System.Drawing.Point(355, 101);
            this.lblMechanic.Name = "lblMechanic";
            this.lblMechanic.TabIndex = 10;
            this.lblMechanic.Text = "Mechanic:";

            this.cmbMechanic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMechanic.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbMechanic.FormattingEnabled = true;
            this.cmbMechanic.Items.AddRange(new object[] { "Ahmed Ali", "Karim Hasan" });
            this.cmbMechanic.Location = new System.Drawing.Point(475, 98);
            this.cmbMechanic.Name = "cmbMechanic";
            this.cmbMechanic.Size = new System.Drawing.Size(210, 24);
            this.cmbMechanic.TabIndex = 11;

            this.lblProblem.AutoSize = true;
            this.lblProblem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProblem.Location = new System.Drawing.Point(16, 137);
            this.lblProblem.Name = "lblProblem";
            this.lblProblem.TabIndex = 12;
            this.lblProblem.Text = "Problem:";

            this.txtProblem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtProblem.Location = new System.Drawing.Point(130, 134);
            this.txtProblem.Name = "txtProblem";
            this.txtProblem.Size = new System.Drawing.Size(555, 24);
            this.txtProblem.TabIndex = 13;

            this.btnInsert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnInsert.FlatAppearance.BorderSize = 0;
            this.btnInsert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInsert.ForeColor = System.Drawing.Color.White;
            this.btnInsert.Location = new System.Drawing.Point(223, 252);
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
            this.btnUpdate.Location = new System.Drawing.Point(321, 252);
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
            this.btnDelete.Location = new System.Drawing.Point(419, 252);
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
            this.btnClear.Location = new System.Drawing.Point(517, 252);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(90, 32);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(635, 255);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(196, 24);
            this.txtSearch.TabIndex = 7;

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(839, 252);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 32);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.White;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(223, 296);
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(706, 247);
            this.dgvBookings.TabIndex = 9;
            this.dgvBookings.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBookings_CellClick);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.grpBookingInfo);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ServiceBookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Service Booking - Vehicle Service Center";
            this.Load += new System.EventHandler(this.ServiceBookingForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.grpBookingInfo.ResumeLayout(false);
            this.grpBookingInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

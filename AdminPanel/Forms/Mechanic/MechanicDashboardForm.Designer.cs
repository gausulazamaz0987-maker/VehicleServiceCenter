namespace VehicleServiceCenter.Forms.Mechanic
{
    partial class MechanicDashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRepairDetails = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnAssignedJobs = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblLoggedIn = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMyJobs = new System.Windows.Forms.Panel();
            this.lblMyJobsCount = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlInProgress = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblInProgressCount = new System.Windows.Forms.Label();
            this.pnlCompleted = new System.Windows.Forms.Panel();
            this.lblCompletedCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.grpActive = new System.Windows.Forms.GroupBox();
            this.dgvActive = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlMyJobs.SuspendLayout();
            this.pnlInProgress.SuspendLayout();
            this.pnlCompleted.SuspendLayout();
            this.grpActive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActive)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnRepairDetails);
            this.pnlSidebar.Controls.Add(this.btnUpdateStatus);
            this.pnlSidebar.Controls.Add(this.btnAssignedJobs);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblPanelTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(205, 544);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 500);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(185, 38);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRepairDetails
            // 
            this.btnRepairDetails.FlatAppearance.BorderSize = 0;
            this.btnRepairDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepairDetails.ForeColor = System.Drawing.Color.White;
            this.btnRepairDetails.Location = new System.Drawing.Point(0, 226);
            this.btnRepairDetails.Name = "btnRepairDetails";
            this.btnRepairDetails.Size = new System.Drawing.Size(205, 42);
            this.btnRepairDetails.TabIndex = 4;
            this.btnRepairDetails.Text = "Repair Details";
            this.btnRepairDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRepairDetails.UseVisualStyleBackColor = false;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.FlatAppearance.BorderSize = 0;
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(0, 184);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(205, 42);
            this.btnUpdateStatus.TabIndex = 3;
            this.btnUpdateStatus.Text = "Update Job Status";
            this.btnUpdateStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            // 
            // btnAssignedJobs
            // 
            this.btnAssignedJobs.FlatAppearance.BorderSize = 0;
            this.btnAssignedJobs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignedJobs.ForeColor = System.Drawing.Color.White;
            this.btnAssignedJobs.Location = new System.Drawing.Point(0, 142);
            this.btnAssignedJobs.Name = "btnAssignedJobs";
            this.btnAssignedJobs.Size = new System.Drawing.Size(205, 42);
            this.btnAssignedJobs.TabIndex = 2;
            this.btnAssignedJobs.Text = "Assigned Jobs";
            this.btnAssignedJobs.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAssignedJobs.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(205, 42);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblPanelTitle
            // 
            this.lblPanelTitle.AutoSize = true;
            this.lblPanelTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPanelTitle.ForeColor = System.Drawing.Color.White;
            this.lblPanelTitle.Location = new System.Drawing.Point(15, 30);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(192, 32);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Mechanic Panel";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblLoggedIn);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Location = new System.Drawing.Point(205, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(739, 48);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblLoggedIn
            // 
            this.lblLoggedIn.AutoSize = true;
            this.lblLoggedIn.Location = new System.Drawing.Point(520, 14);
            this.lblLoggedIn.Name = "lblLoggedIn";
            this.lblLoggedIn.Size = new System.Drawing.Size(92, 25);
            this.lblLoggedIn.TabIndex = 1;
            this.lblLoggedIn.Text = "Logged in";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblTitle.Location = new System.Drawing.Point(15, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(292, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Mechanic Dashboard";
            // 
            // pnlMyJobs
            // 
            this.pnlMyJobs.BackColor = System.Drawing.Color.White;
            this.pnlMyJobs.Controls.Add(this.lblMyJobsCount);
            this.pnlMyJobs.Controls.Add(this.label1);
            this.pnlMyJobs.Controls.Add(this.panel1);
            this.pnlMyJobs.Location = new System.Drawing.Point(225, 62);
            this.pnlMyJobs.Name = "pnlMyJobs";
            this.pnlMyJobs.Size = new System.Drawing.Size(215, 100);
            this.pnlMyJobs.TabIndex = 2;
            // 
            // lblMyJobsCount
            // 
            this.lblMyJobsCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMyJobsCount.Location = new System.Drawing.Point(0, 40);
            this.lblMyJobsCount.Name = "lblMyJobsCount";
            this.lblMyJobsCount.Size = new System.Drawing.Size(215, 45);
            this.lblMyJobsCount.TabIndex = 2;
            this.lblMyJobsCount.Text = "0";
            this.lblMyJobsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(215, 22);
            this.label1.TabIndex = 1;
            this.label1.Text = "My Jobs";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(215, 5);
            this.panel1.TabIndex = 0;
            // 
            // pnlInProgress
            // 
            this.pnlInProgress.BackColor = System.Drawing.Color.White;
            this.pnlInProgress.Controls.Add(this.panel2);
            this.pnlInProgress.Controls.Add(this.label3);
            this.pnlInProgress.Controls.Add(this.lblInProgressCount);
            this.pnlInProgress.Location = new System.Drawing.Point(455, 62);
            this.pnlInProgress.Name = "pnlInProgress";
            this.pnlInProgress.Size = new System.Drawing.Size(215, 100);
            this.pnlInProgress.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(215, 5);
            this.panel2.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(0, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(215, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "In Progress";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInProgressCount
            // 
            this.lblInProgressCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInProgressCount.Location = new System.Drawing.Point(0, 40);
            this.lblInProgressCount.Name = "lblInProgressCount";
            this.lblInProgressCount.Size = new System.Drawing.Size(215, 45);
            this.lblInProgressCount.TabIndex = 3;
            this.lblInProgressCount.Text = "0";
            this.lblInProgressCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCompleted
            // 
            this.pnlCompleted.BackColor = System.Drawing.Color.White;
            this.pnlCompleted.Controls.Add(this.lblCompletedCount);
            this.pnlCompleted.Controls.Add(this.label2);
            this.pnlCompleted.Controls.Add(this.panel3);
            this.pnlCompleted.Location = new System.Drawing.Point(685, 62);
            this.pnlCompleted.Name = "pnlCompleted";
            this.pnlCompleted.Size = new System.Drawing.Size(215, 100);
            this.pnlCompleted.TabIndex = 4;
            // 
            // lblCompletedCount
            // 
            this.lblCompletedCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedCount.Location = new System.Drawing.Point(0, 40);
            this.lblCompletedCount.Name = "lblCompletedCount";
            this.lblCompletedCount.Size = new System.Drawing.Size(215, 45);
            this.lblCompletedCount.TabIndex = 8;
            this.lblCompletedCount.Text = "0";
            this.lblCompletedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(215, 22);
            this.label2.TabIndex = 7;
            this.label2.Text = "Completed";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(215, 5);
            this.panel3.TabIndex = 6;
            // 
            // grpActive
            // 
            this.grpActive.Controls.Add(this.dgvActive);
            this.grpActive.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpActive.Location = new System.Drawing.Point(205, 174);
            this.grpActive.Name = "grpActive";
            this.grpActive.Size = new System.Drawing.Size(733, 370);
            this.grpActive.TabIndex = 6;
            this.grpActive.TabStop = false;
            this.grpActive.Text = "My Active Assigned Jobs";
            this.grpActive.Enter += new System.EventHandler(this.grpActive_Enter_1);
            // 
            // dgvActive
            // 
            this.dgvActive.AllowUserToAddRows = false;
            this.dgvActive.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActive.BackgroundColor = System.Drawing.Color.White;
            this.dgvActive.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvActive.Location = new System.Drawing.Point(3, 27);
            this.dgvActive.MultiSelect = false;
            this.dgvActive.Name = "dgvActive";
            this.dgvActive.ReadOnly = true;
            this.dgvActive.RowHeadersWidth = 62;
            this.dgvActive.RowTemplate.Height = 28;
            this.dgvActive.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActive.Size = new System.Drawing.Size(727, 340);
            this.dgvActive.TabIndex = 0;
            // 
            // MechanicDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(938, 544);
            this.Controls.Add(this.grpActive);
            this.Controls.Add(this.pnlCompleted);
            this.Controls.Add(this.pnlInProgress);
            this.Controls.Add(this.pnlMyJobs);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "MechanicDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mechanic Dashboard - Vehicle Service Center";
            this.Load += new System.EventHandler(this.MechanicDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMyJobs.ResumeLayout(false);
            this.pnlInProgress.ResumeLayout(false);
            this.pnlCompleted.ResumeLayout(false);
            this.grpActive.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActive)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnRepairDetails;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnAssignedJobs;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblLoggedIn;
        private System.Windows.Forms.Panel pnlMyJobs;
        private System.Windows.Forms.Panel pnlInProgress;
        private System.Windows.Forms.Panel pnlCompleted;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblMyJobsCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblInProgressCount;
        private System.Windows.Forms.Label lblCompletedCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox grpActive;
        private System.Windows.Forms.DataGridView dgvActive;
    }
}
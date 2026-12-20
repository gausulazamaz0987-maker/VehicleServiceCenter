namespace VehicleServiceCenter.Forms.Admin
{
    partial class AdminDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblPanelTitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnManageEmployees;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel pnlTopbar;
        private System.Windows.Forms.Label lblPageTitle;

        private System.Windows.Forms.Panel pnlCardCustomers;
        private System.Windows.Forms.Label lblCustTitle;
        private System.Windows.Forms.Label lblCustCount;

        private System.Windows.Forms.Panel pnlCardEmployees;
        private System.Windows.Forms.Label lblEmpTitle;
        private System.Windows.Forms.Label lblEmpCount;

        private System.Windows.Forms.Panel pnlCardVehicles;
        private System.Windows.Forms.Label lblVehTitle;
        private System.Windows.Forms.Label lblVehCount;

        private System.Windows.Forms.Panel pnlCardServices;
        private System.Windows.Forms.Label lblSvcTitle;
        private System.Windows.Forms.Label lblSvcCount;

        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblRevTitle;
        private System.Windows.Forms.Label lblRevenueAmount;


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
            this.btnReports = new System.Windows.Forms.Button();
            this.btnManageEmployees = new System.Windows.Forms.Button();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.lblPanelTitle = new System.Windows.Forms.Label();
            this.pnlTopbar = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlCardCustomers = new System.Windows.Forms.Panel();
            this.lblCustCount = new System.Windows.Forms.Label();
            this.lblCustTitle = new System.Windows.Forms.Label();
            this.pnlCardEmployees = new System.Windows.Forms.Panel();
            this.lblEmpCount = new System.Windows.Forms.Label();
            this.lblEmpTitle = new System.Windows.Forms.Label();
            this.pnlCardVehicles = new System.Windows.Forms.Panel();
            this.lblVehCount = new System.Windows.Forms.Label();
            this.lblVehTitle = new System.Windows.Forms.Label();
            this.pnlCardServices = new System.Windows.Forms.Panel();
            this.lblSvcCount = new System.Windows.Forms.Label();
            this.lblSvcTitle = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueAmount = new System.Windows.Forms.Label();
            this.lblRevTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopbar.SuspendLayout();
            this.pnlCardCustomers.SuspendLayout();
            this.pnlCardEmployees.SuspendLayout();
            this.pnlCardVehicles.SuspendLayout();
            this.pnlCardServices.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.SuspendLayout();
            
            
            
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnManageEmployees);
            this.pnlSidebar.Controls.Add(this.btnManageUsers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblPanelTitle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(205, 561);
            this.pnlSidebar.TabIndex = 0;
            
            
            
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(15, 505);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(175, 36);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            
            
            
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 238);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(205, 42);
            this.btnReports.TabIndex = 5;
            this.btnReports.Text = "   Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            
            
            
            this.btnManageEmployees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnManageEmployees.FlatAppearance.BorderSize = 0;
            this.btnManageEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageEmployees.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageEmployees.ForeColor = System.Drawing.Color.White;
            this.btnManageEmployees.Location = new System.Drawing.Point(0, 192);
            this.btnManageEmployees.Name = "btnManageEmployees";
            this.btnManageEmployees.Size = new System.Drawing.Size(205, 42);
            this.btnManageEmployees.TabIndex = 4;
            this.btnManageEmployees.Text = "   Manage Employees";
            this.btnManageEmployees.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageEmployees.UseVisualStyleBackColor = false;
            this.btnManageEmployees.Click += new System.EventHandler(this.btnManageEmployees_Click);
            
            
            
            this.btnManageUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnManageUsers.FlatAppearance.BorderSize = 0;
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnManageUsers.ForeColor = System.Drawing.Color.White;
            this.btnManageUsers.Location = new System.Drawing.Point(0, 146);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(205, 42);
            this.btnManageUsers.TabIndex = 3;
            this.btnManageUsers.Text = "   Manage Users";
            this.btnManageUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageUsers.UseVisualStyleBackColor = false;
            this.btnManageUsers.Click += new System.EventHandler(this.btnManageUsers_Click);
            
            
            
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, 100);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(205, 42);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            
            this.lblPanelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPanelTitle.ForeColor = System.Drawing.Color.White;
            this.lblPanelTitle.Location = new System.Drawing.Point(10, 22);
            this.lblPanelTitle.Name = "lblPanelTitle";
            this.lblPanelTitle.Size = new System.Drawing.Size(185, 30);
            this.lblPanelTitle.TabIndex = 0;
            this.lblPanelTitle.Text = "Admin Panel";
            this.lblPanelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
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
            this.lblPageTitle.Size = new System.Drawing.Size(260, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Admin Dashboard";
            
            this.pnlCardCustomers.BackColor = System.Drawing.Color.White;
            this.pnlCardCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardCustomers.Controls.Add(this.lblCustCount);
            this.pnlCardCustomers.Controls.Add(this.lblCustTitle);
            this.pnlCardCustomers.Location = new System.Drawing.Point(223, 68);
            this.pnlCardCustomers.Name = "pnlCardCustomers";
            this.pnlCardCustomers.Size = new System.Drawing.Size(168, 105);
            this.pnlCardCustomers.TabIndex = 2;
            
            this.lblCustCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCustCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblCustCount.Location = new System.Drawing.Point(5, 45);
            this.lblCustCount.Name = "lblCustCount";
            this.lblCustCount.Size = new System.Drawing.Size(156, 42);
            this.lblCustCount.TabIndex = 2;
            this.lblCustCount.Text = "0";
            this.lblCustCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblCustTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCustTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblCustTitle.Location = new System.Drawing.Point(5, 16);
            this.lblCustTitle.Name = "lblCustTitle";
            this.lblCustTitle.Size = new System.Drawing.Size(156, 24);
            this.lblCustTitle.TabIndex = 1;
            this.lblCustTitle.Text = "Total Customers";
            this.lblCustTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.pnlCardEmployees.BackColor = System.Drawing.Color.White;
            this.pnlCardEmployees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardEmployees.Controls.Add(this.lblEmpCount);
            this.pnlCardEmployees.Controls.Add(this.lblEmpTitle);
            this.pnlCardEmployees.Location = new System.Drawing.Point(403, 68);
            this.pnlCardEmployees.Name = "pnlCardEmployees";
            this.pnlCardEmployees.Size = new System.Drawing.Size(168, 105);
            this.pnlCardEmployees.TabIndex = 3;
            
            this.lblEmpCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblEmpCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblEmpCount.Location = new System.Drawing.Point(5, 45);
            this.lblEmpCount.Name = "lblEmpCount";
            this.lblEmpCount.Size = new System.Drawing.Size(156, 42);
            this.lblEmpCount.TabIndex = 2;
            this.lblEmpCount.Text = "0";
            this.lblEmpCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblEmpTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmpTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblEmpTitle.Location = new System.Drawing.Point(5, 16);
            this.lblEmpTitle.Name = "lblEmpTitle";
            this.lblEmpTitle.Size = new System.Drawing.Size(156, 24);
            this.lblEmpTitle.TabIndex = 1;
            this.lblEmpTitle.Text = "Total Employees";
            this.lblEmpTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
      
            this.pnlCardVehicles.BackColor = System.Drawing.Color.White;
            this.pnlCardVehicles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardVehicles.Controls.Add(this.lblVehCount);
            this.pnlCardVehicles.Controls.Add(this.lblVehTitle);
            this.pnlCardVehicles.Location = new System.Drawing.Point(583, 68);
            this.pnlCardVehicles.Name = "pnlCardVehicles";
            this.pnlCardVehicles.Size = new System.Drawing.Size(168, 105);
            this.pnlCardVehicles.TabIndex = 4;
        
            this.lblVehCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblVehCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblVehCount.Location = new System.Drawing.Point(5, 45);
            this.lblVehCount.Name = "lblVehCount";
            this.lblVehCount.Size = new System.Drawing.Size(156, 42);
            this.lblVehCount.TabIndex = 2;
            this.lblVehCount.Text = "0";
            this.lblVehCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
         
            this.lblVehTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblVehTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblVehTitle.Location = new System.Drawing.Point(5, 16);
            this.lblVehTitle.Name = "lblVehTitle";
            this.lblVehTitle.Size = new System.Drawing.Size(156, 24);
            this.lblVehTitle.TabIndex = 1;
            this.lblVehTitle.Text = "Total Vehicles";
            this.lblVehTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.pnlCardServices.BackColor = System.Drawing.Color.White;
            this.pnlCardServices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardServices.Controls.Add(this.lblSvcCount);
            this.pnlCardServices.Controls.Add(this.lblSvcTitle);
            this.pnlCardServices.Location = new System.Drawing.Point(763, 68);
            this.pnlCardServices.Name = "pnlCardServices";
            this.pnlCardServices.Size = new System.Drawing.Size(168, 105);
            this.pnlCardServices.TabIndex = 5;
            
            this.lblSvcCount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSvcCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblSvcCount.Location = new System.Drawing.Point(5, 45);
            this.lblSvcCount.Name = "lblSvcCount";
            this.lblSvcCount.Size = new System.Drawing.Size(156, 42);
            this.lblSvcCount.TabIndex = 2;
            this.lblSvcCount.Text = "0";
            this.lblSvcCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblSvcTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSvcTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblSvcTitle.Location = new System.Drawing.Point(5, 16);
            this.lblSvcTitle.Name = "lblSvcTitle";
            this.lblSvcTitle.Size = new System.Drawing.Size(156, 24);
            this.lblSvcTitle.TabIndex = 1;
            this.lblSvcTitle.Text = "Total Services";
            this.lblSvcTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.pnlRevenue.BackColor = System.Drawing.Color.White;
            this.pnlRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRevenue.Controls.Add(this.lblRevenueAmount);
            this.pnlRevenue.Controls.Add(this.lblRevTitle);
            this.pnlRevenue.Location = new System.Drawing.Point(223, 192);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.Size = new System.Drawing.Size(708, 220);
            this.pnlRevenue.TabIndex = 6;
      
            this.lblRevenueAmount.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblRevenueAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(132)))), ((int)(((byte)(73)))));
            this.lblRevenueAmount.Location = new System.Drawing.Point(15, 100);
            this.lblRevenueAmount.Name = "lblRevenueAmount";
            this.lblRevenueAmount.Size = new System.Drawing.Size(678, 52);
            this.lblRevenueAmount.TabIndex = 2;
            this.lblRevenueAmount.Text = "$0.00";
            this.lblRevenueAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblRevTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblRevTitle.Location = new System.Drawing.Point(15, 58);
            this.lblRevTitle.Name = "lblRevTitle";
            this.lblRevTitle.Size = new System.Drawing.Size(678, 32);
            this.lblRevTitle.TabIndex = 1;
            this.lblRevTitle.Text = "Total Revenue";
            this.lblRevTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            
            
            
            // 
            // AdminDashboardForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(944, 561);
            this.Controls.Add(this.pnlRevenue);
            this.Controls.Add(this.pnlCardServices);
            this.Controls.Add(this.pnlCardVehicles);
            this.Controls.Add(this.pnlCardEmployees);
            this.Controls.Add(this.pnlCardCustomers);
            this.Controls.Add(this.pnlTopbar);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - Vehicle Service Center";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTopbar.ResumeLayout(false);
            this.pnlCardCustomers.ResumeLayout(false);
            this.pnlCardEmployees.ResumeLayout(false);
            this.pnlCardVehicles.ResumeLayout(false);
            this.pnlCardServices.ResumeLayout(false);
            this.pnlRevenue.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

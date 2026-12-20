using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Admin
{
    public partial class AdminDashboardForm : Form
    {
        private string currentUserName;

        public AdminDashboardForm(string fullName = "Admin")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        void LoadDashboardData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Customers", con);
                lblCustCount.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Employees", con);
                lblEmpCount.Text = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Vehicles", con);
                lblVehCount.Text = cmd3.ExecuteScalar().ToString();

                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Services", con);
                lblSvcCount.Text = cmd4.ExecuteScalar().ToString();

                SqlCommand cmd5 = new SqlCommand("SELECT ISNULL(SUM(TotalAmount), 0) FROM Payments WHERE PaymentStatus='Paid'", con);
                decimal revenue = Convert.ToDecimal(cmd5.ExecuteScalar());
                lblRevenueAmount.Text = "$" + revenue.ToString("N2");

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            new ManageUsersForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManageEmployees_Click(object sender, EventArgs e)
        {
            new ManageEmployeesForm(currentUserName).Show();
            this.Hide();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm(currentUserName).Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

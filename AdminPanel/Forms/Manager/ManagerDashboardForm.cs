using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Manager
{
    public partial class ManagerDashboardForm : Form
    {
        private string currentUserName;

        public ManagerDashboardForm(string fullName = "Manager")
        {
            InitializeComponent();
            this.currentUserName = fullName;
            lblUser.Text = "Logged in: " + currentUserName + " (Manager)";
        }

        private void ManagerDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        void LoadDashboardData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd1 = new SqlCommand(
                    "SELECT COUNT(*) FROM Bookings WHERE Status='Pending' OR Status='In Progress'", con);
                lblPendingCount.Text = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand(
                    "SELECT COUNT(*) FROM Bookings WHERE Status='Completed'", con);
                lblCompletedCount.Text = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand(
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM Payments WHERE PaymentStatus='Paid'", con);
                decimal totalPayments = Convert.ToDecimal(cmd3.ExecuteScalar());
                lblPaymentsCount.Text = "$" + totalPayments.ToString("N2");
                lblRevenueAmount.Text = "$" + totalPayments.ToString("N2");

                SqlCommand cmd4 = new SqlCommand(
                    "SELECT COUNT(*) FROM Employees WHERE Designation='Mechanic'", con);
                lblMechanicsCount.Text = cmd4.ExecuteScalar().ToString();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT b.BookingID, ISNULL(c.CustomerName, b.CustomerID) AS CustomerName, b.ServiceType, b.Status FROM Bookings b LEFT JOIN Customers c ON b.CustomerID = c.CustomerID ORDER BY b.BookingDate DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRecentServices.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnManageServices_Click(object sender, EventArgs e)
        {
            new ManageServicesForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManagePayments_Click(object sender, EventArgs e)
        {
            new ManagePaymentsForm(currentUserName).Show();
            this.Hide();
        }

        private void btnServiceRecords_Click(object sender, EventArgs e)
        {
            new ServiceRecordsForm(currentUserName).Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

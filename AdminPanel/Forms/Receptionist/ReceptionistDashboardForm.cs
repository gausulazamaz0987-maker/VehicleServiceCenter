using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Receptionist
{
    public partial class ReceptionistDashboardForm : Form
    {
        private string currentUserName;

        public ReceptionistDashboardForm(string fullName = "Receptionist")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void ReceptionistDashboardForm_Load(object sender, EventArgs e)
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

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Vehicles", con);
                lblVehCount.Text = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Bookings WHERE BookingDate = CAST(GETDATE() AS DATE)", con);
                lblTodayCount.Text = cmd3.ExecuteScalar().ToString();

                SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Bookings WHERE Status = 'Pending'", con);
                lblPendingCount.Text = cmd4.ExecuteScalar().ToString();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT BookingID, CustomerID, VehicleNumber, ServiceType, BookingDate, AssignedMechanic, Status FROM Bookings ORDER BY BookingDate DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRecentBookings.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCustomerRegistration_Click(object sender, EventArgs e)
        {
            new CustomerRegistrationForm(currentUserName).Show();
            this.Hide();
        }

        private void btnVehicleRegistration_Click(object sender, EventArgs e)
        {
            new VehicleRegistrationForm(currentUserName).Show();
            this.Hide();
        }

        private void btnServiceBooking_Click(object sender, EventArgs e)
        {
            new ServiceBookingForm(currentUserName).Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

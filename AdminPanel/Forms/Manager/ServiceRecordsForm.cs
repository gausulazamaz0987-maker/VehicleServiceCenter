using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Manager
{
    public partial class ServiceRecordsForm : Form
    {
        private string currentUserName;

        public ServiceRecordsForm(string fullName = "Manager")
        {
            InitializeComponent();
            this.currentUserName = fullName;
            lblUser.Text = "Logged in: " + currentUserName + " (Manager)";
        }

        private void ServiceRecordsForm_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT b.BookingID, ISNULL(c.CustomerName, b.CustomerID) AS CustomerName, b.VehicleNumber, b.ServiceType, b.BookingDate, b.AssignedMechanic, b.Status FROM Bookings b LEFT JOIN Customers c ON b.CustomerID = c.CustomerID ORDER BY b.BookingDate DESC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvServiceRecords.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtBookingID.Clear();
            txtCustomerName.Clear();
            txtVehicleNumber.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                string query =
                    "SELECT b.BookingID, ISNULL(c.CustomerName, b.CustomerID) AS CustomerName, b.VehicleNumber, b.ServiceType, b.BookingDate, b.AssignedMechanic, b.Status " +
                    "FROM Bookings b LEFT JOIN Customers c ON b.CustomerID = c.CustomerID " +
                    "WHERE b.BookingID LIKE @bookingId AND ISNULL(c.CustomerName, b.CustomerID) LIKE @customer AND b.VehicleNumber LIKE @vehicle";

                if (cmbStatus.Text != "All")
                {
                    query += " AND b.Status = @status";
                }

                query += " ORDER BY b.BookingDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bookingId", "%" + txtBookingID.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@customer", "%" + txtCustomerName.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@vehicle", "%" + txtVehicleNumber.Text.Trim() + "%");

                if (cmbStatus.Text != "All")
                {
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvServiceRecords.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new ManagerDashboardForm(currentUserName).Show();
            this.Hide();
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

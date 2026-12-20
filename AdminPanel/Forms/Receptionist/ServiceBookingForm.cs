using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Receptionist
{
    public partial class ServiceBookingForm : Form
    {
        private string currentUserName;

        public ServiceBookingForm(string fullName = "Receptionist")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void ServiceBookingForm_Load(object sender, EventArgs e)
        {
            LoadDropdowns();
            LoadData();
        }

        void LoadDropdowns()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmdSvc = new SqlCommand("SELECT ServiceName FROM Services", con);
                SqlDataReader dr1 = cmdSvc.ExecuteReader();
                if (dr1.HasRows)
                {
                    cmbServiceType.Items.Clear();
                    while (dr1.Read())
                    {
                        cmbServiceType.Items.Add(dr1["ServiceName"].ToString());
                    }
                }
                dr1.Close();

                SqlCommand cmdMech = new SqlCommand("SELECT EmployeeName FROM Employees WHERE Designation='Mechanic'", con);
                SqlDataReader dr2 = cmdMech.ExecuteReader();
                if (dr2.HasRows)
                {
                    cmbMechanic.Items.Clear();
                    while (dr2.Read())
                    {
                        cmbMechanic.Items.Add(dr2["EmployeeName"].ToString());
                    }
                }
                dr2.Close();

                con.Close();
            }
            catch
            {
            }

            if (cmbServiceType.Items.Count > 0) cmbServiceType.SelectedIndex = 0;
            if (cmbMechanic.Items.Count > 0) cmbMechanic.SelectedIndex = 0;
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT BookingID, CustomerID, VehicleNumber, ServiceType, BookingDate, AssignedMechanic, ProblemDescription, Status FROM Bookings", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtBookingID.Clear();
            txtCustomerID.Clear();
            txtVehicleNumber.Clear();
            if (cmbServiceType.Items.Count > 0) cmbServiceType.SelectedIndex = 0;
            dtpBookingDate.Value = DateTime.Today;
            if (cmbMechanic.Items.Count > 0) cmbMechanic.SelectedIndex = 0;
            txtProblem.Clear();
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtBookingID.Text.Trim() == "" || txtCustomerID.Text.Trim() == "" || txtVehicleNumber.Text.Trim() == "")
            {
                MessageBox.Show("Booking ID, Customer ID, and Vehicle Number are required!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Bookings (BookingID, CustomerID, VehicleNumber, ServiceType, BookingDate, AssignedMechanic, ProblemDescription, Status) VALUES (@id, @custId, @vNo, @svc, @date, @mech, @prob, @status)", con);
                cmd.Parameters.AddWithValue("@id", txtBookingID.Text.Trim());
                cmd.Parameters.AddWithValue("@custId", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@vNo", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@svc", cmbServiceType.Text);
                cmd.Parameters.AddWithValue("@date", dtpBookingDate.Value.Date);
                cmd.Parameters.AddWithValue("@mech", cmbMechanic.Text);
                cmd.Parameters.AddWithValue("@prob", txtProblem.Text.Trim());
                cmd.Parameters.AddWithValue("@status", "Pending");

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Service Booking Inserted Successfully!");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtBookingID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Booking to update!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Bookings SET CustomerID=@custId, VehicleNumber=@vNo, ServiceType=@svc, BookingDate=@date, AssignedMechanic=@mech, ProblemDescription=@prob WHERE BookingID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtBookingID.Text.Trim());
                cmd.Parameters.AddWithValue("@custId", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@vNo", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@svc", cmbServiceType.Text);
                cmd.Parameters.AddWithValue("@date", dtpBookingDate.Value.Date);
                cmd.Parameters.AddWithValue("@mech", cmbMechanic.Text);
                cmd.Parameters.AddWithValue("@prob", txtProblem.Text.Trim());

                int result = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(result > 0 ? "Updated Successfully!" : "No record updated!");
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtBookingID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Booking to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Bookings WHERE BookingID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtBookingID.Text.Trim());

                int result = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(result > 0 ? "Deleted Successfully!" : "No record deleted!");
                LoadData();
                ClearFields();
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlCommand cmd = new SqlCommand(
                    "SELECT BookingID, CustomerID, VehicleNumber, ServiceType, BookingDate, AssignedMechanic, ProblemDescription, Status FROM Bookings WHERE BookingID LIKE @s OR CustomerID LIKE @s OR VehicleNumber LIKE @s OR ServiceType LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBookings.CurrentRow != null)
            {
                txtBookingID.Text     = dgvBookings.CurrentRow.Cells["BookingID"].Value.ToString();
                txtCustomerID.Text    = dgvBookings.CurrentRow.Cells["CustomerID"].Value.ToString();
                txtVehicleNumber.Text = dgvBookings.CurrentRow.Cells["VehicleNumber"].Value.ToString();
                cmbServiceType.Text   = dgvBookings.CurrentRow.Cells["ServiceType"].Value.ToString();
                if (dgvBookings.CurrentRow.Cells["BookingDate"].Value != DBNull.Value)
                {
                    dtpBookingDate.Value = Convert.ToDateTime(dgvBookings.CurrentRow.Cells["BookingDate"].Value);
                }
                cmbMechanic.Text      = dgvBookings.CurrentRow.Cells["AssignedMechanic"].Value.ToString();
                txtProblem.Text       = dgvBookings.CurrentRow.Cells["ProblemDescription"].Value.ToString();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new ReceptionistDashboardForm(currentUserName).Show();
            this.Hide();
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

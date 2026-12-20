using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Receptionist
{
    public partial class VehicleRegistrationForm : Form
    {
        private string currentUserName;

        public VehicleRegistrationForm(string fullName = "Receptionist")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void VehicleRegistrationForm_Load(object sender, EventArgs e)
        {
            cmbVehicleType.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT VehicleID, CustomerID, VehicleNumber, Brand, Model, VehicleType, Year FROM Vehicles", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVehicles.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtVehicleID.Clear();
            txtCustomerID.Clear();
            txtVehicleNumber.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            cmbVehicleType.SelectedIndex = 0;
            txtYear.Clear();
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtVehicleID.Text.Trim() == "" || txtCustomerID.Text.Trim() == "" || txtVehicleNumber.Text.Trim() == "")
            {
                MessageBox.Show("Vehicle ID, Customer ID, and Vehicle Number are required!");
                return;
            }

            int year;
            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                MessageBox.Show("Please enter a valid number for Year!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Vehicles (VehicleID, CustomerID, VehicleNumber, Brand, Model, VehicleType, Year) VALUES (@id, @custId, @vNo, @brand, @model, @type, @year)", con);
                cmd.Parameters.AddWithValue("@id", txtVehicleID.Text.Trim());
                cmd.Parameters.AddWithValue("@custId", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@vNo", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@brand", txtBrand.Text.Trim());
                cmd.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@type", cmbVehicleType.Text);
                cmd.Parameters.AddWithValue("@year", year);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Vehicle Inserted Successfully!");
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
            if (txtVehicleID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Vehicle to update!");
                return;
            }

            int year;
            if (!int.TryParse(txtYear.Text.Trim(), out year))
            {
                MessageBox.Show("Please enter a valid number for Year!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Vehicles SET CustomerID=@custId, VehicleNumber=@vNo, Brand=@brand, Model=@model, VehicleType=@type, Year=@year WHERE VehicleID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtVehicleID.Text.Trim());
                cmd.Parameters.AddWithValue("@custId", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@vNo", txtVehicleNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@brand", txtBrand.Text.Trim());
                cmd.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@type", cmbVehicleType.Text);
                cmd.Parameters.AddWithValue("@year", year);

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
            if (txtVehicleID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Vehicle to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Vehicles WHERE VehicleID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtVehicleID.Text.Trim());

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
                    "SELECT VehicleID, CustomerID, VehicleNumber, Brand, Model, VehicleType, Year FROM Vehicles WHERE VehicleID LIKE @s OR CustomerID LIKE @s OR VehicleNumber LIKE @s OR Brand LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVehicles.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVehicles.CurrentRow != null)
            {
                txtVehicleID.Text     = dgvVehicles.CurrentRow.Cells["VehicleID"].Value.ToString();
                txtCustomerID.Text    = dgvVehicles.CurrentRow.Cells["CustomerID"].Value.ToString();
                txtVehicleNumber.Text = dgvVehicles.CurrentRow.Cells["VehicleNumber"].Value.ToString();
                txtBrand.Text         = dgvVehicles.CurrentRow.Cells["Brand"].Value.ToString();
                txtModel.Text         = dgvVehicles.CurrentRow.Cells["Model"].Value.ToString();
                cmbVehicleType.Text   = dgvVehicles.CurrentRow.Cells["VehicleType"].Value.ToString();
                txtYear.Text          = dgvVehicles.CurrentRow.Cells["Year"].Value.ToString();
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

using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Receptionist
{
    public partial class CustomerRegistrationForm : Form
    {
        private string currentUserName;

        public CustomerRegistrationForm(string fullName = "Receptionist")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void CustomerRegistrationForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT CustomerID, CustomerName, Phone, Email, Address FROM Customers", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtCustomerID.Text.Trim() == "" || txtCustomerName.Text.Trim() == "")
            {
                MessageBox.Show("Customer ID and Name are required!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Customers (CustomerID, CustomerName, Phone, Email, Address) VALUES (@id, @name, @phone, @email, @address)", con);
                cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Customer Inserted Successfully!");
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
            if (txtCustomerID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Customer to update!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Customers SET CustomerName=@name, Phone=@phone, Email=@email, Address=@address WHERE CustomerID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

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
            if (txtCustomerID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Customer to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());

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
                    "SELECT CustomerID, CustomerName, Phone, Email, Address FROM Customers WHERE CustomerID LIKE @s OR CustomerName LIKE @s OR Phone LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCustomers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCustomers.CurrentRow != null)
            {
                txtCustomerID.Text   = dgvCustomers.CurrentRow.Cells["CustomerID"].Value.ToString();
                txtCustomerName.Text = dgvCustomers.CurrentRow.Cells["CustomerName"].Value.ToString();
                txtPhone.Text        = dgvCustomers.CurrentRow.Cells["Phone"].Value.ToString();
                txtEmail.Text        = dgvCustomers.CurrentRow.Cells["Email"].Value.ToString();
                txtAddress.Text      = dgvCustomers.CurrentRow.Cells["Address"].Value.ToString();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new ReceptionistDashboardForm(currentUserName).Show();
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

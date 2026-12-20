using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Manager
{
    public partial class ManageServicesForm : Form
    {
        private string currentUserName;

        public ManageServicesForm(string fullName = "Manager")
        {
            InitializeComponent();
            this.currentUserName = fullName;
            lblUser.Text = "Logged in: " + currentUserName + " (Manager)";
        }

        private void ManageServicesForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ServiceID, ServiceName, Description, ServicePrice, Duration FROM Services", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvServices.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtServiceID.Clear();
            txtServiceName.Clear();
            txtServicePrice.Clear();
            txtDuration.Clear();
            txtDescription.Clear();
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtServiceID.Text.Trim() == "" || txtServiceName.Text.Trim() == "" || txtServicePrice.Text.Trim() == "")
            {
                MessageBox.Show("Service ID, Service Name, and Service Price are required!");
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtServicePrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Service Price!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Services (ServiceID, ServiceName, Description, ServicePrice, Duration) VALUES (@id, @name, @desc, @price, @duration)", con);
                cmd.Parameters.AddWithValue("@id", txtServiceID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtServiceName.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@duration", txtDuration.Text.Trim());

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Service Inserted Successfully!");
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
            if (txtServiceID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Service to update!");
                return;
            }

            decimal price;
            if (!decimal.TryParse(txtServicePrice.Text.Trim(), out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Service Price!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Services SET ServiceName=@name, Description=@desc, ServicePrice=@price, Duration=@duration WHERE ServiceID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtServiceID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtServiceName.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@duration", txtDuration.Text.Trim());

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
            if (txtServiceID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Service to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Services WHERE ServiceID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtServiceID.Text.Trim());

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
                    "SELECT ServiceID, ServiceName, Description, ServicePrice, Duration FROM Services WHERE ServiceID LIKE @s OR ServiceName LIKE @s OR Description LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvServices.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvServices.CurrentRow != null)
            {
                txtServiceID.Text    = dgvServices.CurrentRow.Cells["ServiceID"].Value != null ? dgvServices.CurrentRow.Cells["ServiceID"].Value.ToString() : "";
                txtServiceName.Text  = dgvServices.CurrentRow.Cells["ServiceName"].Value != null ? dgvServices.CurrentRow.Cells["ServiceName"].Value.ToString() : "";
                txtDescription.Text  = dgvServices.CurrentRow.Cells["Description"].Value != null ? dgvServices.CurrentRow.Cells["Description"].Value.ToString() : "";
                txtServicePrice.Text = dgvServices.CurrentRow.Cells["ServicePrice"].Value != null ? dgvServices.CurrentRow.Cells["ServicePrice"].Value.ToString() : "";
                txtDuration.Text     = dgvServices.CurrentRow.Cells["Duration"].Value != null ? dgvServices.CurrentRow.Cells["Duration"].Value.ToString() : "";
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new ManagerDashboardForm(currentUserName).Show();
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

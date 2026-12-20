using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Mechanic
{
    public partial class AssignedJobsForm : Form
    {
        public AssignedJobsForm()
        {
            InitializeComponent();
            MechanicNav.Wire(this, btnDashboard, btnAssignedJobs, btnUpdateStatus, btnRepairDetails, btnLogout);
        }

        private void AssignedJobsForm_Load(object sender, EventArgs e)
        {
            string displayUser = string.IsNullOrEmpty(Session.Username) ? "Mechanic" : Session.Username;
            lblLoggedIn.Text = "Logged in: " + displayUser + " (Mechanic)";
            MechanicNav.SyncBookingsToJobs();
            LoadJobs("");
        }

        void LoadJobs(string keyword)
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                string sql = "SELECT JobID, BookingID, CustomerName, VehicleNumber, ServiceType, AssignedDate, JobStatus AS Status, StartDate, CompletionDate FROM Jobs";
                if (keyword != "")
                {
                    sql += " WHERE JobID LIKE @k OR CustomerName LIKE @k OR VehicleNumber LIKE @k OR ServiceType LIKE @k";
                }
                sql += " ORDER BY JobID";

                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                if (keyword != "")
                {
                    da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
                }
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvJobs.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadJobs(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtJobId.Clear();
            txtBookingId.Clear();
            txtCustomer.Clear();
            txtVehicle.Clear();
            txtService.Clear();
            txtAssignedDate.Clear();
            MechanicNav.SyncBookingsToJobs();
            LoadJobs("");
        }

        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvJobs.Rows[e.RowIndex];
            txtJobId.Text     = r.Cells["JobID"].Value != null ? r.Cells["JobID"].Value.ToString() : "";
            txtBookingId.Text = r.Cells["BookingID"].Value != null ? r.Cells["BookingID"].Value.ToString() : "";
            txtCustomer.Text  = r.Cells["CustomerName"].Value != null ? r.Cells["CustomerName"].Value.ToString() : "";
            txtVehicle.Text   = r.Cells["VehicleNumber"].Value != null ? r.Cells["VehicleNumber"].Value.ToString() : "";
            txtService.Text   = r.Cells["ServiceType"].Value != null ? r.Cells["ServiceType"].Value.ToString() : "";
            if (r.Cells["AssignedDate"].Value != null && r.Cells["AssignedDate"].Value != DBNull.Value)
            {
                txtAssignedDate.Text = Convert.ToDateTime(r.Cells["AssignedDate"].Value).ToString("dd/MM/yyyy");
            }
            else
            {
                txtAssignedDate.Clear();
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (txtJobId.Text == "")
            {
                MessageBox.Show("Please select a job first.");
                return;
            }
            MechanicNav.GoTo(this, new UpdateJobStatusForm(txtJobId.Text));
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadJobs(txtSearch.Text.Trim());
        }
    }
}

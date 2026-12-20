using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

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
            lblLoggedIn.Text = "Logged in: " + Session.Username + " (Mechanic)";
            LoadJobs("");
        }

        void LoadJobs(string keyword)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");

            string sql = @"SELECT j.JobID, j.BookingID, c.CustomerName, b.VehicleNumber,
                                  b.ServiceType, b.BookingDate AS AssignedDate,
                                  j.Status, j.StartDate, j.CompletionDate
                           FROM Jobs j
                           JOIN Bookings b ON j.BookingID = b.BookingID
                           JOIN Customers c ON b.CustomerID = c.CustomerID
                           WHERE j.MechanicID = @m";
            if (keyword != "")
                sql += " AND (j.JobID LIKE @k OR c.CustomerName LIKE @k OR b.VehicleNumber LIKE @k)";
            sql += " ORDER BY j.JobID";

            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            da.SelectCommand.Parameters.AddWithValue("@m", Session.UserId);
            da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvJobs.DataSource = dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadJobs(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtJobId.Clear(); txtBookingId.Clear(); txtCustomer.Clear();
            txtVehicle.Clear(); txtService.Clear(); txtAssignedDate.Clear();
            LoadJobs("");
        }

        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvJobs.Rows[e.RowIndex];
            txtJobId.Text = r.Cells["JobID"].Value.ToString();
            txtBookingId.Text = r.Cells["BookingID"].Value.ToString();
            txtCustomer.Text = r.Cells["CustomerName"].Value.ToString();
            txtVehicle.Text = r.Cells["VehicleNumber"].Value.ToString();
            txtService.Text = r.Cells["ServiceType"].Value.ToString();
            txtAssignedDate.Text = Convert.ToDateTime(r.Cells["AssignedDate"].Value)
                                          .ToString("dd/MM/yyyy");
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
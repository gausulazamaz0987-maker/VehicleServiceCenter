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
    public partial class UpdateJobStatusForm : Form
    {
        private string _jobId = "";

        public UpdateJobStatusForm()
        {
            InitializeComponent();
            MechanicNav.Wire(this, btnDashboard, btnAssignedJobs, btnUpdateStatus, btnRepairDetails, btnLogout);
        }

        public UpdateJobStatusForm(string jobId) : this()
        {
            _jobId = jobId;
        }

        private void UpdateJobStatusForm_Load(object sender, EventArgs e)
        {
            lblLoggedIn.Text = "Logged in: " + Session.Username + " (Mechanic)";
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            dtpStart.Checked = false;
            dtpCompletion.Checked = false;
            LoadJobs("", "");

            if (_jobId != "")
            {
                foreach (DataGridViewRow row in dgvJobs.Rows)
                {
                    if (row.Cells["JobID"].Value.ToString() == _jobId)
                    {
                        row.Selected = true;
                        FillFromRow(row);
                        break;
                    }
                }
            }
        }

        void LoadJobs(string jobId, string vehicle)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT j.JobID, b.VehicleNumber, j.Status, j.StartDate, j.CompletionDate
                  FROM Jobs j JOIN Bookings b ON j.BookingID = b.BookingID
                  WHERE j.MechanicID=@m AND j.JobID LIKE @id
                    AND b.VehicleNumber LIKE @v ORDER BY j.JobID", con);
            da.SelectCommand.Parameters.AddWithValue("@m", Session.UserId);
            da.SelectCommand.Parameters.AddWithValue("@id", "%" + jobId + "%");
            da.SelectCommand.Parameters.AddWithValue("@v", "%" + vehicle + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvJobs.DataSource = dt;
            dgvJobs.Columns["StartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvJobs.Columns["CompletionDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void SetDate(DateTimePicker d, object value)
        {
            if (value == null || value == DBNull.Value) { d.Checked = false; return; }
            d.Value = Convert.ToDateTime(value);
            d.Checked = true;
        }

        private void FillFromRow(DataGridViewRow r)
        {
            txtJobId.Text = r.Cells["JobID"].Value.ToString();
            txtVehicle.Text = r.Cells["VehicleNumber"].Value.ToString();
            cmbStatus.Text = r.Cells["Status"].Value.ToString();
            SetDate(dtpStart, r.Cells["StartDate"].Value);
            SetDate(dtpCompletion, r.Cells["CompletionDate"].Value);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtJobId.Text.Trim() == "" || cmbStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Select a job and a status.");
                return;
            }
            if (cmbStatus.Text != "Pending" && !dtpStart.Checked)
            {
                MessageBox.Show("Please tick and set the Start Date.");
                return;
            }
            if (cmbStatus.Text == "Completed" && !dtpCompletion.Checked)
            {
                MessageBox.Show("Please tick and set the Completion Date.");
                return;
            }
            if (dtpStart.Checked && dtpCompletion.Checked &&
                dtpCompletion.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Completion date cannot be before start date.");
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Jobs SET Status=@s, StartDate=@sd, CompletionDate=@cd WHERE JobID=@id AND MechanicID=@m", con);
                cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@sd",
                    dtpStart.Checked ? (object)dtpStart.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@cd",
                    dtpCompletion.Checked ? (object)dtpCompletion.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@id", txtJobId.Text.Trim());
                cmd.Parameters.AddWithValue("@m", Session.UserId);
                int n = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(n > 0 ? "Job status updated."
                                      : "Job not found, or not assigned to you.");
                LoadJobs("", "");
            }
            catch (SqlException ex)
            {
                con.Close();
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtJobId.Clear(); txtVehicle.Clear();
            cmbStatus.SelectedIndex = -1;
            dtpStart.Checked = false; dtpCompletion.Checked = false;
            LoadJobs("", "");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadJobs(txtJobId.Text.Trim(), txtVehicle.Text.Trim());
        }

        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) FillFromRow(dgvJobs.Rows[e.RowIndex]);
        }
    }
}
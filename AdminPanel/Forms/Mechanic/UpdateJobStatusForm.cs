using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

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
            string displayUser = string.IsNullOrEmpty(Session.Username) ? "Mechanic" : Session.Username;
            lblLoggedIn.Text = "Logged in: " + displayUser + " (Mechanic)";
            dgvJobs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed" });
            dtpStart.Checked = false;
            dtpCompletion.Checked = false;
            MechanicNav.SyncBookingsToJobs();
            LoadJobs("", "");

            if (_jobId != "")
            {
                foreach (DataGridViewRow row in dgvJobs.Rows)
                {
                    if (row.Cells["JobID"].Value != null && row.Cells["JobID"].Value.ToString() == _jobId)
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
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT JobID, VehicleNumber, JobStatus AS Status, StartDate, CompletionDate FROM Jobs WHERE JobID LIKE @id AND ISNULL(VehicleNumber, '') LIKE @v ORDER BY JobID", con);
                da.SelectCommand.Parameters.AddWithValue("@id", "%" + jobId + "%");
                da.SelectCommand.Parameters.AddWithValue("@v", "%" + vehicle + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvJobs.DataSource = dt;
                if (dgvJobs.Columns["StartDate"] != null)
                    dgvJobs.Columns["StartDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (dgvJobs.Columns["CompletionDate"] != null)
                    dgvJobs.Columns["CompletionDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void SetDate(DateTimePicker d, object value)
        {
            if (value == null || value == DBNull.Value)
            {
                d.Checked = false;
                return;
            }
            d.Value = Convert.ToDateTime(value);
            d.Checked = true;
        }

        private void FillFromRow(DataGridViewRow r)
        {
            txtJobId.Text   = r.Cells["JobID"].Value != null ? r.Cells["JobID"].Value.ToString() : "";
            txtVehicle.Text = r.Cells["VehicleNumber"].Value != null ? r.Cells["VehicleNumber"].Value.ToString() : "";
            cmbStatus.Text  = r.Cells["Status"].Value != null ? r.Cells["Status"].Value.ToString() : "Pending";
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
            if (dtpStart.Checked && dtpCompletion.Checked && dtpCompletion.Value.Date < dtpStart.Value.Date)
            {
                MessageBox.Show("Completion date cannot be before start date.");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Jobs SET JobStatus=@s, StartDate=@sd, CompletionDate=@cd WHERE JobID=@id", con);
                cmd.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmd.Parameters.AddWithValue("@sd", dtpStart.Checked ? (object)dtpStart.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@cd", dtpCompletion.Checked ? (object)dtpCompletion.Value.Date : DBNull.Value);
                cmd.Parameters.AddWithValue("@id", txtJobId.Text.Trim());
                int n = cmd.ExecuteNonQuery();

                SqlCommand cmdBooking = new SqlCommand(
                    "UPDATE Bookings SET Status=@s WHERE BookingID = (SELECT BookingID FROM Jobs WHERE JobID=@id)", con);
                cmdBooking.Parameters.AddWithValue("@s", cmbStatus.Text);
                cmdBooking.Parameters.AddWithValue("@id", txtJobId.Text.Trim());
                cmdBooking.ExecuteNonQuery();

                con.Close();

                MessageBox.Show(n > 0 ? "Job status updated Successfully!" : "Job not found!");
                LoadJobs("", "");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtJobId.Clear();
            txtVehicle.Clear();
            cmbStatus.SelectedIndex = -1;
            dtpStart.Checked = false;
            dtpCompletion.Checked = false;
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

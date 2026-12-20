using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Mechanic
{
    public partial class MechanicDashboardForm : Form
    {
        public MechanicDashboardForm()
        {
            InitializeComponent();
            MechanicNav.Wire(this, btnDashboard, btnAssignedJobs, btnUpdateStatus, btnRepairDetails, btnLogout);
        }

        public MechanicDashboardForm(string fullName) : this()
        {
            if (!string.IsNullOrEmpty(fullName))
            {
                Session.Username = fullName;
            }
        }

        private void MechanicDashboardForm_Load(object sender, EventArgs e)
        {
            string displayUser = string.IsNullOrEmpty(Session.Username) ? "Mechanic" : Session.Username;
            lblLoggedIn.Text = "Logged in: " + displayUser + " (Mechanic)";
            MechanicNav.SyncBookingsToJobs();
            LoadDashboardStatsAndData();
        }

        void LoadDashboardStatsAndData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmdAll = new SqlCommand("SELECT COUNT(*) FROM Jobs", con);
                lblMyJobsCount.Text = cmdAll.ExecuteScalar().ToString();

                SqlCommand cmdProg = new SqlCommand("SELECT COUNT(*) FROM Jobs WHERE JobStatus='In Progress'", con);
                lblInProgressCount.Text = cmdProg.ExecuteScalar().ToString();

                SqlCommand cmdDone = new SqlCommand("SELECT COUNT(*) FROM Jobs WHERE JobStatus='Completed'", con);
                lblCompletedCount.Text = cmdDone.ExecuteScalar().ToString();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT JobID, BookingID, CustomerName, VehicleNumber, ServiceType, AssignedDate, JobStatus AS Status, StartDate, CompletionDate FROM Jobs ORDER BY JobID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvActive.DataSource = dt;

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
        }

        private void grpActive_Enter(object sender, EventArgs e)
        {
        }

        private void grpActive_Enter_1(object sender, EventArgs e)
        {
        }
    }

    public static class MechanicNav
    {
        public static void SyncBookingsToJobs()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Jobs (JobID, BookingID, CustomerName, VehicleNumber, ServiceType, AssignedDate, JobStatus)
                      SELECT CASE WHEN b.BookingID LIKE 'B%' THEN 'J' + SUBSTRING(b.BookingID, 2, 19) ELSE LEFT('J' + b.BookingID, 20) END,
                             b.BookingID,
                             ISNULL(c.CustomerName, b.CustomerID),
                             b.VehicleNumber,
                             b.ServiceType,
                             b.BookingDate,
                             ISNULL(b.Status, 'Pending')
                      FROM Bookings b
                      LEFT JOIN Customers c ON b.CustomerID = c.CustomerID
                      WHERE NOT EXISTS (SELECT 1 FROM Jobs j WHERE j.BookingID = b.BookingID)
                        AND NOT EXISTS (SELECT 1 FROM Jobs j2 WHERE j2.JobID = CASE WHEN b.BookingID LIKE 'B%' THEN 'J' + SUBSTRING(b.BookingID, 2, 19) ELSE LEFT('J' + b.BookingID, 20) END)", con);
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch
            {
            }
        }

        public static void Wire(Form cur, Button dash, Button jobs, Button status, Button repair, Button logout)
        {
            dash.Click += (s, e) => GoTo(cur, new MechanicDashboardForm());
            jobs.Click += (s, e) => GoTo(cur, new AssignedJobsForm());
            status.Click += (s, e) => GoTo(cur, new UpdateJobStatusForm());
            repair.Click += (s, e) => GoTo(cur, new RepairDetailsForm());
            logout.Click += (s, e) => Logout(cur);
        }

        public static void GoTo(Form cur, Form next)
        {
            if (cur.GetType() == next.GetType())
            {
                next.Dispose();
                return;
            }
            next.Show();
            cur.Hide();
        }

        private static void Logout(Form cur)
        {
            Session.Clear();
            LoginForm login = new LoginForm();
            login.Show();
            cur.Hide();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VehicleServiceCenter.Forms.Mechanic
{
    public partial class MechanicDashboardForm : Form
    {
        public MechanicDashboardForm()
        {
            InitializeComponent();
            MechanicNav.Wire(this, btnDashboard, btnAssignedJobs, btnUpdateStatus, btnRepairDetails, btnLogout);
        }

        private void MechanicDashboardForm_Load(object sender, EventArgs e)
        {
            lblLoggedIn.Text = "Logged in: " + Session.Username + " (Mechanic)";
            lblMyJobsCount.Text = CountJobs(null).ToString();
            lblInProgressCount.Text = CountJobs("In Progress").ToString();
            lblCompletedCount.Text = CountJobs("Completed").ToString();
            LoadData();
        }
        private void grpActive_Enter(object sender, EventArgs e)
        {

        }

        void LoadData()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT j.JobID, j.BookingID, c.CustomerName, b.VehicleNumber,
                         b.ServiceType, b.BookingDate AS AssignedDate,
                         j.Status, j.StartDate, j.CompletionDate
                  FROM Jobs j
                  JOIN Bookings b ON j.BookingID = b.BookingID
                  JOIN Customers c ON b.CustomerID = c.CustomerID
                  WHERE j.MechanicID = @m
                  ORDER BY j.JobID", con);
            da.SelectCommand.Parameters.AddWithValue("@m", Session.UserId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvActive.DataSource = dt;
        }

        private int CountJobs(string status)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            string sql = "SELECT COUNT(*) FROM Jobs WHERE MechanicID=@m";
            if (status != null) sql += " AND Status=@s";

            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@m", Session.UserId);
            if (status != null) cmd.Parameters.AddWithValue("@s", status);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {

        }

        private void grpActive_Enter_1(object sender, EventArgs e)
        {

        }
    }


    public static class MechanicNav
    {
        public static void Wire(Form cur, Button dash, Button jobs,
                                Button status, Button repair, Button logout)
        {
            dash.Click += (s, e) => GoTo(cur, new MechanicDashboardForm());
            jobs.Click += (s, e) => GoTo(cur, new AssignedJobsForm());
            status.Click += (s, e) => GoTo(cur, new UpdateJobStatusForm());
            repair.Click += (s, e) => GoTo(cur, new RepairDetailsForm());
            logout.Click += (s, e) => Logout(cur);
        }

        public static void GoTo(Form cur, Form next)
        {
            if (cur.GetType() == next.GetType()) { next.Dispose(); return; }
            next.FormClosed += (s, e) => Application.Exit();
            next.Show();
            cur.Hide();
        }

        private static void Logout(Form cur)
        {
            Session.Clear();
            LoginForm login = new LoginForm();
            login.FormClosed += (s, e) => Application.Exit();
            login.Show();
            cur.Hide();
        }
    }
}
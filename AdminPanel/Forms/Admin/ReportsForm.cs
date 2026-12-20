using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Admin
{
    public partial class ReportsForm : Form
    {
        private string currentUserName;

        public ReportsForm(string fullName = "Admin")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ReportID, ReportType, FromDate, ToDate, TotalAmount FROM Reports", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvReports.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (txtReportID.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Report ID!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                string calcQuery;
                if (cmbReportType.Text == "Revenue Report" || cmbReportType.Text == "Payment Report")
                    calcQuery = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Payments WHERE PaymentDate BETWEEN @from AND @to";
                else if (cmbReportType.Text == "Employee Salary Report")
                    calcQuery = "SELECT ISNULL(SUM(Salary), 0) FROM Employees";
                else
                    calcQuery = "SELECT ISNULL(SUM(ServicePrice), 0) FROM Services";

                SqlCommand cmdCalc = new SqlCommand(calcQuery, con);
                cmdCalc.Parameters.AddWithValue("@from", dtpFromDate.Value.Date);
                cmdCalc.Parameters.AddWithValue("@to", dtpToDate.Value.Date);
                decimal totalAmount = Convert.ToDecimal(cmdCalc.ExecuteScalar());

                SqlCommand cmdInsert = new SqlCommand(
                    "INSERT INTO Reports (ReportID, ReportType, FromDate, ToDate, TotalAmount) VALUES (@id, @type, @from, @to, @total)", con);
                cmdInsert.Parameters.AddWithValue("@id", txtReportID.Text.Trim());
                cmdInsert.Parameters.AddWithValue("@type", cmbReportType.Text);
                cmdInsert.Parameters.AddWithValue("@from", dtpFromDate.Value.Date);
                cmdInsert.Parameters.AddWithValue("@to", dtpToDate.Value.Date);
                cmdInsert.Parameters.AddWithValue("@total", totalAmount);
                cmdInsert.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Report Generated Successfully! Total: $" + totalAmount.ToString("N2"));
                LoadData();
                txtReportID.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReportID.Clear();
            cmbReportType.SelectedIndex = 0;
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
            LoadData();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new AdminDashboardForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            new ManageUsersForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManageEmployees_Click(object sender, EventArgs e)
        {
            new ManageEmployeesForm(currentUserName).Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}

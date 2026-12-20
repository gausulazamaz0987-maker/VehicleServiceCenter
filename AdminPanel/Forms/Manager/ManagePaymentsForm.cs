using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Manager
{
    public partial class ManagePaymentsForm : Form
    {
        private string currentUserName;

        public ManagePaymentsForm(string fullName = "Manager")
        {
            InitializeComponent();
            this.currentUserName = fullName;
            lblUser.Text = "Logged in: " + currentUserName + " (Manager)";
        }

        private void ManagePaymentsForm_Load(object sender, EventArgs e)
        {
            cmbPaymentMethod.SelectedIndex = 0;
            cmbPaymentStatus.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PaymentID, BookingID, CustomerName, TotalAmount, PaymentMethod, PaymentDate, PaymentStatus FROM Payments", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPayments.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtPaymentID.Clear();
            txtBookingID.Clear();
            txtCustomerName.Clear();
            txtTotalAmount.Clear();
            cmbPaymentMethod.SelectedIndex = 0;
            dtpPaymentDate.Value = DateTime.Today;
            cmbPaymentStatus.SelectedIndex = 0;
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtPaymentID.Text.Trim() == "" || txtBookingID.Text.Trim() == "" || txtCustomerName.Text.Trim() == "" || txtTotalAmount.Text.Trim() == "")
            {
                MessageBox.Show("Payment ID, Booking ID, Customer Name, and Total Amount are required!");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtTotalAmount.Text.Trim(), out amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Total Amount!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Payments (PaymentID, BookingID, CustomerName, TotalAmount, PaymentMethod, PaymentDate, PaymentStatus) VALUES (@id, @bookingId, @custName, @amount, @method, @date, @status)", con);
                cmd.Parameters.AddWithValue("@id", txtPaymentID.Text.Trim());
                cmd.Parameters.AddWithValue("@bookingId", txtBookingID.Text.Trim());
                cmd.Parameters.AddWithValue("@custName", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@method", cmbPaymentMethod.Text);
                cmd.Parameters.AddWithValue("@date", dtpPaymentDate.Value.Date);
                cmd.Parameters.AddWithValue("@status", cmbPaymentStatus.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Payment Inserted Successfully!");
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
            if (txtPaymentID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Payment to update!");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtTotalAmount.Text.Trim(), out amount) || amount < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Total Amount!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Payments SET BookingID=@bookingId, CustomerName=@custName, TotalAmount=@amount, PaymentMethod=@method, PaymentDate=@date, PaymentStatus=@status WHERE PaymentID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtPaymentID.Text.Trim());
                cmd.Parameters.AddWithValue("@bookingId", txtBookingID.Text.Trim());
                cmd.Parameters.AddWithValue("@custName", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@method", cmbPaymentMethod.Text);
                cmd.Parameters.AddWithValue("@date", dtpPaymentDate.Value.Date);
                cmd.Parameters.AddWithValue("@status", cmbPaymentStatus.Text);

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
            if (txtPaymentID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a Payment to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Payments WHERE PaymentID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtPaymentID.Text.Trim());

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
                    "SELECT PaymentID, BookingID, CustomerName, TotalAmount, PaymentMethod, PaymentDate, PaymentStatus FROM Payments WHERE PaymentID LIKE @s OR BookingID LIKE @s OR CustomerName LIKE @s OR PaymentStatus LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPayments.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvPayments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPayments.CurrentRow != null)
            {
                txtPaymentID.Text     = dgvPayments.CurrentRow.Cells["PaymentID"].Value != null ? dgvPayments.CurrentRow.Cells["PaymentID"].Value.ToString() : "";
                txtBookingID.Text     = dgvPayments.CurrentRow.Cells["BookingID"].Value != null ? dgvPayments.CurrentRow.Cells["BookingID"].Value.ToString() : "";
                txtCustomerName.Text  = dgvPayments.CurrentRow.Cells["CustomerName"].Value != null ? dgvPayments.CurrentRow.Cells["CustomerName"].Value.ToString() : "";
                txtTotalAmount.Text   = dgvPayments.CurrentRow.Cells["TotalAmount"].Value != null ? dgvPayments.CurrentRow.Cells["TotalAmount"].Value.ToString() : "";
                cmbPaymentMethod.Text = dgvPayments.CurrentRow.Cells["PaymentMethod"].Value != null ? dgvPayments.CurrentRow.Cells["PaymentMethod"].Value.ToString() : "Cash";
                if (dgvPayments.CurrentRow.Cells["PaymentDate"].Value != null && dgvPayments.CurrentRow.Cells["PaymentDate"].Value != DBNull.Value)
                {
                    dtpPaymentDate.Value = Convert.ToDateTime(dgvPayments.CurrentRow.Cells["PaymentDate"].Value);
                }
                cmbPaymentStatus.Text = dgvPayments.CurrentRow.Cells["PaymentStatus"].Value != null ? dgvPayments.CurrentRow.Cells["PaymentStatus"].Value.ToString() : "Pending";
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new ManagerDashboardForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManageServices_Click(object sender, EventArgs e)
        {
            new ManageServicesForm(currentUserName).Show();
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

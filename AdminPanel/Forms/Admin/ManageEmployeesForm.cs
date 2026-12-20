using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Admin
{
    public partial class ManageEmployeesForm : Form
    {
        private string currentUserName;

        public ManageEmployeesForm(string fullName = "Admin")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void ManageEmployeesForm_Load(object sender, EventArgs e)
        {
            cmbDesignation.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT EmployeeID, EmployeeName, Phone, Email, Address, Designation, Salary FROM Employees", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtEmployeeID.Clear();
            txtEmployeeName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbDesignation.SelectedIndex = 0;
            txtSalary.Clear();
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtEmployeeID.Text.Trim() == "" || txtEmployeeName.Text.Trim() == "")
            {
                MessageBox.Show("Employee ID and Name are required!");
                return;
            }

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text.Trim(), out salary))
            {
                MessageBox.Show("Please enter a valid number for Salary!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Employees (EmployeeID, EmployeeName, Phone, Email, Address, Designation, Salary) VALUES (@id, @name, @phone, @email, @address, @designation, @salary)", con);
                cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtEmployeeName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@designation", cmbDesignation.Text);
                cmd.Parameters.AddWithValue("@salary", salary);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Employee Inserted Successfully!");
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
            if (txtEmployeeID.Text.Trim() == "")
            {
                MessageBox.Show("Please select an Employee to update!");
                return;
            }

            decimal salary;
            if (!decimal.TryParse(txtSalary.Text.Trim(), out salary))
            {
                MessageBox.Show("Please enter a valid number for Salary!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Employees SET EmployeeName=@name, Phone=@phone, Email=@email, Address=@address, Designation=@designation, Salary=@salary WHERE EmployeeID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtEmployeeName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@designation", cmbDesignation.Text);
                cmd.Parameters.AddWithValue("@salary", salary);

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
            if (txtEmployeeID.Text.Trim() == "")
            {
                MessageBox.Show("Please select an Employee to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Employees WHERE EmployeeID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim());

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
                    "SELECT EmployeeID, EmployeeName, Phone, Email, Address, Designation, Salary FROM Employees WHERE EmployeeID LIKE @s OR EmployeeName LIKE @s OR Designation LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEmployees.CurrentRow != null)
            {
                txtEmployeeID.Text   = dgvEmployees.CurrentRow.Cells["EmployeeID"].Value.ToString();
                txtEmployeeName.Text = dgvEmployees.CurrentRow.Cells["EmployeeName"].Value.ToString();
                txtPhone.Text        = dgvEmployees.CurrentRow.Cells["Phone"].Value.ToString();
                txtEmail.Text        = dgvEmployees.CurrentRow.Cells["Email"].Value.ToString();
                txtAddress.Text      = dgvEmployees.CurrentRow.Cells["Address"].Value.ToString();
                cmbDesignation.Text  = dgvEmployees.CurrentRow.Cells["Designation"].Value.ToString();
                txtSalary.Text       = dgvEmployees.CurrentRow.Cells["Salary"].Value.ToString();
            }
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

        private void btnReports_Click(object sender, EventArgs e)
        {
            new ReportsForm(currentUserName).Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void lblDesignation_Click(object sender, EventArgs e)
        {

        }
    }
}

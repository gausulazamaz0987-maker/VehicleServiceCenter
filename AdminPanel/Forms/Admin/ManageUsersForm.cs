using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Admin
{
    public partial class ManageUsersForm : Form
    {
        private string currentUserName;

        public ManageUsersForm(string fullName = "Admin")
        {
            InitializeComponent();
            this.currentUserName = fullName;
        }

        private void ManageUsersForm_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0;
            LoadData();
        }

        void LoadData()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter("SELECT UserID, FullName, Username, Password, Role FROM Users", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        void ClearFields()
        {
            txtUserID.Clear();
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = 0;
            txtSearch.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtUserID.Text.Trim() == "" || txtFullName.Text.Trim() == "" || txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users (UserID, FullName, Username, Password, Role) VALUES (@id, @fullName, @username, @password, @role)", con);
                cmd.Parameters.AddWithValue("@id", txtUserID.Text.Trim());
                cmd.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("User Inserted Successfully!");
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
            if (txtUserID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a User to update!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Users SET FullName=@fullName, Username=@username, Password=@password, Role=@role WHERE UserID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtUserID.Text.Trim());
                cmd.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@role", cmbRole.Text);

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
            if (txtUserID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a User to delete!");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtUserID.Text.Trim());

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
                    "SELECT UserID, FullName, Username, Password, Role FROM Users WHERE UserID LIKE @s OR FullName LIKE @s OR Username LIKE @s", con);
                cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.CurrentRow != null)
            {
                txtUserID.Text   = dgvUsers.CurrentRow.Cells["UserID"].Value.ToString();
                txtFullName.Text = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
                txtUsername.Text = dgvUsers.CurrentRow.Cells["Username"].Value.ToString();
                txtPassword.Text = dgvUsers.CurrentRow.Cells["Password"].Value.ToString();
                cmbRole.Text     = dgvUsers.CurrentRow.Cells["Role"].Value.ToString();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new AdminDashboardForm(currentUserName).Show();
            this.Hide();
        }

        private void btnManageEmployees_Click(object sender, EventArgs e)
        {
            new ManageEmployeesForm(currentUserName).Show();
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
    }
}

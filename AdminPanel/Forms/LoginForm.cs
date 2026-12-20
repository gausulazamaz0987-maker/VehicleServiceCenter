using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;
using VehicleServiceCenter.Forms.Admin;
using VehicleServiceCenter.Forms.Manager;
using VehicleServiceCenter.Forms.Mechanic;
using VehicleServiceCenter.Forms.Receptionist;

namespace VehicleServiceCenter.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Username and Password!");
                return;
            }

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT UserID, FullName, Role FROM Users WHERE Username=@username AND Password=@password", con);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string userId = dr["UserID"].ToString();
                    string fullName = dr["FullName"].ToString();
                    string role = dr["Role"].ToString();
                    dr.Close();
                    con.Close();

                    Session.UserId = userId;
                    Session.Username = fullName;
                    Session.Role = role;

                    if (role == "Admin")
                    {
                        AdminDashboardForm dash = new AdminDashboardForm(fullName);
                        dash.Show();
                        this.Hide();
                    }
                    else if (role == "Manager")
                    {
                        ManagerDashboardForm dash = new ManagerDashboardForm(fullName);
                        dash.Show();
                        this.Hide();
                    }
                    else if (role == "Receptionist")
                    {
                        ReceptionistDashboardForm dash = new ReceptionistDashboardForm(fullName);
                        dash.Show();
                        this.Hide();
                    }
                    else if (role == "Mechanic")
                    {
                        MechanicDashboardForm dash = new MechanicDashboardForm(fullName);
                        dash.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Welcome " + fullName + " (" + role + ")!");
                    }
                }
                else
                {
                    dr.Close();
                    con.Close();
                    MessageBox.Show("Invalid Username or Password!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

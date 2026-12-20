using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using VehicleServiceCenter.Database;

namespace VehicleServiceCenter.Forms.Mechanic
{
    public partial class RepairDetailsForm : Form
    {
        public RepairDetailsForm()
        {
            InitializeComponent();
            MechanicNav.Wire(this, btnDashboard, btnAssignedJobs, btnUpdateStatus, btnRepairDetails, btnLogout);
            txtPartsCost.TextChanged += CalcTotal;
            txtLaborCost.TextChanged += CalcTotal;
        }

        private void RepairDetailsForm_Load(object sender, EventArgs e)
        {
            string displayUser = string.IsNullOrEmpty(Session.Username) ? "Mechanic" : Session.Username;
            lblLoggedIn.Text = "Logged in: " + displayUser + " (Mechanic)";
            dgvRepairs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            MechanicNav.SyncBookingsToJobs();
            txtRepairId.Text = NextRepairId();
            LoadRepairs();
        }

        private decimal Money(string text)
        {
            decimal d;
            decimal.TryParse(text, out d);
            return d;
        }

        private void CalcTotal(object sender, EventArgs e)
        {
            txtTotalCost.Text = (Money(txtPartsCost.Text) + Money(txtLaborCost.Text)).ToString("0.##");
        }

        private string NextRepairId()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) + 1 FROM RepairDetails", con);
                int next = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                return "R" + next.ToString("000");
            }
            catch
            {
                return "R001";
            }
        }

        void LoadRepairs()
        {
            try
            {
                SqlConnection con = DbConnection.GetConnection();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT RepairID, JobID, PartsUsed, RepairDescription, PartsCost, LaborCost, TotalCost FROM RepairDetails ORDER BY RepairID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRepairs.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (txtRepairId.Text.Trim() == "" || txtJobId.Text.Trim() == "" || txtPartsUsed.Text.Trim() == "")
            {
                MessageBox.Show("Repair ID, Job ID, and Parts Used are required.");
                return false;
            }
            decimal p, l;
            if (!decimal.TryParse(txtPartsCost.Text, out p) || !decimal.TryParse(txtLaborCost.Text, out l) || p < 0 || l < 0)
            {
                MessageBox.Show("Enter valid costs (numbers, 0 or more).");
                return false;
            }
            return true;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                decimal pc = Money(txtPartsCost.Text);
                decimal lc = Money(txtLaborCost.Text);

                SqlConnection con = DbConnection.GetConnection();
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO RepairDetails (RepairID, JobID, PartsUsed, RepairDescription, PartsCost, LaborCost, TotalCost) VALUES (@id, @job, @parts, @desc, @pc, @lc, @tc)", con);
                cmd.Parameters.AddWithValue("@id", txtRepairId.Text.Trim());
                cmd.Parameters.AddWithValue("@job", txtJobId.Text.Trim());
                cmd.Parameters.AddWithValue("@parts", txtPartsUsed.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@pc", pc);
                cmd.Parameters.AddWithValue("@lc", lc);
                cmd.Parameters.AddWithValue("@tc", pc + lc);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Repair Details Inserted Successfully!");
                LoadRepairs();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                decimal pc = Money(txtPartsCost.Text);
                decimal lc = Money(txtLaborCost.Text);

                SqlConnection con = DbConnection.GetConnection();
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE RepairDetails SET JobID=@job, PartsUsed=@parts, RepairDescription=@desc, PartsCost=@pc, LaborCost=@lc, TotalCost=@tc WHERE RepairID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtRepairId.Text.Trim());
                cmd.Parameters.AddWithValue("@job", txtJobId.Text.Trim());
                cmd.Parameters.AddWithValue("@parts", txtPartsUsed.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@pc", pc);
                cmd.Parameters.AddWithValue("@lc", lc);
                cmd.Parameters.AddWithValue("@tc", pc + lc);
                int n = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(n > 0 ? "Updated Successfully!" : "No record updated!");
                LoadRepairs();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRepairId.Text.Trim() == "")
            {
                MessageBox.Show("Select a repair from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this repair record?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                SqlConnection con = DbConnection.GetConnection();
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM RepairDetails WHERE RepairID=@id", con);
                cmd.Parameters.AddWithValue("@id", txtRepairId.Text.Trim());
                int n = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(n > 0 ? "Deleted Successfully!" : "No record deleted!");
                LoadRepairs();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            LoadRepairs();
        }

        private void ClearForm()
        {
            txtJobId.Clear();
            txtPartsUsed.Clear();
            txtDescription.Clear();
            txtPartsCost.Clear();
            txtLaborCost.Clear();
            txtTotalCost.Clear();
            txtRepairId.Text = NextRepairId();
        }

        private void dgvRepairs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvRepairs.Rows[e.RowIndex];
            txtRepairId.Text    = r.Cells["RepairID"].Value != null ? r.Cells["RepairID"].Value.ToString() : "";
            txtJobId.Text       = r.Cells["JobID"].Value != null ? r.Cells["JobID"].Value.ToString() : "";
            txtPartsUsed.Text   = r.Cells["PartsUsed"].Value != null ? r.Cells["PartsUsed"].Value.ToString() : "";
            txtDescription.Text = r.Cells["RepairDescription"].Value != null ? r.Cells["RepairDescription"].Value.ToString() : "";
            txtPartsCost.Text   = r.Cells["PartsCost"].Value != null ? r.Cells["PartsCost"].Value.ToString() : "";
            txtLaborCost.Text   = r.Cells["LaborCost"].Value != null ? r.Cells["LaborCost"].Value.ToString() : "";
        }

        private void grpRepair_Enter(object sender, EventArgs e)
        {
        }
    }
}

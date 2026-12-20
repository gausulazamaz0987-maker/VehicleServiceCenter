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
            lblLoggedIn.Text = "Logged in: " + Session.Username + " (Mechanic)";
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
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(MAX(CAST(SUBSTRING(RepairID,2,10) AS INT)),0)+1 FROM Repairs", con);
            int next = (int)cmd.ExecuteScalar();
            con.Close();
            return "R" + next.ToString("000");
        }

        void LoadRepairs()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT r.RepairID, r.JobID, r.PartsUsed, r.RepairDescription,
                         r.PartsCost, r.LaborCost, r.TotalCost
                  FROM Repairs r JOIN Jobs j ON r.JobID = j.JobID
                  WHERE j.MechanicID=@m ORDER BY r.RepairID", con);
            da.SelectCommand.Parameters.AddWithValue("@m", Session.UserId);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvRepairs.DataSource = dt;
        }

        private bool ValidateInput()
        {
            if (txtJobId.Text.Trim() == "" || txtPartsUsed.Text.Trim() == "")
            {
                MessageBox.Show("Job ID and Parts Used are required.");
                return false;
            }
            decimal p, l;
            if (!decimal.TryParse(txtPartsCost.Text, out p) ||
                !decimal.TryParse(txtLaborCost.Text, out l) || p < 0 || l < 0)
            {
                MessageBox.Show("Enter valid costs (numbers, 0 or more).");
                return false;
            }
            return true;
        }

        private bool JobIsMine(string jobId)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Jobs WHERE JobID=@j AND MechanicID=@m", con);
            cmd.Parameters.AddWithValue("@j", jobId);
            cmd.Parameters.AddWithValue("@m", Session.UserId);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        
        private void RunWrite(string sql, string okMessage)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;User ID=sa;Password=12345@54321;");
            try
            {
                decimal pc = Money(txtPartsCost.Text);
                decimal lc = Money(txtLaborCost.Text);

                con.Open();
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", txtRepairId.Text);
                cmd.Parameters.AddWithValue("@job", txtJobId.Text.Trim());
                cmd.Parameters.AddWithValue("@parts", txtPartsUsed.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@pc", pc);
                cmd.Parameters.AddWithValue("@lc", lc);
                cmd.Parameters.AddWithValue("@tc", pc + lc);
                int n = cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show(n > 0 ? okMessage : "Nothing changed. Check the Repair ID.");
                ClearForm();
                LoadRepairs();
            }
            catch (SqlException ex)
            {
                con.Close();
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            if (!JobIsMine(txtJobId.Text.Trim()))
            {
                MessageBox.Show("This Job ID is not in your assigned jobs.");
                return;
            }
            txtRepairId.Text = NextRepairId();
            RunWrite("INSERT INTO Repairs(RepairID,JobID,PartsUsed,RepairDescription,PartsCost,LaborCost,TotalCost) VALUES(@id,@job,@parts,@desc,@pc,@lc,@tc)", "Repair saved.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            if (!JobIsMine(txtJobId.Text.Trim()))
            {
                MessageBox.Show("This Job ID is not in your assigned jobs.");
                return;
            }
            RunWrite("UPDATE Repairs SET JobID=@job, PartsUsed=@parts, RepairDescription=@desc, PartsCost=@pc, LaborCost=@lc, TotalCost=@tc WHERE RepairID=@id", "Repair updated.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRepairs.CurrentRow == null || txtRepairId.Text == "")
            {
                MessageBox.Show("Select a repair from the table first.");
                return;
            }
            if (MessageBox.Show("Delete this repair record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            RunWrite("DELETE FROM Repairs WHERE RepairID=@id", "Repair deleted.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtJobId.Clear(); txtPartsUsed.Clear(); txtDescription.Clear();
            txtPartsCost.Clear(); txtLaborCost.Clear(); txtTotalCost.Clear();
            txtRepairId.Text = NextRepairId();
        }

        private void dgvRepairs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvRepairs.Rows[e.RowIndex];
            txtRepairId.Text = r.Cells["RepairID"].Value.ToString();
            txtJobId.Text = r.Cells["JobID"].Value.ToString();
            txtPartsUsed.Text = r.Cells["PartsUsed"].Value.ToString();
            txtDescription.Text = r.Cells["RepairDescription"].Value.ToString();
            txtPartsCost.Text = r.Cells["PartsCost"].Value.ToString();
            txtLaborCost.Text = r.Cells["LaborCost"].Value.ToString();
        }

        private void grpRepair_Enter(object sender, EventArgs e)
        {

        }
    }
}
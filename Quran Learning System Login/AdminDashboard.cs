using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quran_Learning_System_Login
{
    public partial class AdminDashboard : Form
    {
        string conStr = @"Data Source=DESKTOP-I719BU7\SQLEXPRESS;
                          Initial Catalog=QuranLearningSystem;
                          Integrated Security=True;
                          TrustServerCertificate=True";

        const int TOTAL_SURAHS = 114;
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access Denied ❌");
                this.Close();
            }
            StyleGrid();
            LoadAllUsersProgress();
        }
        void StyleGrid()
        {
            dgvUsersProgress.ReadOnly = true;
            dgvUsersProgress.AllowUserToAddRows = false;
            dgvUsersProgress.AllowUserToDeleteRows = false;
            dgvUsersProgress.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsersProgress.MultiSelect = false;
            dgvUsersProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsersProgress.RowTemplate.Height = 35;
            dgvUsersProgress.RowHeadersVisible = false;

            dgvUsersProgress.EnableHeadersVisualStyles = false;
            dgvUsersProgress.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            dgvUsersProgress.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvUsersProgress.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);

            dgvUsersProgress.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(174, 214, 241);
            dgvUsersProgress.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.Black;


            dgvUsersProgress.DefaultCellStyle.Font =
       new System.Drawing.Font("Segoe UI", 10);

            dgvUsersProgress.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(174, 214, 241);
            dgvUsersProgress.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.Black;
        }

        // ================= LOAD USERS + PROGRESS =================
        void LoadAllUsersProgress(string search = "")
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                string query = @"
SELECT 
    u.UserId,
    u.FullName,
    u.UserName,

    COUNT(DISTINCT CASE WHEN up.Status = 2 THEN up.SurahIndex END) AS CompletedSurahs,

    CAST(
        (
            COUNT(CASE WHEN up.Status = 2 THEN 1 END) * 100.0 +
            COUNT(CASE WHEN up.Status = 1 THEN 1 END) * 50.0
        ) / 114.0
    AS DECIMAL(5,1)) AS AveragePercent

FROM Users u
LEFT JOIN UserProgress up ON u.UserId = up.UserId
WHERE u.Role = 'User'
  AND (
        @search = ''
        OR u.FullName LIKE @search + '%'
      )
GROUP BY u.UserId, u.FullName, u.UserName
ORDER BY u.FullName;
";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", search);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvUsersProgress.DataSource = dt;

                dgvUsersProgress.Columns["UserId"].HeaderText = "ID";
                dgvUsersProgress.Columns["FullName"].HeaderText = "Full Name";
                dgvUsersProgress.Columns["UserName"].HeaderText = "Username";
                dgvUsersProgress.Columns["CompletedSurahs"].HeaderText = "Surahs Completed";
                dgvUsersProgress.Columns["AveragePercent"].HeaderText = "Average of surahs users listened %";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonrestrt_Click(object sender, EventArgs e)
        {
            if (dgvUsersProgress.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            int userId = Convert.ToInt32(dgvUsersProgress.SelectedRows[0].Cells["UserId"].Value);
            string name = dgvUsersProgress.SelectedRows[0].Cells["FullName"].Value.ToString();

            DialogResult dr = MessageBox.Show(
                $"Are you sure you want to delete:\n{name} ?\n\nAll progress will be removed.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                // Delete progress first
                SqlCommand c1 = new SqlCommand(
                    @"DELETE FROM UserProgress WHERE UserId=@u", con);
                c1.Parameters.AddWithValue("@u", userId);
                c1.ExecuteNonQuery();

                // Delete user
                SqlCommand c2 = new SqlCommand(
                    @"DELETE FROM Users WHERE UserId=@u", con);
                c2.Parameters.AddWithValue("@u", userId);
                c2.ExecuteNonQuery();

                MessageBox.Show("User deleted successfully ✔");

                LoadAllUsersProgress();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvUsersProgress_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void Exit_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadAllUsersProgress(txtSearch.Text.Trim());
        }
    }
}

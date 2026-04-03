using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Quran_Learning_System_Login
{
    public partial class UserDashboard : Form
    {
        string conStr = @"Data Source=DESKTOP-I719BU7\SQLEXPRESS;
                          Initial Catalog=QuranLearningSystem;
                          Integrated Security=True;
                          TrustServerCertificate=True";

        const int TOTAL_SURAHS = 114;
        string[] SurahNames =
{
    "الفاتحة - Al-Fatiha","البقرة - Al-Baqarah","آل عمران - Aal-Imran","النساء - An-Nisa",
    "المائدة - Al-Ma'idah","الأنعام - Al-An'am","الأعراف - Al-A'raf","الأنفال - Al-Anfal",
    "التوبة - At-Tawbah","يونس - Yunus","هود - Hud","يوسف - Yusuf","الرعد - Ar-Ra'd",
    "إبراهيم - Ibrahim","الحجر - Al-Hijr","النحل - An-Nahl","الإسراء - Al-Isra",
    "الكهف - Al-Kahf","مريم - Maryam","طه - Ta-Ha","الأنبياء - Al-Anbiya","الحج - Al-Hajj",
    "المؤمنون - Al-Mu'minun","النور - An-Nur","الفرقان - Al-Furqan","الشعراء - Ash-Shu'ara",
    "النمل - An-Naml","القصص - Al-Qasas","العنكبوت - Al-Ankabut","الروم - Ar-Rum",
    "لقمان - Luqman","السجدة - As-Sajdah","الأحزاب - Al-Ahzab","سبإ - Saba",
    "فاطر - Fatir","يس - Ya-Sin","الصافات - As-Saffat","ص - Sad","الزمر - Az-Zumar",
    "غافر - Ghafir","فصلت - Fussilat","الشورى - Ash-Shura","الزخرف - Az-Zukhruf",
    "الدخان - Ad-Dukhan","الجاثية - Al-Jathiyah","الأحقاف - Al-Ahqaf","محمد - Muhammad",
    "الفتح - Al-Fath","الحجرات - Al-Hujurat","ق - Qaf","الذاريات - Adh-Dhariyat",
    "الطور - At-Tur","النجم - An-Najm","القمر - Al-Qamar","الرحمن - Ar-Rahman",
    "الواقعة - Al-Waqi'ah","الحديد - Al-Hadid","المجادلة - Al-Mujadilah","الحشر - Al-Hashr",
    "الممتحنة - Al-Mumtahanah","الصف - As-Saff","الجمعة - Al-Jumu'ah","المنافقون - Al-Munafiqun",
    "التغابن - At-Taghabun","الطلاق - At-Talaq","التحريم - At-Tahrim","الملك - Al-Mulk",
    "القلم - Al-Qalam","الحاقة - Al-Haqqah","المعارج - Al-Ma'arij","نوح - Nuh",
    "الجن - Al-Jinn","المزمل - Al-Muzzammil","المدثر - Al-Muddaththir","القيامة - Al-Qiyamah",
    "الإنسان - Al-Insan","المرسلات - Al-Mursalat","النبأ - An-Naba","النازعات - An-Nazi'at",
    "عبس - Abasa","التكوير - At-Takwir","الإنفطار - Al-Infitar","المطففين - Al-Mutaffifin",
    "الإنشقاق - Al-Inshiqaq","البروج - Al-Buruj","الطارق - At-Tariq","الأعلى - Al-A'la",
    "الغاشية - Al-Ghashiyah","الفجر - Al-Fajr","البلد - Al-Balad","الشمس - Ash-Shams",
    "الليل - Al-Layl","الضحى - Ad-Duha","الشرح - Ash-Sharh","التين - At-Tin",
    "العلق - Al-Alaq","القدر - Al-Qadr","البينة - Al-Bayyinah","الزلزلة - Az-Zalzalah",
    "العاديات - Al-Adiyat","القارعة - Al-Qari'ah","التكاثر - At-Takathur","العصر - Al-Asr",
    "الهمزة - Al-Humazah","الفيل - Al-Fil","قريش - Quraysh","الماعون - Al-Ma'un",
    "الكوثر - Al-Kawthar","الكافرون - Al-Kafirun","النصر - An-Nasr","المسد - Al-Masad",
    "الإخلاص - Al-Ikhlas","الفلق - Al-Falaq","الناس - An-Nas"
};

        public UserDashboard()
        {
            InitializeComponent();
            this.Activated += UserDashboard_Activated;
        }

        private void UserDashboard_Load(object sender, EventArgs e)
        {
            if (Session.Role != "User")
            {
                MessageBox.Show("Access Denied ❌");
                this.Close();
            }



            LoadUserInfo();
            LoadProgressSummary();
            UpdateStartResumeButton();
            LoadCompletedSurahs(); // ✅
        }

        private void UserDashboard_Activated(object sender, EventArgs e)
        {
            LoadProgressSummary();
            UpdateStartResumeButton();
            LoadCompletedSurahs(); // ✅
        }

        // ================= USER INFO =================
        void LoadUserInfo()
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT FirstName, LastName 
                      FROM Users 
                      WHERE UserId=@u", con);

                cmd.Parameters.AddWithValue("@u", Session.UserId);

                using SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    lblWelcome.Text = $"Welcome, {rd["FirstName"]} {rd["LastName"]}!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= PROGRESS SUMMARY =================
        void LoadProgressSummary()
        {
            try
            {
                int completed = 0;
                int inProgress = 0;
                double averagePercent = 0;

                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                // COMPLETED
                SqlCommand c1 = new SqlCommand(
@"SELECT COUNT(DISTINCT SurahIndex)
  FROM UserProgress
  WHERE UserId=@u AND Status=2", con);

                c1.Parameters.AddWithValue("@u", Session.UserId);
                completed = Convert.ToInt32(c1.ExecuteScalar());

                // IN PROGRESS
                SqlCommand c2 = new SqlCommand(
@"SELECT COUNT(DISTINCT SurahIndex)
  FROM UserProgress
  WHERE UserId=@u AND Status=1", con);

                c2.Parameters.AddWithValue("@u", Session.UserId);
                inProgress = Convert.ToInt32(c2.ExecuteScalar());

                // AVERAGE %
                SqlCommand c3 = new SqlCommand(
@"SELECT
 (COUNT(CASE WHEN Status=2 THEN 1 END) * 100.0 +
  COUNT(CASE WHEN Status=1 THEN 1 END) * 50.0) / 114.0
 FROM (
     SELECT DISTINCT SurahIndex, Status
     FROM UserProgress
     WHERE UserId=@u
 ) t", con);

                c3.Parameters.AddWithValue("@u", Session.UserId);

                object r = c3.ExecuteScalar();
                averagePercent = r == DBNull.Value ? 0 : Math.Round(Convert.ToDouble(r), 1);

                lblProgress.Text =
                    $"You have completed {completed} Surahs.\n" +
                    $"{(inProgress > 0 ? "Some Surahs are still in progress.\n" : "")}" +
                    $"Overall listening progress is {averagePercent}% of the Qur'an.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ================= COMPLETED SURAHS LIST =================
      void LoadCompletedSurahs()
{
    try
    {
        using SqlConnection con = new SqlConnection(conStr);
        con.Open();

        SqlCommand cmd = new SqlCommand(
@"SELECT DISTINCT SurahIndex
  FROM UserProgress
  WHERE UserId = @u AND Status = 2
  ORDER BY SurahIndex", con);

        cmd.Parameters.AddWithValue("@u", Session.UserId);

        SqlDataReader rd = cmd.ExecuteReader();

        DataTable dt = new DataTable();
        dt.Columns.Add("Completed Surahs");

        while (rd.Read())
        {
            int index = Convert.ToInt32(rd["SurahIndex"]);
            if (index >= 1 && index <= 114)
            {
                dt.Rows.Add(SurahNames[index - 1]);
            }
        }

        dgvCompletedSurahs.DataSource = dt;
        StyleCompletedSurahsGrid();
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }
}


        // ================= DATAGRIDVIEW STYLE =================
        void StyleCompletedSurahsGrid()
        {
            dgvCompletedSurahs.BackgroundColor = Color.White;
            dgvCompletedSurahs.BorderStyle = BorderStyle.None;
            dgvCompletedSurahs.RowHeadersVisible = false;
            dgvCompletedSurahs.ReadOnly = true;

            dgvCompletedSurahs.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(0, 150, 136); // teal
            dgvCompletedSurahs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCompletedSurahs.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 16, FontStyle.Bold);

            dgvCompletedSurahs.EnableHeadersVisualStyles = false;

            dgvCompletedSurahs.DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvCompletedSurahs.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(224, 242, 241);
            dgvCompletedSurahs.DefaultCellStyle.SelectionForeColor = Color.Black;

            if (dgvCompletedSurahs.Columns.Count > 0)
            {
                dgvCompletedSurahs.Columns[0].Width = 120;
                dgvCompletedSurahs.Columns[0].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
        }

        // ================= BUTTONS =================
        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Exit_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonrestrt_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show(
                "Are you sure you want to restart learning?\nAll your progress will be deleted.",
                "Confirm Restart",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    @"DELETE FROM UserProgress WHERE UserId = @u", con);

                cmd.Parameters.AddWithValue("@u", Session.UserId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Learning progress has been reset.");

                LoadProgressSummary();
                UpdateStartResumeButton();
                LoadCompletedSurahs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void UpdateStartResumeButton()
        {
            using SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
@"SELECT COUNT(*) 
  FROM UserProgress 
  WHERE UserId = @u", con);

            cmd.Parameters.AddWithValue("@u", Session.UserId);

            int count = Convert.ToInt32(cmd.ExecuteScalar());
            btnStart.Text = count > 0 ? "Resume Learning" : "Start Learning";
        }

        private void dgvCompletedSurahs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}

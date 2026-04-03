using Microsoft.Data.SqlClient;
using NAudio.Wave;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static Quran_Learning_System_Login.Ali_Jaabir_Alsaeedi;

namespace Quran_Learning_System_Login
{
    public partial class Ali_Jaabir_Alsaeedi : Form
    {
        string conStr = @"Data Source=DESKTOP-I719BU7\SQLEXPRESS;
                          Initial Catalog=QuranLearningSystem;
                          Integrated Security=True;
                          TrustServerCertificate=True";

        WaveOutEvent outputDevice;
        AudioFileReader audioFile;

        bool isPlaying = false;
        bool isRepeating = false;
        bool completedMarked = false;
        int currentIndex = -1;

        string basePath = @"C:\Users\HP\Documents\Shiiq's\Ali-Jabir";

        System.Windows.Forms.Timer timer1;

        Dictionary<int, SurahInfo> surahInfoMap = new Dictionary<int, SurahInfo>();
        public Ali_Jaabir_Alsaeedi()
        {
            InitializeComponent();
            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 500;
            timer1.Tick += Timer1_Tick;

            this.Load += Ali_Jaabir_Alsaeedi_Load;
        }
        public class SurahInfo
        {
            public string Name { get; set; }
            public string Revelation { get; set; }
            public int Ayahs { get; set; }
        }
        private void Ali_Jaabir_Alsaeedi_Load(object sender, EventArgs e)
        {
            grpSurahs.Items.Clear();
            surahInfoMap.Clear();

            string[] surahs =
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

            int[] ayaat =
            {
                7,286,200,176,120,165,206,75,129,109,123,111,43,52,99,128,111,110,98,135,
                112,78,118,64,77,227,93,88,69,60,34,30,73,54,45,83,182,88,75,85,
                54,53,89,59,37,35,38,29,18,45,60,49,62,55,78,96,29,22,24,13,
                14,11,11,18,12,12,30,52,52,44,28,28,20,56,40,31,50,40,
                46,42,29,19,36,25,22,17,19,26,30,20,15,21,11,8,
                8,19,5,8,8,11,11,8,3,9,5,4,7,3,6,3,5,4,5,6
            };
            string[] revelation =
            {
    "Makki","Madani","Madani","Madani","Madani",
    "Makki","Makki","Madani","Madani","Makki",
    "Makki","Makki","Madani","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Madani","Makki","Madani","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Madani","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Madani","Madani","Madani","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Madani","Madani","Madani",
    "Madani","Madani","Madani","Madani","Madani",
    "Madani","Madani","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Madani","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Madani","Madani","Madani","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki","Makki",
    "Makki","Makki","Makki","Makki"
};
            int total = Math.Min(surahs.Length, ayaat.Length);

            for (int i = 0; i < total; i++)
            {
                grpSurahs.Items.Add(surahs[i]);

                bool isMadani =
                    i == 1 || i == 2 || i == 3 || i == 4 || i == 7 || i == 8 ||
                    i == 22 || i == 24 || i == 33 || i == 47 || i == 48 ||
                    i == 49 || i == 57 || i == 58 || i == 59 || i == 60 ||
                    i == 61 || i == 62 || i == 63 || i == 64 || i == 65;

                surahInfoMap[i] = new SurahInfo
                {
                    Name = surahs[i],
                    Revelation = isMadani ? "Madani" : "Makki",
                    Ayahs = ayaat[i]
                };
            }

            time1.Text = "00:00:00";
            time2.Text = "00:00:00";
            progressBar.Minimum = 0;
            progressBar.Value = 0;
            LoadLastProgress();
        }

        private void LoadLastProgress()
        {
            using SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 SurahIndex
          FROM UserProgress
          WHERE UserId = @u AND Status = 1
          ORDER BY SurahIndex DESC", con);

            cmd.Parameters.AddWithValue("@u", Session.UserId);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                int dbIndex = Convert.ToInt32(result);   // 1-based
                int listIndex = dbIndex - 1;             // 0-based

                if (listIndex >= 0 && listIndex < grpSurahs.Items.Count)
                    grpSurahs.SelectedIndex = listIndex;
            }
        }



        void UpdateSurahStatus(int index, int newStatus)
        {
            try
            {
                using SqlConnection con = new SqlConnection(conStr);
                con.Open();

                SqlCommand checkCmd = new SqlCommand(
                    @"SELECT Status 
              FROM UserProgress 
              WHERE UserId=@u AND SurahIndex=@s", con);

                checkCmd.Parameters.AddWithValue("@u", Session.UserId);
                checkCmd.Parameters.AddWithValue("@s", index + 1);

                object existing = checkCmd.ExecuteScalar();

                if (existing != null)
                {
                    int oldStatus = Convert.ToInt32(existing);

                    // ❗ ha hoos u dhigin haddii uu hore u Completed yahay
                    if (oldStatus == 2)
                        return;

                    SqlCommand updateCmd = new SqlCommand(
                        @"UPDATE UserProgress 
                  SET Status=@st 
                  WHERE UserId=@u AND SurahIndex=@s", con);

                    updateCmd.Parameters.AddWithValue("@u", Session.UserId);
                    updateCmd.Parameters.AddWithValue("@s", index + 1);
                    updateCmd.Parameters.AddWithValue("@st", newStatus);
                    updateCmd.ExecuteNonQuery();
                }
                else if (newStatus != 0)
                {
                    SqlCommand insertCmd = new SqlCommand(
                        @"INSERT INTO UserProgress (UserId, SurahIndex, Status)
                  VALUES (@u, @s, @st)", con);

                    insertCmd.Parameters.AddWithValue("@u", Session.UserId);
                    insertCmd.Parameters.AddWithValue("@s", index + 1);
                    insertCmd.Parameters.AddWithValue("@st", newStatus);
                    insertCmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Status error: " + ex.Message);
            }
        }

        int GetSurahStatus(int index)
        {
            using SqlConnection con = new SqlConnection(conStr);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                @"SELECT Status 
          FROM UserProgress
          WHERE UserId=@u AND SurahIndex=@s", con);

            cmd.Parameters.AddWithValue("@u", Session.UserId);
            cmd.Parameters.AddWithValue("@s", index + 1);

            object r = cmd.ExecuteScalar();
            return r == null ? 0 : Convert.ToInt32(r);
        }

        void PlaySurah(int index)
        {
            StopAudio();
            completedMarked = false;

            if (index < 0) return;

            currentIndex = index;

            if (GetSurahStatus(index) != 2)
                UpdateSurahStatus(index, 1); // In Progress

            string file = Path.Combine(basePath, (index + 1).ToString("000") + ".mp3");
            if (!File.Exists(file)) return;

            audioFile = new AudioFileReader(file);
            outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.Play();

            isPlaying = true;
            btnPlay.Text = "⏸ Pause";

            progressBar.Maximum = (int)audioFile.TotalTime.TotalSeconds;
            progressBar.Value = 0;

            time2.Text = audioFile.TotalTime.ToString(@"hh\:mm\:ss");
            timer1.Start();
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile == null) return;

            int cur = (int)audioFile.CurrentTime.TotalSeconds;
            progressBar.Value = Math.Min(cur, progressBar.Maximum);
            time1.Text = audioFile.CurrentTime.ToString(@"hh\:mm\:ss");

            if (cur >= progressBar.Maximum && !completedMarked)
            {
                completedMarked = true;
                UpdateSurahStatus(currentIndex, 2); // Completed
                timer1.Stop();

                if (isRepeating)
                    PlaySurah(currentIndex);
                else if (currentIndex < grpSurahs.Items.Count - 1)
                    grpSurahs.SelectedIndex = currentIndex + 1;
            }
        }


        private void grpSurahs_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentIndex = grpSurahs.SelectedIndex;
            var s = surahInfoMap[currentIndex];

            lblSurahName.Text = s.Name;
            lblSurahmakkiormadani.Text = s.Revelation;
            lblAyahCount.Text = "Ayahs: " + s.Ayahs;

            PlaySurah(currentIndex);
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (audioFile == null) return;

            if (isPlaying)
            {
                outputDevice.Pause();
                btnPlay.Text = "▶ Play";
            }
            else
            {
                outputDevice.Play();
                btnPlay.Text = "⏸ Pause";
            }
            isPlaying = !isPlaying;
        }

        private void prevbutton_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
                grpSurahs.SelectedIndex = currentIndex - 1;
        }

        private void nextbutton_Click(object sender, EventArgs e)
        {
            if (currentIndex < grpSurahs.Items.Count - 1)
                grpSurahs.SelectedIndex = currentIndex + 1;
        }

        private void repitbutton_Click(object sender, EventArgs e)
        {
            isRepeating = !isRepeating;
            repitbutton.BackColor = isRepeating ? Color.LightSkyBlue : Color.White;
        }

        void StopAudio()
        {
            timer1.Stop();
            outputDevice?.Stop();
            outputDevice?.Dispose();
            audioFile?.Dispose();
            outputDevice = null;
            audioFile = null;
            isPlaying = false;
        }

        private void progressBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (audioFile == null) return;

            double percent = (double)e.X / progressBar.Width;
            int newSecond = (int)(percent * progressBar.Maximum);

            if (newSecond < 0) newSecond = 0;
            if (newSecond > progressBar.Maximum)
                newSecond = progressBar.Maximum;

            audioFile.CurrentTime = TimeSpan.FromSeconds(newSecond);
            progressBar.Value = newSecond;
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            if (currentIndex >= 0 && audioFile != null)
            {
                int cur = (int)audioFile.CurrentTime.TotalSeconds;
                int max = progressBar.Maximum;

                if (cur >= max - 2)
                    UpdateSurahStatus(currentIndex, 2); // Completed
                else if (cur > 2)
                    UpdateSurahStatus(currentIndex, 1); // In Progress
            }

            StopAudio();
            this.Close();
        }
    }
}

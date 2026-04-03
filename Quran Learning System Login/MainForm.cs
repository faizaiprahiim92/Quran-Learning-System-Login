using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Windows.Forms;

namespace Quran_Learning_System_Login
{
    public partial class MainForm : Form
    {
        // 👉 Form-ka hadda Qur'aanka ciyaarinaya
        public Form currentPlayerForm;

        public MainForm()
        {
            InitializeComponent();
        }

        // ================== LOAD ==================
        private void MainForm_Load(object sender, EventArgs e)
        {
            if (Session.Role == "Admin")
            {
                Admin_Dashboard_Btn.Visible = true;
                User_Dashboard_Btn.Visible = false;
            }
            else if (Session.Role == "User")
            {
                Admin_Dashboard_Btn.Visible = false;
                User_Dashboard_Btn.Visible = true;
            }
            else
            {
                // Haddii role jirin ama qalad jiro
                Admin_Dashboard_Btn.Visible = false;
                User_Dashboard_Btn.Visible = false;
            }
        }

        // ================== BUTTONS ==================
    

        private void MisharyAlAFasy_Btn_Click(object sender, EventArgs e)
        {
            mishary_al_afasy f = new mishary_al_afasy();
            currentPlayerForm = f;
            f.Show();
        }

        private void MahirMucayqali_Btn_Click(object sender, EventArgs e)
        {
            mahir_Almucayqali f = new mahir_Almucayqali();
            currentPlayerForm = f;
            f.Show();
        }

        private void YaasirAldosari_Btn_Click(object sender, EventArgs e)
        {
            Yasir_Aldowsari f = new Yasir_Aldowsari();
            currentPlayerForm = f;
            f.Show();
        }

        private void Alijabir_button_Click(object sender, EventArgs e)
        {
            Ali_Jaabir_Alsaeedi f = new Ali_Jaabir_Alsaeedi();
            currentPlayerForm = f;
            f.Show();
        }

        private void Abdirashiidbutton_Click(object sender, EventArgs e)
        {
            Abdi_Rashiid_Ali_Suufi f = new Abdi_Rashiid_Ali_Suufi();
            currentPlayerForm = f;
            f.Show();
        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // wax notify icon ah lama nadiifinayo
        }

        private void Saadalghamdi_Btn_Click(object sender, EventArgs e)
        {
            Sa_ad_al_ghamdi f = new Sa_ad_al_ghamdi();
            currentPlayerForm = f;
            f.Show();
        }

        private void Sudysibutton_Click(object sender, EventArgs e)
        {
            Abdul_Rahmn_Sudysi f = new Abdul_Rahmn_Sudysi();
            currentPlayerForm = f;
            f.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            khaalid_Al_Jaliil f = new khaalid_Al_Jaliil();
            currentPlayerForm = f;
            f.Show();
        }

        private void nassir_Btn_Click(object sender, EventArgs e)
        {
            Nassir_Al_Qattami f = new Nassir_Al_Qattami();
            currentPlayerForm = f;
            f.Show();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void Abdullhi_Btn_Click(object sender, EventArgs e)
        {
            Abdullahi_Almatroud f = new Abdullahi_Almatroud();
            currentPlayerForm = f;
            f.Show();
        }



        private void User_Dashboard_Btn_Click(object sender, EventArgs e)
        {
            UserDashboard f = new UserDashboard();
            f.Show();
        }

        private void Admin_Dashboard_Btn_Click(object sender, EventArgs e)
        {
            AdminDashboard f = new AdminDashboard();
            f.Show();
        }

        private void button_Logout_Click(object sender, EventArgs e)
        {
            LoginForm f = new LoginForm();
            f.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Bandar_Bilaylah f = new Bandar_Bilaylah();
            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Ahmed_AlNufais f = new Ahmed_AlNufais();
            f.Show();
        }
    }
}

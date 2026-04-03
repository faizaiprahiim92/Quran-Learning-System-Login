using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Quran_Learning_System_Login
{
    public partial class RegistrationForm : Form
    {
        string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=QuranLearningSystem;
              Integrated Security=True;
              Encrypt=False;
              TrustServerCertificate=True;";

        private string baseFullName = "";

        public RegistrationForm()
        {
            InitializeComponent();
            this.AutoValidate = AutoValidate.EnablePreventFocusChange;
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            UpdateBaseFullName();
        }

        // ================= AUTO FULL NAME =================
        private void FrstName_txt_TextChanged(object sender, EventArgs e)
        {
            UpdateBaseFullName();
        }

        private void Lastname_txt_TextChanged(object sender, EventArgs e)
        {
            UpdateBaseFullName();
        }

        private void UpdateBaseFullName()
        {
            baseFullName = $"{FrstName_txt.Text.Trim()} {Lastname_txt.Text.Trim()}".Trim();

            if (!fullname_txt.Text.StartsWith(baseFullName))
            {
                fullname_txt.Text = baseFullName;
                fullname_txt.SelectionStart = fullname_txt.Text.Length;
            }
        }

        // ================= VALIDATION =================
        private void FrstName_txt_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FrstName_txt.Text))
            {
                errorProvider1.SetError(FrstName_txt, "First name is required.");
                e.Cancel = true;
            }
            else errorProvider1.SetError(FrstName_txt, "");
        }

        private void Lastname_txt_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Lastname_txt.Text))
            {
                errorProvider1.SetError(Lastname_txt, "Last name is required.");
                e.Cancel = true;
            }
            else errorProvider1.SetError(Lastname_txt, "");
        }

        private void Email_txt_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string email = Email_txt.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider1.SetError(Email_txt, "Email is required.");
                e.Cancel = true;
            }
            else if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                errorProvider1.SetError(Email_txt, "Email must be a valid Gmail address.");
                e.Cancel = true;
            }
            else errorProvider1.SetError(Email_txt, "");
        }

        private void Comfrom_Txt_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (Comfrom_Txt.Text != txtRegPassword.Text)
            {
                errorProvider1.SetError(Comfrom_Txt, "Passwords do not match.");
                e.Cancel = true;
            }
            else errorProvider1.SetError(Comfrom_Txt, "");
        }

        // ================= REGISTER =================
        private void buttonregistration_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 🔎 CHECK USERNAME
                SqlCommand checkUser = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE UserName=@u", con);
                checkUser.Parameters.AddWithValue("@u", txtRegUsername.Text.Trim());

                if ((int)checkUser.ExecuteScalar() > 0)
                {
                    errorProvider1.SetError(txtRegUsername, "Username already exists.");
                    txtRegUsername.Focus();
                    return;
                }

                // 🔎 CHECK EMAIL
                SqlCommand checkEmail = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Email=@e", con);
                checkEmail.Parameters.AddWithValue("@e", Email_txt.Text.Trim());

                if ((int)checkEmail.ExecuteScalar() > 0)
                {
                    errorProvider1.SetError(Email_txt, "Email already exists.");
                    Email_txt.Focus();
                    return;
                }

                // ✅ INSERT
                SqlCommand insert = new SqlCommand(
                    @"INSERT INTO Users (FirstName, LastName, UserName, Email, PasswordHash, Role)
                      VALUES (@f,@l,@u,@e,@p,'User')", con);

                insert.Parameters.AddWithValue("@f", FrstName_txt.Text.Trim());
                insert.Parameters.AddWithValue("@l", Lastname_txt.Text.Trim());
                insert.Parameters.AddWithValue("@u", txtRegUsername.Text.Trim());
                insert.Parameters.AddWithValue("@e", Email_txt.Text.Trim());
                insert.Parameters.AddWithValue("@p", HashPassword(txtRegPassword.Text));

                insert.ExecuteNonQuery();

                MessageBox.Show(
                    "Registration successful! Please login.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                new LoginForm().Show();
                this.Close();
            }
        }

        // ================= HASH =================
        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}

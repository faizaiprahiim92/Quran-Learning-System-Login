using System;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Quran_Learning_System_Login
{
    public partial class LoginForm : Form
    {
        string connectionString =
@"Data Source=DESKTOP-I719BU7\SQLEXPRESS;
Initial Catalog=QuranLearningSystem;
Integrated Security=True;
TrustServerCertificate=True";

        public LoginForm()
        {
            InitializeComponent();
            this.AutoValidate = AutoValidate.EnablePreventFocusChange;
        }

        // ================= VALIDATION =================

        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Username is required");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtUsername, "");
        }

        private void Emai_txt_Validating(object sender, CancelEventArgs e)
        {
            string email = Emai_txt.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider1.SetError(Emai_txt, "Email is required");
                e.Cancel = true;
            }
            else if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                errorProvider1.SetError(Emai_txt, "Email must end with @gmail.com");
                e.Cancel = true;
            }
            else errorProvider1.SetError(Emai_txt, "");
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Password is required");
                e.Cancel = true;
            }
            else errorProvider1.SetError(txtPassword, "");
        }

        // ================= LOGIN =================

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            string username = txtUsername.Text.Trim();
            string email = Emai_txt.Text.Trim();
            string passwordHash = HashPassword(txtPassword.Text);

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
SELECT UserId, UserName, Role
FROM Users
WHERE UserName = @UserName
AND Email = @Email
AND PasswordHash = @PasswordHash";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.Add("@UserName", System.Data.SqlDbType.NVarChar).Value = username;
                    cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar).Value = email;
                    cmd.Parameters.Add("@PasswordHash", System.Data.SqlDbType.NVarChar).Value = passwordHash;

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        Session.UserId = Convert.ToInt32(dr["UserId"]);
                        Session.UserName = dr["UserName"].ToString();
                        Session.Role = dr["Role"].ToString();

                        MessageBox.Show("Login Successful ✔", "Success");

                        // ================= ROLE BASED DASHBOARD =================

                        if (Session.Role == "Admin")
                        {
                            MainForm admin = new MainForm();
                            admin.Show();
                        }
                        else
                        {
                            MainForm user = new MainForm();
                            user.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid username, email or password",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            new RegistrationForm().Show();
            this.Hide();
        }

        // ================= PASSWORD HASH =================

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}

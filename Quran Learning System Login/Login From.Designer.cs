namespace Quran_Learning_System_Login
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnLogin = new Button();
            label3 = new Label();
            buttonSignUp = new Button();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            txtFullName = new TextBox();
            label5 = new Label();
            Emai_txt = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            label6 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.AliceBlue;
            txtUsername.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(316, 147);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Size = new Size(378, 33);
            txtUsername.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.AliceBlue;
            txtPassword.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(316, 266);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '.';
            txtPassword.PlaceholderText = "Enter your password";
            txtPassword.Size = new Size(378, 33);
            txtPassword.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(316, 127);
            label1.Name = "label1";
            label1.Size = new Size(87, 17);
            label1.TabIndex = 3;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(316, 246);
            label2.Name = "label2";
            label2.Size = new Size(84, 17);
            label2.TabIndex = 4;
            label2.Text = "Password:";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.CornflowerBlue;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Sylfaen", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(316, 305);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(378, 46);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label3
            // 
            label3.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(341, 354);
            label3.Name = "label3";
            label3.Size = new Size(214, 40);
            label3.TabIndex = 8;
            label3.Text = "Dont  have an account?";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonSignUp
            // 
            buttonSignUp.BackColor = Color.Transparent;
            buttonSignUp.Cursor = Cursors.Hand;
            buttonSignUp.Font = new Font("HP Simplified Hans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSignUp.ForeColor = Color.Red;
            buttonSignUp.Location = new Point(535, 357);
            buttonSignUp.Name = "buttonSignUp";
            buttonSignUp.Size = new Size(97, 30);
            buttonSignUp.TabIndex = 6;
            buttonSignUp.Text = "Sign Up";
            buttonSignUp.UseVisualStyleBackColor = false;
            buttonSignUp.Click += buttonSignUp_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-19, 122);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(354, 211);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(316, 63);
            label4.Name = "label4";
            label4.Size = new Size(88, 17);
            label4.TabIndex = 11;
            label4.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.AliceBlue;
            txtFullName.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtFullName.Location = new Point(316, 83);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Enter your FullName";
            txtFullName.Size = new Size(378, 33);
            txtFullName.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(316, 190);
            label5.Name = "label5";
            label5.Size = new Size(55, 17);
            label5.TabIndex = 14;
            label5.Text = "Email:";
            // 
            // Emai_txt
            // 
            Emai_txt.BackColor = Color.AliceBlue;
            Emai_txt.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Emai_txt.Location = new Point(316, 210);
            Emai_txt.Name = "Emai_txt";
            Emai_txt.PlaceholderText = "Enter your Email";
            Emai_txt.Size = new Size(378, 33);
            Emai_txt.TabIndex = 3;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label6
            // 
            label6.BackColor = Color.LightBlue;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Plantagenet Cherokee", 20.25F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(750, 50);
            label6.TabIndex = 15;
            label6.Text = "Quran Learning System";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.AliceBlue;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(664, 83);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(30, 33);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 12;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.AliceBlue;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(664, 147);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(30, 33);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 16;
            pictureBox5.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.AliceBlue;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(664, 210);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 33);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 17;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.AliceBlue;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(664, 266);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 33);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // buttonClose
            // 
            buttonClose.BackColor = Color.LightGray;
            buttonClose.Cursor = Cursors.Hand;
            buttonClose.Font = new Font("HP Simplified Hans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonClose.ForeColor = Color.Black;
            buttonClose.Location = new Point(0, 375);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(97, 30);
            buttonClose.TabIndex = 19;
            buttonClose.Text = "&CLOSE";
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += buttonClose_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(750, 405);
            Controls.Add(buttonClose);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox5);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(Emai_txt);
            Controls.Add(pictureBox4);
            Controls.Add(label4);
            Controls.Add(txtFullName);
            Controls.Add(buttonSignUp);
            Controls.Add(label3);
            Controls.Add(btnLogin);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI Semilight", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "LoginForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login From";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label label1;
        private Label label2;
        private Button btnLogin;
        private Label label3;
        private Button buttonSignUp;
        private PictureBox pictureBox1;
        private Label label4;
        private TextBox txtFullName;
        private Label label5;
        private TextBox Emai_txt;
        private ErrorProvider errorProvider1;
        private Label label6;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private Button buttonClose;
    }
}

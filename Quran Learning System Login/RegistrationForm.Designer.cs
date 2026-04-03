namespace Quran_Learning_System_Login
{
    partial class RegistrationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            label2 = new Label();
            label1 = new Label();
            txtRegPassword = new TextBox();
            fullname_txt = new TextBox();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            FrstName_txt = new TextBox();
            label4 = new Label();
            Lastname_txt = new TextBox();
            label5 = new Label();
            txtRegUsername = new TextBox();
            label6 = new Label();
            Comfrom_Txt = new TextBox();
            label7 = new Label();
            Email_txt = new TextBox();
            buttonregistration = new Button();
            label8 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pictureBox9 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox5 = new PictureBox();
            pictureBox6 = new PictureBox();
            pictureBox7 = new PictureBox();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(383, 385);
            label2.Name = "label2";
            label2.Size = new Size(84, 17);
            label2.TabIndex = 15;
            label2.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(383, 184);
            label1.Name = "label1";
            label1.Size = new Size(88, 17);
            label1.TabIndex = 14;
            label1.Text = "Full Name:";
            // 
            // txtRegPassword
            // 
            txtRegPassword.BackColor = Color.AliceBlue;
            txtRegPassword.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtRegPassword.Location = new Point(383, 405);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.PlaceholderText = "Enter your Password";
            txtRegPassword.Size = new Size(378, 33);
            txtRegPassword.TabIndex = 6;
            // 
            // fullname_txt
            // 
            fullname_txt.BackColor = Color.AliceBlue;
            fullname_txt.Font = new Font("Yu Mincho", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fullname_txt.Location = new Point(383, 204);
            fullname_txt.Name = "fullname_txt";
            fullname_txt.PlaceholderText = "FullName";
            fullname_txt.Size = new Size(378, 33);
            fullname_txt.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-30, 88);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(439, 392);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(383, 58);
            label3.Name = "label3";
            label3.Size = new Size(94, 17);
            label3.TabIndex = 25;
            label3.Text = "Frist Name:";
            // 
            // FrstName_txt
            // 
            FrstName_txt.BackColor = Color.AliceBlue;
            FrstName_txt.Font = new Font("Yu Mincho", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FrstName_txt.Location = new Point(383, 78);
            FrstName_txt.Name = "FrstName_txt";
            FrstName_txt.PlaceholderText = "Enter your FristName";
            FrstName_txt.Size = new Size(378, 33);
            FrstName_txt.TabIndex = 1;
            FrstName_txt.TextChanged += FrstName_txt_TextChanged;
            FrstName_txt.Validating += FrstName_txt_Validating;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(383, 117);
            label4.Name = "label4";
            label4.Size = new Size(91, 17);
            label4.TabIndex = 28;
            label4.Text = "Last Name:";
            // 
            // Lastname_txt
            // 
            Lastname_txt.BackColor = Color.AliceBlue;
            Lastname_txt.Font = new Font("Yu Mincho", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lastname_txt.Location = new Point(383, 137);
            Lastname_txt.Name = "Lastname_txt";
            Lastname_txt.PlaceholderText = "Enter your LastName";
            Lastname_txt.Size = new Size(378, 33);
            Lastname_txt.TabIndex = 2;
            Lastname_txt.TextChanged += Lastname_txt_TextChanged;
            Lastname_txt.Validating += Lastname_txt_Validating;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(383, 254);
            label5.Name = "label5";
            label5.Size = new Size(87, 17);
            label5.TabIndex = 31;
            label5.Text = "Username:";
            // 
            // txtRegUsername
            // 
            txtRegUsername.BackColor = Color.AliceBlue;
            txtRegUsername.Font = new Font("Yu Mincho", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegUsername.Location = new Point(383, 274);
            txtRegUsername.Name = "txtRegUsername";
            txtRegUsername.PlaceholderText = "Enter your UserName";
            txtRegUsername.Size = new Size(378, 33);
            txtRegUsername.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(383, 447);
            label6.Name = "label6";
            label6.Size = new Size(155, 17);
            label6.TabIndex = 34;
            label6.Text = "Comfrom Password:";
            // 
            // Comfrom_Txt
            // 
            Comfrom_Txt.BackColor = Color.AliceBlue;
            Comfrom_Txt.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Comfrom_Txt.Location = new Point(383, 467);
            Comfrom_Txt.Name = "Comfrom_Txt";
            Comfrom_Txt.PasswordChar = '.';
            Comfrom_Txt.PlaceholderText = "Password Comfrom";
            Comfrom_Txt.Size = new Size(378, 33);
            Comfrom_Txt.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(383, 319);
            label7.Name = "label7";
            label7.Size = new Size(55, 17);
            label7.TabIndex = 37;
            label7.Text = "Email:";
            // 
            // Email_txt
            // 
            Email_txt.BackColor = Color.AliceBlue;
            Email_txt.Font = new Font("Yu Mincho Demibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Email_txt.Location = new Point(383, 339);
            Email_txt.Name = "Email_txt";
            Email_txt.PlaceholderText = "Enter your Email";
            Email_txt.Size = new Size(378, 33);
            Email_txt.TabIndex = 5;
            Email_txt.Validating += Email_txt_Validating;
            // 
            // buttonregistration
            // 
            buttonregistration.BackColor = Color.Transparent;
            buttonregistration.Cursor = Cursors.Hand;
            buttonregistration.Font = new Font("HP Simplified Hans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonregistration.ForeColor = Color.Red;
            buttonregistration.Location = new Point(651, 505);
            buttonregistration.Name = "buttonregistration";
            buttonregistration.Size = new Size(130, 30);
            buttonregistration.TabIndex = 40;
            buttonregistration.Text = "Register Now";
            buttonregistration.UseVisualStyleBackColor = false;
            buttonregistration.Click += buttonregistration_Click;
            // 
            // label8
            // 
            label8.Font = new Font("HP Simplified Hans", 11.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(352, 504);
            label8.Name = "label8";
            label8.Size = new Size(315, 30);
            label8.TabIndex = 39;
            label8.Text = "Ready to complete your registration?";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.AliceBlue;
            pictureBox9.Image = (Image)resources.GetObject("pictureBox9.Image");
            pictureBox9.Location = new Point(731, 78);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(30, 33);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 43;
            pictureBox9.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.AliceBlue;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(731, 137);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(30, 33);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 44;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.AliceBlue;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(731, 204);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(30, 33);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 45;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.AliceBlue;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(731, 274);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(30, 33);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 46;
            pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.AliceBlue;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(731, 339);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(30, 33);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 47;
            pictureBox5.TabStop = false;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.AliceBlue;
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(731, 405);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(30, 33);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 48;
            pictureBox6.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.BackColor = Color.AliceBlue;
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(731, 466);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(30, 33);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 49;
            pictureBox7.TabStop = false;
            // 
            // label9
            // 
            label9.BackColor = Color.LightBlue;
            label9.Dock = DockStyle.Top;
            label9.Font = new Font("Plantagenet Cherokee", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(842, 50);
            label9.TabIndex = 50;
            label9.Text = "Create an account to access the system";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(842, 545);
            Controls.Add(label9);
            Controls.Add(pictureBox7);
            Controls.Add(pictureBox6);
            Controls.Add(pictureBox5);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox9);
            Controls.Add(buttonregistration);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(Email_txt);
            Controls.Add(label6);
            Controls.Add(Comfrom_Txt);
            Controls.Add(label5);
            Controls.Add(txtRegUsername);
            Controls.Add(label4);
            Controls.Add(Lastname_txt);
            Controls.Add(label3);
            Controls.Add(FrstName_txt);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRegPassword);
            Controls.Add(fullname_txt);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "RegistrationForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registration Form";
            Load += RegistrationForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label1;
        private TextBox txtRegPassword;
        private TextBox fullname_txt;
        private PictureBox pictureBox1;
        private Label label3;
        private TextBox FrstName_txt;
        private Label label4;
        private TextBox Lastname_txt;
        private Label label5;
        private TextBox txtRegUsername;
        private Label label6;
        private TextBox Comfrom_Txt;
        private Label label7;
        private TextBox Email_txt;
        private Button buttonregistration;
        private Label label8;
        private ErrorProvider errorProvider1;
        private PictureBox pictureBox7;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox9;
        private Label label9;
    }
}
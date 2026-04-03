namespace Quran_Learning_System_Login
{
    partial class AdminDashboard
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
            lblWelcome = new Label();
            dgvUsersProgress = new DataGridView();
            buttonrestrt = new Button();
            Exit_Btn = new Button();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvUsersProgress).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.FromArgb(102, 183, 199);
            lblWelcome.Dock = DockStyle.Top;
            lblWelcome.Font = new Font("Yu Mincho Demibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = SystemColors.ButtonHighlight;
            lblWelcome.Location = new Point(0, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(963, 70);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Admin Dashboard";
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvUsersProgress
            // 
            dgvUsersProgress.AllowUserToAddRows = false;
            dgvUsersProgress.AllowUserToDeleteRows = false;
            dgvUsersProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsersProgress.BackgroundColor = SystemColors.ButtonHighlight;
            dgvUsersProgress.BorderStyle = BorderStyle.None;
            dgvUsersProgress.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsersProgress.Dock = DockStyle.Fill;
            dgvUsersProgress.Location = new Point(0, 70);
            dgvUsersProgress.MultiSelect = false;
            dgvUsersProgress.Name = "dgvUsersProgress";
            dgvUsersProgress.ReadOnly = true;
            dgvUsersProgress.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsersProgress.Size = new Size(963, 373);
            dgvUsersProgress.TabIndex = 2;
            dgvUsersProgress.CellContentClick += dgvUsersProgress_CellContentClick;
            // 
            // buttonrestrt
            // 
            buttonrestrt.BackColor = Color.Red;
            buttonrestrt.Cursor = Cursors.Hand;
            buttonrestrt.Font = new Font("Palatino Linotype", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonrestrt.ForeColor = SystemColors.ButtonHighlight;
            buttonrestrt.Location = new Point(675, 12);
            buttonrestrt.Name = "buttonrestrt";
            buttonrestrt.Size = new Size(141, 42);
            buttonrestrt.TabIndex = 4;
            buttonrestrt.Text = "Dalete User";
            buttonrestrt.UseVisualStyleBackColor = false;
            buttonrestrt.Click += buttonrestrt_Click;
            // 
            // Exit_Btn
            // 
            Exit_Btn.BackColor = Color.LightSeaGreen;
            Exit_Btn.Cursor = Cursors.Hand;
            Exit_Btn.Font = new Font("Lao UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exit_Btn.ForeColor = SystemColors.ButtonHighlight;
            Exit_Btn.Location = new Point(822, 11);
            Exit_Btn.Name = "Exit_Btn";
            Exit_Btn.Size = new Size(133, 42);
            Exit_Btn.TabIndex = 8;
            Exit_Btn.Text = "&Exit";
            Exit_Btn.UseVisualStyleBackColor = false;
            Exit_Btn.Click += Exit_Btn_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.AliceBlue;
            txtSearch.Font = new Font("Yu Mincho", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(394, 12);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search By Name....";
            txtSearch.Size = new Size(275, 40);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 246, 249);
            ClientSize = new Size(963, 443);
            ControlBox = false;
            Controls.Add(txtSearch);
            Controls.Add(Exit_Btn);
            Controls.Add(buttonrestrt);
            Controls.Add(dgvUsersProgress);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminDashboard";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminDashboard";
            Load += AdminDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsersProgress).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private DataGridView dgvUsersProgress;
        private Button buttonrestrt;
        private Button Exit_Btn;
        private TextBox txtSearch;
    }
}
namespace Quran_Learning_System_Login
{
    partial class UserDashboard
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
            lblProgress = new Label();
            btnStart = new Button();
            lblCompleted = new Label();
            lbl_InProgress = new Label();
            Lbl_Total_Surahs_Listened = new Label();
            pnlProgress = new Panel();
            buttonrestrt = new Button();
            Exit_Btn = new Button();
            dgvCompletedSurahs = new DataGridView();
            pnlProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedSurahs).BeginInit();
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
            lblWelcome.Size = new Size(938, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Dashboard";
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Font = new Font("Yu Mincho Demibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgress.ForeColor = Color.Black;
            lblProgress.Location = new Point(219, 32);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(451, 30);
            lblProgress.TabIndex = 1;
            lblProgress.Text = "You have completed 0 out of 114 Surahs";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(76, 175, 80);
            btnStart.Cursor = Cursors.Hand;
            btnStart.Font = new Font("Palatino Linotype", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = SystemColors.ButtonHighlight;
            btnStart.Location = new Point(3, 176);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(204, 42);
            btnStart.TabIndex = 2;
            btnStart.Text = "Resume Learning";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblCompleted
            // 
            lblCompleted.Font = new Font("Rockwell Nova Cond", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCompleted.ForeColor = Color.SeaGreen;
            lblCompleted.Location = new Point(808, 0);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(57, 53);
            lblCompleted.TabIndex = 1;
            lblCompleted.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_InProgress
            // 
            lbl_InProgress.Font = new Font("Rockwell Nova Cond", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_InProgress.ForeColor = Color.Goldenrod;
            lbl_InProgress.Location = new Point(803, 85);
            lbl_InProgress.Name = "lbl_InProgress";
            lbl_InProgress.Size = new Size(57, 53);
            lbl_InProgress.TabIndex = 1;
            lbl_InProgress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Lbl_Total_Surahs_Listened
            // 
            Lbl_Total_Surahs_Listened.Font = new Font("Rockwell Nova Cond", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Total_Surahs_Listened.ForeColor = Color.DodgerBlue;
            Lbl_Total_Surahs_Listened.Location = new Point(803, 41);
            Lbl_Total_Surahs_Listened.Name = "Lbl_Total_Surahs_Listened";
            Lbl_Total_Surahs_Listened.Size = new Size(57, 53);
            Lbl_Total_Surahs_Listened.TabIndex = 1;
            Lbl_Total_Surahs_Listened.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.White;
            pnlProgress.BorderStyle = BorderStyle.FixedSingle;
            pnlProgress.Controls.Add(buttonrestrt);
            pnlProgress.Controls.Add(lblProgress);
            pnlProgress.Controls.Add(lbl_InProgress);
            pnlProgress.Controls.Add(Lbl_Total_Surahs_Listened);
            pnlProgress.Controls.Add(lblCompleted);
            pnlProgress.Controls.Add(btnStart);
            pnlProgress.Location = new Point(40, 292);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(861, 223);
            pnlProgress.TabIndex = 6;
            // 
            // buttonrestrt
            // 
            buttonrestrt.BackColor = Color.Red;
            buttonrestrt.Cursor = Cursors.Hand;
            buttonrestrt.Font = new Font("Palatino Linotype", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonrestrt.ForeColor = SystemColors.ButtonHighlight;
            buttonrestrt.Location = new Point(652, 176);
            buttonrestrt.Name = "buttonrestrt";
            buttonrestrt.Size = new Size(204, 42);
            buttonrestrt.TabIndex = 3;
            buttonrestrt.Text = "Restart  Learning";
            buttonrestrt.UseVisualStyleBackColor = false;
            buttonrestrt.Click += buttonrestrt_Click;
            // 
            // Exit_Btn
            // 
            Exit_Btn.BackColor = Color.LightSeaGreen;
            Exit_Btn.Cursor = Cursors.Hand;
            Exit_Btn.FlatStyle = FlatStyle.Popup;
            Exit_Btn.Font = new Font("Lao UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exit_Btn.ForeColor = SystemColors.ButtonHighlight;
            Exit_Btn.Location = new Point(870, 11);
            Exit_Btn.Name = "Exit_Btn";
            Exit_Btn.Size = new Size(67, 34);
            Exit_Btn.TabIndex = 7;
            Exit_Btn.Text = "&Exit";
            Exit_Btn.UseVisualStyleBackColor = false;
            Exit_Btn.Click += Exit_Btn_Click;
            // 
            // dgvCompletedSurahs
            // 
            dgvCompletedSurahs.AllowUserToAddRows = false;
            dgvCompletedSurahs.AllowUserToDeleteRows = false;
            dgvCompletedSurahs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompletedSurahs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCompletedSurahs.Location = new Point(272, 64);
            dgvCompletedSurahs.Name = "dgvCompletedSurahs";
            dgvCompletedSurahs.ReadOnly = true;
            dgvCompletedSurahs.RowHeadersVisible = false;
            dgvCompletedSurahs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCompletedSurahs.Size = new Size(393, 222);
            dgvCompletedSurahs.TabIndex = 8;
            dgvCompletedSurahs.CellContentClick += dgvCompletedSurahs_CellContentClick;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 246, 249);
            ClientSize = new Size(938, 544);
            ControlBox = false;
            Controls.Add(dgvCompletedSurahs);
            Controls.Add(Exit_Btn);
            Controls.Add(pnlProgress);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UserDashboard";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UserDashboard";
            Load += UserDashboard_Load;
            pnlProgress.ResumeLayout(false);
            pnlProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCompletedSurahs).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblWelcome;
        private Label lblProgress;
        private Button btnStart;
        private Label lblCompleted;
        private Label lbl_InProgress;
        private Label Lbl_Total_Surahs_Listened;
        private Panel pnlProgress;
        private Button Exit_Btn;
        private Button buttonrestrt;
        private DataGridView dgvCompletedSurahs;
    }
}
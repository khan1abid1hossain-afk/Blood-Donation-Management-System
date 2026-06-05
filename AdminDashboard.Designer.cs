namespace BloodDonationSystem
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            this.lblAdminDashboard = new System.Windows.Forms.Label();
            this.btnbloodRequest = new System.Windows.Forms.Button();
            this.btnManageDonors = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAdminDashboard
            // 
            this.lblAdminDashboard.AutoSize = true;
            this.lblAdminDashboard.Font = new System.Drawing.Font("Segoe UI Emoji", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminDashboard.Location = new System.Drawing.Point(283, 65);
            this.lblAdminDashboard.Name = "lblAdminDashboard";
            this.lblAdminDashboard.Size = new System.Drawing.Size(250, 40);
            this.lblAdminDashboard.TabIndex = 0;
            this.lblAdminDashboard.Text = "Welcome Admin";
            // 
            // btnbloodRequest
            // 
            this.btnbloodRequest.BackColor = System.Drawing.Color.Coral;
            this.btnbloodRequest.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbloodRequest.Location = new System.Drawing.Point(340, 156);
            this.btnbloodRequest.Name = "btnbloodRequest";
            this.btnbloodRequest.Size = new System.Drawing.Size(126, 66);
            this.btnbloodRequest.TabIndex = 1;
            this.btnbloodRequest.Text = "Blood Request";
            this.btnbloodRequest.UseVisualStyleBackColor = false;
            this.btnbloodRequest.Click += new System.EventHandler(this.btnbloodRequest_Click);
            // 
            // btnManageDonors
            // 
            this.btnManageDonors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnManageDonors.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageDonors.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnManageDonors.Location = new System.Drawing.Point(128, 156);
            this.btnManageDonors.Name = "btnManageDonors";
            this.btnManageDonors.Size = new System.Drawing.Size(135, 66);
            this.btnManageDonors.TabIndex = 3;
            this.btnManageDonors.Text = "Manage Donors";
            this.btnManageDonors.UseVisualStyleBackColor = false;
            this.btnManageDonors.Click += new System.EventHandler(this.btnManageDonors_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.YellowGreen;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Location = new System.Drawing.Point(546, 156);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(125, 66);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(226, 261);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(359, 208);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // AdminDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(832, 503);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnManageDonors);
            this.Controls.Add(this.btnbloodRequest);
            this.Controls.Add(this.lblAdminDashboard);
            this.Name = "AdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAdminDashboard;
        private System.Windows.Forms.Button btnbloodRequest;
        private System.Windows.Forms.Button btnManageDonors;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
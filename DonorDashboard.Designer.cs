namespace BloodDonationSystem
{
    partial class DonorDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DonorDashboard));
            this.lblWelcomeDonor = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnRequestBlood = new System.Windows.Forms.Button();
            this.btnViewRequest = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblWelcomeDonor
            // 
            this.lblWelcomeDonor.AutoSize = true;
            this.lblWelcomeDonor.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeDonor.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.lblWelcomeDonor.Location = new System.Drawing.Point(316, 26);
            this.lblWelcomeDonor.Name = "lblWelcomeDonor";
            this.lblWelcomeDonor.Size = new System.Drawing.Size(229, 38);
            this.lblWelcomeDonor.TabIndex = 0;
            this.lblWelcomeDonor.Text = "Welcome Donor";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Teal;
            this.btnLogout.Location = new System.Drawing.Point(572, 92);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(119, 62);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRequestBlood
            // 
            this.btnRequestBlood.BackColor = System.Drawing.Color.ForestGreen;
            this.btnRequestBlood.Location = new System.Drawing.Point(158, 92);
            this.btnRequestBlood.Name = "btnRequestBlood";
            this.btnRequestBlood.Size = new System.Drawing.Size(121, 62);
            this.btnRequestBlood.TabIndex = 2;
            this.btnRequestBlood.Text = "Request Blood";
            this.btnRequestBlood.UseVisualStyleBackColor = false;
            this.btnRequestBlood.Click += new System.EventHandler(this.btnRequestBlood_Click);
            // 
            // btnViewRequest
            // 
            this.btnViewRequest.BackColor = System.Drawing.Color.Fuchsia;
            this.btnViewRequest.Location = new System.Drawing.Point(364, 92);
            this.btnViewRequest.Name = "btnViewRequest";
            this.btnViewRequest.Size = new System.Drawing.Size(127, 62);
            this.btnViewRequest.TabIndex = 3;
            this.btnViewRequest.Text = "View Request";
            this.btnViewRequest.UseVisualStyleBackColor = false;
            this.btnViewRequest.Click += new System.EventHandler(this.btnViewRequest_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(168, 160);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(501, 399);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // DonorDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(832, 503);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnViewRequest);
            this.Controls.Add(this.btnRequestBlood);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblWelcomeDonor);
            this.Name = "DonorDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DonorDashboard";
            this.Load += new System.EventHandler(this.DonorDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblWelcomeDonor;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnRequestBlood;
        private System.Windows.Forms.Button btnViewRequest;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
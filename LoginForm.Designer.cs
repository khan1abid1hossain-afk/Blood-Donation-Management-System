namespace BloodDonationSystem
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.lbllUserId = new System.Windows.Forms.Label();
            this.lblPass = new System.Windows.Forms.Label();
            this.btnLoginn = new System.Windows.Forms.Button();
            this.btnClearr = new System.Windows.Forms.Button();
            this.txttPassword = new System.Windows.Forms.TextBox();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.llblUserId = new System.Windows.Forms.Label();
            this.lblLoginForm = new System.Windows.Forms.Label();
            this.btnMemberRegister = new System.Windows.Forms.Button();
            this.imgLoginForm = new System.Windows.Forms.PictureBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgLoginForm)).BeginInit();
            this.SuspendLayout();
            // 
            // lbllUserId
            // 
            this.lbllUserId.AutoSize = true;
            this.lbllUserId.Location = new System.Drawing.Point(256, 149);
            this.lbllUserId.Name = "lbllUserId";
            this.lbllUserId.Size = new System.Drawing.Size(0, 16);
            this.lbllUserId.TabIndex = 0;
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPass.Location = new System.Drawing.Point(287, 196);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(113, 25);
            this.lblPass.TabIndex = 1;
            this.lblPass.Text = "Password:";
            // 
            // btnLoginn
            // 
            this.btnLoginn.BackColor = System.Drawing.Color.LightCoral;
            this.btnLoginn.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoginn.Location = new System.Drawing.Point(292, 263);
            this.btnLoginn.Name = "btnLoginn";
            this.btnLoginn.Size = new System.Drawing.Size(120, 48);
            this.btnLoginn.TabIndex = 2;
            this.btnLoginn.Text = "Login";
            this.btnLoginn.UseVisualStyleBackColor = false;
            this.btnLoginn.Click += new System.EventHandler(this.btnLoginn_Click);
            // 
            // btnClearr
            // 
            this.btnClearr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClearr.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearr.Location = new System.Drawing.Point(462, 263);
            this.btnClearr.Name = "btnClearr";
            this.btnClearr.Size = new System.Drawing.Size(114, 48);
            this.btnClearr.TabIndex = 3;
            this.btnClearr.Text = "Clear";
            this.btnClearr.UseVisualStyleBackColor = false;
            this.btnClearr.Click += new System.EventHandler(this.btnClearr_Click);
            // 
            // txttPassword
            // 
            this.txttPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttPassword.Location = new System.Drawing.Point(405, 196);
            this.txttPassword.Name = "txttPassword";
            this.txttPassword.PasswordChar = '*';
            this.txttPassword.Size = new System.Drawing.Size(145, 27);
            this.txttPassword.TabIndex = 4;
            // 
            // txtUserId
            // 
            this.txtUserId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserId.Location = new System.Drawing.Point(405, 143);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(145, 27);
            this.txtUserId.TabIndex = 5;
            // 
            // llblUserId
            // 
            this.llblUserId.AutoSize = true;
            this.llblUserId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llblUserId.Location = new System.Drawing.Point(292, 143);
            this.llblUserId.Name = "llblUserId";
            this.llblUserId.Size = new System.Drawing.Size(82, 29);
            this.llblUserId.TabIndex = 6;
            this.llblUserId.Text = "User Id:";
            this.llblUserId.UseCompatibleTextRendering = true;
            // 
            // lblLoginForm
            // 
            this.lblLoginForm.AutoSize = true;
            this.lblLoginForm.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoginForm.Location = new System.Drawing.Point(286, 68);
            this.lblLoginForm.Name = "lblLoginForm";
            this.lblLoginForm.Size = new System.Drawing.Size(334, 32);
            this.lblLoginForm.TabIndex = 7;
            this.lblLoginForm.Text = "Welcome! Please Login";
            // 
            // btnMemberRegister
            // 
            this.btnMemberRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnMemberRegister.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMemberRegister.Location = new System.Drawing.Point(363, 337);
            this.btnMemberRegister.Name = "btnMemberRegister";
            this.btnMemberRegister.Size = new System.Drawing.Size(143, 58);
            this.btnMemberRegister.TabIndex = 8;
            this.btnMemberRegister.Text = "Member Register";
            this.btnMemberRegister.UseVisualStyleBackColor = false;
            this.btnMemberRegister.Click += new System.EventHandler(this.MemberRegister_Click);
            // 
            // imgLoginForm
            // 
            this.imgLoginForm.Image = ((System.Drawing.Image)(resources.GetObject("imgLoginForm.Image")));
            this.imgLoginForm.Location = new System.Drawing.Point(22, 128);
            this.imgLoginForm.Name = "imgLoginForm";
            this.imgLoginForm.Size = new System.Drawing.Size(228, 231);
            this.imgLoginForm.TabIndex = 9;
            this.imgLoginForm.TabStop = false;
            this.imgLoginForm.Click += new System.EventHandler(this.imgLoginForm_Click);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.chkShowPassword.Location = new System.Drawing.Point(572, 203);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(125, 20);
            this.chkShowPassword.TabIndex = 10;
            this.chkShowPassword.Text = "Show Password";
            this.chkShowPassword.UseVisualStyleBackColor = false;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // LoginForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Brown;
            this.ClientSize = new System.Drawing.Size(832, 503);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.imgLoginForm);
            this.Controls.Add(this.btnMemberRegister);
            this.Controls.Add(this.lblLoginForm);
            this.Controls.Add(this.llblUserId);
            this.Controls.Add(this.txtUserId);
            this.Controls.Add(this.txttPassword);
            this.Controls.Add(this.btnClearr);
            this.Controls.Add(this.btnLoginn);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.lbllUserId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.imgLoginForm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lbllUserId;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Button btnLoginn;
        private System.Windows.Forms.Button btnClearr;
        private System.Windows.Forms.TextBox txttPassword;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label llblUserId;
        private System.Windows.Forms.Label lblLoginForm;
        private System.Windows.Forms.Button btnMemberRegister;
        private System.Windows.Forms.PictureBox imgLoginForm;
        private System.Windows.Forms.CheckBox chkShowPassword;
    }
}
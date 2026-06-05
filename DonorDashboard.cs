using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodDonationSystem
{
    public partial class DonorDashboard : Form
    {
        public DonorDashboard()
        {
            InitializeComponent();
        }
        private Form LoginForm;
       
        public DonorDashboard(string name, Form login)
        {
            InitializeComponent();
            LoginForm = login;
          
            this.Text = "Admin Dashboard: " + name;  
        }

        private void DonorDashboard_Load(object sender, EventArgs e)
        {

        }
        private void btnRequestBlood_Click(object sender, EventArgs e)
        {
            try
            {
                DonorRequest requestForm = new DonorRequest(this, false);
                requestForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnViewRequest_Click(object sender, EventArgs e)
        {
            try
            {
                ViewRequest viewForm = new ViewRequest("");
                viewForm.Show();
                this.Hide();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm lf = new LoginForm();
                lf.Show();
                this.Close();
            }
        }
    }
}

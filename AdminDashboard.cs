using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BloodDonationSystem
{
    public partial class AdminDashboard : Form
    {
        private Form LoginForm;
        public AdminDashboard(string name, Form login)
        {
            InitializeComponent();
            LoginForm = login;
            this.Text = "Admin Dashboard: " + name;
        }

        private void btnManageDonors_Click(object sender, EventArgs e)
        {

            try
            {
                ManageDonors donorForm = new ManageDonors();
                donorForm.Show();
                this.Hide();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

       
        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                var result = MessageBox.Show( "Are you sure you want to logout?", "Logout",  MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    LoginForm login = new LoginForm(); 
                    login.Show();                      
                    this.Close();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void btnbloodRequest_Click(object sender, EventArgs e)
        {
            try
            {
                DonorRequest Dr  = new DonorRequest();
                Dr.Show();
                this.Hide();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }
    }
}

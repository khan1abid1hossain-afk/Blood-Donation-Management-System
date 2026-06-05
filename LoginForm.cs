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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }




        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLoginn_Click(object sender, EventArgs e)
        {
            string sql = "select * from UserDetails where Id = '" + this.txtUserId.Text + "' and Password = '" + this.txttPassword.Text + "';";
            SqlConnection sqlcon = new SqlConnection(@"Data Source=LAPTOP-ABID\SQLEXPRESS;Initial Catalog=BloodDonationDB;User ID=sa;Password=@abcd123;Encrypt=False");
            sqlcon.Open();
            SqlCommand sqlcom = new SqlCommand(sql, sqlcon);
            SqlDataAdapter sda = new SqlDataAdapter(sqlcom);
            DataSet ds = new DataSet();
            sda.Fill(ds);

            if (ds.Tables[0].Rows.Count == 1)
            {
                var name = ds.Tables[0].Rows[0][1].ToString();
                MessageBox.Show("Valid User");
                this.Visible = false;

                if (ds.Tables[0].Rows[0][3].ToString().Equals("Admin"))
                {
                    new AdminDashboard(name, this).Visible = true;
                }
               else if (ds.Tables[0].Rows[0][3].ToString().Equals("Member"))
                 {
                     new DonorDashboard (name, this).Visible = true;
                 } 
            }

            else
            {
                MessageBox.Show("Invalid User");
            }
            sqlcon.Close();
        }

        private void btnClearr_Click(object sender, EventArgs e)
        {
            txtUserId.Clear();
            txttPassword.Clear();
        }

        private void MemberRegister_Click(object sender, EventArgs e)
        {
            RegisterForm rf = new RegisterForm();
            rf.Show();
            this.Hide();
        }

        private void imgLoginForm_Click(object sender, EventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
                txttPassword.PasswordChar = '\0';
            else
                txttPassword.PasswordChar = '*';
        }
    }
}

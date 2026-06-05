using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BloodDonationSystem
{
    public partial class RegisterForm : Form
    {
        public DataAccess Da { get; set; }

        public RegisterForm()

        {
            InitializeComponent();
            this.Da = new DataAccess();

            cmbBloodGroup.Items.AddRange(new string[]
            { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToRegister())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                var checkQuery = "SELECT * FROM UserDetails WHERE Id = '" + txtUserName.Text + "'";
                var dt = this.Da.ExecuteQueryTable(checkQuery);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Username already exists! Try another.");
                    txtUserName.Clear();
                    return;
                }
      
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match!");
                    txtConfirmPassword.Clear();
                    return;
                }

                var userSql = "INSERT INTO UserDetails VALUES('" +
                               txtUserName.Text + "', '" +                   
                               txtPassword.Text + "', 'member')";
                var userCount = this.Da.ExecuteDMLQuery(userSql);

                var donorSql = "INSERT INTO Donorss VALUES('" +
                                txtUserName.Text + "', '" +
                                cmbBloodGroup.Text + "', '" +
                                txtPhone.Text + "', '" +
                                txtAge.Text + "', '" +
                                txtAddress.Text + "')";
                var donorCount = this.Da.ExecuteDMLQuery(donorSql);

                if (userCount == 1 && donorCount == 1)
                    MessageBox.Show("Registration Successful! Please Login.");
                else
                    MessageBox.Show("Registration Failed!");

                this.Close();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred in the system, please try again.\n" + exc.Message);
            }
        }        
        private bool IsValidToRegister()
        {
            if (string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(txtPassword.Text) ||
                string.IsNullOrEmpty(txtConfirmPassword.Text) || string.IsNullOrEmpty(txtPhone.Text) ||
                string.IsNullOrEmpty(cmbBloodGroup.Text))
                return false;
            else
                return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtPhone.Clear();
            txtAge.Clear();
            txtAddress.Clear();
            cmbBloodGroup.SelectedIndex = -1;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

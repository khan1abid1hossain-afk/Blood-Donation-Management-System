using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace BloodDonationSystem
{
    public partial class ManageDonors : Form
    {
        public DataAccess Da { get; set; }

        public ManageDonors()
        {
            InitializeComponent();
            this.Da = new DataAccess(); 
            this.PopulateGridView();
        }

        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtName.Text) ||
                string.IsNullOrEmpty(this.txtPhone.Text) ||
                string.IsNullOrEmpty(this.txtAge.Text) ||
                string.IsNullOrEmpty(this.cmbBloodGroup.Text))
                return false;
            else
                return true;
        }

        private void PopulateGridView(string sql = "SELECT * FROM Donors")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvDonorss.AutoGenerateColumns = true;
            this.dgvDonorss.DataSource = ds.Tables[0];
        }
        private void label2_Click(object sender, EventArgs e)
        {
          
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadData()
        {    

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ManageDonors_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                var checkSql = "select * from Donors where DonorId = '" + this.txtDonorId.Text + "';";
                var ds = this.Da.ExecuteQuery(checkSql);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    var sql = @"update Donors set 
                                FullName = '" + this.txtName.Text + @"',
                                BloodGroup = '" + this.cmbBloodGroup.Text + @"',
                                Phone = '" + this.txtPhone.Text + @"',
                                Age = " + this.txtAge.Text + @",
                                Address = '" + this.txtAddress.Text + @"'
                                where DonorID = '" + this.txtDonorId.Text + "';";

                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Data has been updated in the list");
                    else
                        MessageBox.Show("Data hasn't been updated in the list");
                }
                else
                {
                    
                    var sql = "insert into Donors (DonorId, FullName, BloodGroup, Phone, Age, Address) " +
                              "values ('" + this.txtDonorId.Text + "', '" +
                                this.txtName.Text + "', '" +
                                this.cmbBloodGroup.Text + "', '" +
                                this.txtPhone.Text + "', " +
                                this.txtAge.Text + ", '" +
                                this.txtAddress.Text + "');";

                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Data has been updated in the list");
                    else
                        MessageBox.Show("Data hasn't been updated in the list");
                }

                this.PopulateGridView();
                this.txtDonorId.Text = "";
                this.txtName.Text = "";
                this.txtAge.Text = "";
                this.txtPhone.Text = "";
                this.txtAddress.Text = "";
                this.cmbBloodGroup.SelectedIndex = -1;
                this.txtSearch.Text = "";
                this.dgvDonorss.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvDonorss.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Select Row First!", "Alert",
                        MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                var id = this.dgvDonorss.CurrentRow.Cells["DonorID"].Value.ToString();
                var name = this.dgvDonorss.CurrentRow.Cells["FullName"].Value.ToString();

                var result = MessageBox.Show("Are you sure want to delete?", "Warning",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

                if (result == DialogResult.No) return;

                var sql = "delete from Donors where DonorID = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " deleted!");
                else
                    MessageBox.Show("Not Deleted!");

                this.PopulateGridView();

                this.txtDonorId.Text = "";
                this.txtName.Text = "";
                this.txtAge.Text = "";
                this.txtPhone.Text = "";
                this.txtAddress.Text = "";
                this.cmbBloodGroup.SelectedIndex = -1;
                this.txtSearch.Text = "";
                this.dgvDonorss.ClearSelection();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Donors where BloodGroup like '" +
                      this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtDonorId.Text = "";
            this.txtName.Text = "";
            this.txtAge.Text = "";
            this.txtPhone.Text = "";
            this.txtAddress.Text = "";
            this.cmbBloodGroup.SelectedIndex = -1;
            this.txtSearch.Text = "";
            this.dgvDonorss.ClearSelection();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(this.txtDonorId.Text))
                {
                    MessageBox.Show("Please select a Donor from the list first!", "Warning");
                    return;
                }

                if (string.IsNullOrEmpty(this.txtName.Text) ||
                    string.IsNullOrEmpty(this.txtPhone.Text) ||
                    string.IsNullOrEmpty(this.txtAge.Text) ||
                    string.IsNullOrEmpty(this.cmbBloodGroup.Text))
                {
                    MessageBox.Show("Please fill all the fields!", "Validation Error");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to update this donor?",
                    "Confirm Update",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No) return;

                var sql = "update Donors set " +
                          "FullName = '" + this.txtName.Text + "', " +
                          "BloodGroup = '" + this.cmbBloodGroup.Text + "', " +
                          "Phone = '" + this.txtPhone.Text + "', " +
                          "Age = " + this.txtAge.Text + ", " +
                          "Address = '" + this.txtAddress.Text + "' " +
                          "where DonorId = " + this.txtDonorId.Text + ";";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Donor updated successfully!", "Success");
                else
                    MessageBox.Show("Update failed!", "Failed");

                this.PopulateGridView();

                this.txtDonorId.Text = "";
                this.txtName.Text = "";
                this.txtAge.Text = "";
                this.txtPhone.Text = "";
                this.txtAddress.Text = "";
                this.cmbBloodGroup.SelectedIndex = -1;
                this.txtSearch.Text = "";
                this.dgvDonorss.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void dgvDonorss_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgvDonorss.CurrentRow != null)
                {
                    this.txtDonorId.Text = this.dgvDonorss.CurrentRow.Cells["DonorId"].Value.ToString();
                    this.txtName.Text = this.dgvDonorss.CurrentRow.Cells["FullName"].Value.ToString();
                    this.cmbBloodGroup.Text = this.dgvDonorss.CurrentRow.Cells["BloodGroup"].Value.ToString();
                    this.txtPhone.Text = this.dgvDonorss.CurrentRow.Cells["Phone"].Value.ToString();
                    this.txtAge.Text = this.dgvDonorss.CurrentRow.Cells["Age"].Value.ToString();
                    this.txtAddress.Text = this.dgvDonorss.CurrentRow.Cells["Address"].Value.ToString();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard aD = new AdminDashboard("admin", null);
            aD.Show();
            this.Close();
        }
    }
}


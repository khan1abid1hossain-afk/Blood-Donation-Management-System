using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloodDonationSystem
{
    public partial class ViewRequest : Form
    {
        private string loggedInUser;
        public ViewRequest(string loggedInUser)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.loggedInUser = loggedInUser;
            this.PopulateGridView();
            ;
        }

        public DataAccess Da { get; set; }

        private void PopulateGridView(string sql = null)
        {
            try
            {
                if (sql == null)
                {
                    sql = "SELECT * FROM BloodRequest WHERE PatienetName = '" + loggedInUser + "';";
                }

                var ds = this.Da.ExecuteQuery(sql);
                this.dgvRequest.AutoGenerateColumns = true;
                this.dgvRequest.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }
        private void ViewRequest_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DonorDashboard donorDashboard = new DonorDashboard("", null);
            donorDashboard.Show();
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var sql = "select * from BloodRequest where PatienetName like '" +
                          this.txtSearch.Text + "%' or BloodGroup like '" +
                          this.txtSearch.Text + "%' or Status like '" +
                          this.txtSearch.Text + "%';";
                this.PopulateGridView(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

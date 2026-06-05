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
    
    public partial class DonorRequest : Form
    {
        public DonorRequest()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            cmbBloodGroup.Items.AddRange(new string[]
        {
            "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"
        });

            this.PopulateGridView();
            this.Da = new DataAccess();
            this.AutoIdGenerate();
            
        }
        public DataAccess Da { get; set; }

        public DonorRequest(Form prev, bool admin = false)
        {
            InitializeComponent();
            this.Da = new DataAccess();
          ;
            cmbBloodGroup.Items.AddRange(new string[]
            { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });

            this.AutoIdGenerate();
            this.PopulateGridView(); 
        }

        private void AutoIdGenerate()
        {
            var sql = "SELECT MAX(RequestId) FROM BloodRequest";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldId = dt.Rows[0][0].ToString();

            if (string.IsNullOrEmpty(oldId))
                this.txtRequestId.Text = "1";
            else
                this.txtRequestId.Text = (Convert.ToInt32(oldId) + 1).ToString();
        }



        private void PopulateGridView(string sql = "select * from BloodRequest;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvRequest.AutoGenerateColumns = true;
            this.dgvRequest.DataSource = ds.Tables[0];
        }

        private void DonorRequest_Load(object sender, EventArgs e)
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


                var sql = "INSERT INTO BloodRequest (RequestId, PatienetName, BloodGroup, UnitsNeeded, Hospital, RequestDate, Status) " +
                  "VALUES (" + this.txtRequestId.Text + ", '" +
                  this.txtPatienetName.Text + "', '" +
                     this.cmbBloodGroup.Text + "', " +
                    this.txtUnitsNeeded.Text + ", '" +
                      this.txtHospital.Text + "', '" +
                    DateTime.Now.ToString("yyyy-MM-dd") + "', 'Pending')";

                var count = this.Da.ExecuteDMLQuery(sql);  

                if (count == 1)
                    MessageBox.Show("Data has been added in the list");
                else
                    MessageBox.Show("Data hasn't been added in the list");

                this.PopulateGridView();
                this.txtPatienetName.Text = "";
                this.cmbBloodGroup.SelectedIndex = -1;
                this.txtUnitsNeeded.Text = "";
                this.txtHospital.Text = "";
                this.dgvRequest.ClearSelection();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred in the system, \n" + exc.Message);
            }
        }


        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtPatienetName.Text) ||
                string.IsNullOrEmpty(this.txtHospital.Text) ||
                string.IsNullOrEmpty(this.txtUnitsNeeded.Text) ||
                string.IsNullOrEmpty(this.cmbBloodGroup.Text))
                return false;
            else
                return true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DonorDashboard Da = new DonorDashboard("",null);
            Da.Show();
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtPatienetName.Text = "";
            this.cmbBloodGroup.SelectedIndex = -1;
            this.txtUnitsNeeded.Text = "";
            this.txtHospital.Text = "";
            this.dgvRequest.ClearSelection();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRequest.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row to delete");
                    return;
                }

                var requestId = dgvRequest.SelectedRows[0].Cells["RequestId"].Value.ToString();

                var confirm = MessageBox.Show("Are you sure you want to delete?", "Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    var sql = "DELETE FROM BloodRequest WHERE RequestId = " + requestId;
                    var count = this.Da.ExecuteDMLQuery(sql);

                    if (count == 1)
                        MessageBox.Show("Deleted successfully!");
                    else
                        MessageBox.Show("Delete failed!");

                    this.PopulateGridView(); 
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }
    }
}

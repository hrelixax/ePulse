using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmReferralPaymentModuleList : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;
        public string Public_Flag_For_Rpt;

        DOSpecalistHospitalSystem.DOLicenceSchedule objDOLicenceSchedule;
        DALSpecalistHospitalSystem.DALLicenceSchedule objDALLicenceSchedule;

        public DataTable dt;
        
        public int IPDPId;

        public frmReferralPaymentModuleList()
        {
            try
            {
                InitializeComponent();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public frmReferralPaymentModuleList(DataTable dt)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt; 

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }              

     

      

        private void frmIPDBilling_Load(object sender, EventArgs e)
        {
          
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                frmLicenceSchedule o = new frmLicenceSchedule(Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value));
                o.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
    }
}

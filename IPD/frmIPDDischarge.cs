using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SpecalistHospitalSystem
{
    public partial class frmIPDDischarge : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        public DataTable dt;
        
        public int IPDPId;

        public frmIPDDischarge()
        {
            try
            {
                InitializeComponent();
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.Flag = 5;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dt.DefaultView.Sort = "AdmissionDate desc";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;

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

  

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if (selectedby == 0)
                txtSearch.Visible = true;
            else if (selectedby == 1)
                txtSearch.Visible = true;
            else if (selectedby == 2)
                txtSearch.Visible = true;
            else if (selectedby == 3)
                txtSearch.Visible = false;
        }

      

        private void frmIPDDischarge_Load(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
           
            dt.DefaultView.Sort = "AdmissionDate desc";
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {           
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//By Name
                {
                    objDOPatientIPD.RelativeFName = txtSearch.Text;
                    objDOPatientIPD.Flag = 6;
                    flag_update_checked = 0;
                }
                else if (selectedby == 1)//By Checked Only
                {
                    objDOPatientIPD.Flag = 7;
                    flag_update_checked = 1;
                }
                DataTable dt1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                if (dt1.Rows.Count != 0)                 
                {
                    dt1.DefaultView.Sort = "AdmissionDate desc";
                    dataGridView1.DataSource = dt1;
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
            }
        }

       
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmIPDDischarge_Load(sender ,e);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            IPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
            frmFillIPDDischarge o = new frmFillIPDDischarge(IPDPId);
            o.Show();
        }

        private void frmIPDDischarge_Load_1(object sender, EventArgs e)
        {

        }

      
    }
}

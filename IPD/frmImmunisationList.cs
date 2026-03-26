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
    public partial class frmImmunisationList : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        public DataTable dt;
        
        public int IPDPId;

        public frmImmunisationList()
        {
            try
            {
                InitializeComponent();
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.Flag = 15;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                pnlImmunisation.Visible = false;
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

        private void frmIPDMain_Load(object sender, EventArgs e)
        {
           
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            //dt.DefaultView.Sort = "";
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
            }
            pnlImmunisation.Visible = false;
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
                    dataGridView1.DataSource = dt1;
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlImmunisation.Visible = true;

            ////new
            //IPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
            //frmImmunization_Schedule o = new frmImmunization_Schedule(IPDPId);
            //o.Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmIPDMain_Load(sender ,e);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPediatrician_Click(object sender, EventArgs e)
        {
            IPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
            frmImmunization_Schedule o = new frmImmunization_Schedule(IPDPId);
            o.Show();

        }

        private void btnGynecologist_Click(object sender, EventArgs e)
        {
            IPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
            IPD.frmMaster_ImmunizationGyn o = new IPD.frmMaster_ImmunizationGyn(IPDPId);
            
            o.Show();
        }

        private void btnExitPnl_Click(object sender, EventArgs e)
        {
            pnlImmunisation.Visible = false;
        }

      
    }
}

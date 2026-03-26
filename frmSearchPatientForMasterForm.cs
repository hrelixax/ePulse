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
    public partial class frmSearchPatientForMasterForm : Form
    {

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        

        public frmSearchPatientForMasterForm()
        {
            try
            {
                InitializeComponent();
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                
                objDOPatientIPD.Flag = 5;
                DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                if (dtnew.Rows.Count != 0)
                    dataGridView1.DataSource = dtnew;

                //for hiding PatientIPDID
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                ////for hiding DischargeDate
                //dataGridView1.Columns["DischargeDate"].Visible = false;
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

        private void btnSearch_Click(object sender, EventArgs e)
        {

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.RelativeFName = txtSearch.Text;//here relativeFName is used as PatientName 
            objDOPatientIPD.Flag = 6;
            DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dtnew.Rows.Count != 0)
                dataGridView1.DataSource = dtnew;
            else
                MessageBox.Show("Record Is Not Present!!!");
        
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

            objDOPatientIPD.Flag = 5;
            DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dtnew.Rows.Count != 0)
                dataGridView1.DataSource = dtnew;

            //for hiding PatientIPDID
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            //for hiding PatientId
            dataGridView1.Columns["PatientId"].Visible = false;
            ////for hiding DischargeDate
            //dataGridView1.Columns["DischargeDate"].Visible = false;

            txtSearch.Clear();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        
     
    }
}

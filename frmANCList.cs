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
    public partial class frmANCList : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOANC_List objDOANC_List;
        DALSpecalistHospitalSystem.DALANC_List objDALANC_List;

        DOSpecalistHospitalSystem.DOANC_Visit_Details objDOANC_Visit_Details;
        DALSpecalistHospitalSystem.DALANC_Visit_Details objDALANC_Visit_Details;
        
        private int Public_OPDID;

        

        public frmANCList(DataTable dtDGV)
        {
            try
            {
                InitializeComponent();
                DGVPatientIntro.DataSource = dtDGV;
                //for hiding PatientOPDId
                DGVPatientIntro.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                DGVPatientIntro.Columns["PatientId"].Visible = false;
                Public_OPDID = Convert.ToInt32(dtDGV.Rows[0]["PatientOPDId"]);

                objDOANC_Visit_Details = new DOSpecalistHospitalSystem.DOANC_Visit_Details();
                objDALANC_Visit_Details = new DALSpecalistHospitalSystem.DALANC_Visit_Details();
                objDOANC_Visit_Details.OPDID = Public_OPDID;
                objDOANC_Visit_Details.Flag=6;
                dataGridView1.DataSource = objDALANC_Visit_Details.Load(objDOANC_Visit_Details).Tables[0];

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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {                
                frmFillANCVisitDetails o = new frmFillANCVisitDetails(Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value),"UPDATE");
                o.Show();
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            try
            {
                
                    objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                    objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                    objDOANC_List.OPDID = Public_OPDID;
                    objDOANC_List.Flag = 6;

                    if (objDALANC_List.Load(objDOANC_List).Tables[0].Rows.Count == 0)
                    {
                        frmFillANCInfoAndInvestigations o = new frmFillANCInfoAndInvestigations(Public_OPDID, "INSERT");
                        o.Show();
                    }
                    else
                    {
                        frmFillANCVisitDetails o = new frmFillANCVisitDetails(Public_OPDID,"INSERT");
                        o.Show();
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnUpdateInfoAndInvestigations_Click(object sender, EventArgs e)
        {
            try
            {
                    objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                    objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                    objDOANC_List.OPDID = Public_OPDID;
                    objDOANC_List.Flag = 6;

                    if (objDALANC_List.Load(objDOANC_List).Tables[0].Rows.Count > 0)
                    {
                        frmFillANCInfoAndInvestigations o = new frmFillANCInfoAndInvestigations(Public_OPDID, "UPDATE");
                        o.Show();
                    }
                    else
                    {
                        frmFillANCInfoAndInvestigations o = new frmFillANCInfoAndInvestigations(Public_OPDID, "INSERT");
                        o.Show();
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmANCList_Load(object sender, EventArgs e)
        {

        }     

  

      
     
      
    }
}

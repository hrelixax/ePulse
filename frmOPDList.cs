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
    public partial class frmOPDList : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;
        public int OPDPId;

        public frmOPDList()
        {
            try
            {
                InitializeComponent();

                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();

                
                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();

                objDOMaster_Consultant.Flag = 6;
                DataTable dtonsultant = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                cmbConsultant.DataSource = dtonsultant;
                dtonsultant.DefaultView.Sort = "Name asc";
                cmbConsultant.DisplayMember = "Name";
                cmbConsultant.ValueMember = "ConsultantID";
                DataRow drr;
                drr = dtonsultant.NewRow();
                drr["ConsultantID"] = "0";
                drr["Name"] = "$---Select---$";
                dtonsultant.Rows.Add(drr);
                dtonsultant.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbConsultant.DataSource = dtonsultant;
                cmbConsultant.DisplayMember = "Name";
                cmbConsultant.ValueMember = "ConsultantID";
                cmbConsultant.Text = "$---Select---$";

                objDOMaster_ReferredDoc.Flag = 8;
                DataTable dtReferredDoc = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                //-------------------------
                //adding SELF

                DataRow drr1;
                drr1 = dtReferredDoc.NewRow();
                drr1["RefDocId"] = "0";
                drr1["Name"] = "Self";
                dtReferredDoc.Rows.Add(drr1);
                dtReferredDoc.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbRefferedBy.DataSource = dtReferredDoc;
                cmbRefferedBy.DisplayMember = "Name";
                cmbRefferedBy.ValueMember = "RefDocId";
                cmbRefferedBy.Text = "Self";

                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                objDOPatientOPD.Flag = 6;
                DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                dt.DefaultView.Sort = "VisitDate DESC";
                dataGridView1.DataSource = dt;
                
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;

                dataGridView1.Columns["ReferredId"].Visible = false;

                dataGridView1.Columns["ConsultantID"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;
                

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

     

        //private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        //{
        //    try
        //    {
        //        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
        //        frmFillOPD o = new frmFillOPD(OPDPId,flag_update_checked);
        //        o.Show();
        //        this.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.ToString());
        //    }
        //}

  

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

      

        private void frmOPDList_Load(object sender, EventArgs e)
        {
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            objDOPatientOPD.Flag = 6;
            
            DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
            dt.DefaultView.Sort = "VisitDate desc";
            dataGridView1.DataSource = dt;
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            if (selectedby == 0)//By Name
            {
                objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.Flag = 8;
                flag_update_checked = 0;
            }
            else if (selectedby == 1)//By PatientId
            {
                objDOPatientIntro.PatientId = Convert.ToInt32(txtSearch.Text);
                objDOPatientIntro.Flag = 10;
                flag_update_checked = 0;
            }
            else if (selectedby == 2)//By PatientOPDId
            {
                objDOPatientOPD.PatientOPDId = Convert.ToInt32(txtSearch.Text);
                objDOPatientOPD.Flag = 10;

                DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                int PatientID = Convert.ToInt32(dt.Rows[0]["PatientId"]);

                objDOPatientIntro.PatientId = PatientID;
                objDOPatientIntro.Flag = 10;
                flag_update_checked = 0;
            }
            else if (selectedby == 3)//By Checked Only
            {
                objDOPatientIntro.Flag = 11;
                flag_update_checked = 1;
            }
            DataTable dt1 = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
            if (dt1.Rows.Count != 0)
            {
                dt1.DefaultView.Sort = "VisitDate desc";
                dataGridView1.DataSource = dt1;
                dataGridView1.Columns["AddedOn"].Visible = false;

                cmbConsultant.Enabled=true;
                cmbRefferedBy.Enabled=true;
                btnSave.Enabled = true;
            }
            else
                MessageBox.Show("Record Is Not Present!!!");
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            frmOPDList_Load(sender, e);
            txtSearch.Clear();
            txtSearch.Visible = true;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                cmbRefferedBy.SelectedValue = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ReferredId"].Value);
                cmbConsultant.SelectedValue = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ConsultantID"].Value);           
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                objDOPatientOPD.PatientOPDId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                objDOPatientOPD.Flag=12;
                DataTable dtPatientOPD = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

                //update with new values...
                
                objDOPatientOPD.PatientOPDId = Convert.ToInt32(dtPatientOPD.Rows[0]["PatientOPDId"]);
                objDOPatientOPD.PatientId = Convert.ToInt32(dtPatientOPD.Rows[0]["PatientId"]);
                objDOPatientOPD.Summary = dtPatientOPD.Rows[0]["Summary"].ToString();
                objDOPatientOPD.Treatement = dtPatientOPD.Rows[0]["Treatement"].ToString();
                objDOPatientOPD.ChargesId = Convert.ToInt32(dtPatientOPD.Rows[0]["ChargesId"]);
                objDOPatientOPD.ECG = Convert.ToInt32(dtPatientOPD.Rows[0]["ECG"]);
                objDOPatientOPD.XRAY = Convert.ToInt32(dtPatientOPD.Rows[0]["XRAY"]);
                objDOPatientOPD.OPDSurgicalProcedureID = Convert.ToInt32(dtPatientOPD.Rows[0]["OPDSurgicalProcedureID"]);
             
                //objDOPatientOPD.ReferredId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ReferredId"].Value);
                //objDOPatientOPD.ConsultantID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ConsultantID"].Value);

                objDOPatientOPD.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                objDOPatientOPD.ConsultantID = Convert.ToInt32(cmbConsultant.SelectedValue);
                
                //check date here
                objDOPatientOPD.VisitDate = Convert.ToDateTime(dtPatientOPD.Rows[0]["VisitDate"]);
                objDOPatientOPD.IsCheck = Convert.ToInt32(dtPatientOPD.Rows[0]["IsCheck"]);
                objDOPatientOPD.FollowUpDate = Convert.ToString(dtPatientOPD.Rows[0]["FollowUpDate"]);
                objDOPatientOPD.Sonography = Convert.ToInt32(dtPatientOPD.Rows[0]["Sonography"]);
                objDOPatientOPD.PatientOPDIdWithSr = Convert.ToString(dtPatientOPD.Rows[0]["PatientOPDIdWithSr"]);
                objDOPatientOPD.Flag = 2;
                objDALPatientOPD.Load(objDOPatientOPD);
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

      
    }
}

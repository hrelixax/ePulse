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
    public partial class frmOPDHistory : Form
    {      

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        public int selectedby;

        public frmOPDHistory()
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

        private void frmOPDHistory_Load(object sender, EventArgs e)
        {
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            //objDOPatientOPD.Flag=13;
            //DataTable dt= objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
            //dt.DefaultView.Sort = "VisitDate DESC";
            //dataGridView1.DataSource=dt;
            ////for hiding PatientOPDId
            //dataGridView1.Columns["PatientOPDId"].Visible = false;
            ////for hiding PatientId
            //dataGridView1.Columns["PatientId"].Visible = false;

            dataGridView1.DataSource = null;
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

    

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            //show_Hide_Dates();
        }

        private void show_Hide_Dates()
        {
            if (selectedby == 0)
            {
                label1.Visible = false;   
                txtName.Visible = false;

                label3.Visible = true;
                dtpFromDate.Visible = true;
                dtpToDate.Visible = true;
                lblTo.Visible = true;
            }
            else if (selectedby > 0)
            {
                label1.Visible = true;
                    txtName.Visible = true;

                    label3.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    lblTo.Visible = false;
            }           
            
        }


     
      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                string From_Date = dtpFromDate.Value.ToString();
                string To_Date = dtpToDate.Value.ToString();

                if (selectedby == 0)//By Patient Name With Dates
                {
                   
                    objDOPatientOPD.PatientOPDIdWithSr = txtName.Text;
                    objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                    objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date

                    objDOPatientOPD.Flag = 17;
                }
                else if (selectedby == 1)//By Consultant Name With Dates
                {
                    objDOPatientOPD.PatientOPDIdWithSr = txtName.Text;
                    objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                    objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date
                    objDOPatientOPD.Flag = 30;                 
                }
                else if (selectedby == 2)//By Ref Doc Name With Dates
                {
                    objDOPatientOPD.PatientOPDIdWithSr = txtName.Text;
                    objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                    objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date
                    objDOPatientOPD.Flag = 32;
                }
              


              
                DataTable dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                if (dt1.Rows.Count != 0)
                {
                    dataGridView1.DataSource = dt1;
                    //for hiding PatientOPDId
                    dataGridView1.Columns["PatientOPDId"].Visible = false;
                    //for hiding PatientId
                    dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["AddedOn"].Visible = false;
                    dt1.DefaultView.Sort = "VisitDate DESC";
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmOPDHistory_Load(sender, e);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                  //2 for Login to server                 
                Reports.rptOPDHistory cryRptNew = new Reports.rptOPDHistory();


                     TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                     TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                     ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                     Tables CrTablesNew;

                     crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                     crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                     crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                     crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                     CrTablesNew = cryRptNew.Database.Tables;
                     foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                     {
                         crtableLogoninfoNew = CrTable.LogOnInfo;
                         crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                         CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                     }

                     cryRptNew.SetParameterValue("FromDate", dtpFromDate.Value);
                     cryRptNew.SetParameterValue("ToDate", dtpToDate.Value);

                     cryRptNew.SetParameterValue("@PatientOPDId", 0);
                     cryRptNew.SetParameterValue("@PatientId", 0);
                     cryRptNew.SetParameterValue("@Summary", dtpFromDate.Value.ToString());
                     cryRptNew.SetParameterValue("@Treatement", dtpToDate.Value.ToString());
                     cryRptNew.SetParameterValue("@ChargesId", 0);             
                              
                     cryRptNew.SetParameterValue("@ECG", 0);
                     cryRptNew.SetParameterValue("@XRAY", 0);
                     cryRptNew.SetParameterValue("@OPDSurgicalProcedureID", 0);
                     cryRptNew.SetParameterValue("@ConsultantID", 0);
                     cryRptNew.SetParameterValue("@ReferredId", 0);

                     cryRptNew.SetParameterValue("@VisitDate", DateTime.Now);
                     cryRptNew.SetParameterValue("@IsCheck", 0);
                     cryRptNew.SetParameterValue("@FollowUpDate", DateTime.Now);
                     cryRptNew.SetParameterValue("@Sonography", 0);
                     cryRptNew.SetParameterValue("@PatientOPDIdWithSr", txtName.Text);
                     cryRptNew.SetParameterValue("@Flag", 17);

                     frmrptOPDPaper obj = new frmrptOPDPaper();
                     //frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                     obj.crystalReportViewer1.ReportSource = cryRptNew;
                     obj.Refresh();
                     obj.Show();

                     this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

         
    
    }
}

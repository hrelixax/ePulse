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
    public partial class frmReferralPaymentSummaryList : Form
    {
        DOSpecalistHospitalSystem.DOReferralPaymentModule objDOReferralPaymentModule;
        DALSpecalistHospitalSystem.DALReferralPaymentModule objDALReferralPaymentModule;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;
      

        public int selectedby;
        public DataTable dt1;
        public int Public_Flag_For_Rpt;

        public frmReferralPaymentSummaryList()
        {
            try
            {
                InitializeComponent();
                DeclareAllObj();
                FillCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    
        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                
                //-----------------
                //2 for Login to server
                Reports.Master_Reports.rptReferralConsultantPaymentModule cryRpt = new Reports.Master_Reports.rptReferralConsultantPaymentModule();
                //Reports.rptLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.Reports.rptLabPaymentReceipt();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                ////crConnectionInfo.UserID = "SSH1";
                ////crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                
                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTables = cryRpt.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }
                //-----------------

                //cryRpt.SetDataSource(dt1);
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value.ToString());
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value.ToString());
                cryRpt.SetParameterValue("RefDocName", cmbRefferedBy.Text);
                cryRpt.SetParameterValue("PatientName", cmbPatientName.Text);
                cryRpt.SetParameterValue("Flag", cmbSearchBy.Text);

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void DeclareAllObj()
        {
            try
            {
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();

                objDOReferralPaymentModule = new DOSpecalistHospitalSystem.DOReferralPaymentModule();
                objDALReferralPaymentModule = new DALSpecalistHospitalSystem.DALReferralPaymentModule();

                FillCombo();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public void FillCombo()
        {

            try
            {
                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;


                //fill Ref Doc combo
                objDOMaster_ReferredDoc.Flag = 8;
                DataTable dt2 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                //-------------------------
                //adding SELF

                //DataRow drr1;
                //drr1 = dt2.NewRow();
                //drr1["RefDocId"] = "0";
                //drr1["Name"] = "Self";
                //dt2.Rows.Add(drr1);
                dt2.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbRefferedBy.DataSource = dt2;
                cmbRefferedBy.DisplayMember = "Name";
                cmbRefferedBy.ValueMember = "RefDocId";
                //                cmbRefferedBy.Text = "Self";


                //fill Patient combo
                objDOReferralPaymentModule.Flag=7;
                DataTable dtPatientName = objDALReferralPaymentModule.Load(objDOReferralPaymentModule).Tables[0];                
                cmbPatientName.DataSource = dtPatientName;
                cmbPatientName.DisplayMember = "PatientName";
                //cmbPatientName.ValueMember = "RefDocId";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Between Cheque Date
                //By Doctor Name And Date
                //By Patient Name And Date
                               

                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                if (selectedby == 0)//Between Cheque Date
                {
                    //lblFrom.Visible = true;
                    //lblTo.Visible = true;
                    //dtpFromDate.Visible = true;
                    //dtpToDate.Visible = true;

                    cmbRefferedBy.Visible = false;
                    cmbPatientName.Visible = false;
                    
                  
                }
                else if (selectedby == 1)//By Ref Doctor Name
                {
                    //lblFrom.Visible = false;
                    //lblTo.Visible = false;
                    //dtpFromDate.Visible = false;
                    //dtpToDate.Visible = false;

                    cmbRefferedBy.Visible = true;
                    cmbPatientName.Visible = false;
                   
                }
                else if (selectedby == 2)//By Patient Name
                {
                    //lblFrom.Visible = false;
                    //lblTo.Visible = false;
                    //dtpFromDate.Visible = false;
                    //dtpToDate.Visible = false;

                    cmbRefferedBy.Visible = false;
                    cmbPatientName.Visible = true;
                }
                
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void frmReferralPaymentSummaryList_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;

            lblTo.Visible = false;
            dtpFromDate.Visible = false;
            dtpToDate.Visible = false;

            cmbRefferedBy.Visible = false;
            cmbPatientName.Visible = false;
        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}

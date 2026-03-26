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
    public partial class frmDailyAdmissionReport : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        
        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public int selectedby;
        public DataTable dt1;
        public string Name;

       

        public frmDailyAdmissionReport()
        {
            try
            {
                InitializeComponent();
                dtpReportDate.Value = System.DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
         public frmDailyAdmissionReport(string s)
        {
            try
            {
                InitializeComponent();
                dtpReportDate.Value = System.DateTime.Now;

                Name=s;
                lblHeading.Text = Name;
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
                //update ipdbillinginfo table upto current date

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.Flag = 5;
                DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        frmFillIPDBilling o = new frmFillIPDBilling(Convert.ToInt32(dt.Rows[i]["PatientIPDID"]),dtpReportDate.Value);
                    }

                    #region "DAILY ADMISSION REPORT"
                    if (Name == "DAILY ADMISSION REPORT")
                    {
                        frmrptIPDSummary o = new frmrptIPDSummary();
                        IPD.IPDReports.rptDailyAdmissionReport cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptDailyAdmissionReport();
                        //-----------------
                        //2 for Login to server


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


                        cryRpt.SetParameterValue("Report_Date", dtpReportDate.Value);


                        o.crystalReportViewer1.ReportSource = cryRpt;
                        o.Show();
                    }
                    #endregion

                    
                }
                else
                    MessageBox.Show("No Patient Is Admitted...");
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

        private void cmbCriteria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmDailyAdmissionReport_Load(object sender, EventArgs e)
        {
           
            
            
            
        }

      

     

         
    
    }
}

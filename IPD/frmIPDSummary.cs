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
    public partial class frmIPDSummary : Form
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

        public frmIPDSummary()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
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
                    IPD.IPDReports.rptIPDSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDSummary();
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
                    //cryRpt.SetDatabaseLogon("sa", "123", "COMP-PC\SQLEXPRESS", "Db_BNH"); 


                    cryRpt.SetParameterValue("FromDate", dtpFromDate.Value);
                    cryRpt.SetParameterValue("ToDate", dtpToDate.Value);
                    cryRpt.SetParameterValue("Status", cmbSearchBy.Text);
                    cryRpt.SetParameterValue("Name", txtName.Text);

                    o.crystalReportViewer1.ReportSource = cryRpt;
                    o.Show();
             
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

     
    
    }
}

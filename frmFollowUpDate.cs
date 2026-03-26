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
    public partial class frmFollowUpDate : Form
    {

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        string Heading = "";
        public frmFollowUpDate()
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
        public frmFollowUpDate(string strHeading)
        {
            try
            {
                InitializeComponent();
                Heading = strHeading;
                lblHeading.Text = Heading + " Follow Up Date Report";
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
                Reports.rptFollowUpDateOPD cryRptOPD = new Reports.rptFollowUpDateOPD();
                IPD.IPDReports.rptFollowUpDateIPD cryRptIPD = new IPD.IPDReports.rptFollowUpDateIPD();

                    
                    //-----------------
                    //2 for Login to server
                    //IPD.IPDReports.rptIPDSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDSummary();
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

                    if (Heading == "OPD")
                        CrTables = cryRptOPD.Database.Tables;
                    else
                        CrTables = cryRptIPD.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }
                    //-----------------

                    if (Heading == "OPD")
                    {                       
                        cryRptOPD.SetParameterValue("@VisitDate", dtpFromDate.Value);
                        cryRptOPD.SetParameterValue("@FollowUpDate", dtpToDate.Value);
                    }
                    else
                    {
                        cryRptIPD.SetParameterValue("@AdmissionDate", dtpFromDate.Value);
                        cryRptIPD.SetParameterValue("@FollowUpDate", dtpToDate.Value);
                    }
                    
                    frmrptIPDSummary o=new frmrptIPDSummary();
                    if (Heading == "OPD")
                        o.crystalReportViewer1.ReportSource = cryRptOPD;
                    else
                        o.crystalReportViewer1.ReportSource = cryRptIPD;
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

    
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region filling DGV...
                DataTable dt;
                if (Heading == "OPD")
                {
                    objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                    objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                    objDOPatientOPD.VisitDate = dtpFromDate.Value;
                    objDOPatientOPD.FollowUpDate = Convert.ToString(dtpToDate.Value);
                    objDOPatientOPD.Flag = 24;
                    dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                    dataGridView1.DataSource = dt;
                    //dataGridView1.Columns[""].Visible = false;
                }
                else
                {
                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.AdmissionDate = dtpFromDate.Value;
                    objDOPatientIPD.FollowUpDate = dtpToDate.Value;
                    objDOPatientIPD.Flag = 14;
                    dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["PatientIPDID"].Visible = false;
                }



                //Hide Columns here...



                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmFollowUpDate_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

     
    
    }
}

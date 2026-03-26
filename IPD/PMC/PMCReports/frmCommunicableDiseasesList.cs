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
    public partial class frmCommunicableDiseasesList : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;
        public string Public_Flag_For_Rpt;

        DOSpecalistHospitalSystem.DOPMC_CommunicableDiseasesModule objDOPMC_CommunicableDiseasesModule;
        DALSpecalistHospitalSystem.DALPMC_CommunicableDiseasesModule objDALPMC_CommunicableDiseasesModule;

        public DataTable dt;
        
        public int IPDPId;

        public frmCommunicableDiseasesList()
        {
            try
            {
                InitializeComponent();
                FillData();
               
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
            if (selectedby == 0)//Between Admission Dates
            {
                Public_Flag_For_Rpt = "Between Admission Date";

                lblFrom.Visible=true;
                dtpFromDate.Visible=true;
                lblTo.Visible=true;
                dtpToDate.Visible=true;

                lblDiseaseName.Visible = false;
                cmbDiseaseName.Visible = false;
                
                
            }
            else if (selectedby == 1)//By Disease Name
            {
                Public_Flag_For_Rpt = "Disease Name";
                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblDiseaseName.Visible = true;
                cmbDiseaseName.Visible = true;
                

            }
            else//Between Diagnosis Date
            {
                Public_Flag_For_Rpt = "Between Diagnosis Date";

                lblFrom.Visible = true;
                dtpFromDate.Visible = true;
                lblTo.Visible = true;
                dtpToDate.Visible = true;

                lblDiseaseName.Visible = false;
                cmbDiseaseName.Visible = false;
                
                
            }
        }

      

        private void frmIPDBilling_Load(object sender, EventArgs e)
        {
            FillData();
        }

        private void FillData()
        {
            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now;


            objDOPMC_CommunicableDiseasesModule = new DOSpecalistHospitalSystem.DOPMC_CommunicableDiseasesModule();
            objDALPMC_CommunicableDiseasesModule = new DALSpecalistHospitalSystem.DALPMC_CommunicableDiseasesModule();
            objDOPMC_CommunicableDiseasesModule.Flag = 6;
            DataTable dt = objDALPMC_CommunicableDiseasesModule.Load(objDOPMC_CommunicableDiseasesModule).Tables[0];
            cmbDiseaseName.DataSource = dt;
            cmbDiseaseName.DisplayMember = "DiseaseName";
            //cmbDiseaseName.ValueMember = "PatientIPDID";
            dataGridView1.DataSource = null;
        }
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOPMC_CommunicableDiseasesModule = new DOSpecalistHospitalSystem.DOPMC_CommunicableDiseasesModule();
            objDALPMC_CommunicableDiseasesModule = new DALSpecalistHospitalSystem.DALPMC_CommunicableDiseasesModule();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//Between Admission Dates
                {

                    objDOPMC_CommunicableDiseasesModule.AdmissionDate = dtpFromDate.Value;
                    objDOPMC_CommunicableDiseasesModule.DischargeDate = dtpToDate.Value;
                    objDOPMC_CommunicableDiseasesModule.Flag = 7;
                    DataTable dt = objDALPMC_CommunicableDiseasesModule.Load(objDOPMC_CommunicableDiseasesModule).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 1)//By Disease Name
                {

                    objDOPMC_CommunicableDiseasesModule.DiseaseName = cmbDiseaseName.Text;
                    objDOPMC_CommunicableDiseasesModule.Flag = 8;
                    DataTable dt = objDALPMC_CommunicableDiseasesModule.Load(objDOPMC_CommunicableDiseasesModule).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 2)//Between Diagnosis Date
                {

                    objDOPMC_CommunicableDiseasesModule.AdmissionDate = dtpFromDate.Value;
                    objDOPMC_CommunicableDiseasesModule.DiagnosisDate = dtpToDate.Value;
                    objDOPMC_CommunicableDiseasesModule.Flag = 9;
                    DataTable dt = objDALPMC_CommunicableDiseasesModule.Load(objDOPMC_CommunicableDiseasesModule).Tables[0];
                    dataGridView1.DataSource = dt;
                }              
               
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmIPDBilling_Load(sender ,e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                  frmrptIPDSummary o = new frmrptIPDSummary();
                  
                //-----------------
                //2 for Login to server
                  IPD.PMC.PMCReports.rptCommunicableDiseases cryRpt = new IPD.PMC.PMCReports.rptCommunicableDiseases();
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
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value);
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value);
                cryRpt.SetParameterValue("Disease_Name", cmbDiseaseName.Text);                
                cryRpt.SetParameterValue("Flag", Public_Flag_For_Rpt);

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
    }
}

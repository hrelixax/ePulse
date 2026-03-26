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
    public partial class frmMTPCasesReportList : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;
        public string Public_Flag_For_Rpt;

        DOSpecalistHospitalSystem.DOPMC_MTP_Cases objDOPMC_MTP_Cases;
        DALSpecalistHospitalSystem.DALPMC_MTP_Cases objDALPMC_MTP_Cases;

        public DataTable dt;
        
        public int IPDPId;

        public frmMTPCasesReportList()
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
            if (selectedby == 0)//Between Dates
            {
                Public_Flag_For_Rpt = "Between Date";

                lblFrom.Visible=true;
                dtpFromDate.Visible=true;
                lblTo.Visible=true;
                dtpToDate.Visible=true;

                lblPatientName.Visible = false;
                cmbPatientName.Visible = false;
                lblMTPDate.Visible = false;
                dtpMTPDate.Visible = false;
                
            }
            else if (selectedby == 1)//By Patient Name
            {
                Public_Flag_For_Rpt = "By Patient Name";
                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblPatientName.Visible = true;
                cmbPatientName.Visible = true;
                lblMTPDate.Visible = false;
                dtpMTPDate.Visible = false;

            }
            else//By DOC Date
            {
                Public_Flag_For_Rpt = "By MTP Date";

                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblPatientName.Visible = false;
                cmbPatientName.Visible = false;
                lblMTPDate.Visible = true;
                dtpMTPDate.Visible = true;
                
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
            dtpMTPDate.Value = DateTime.Now;

            objDOPMC_MTP_Cases = new DOSpecalistHospitalSystem.DOPMC_MTP_Cases();
            objDALPMC_MTP_Cases = new DALSpecalistHospitalSystem.DALPMC_MTP_Cases();
            objDOPMC_MTP_Cases.Flag = 6;
            DataTable dt = objDALPMC_MTP_Cases.Load(objDOPMC_MTP_Cases).Tables[0];
            cmbPatientName.DataSource = dt;
            cmbPatientName.DisplayMember = "PatientName";
            //cmbPatientName.ValueMember = "PatientIPDID";
            dataGridView1.DataSource = null;
        }
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOPMC_MTP_Cases = new DOSpecalistHospitalSystem.DOPMC_MTP_Cases();
            objDALPMC_MTP_Cases = new DALSpecalistHospitalSystem.DALPMC_MTP_Cases();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//Between Dates
                {
                 
                    objDOPMC_MTP_Cases.AdmissionDate = dtpFromDate.Value;
                    objDOPMC_MTP_Cases.DischargeDate = dtpToDate.Value;
                    objDOPMC_MTP_Cases.Flag = 7;
                    DataTable dt = objDALPMC_MTP_Cases.Load(objDOPMC_MTP_Cases).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 1)//By Patient Name
                {

                    objDOPMC_MTP_Cases.PatientName = cmbPatientName.Text;
                    objDOPMC_MTP_Cases.Flag = 8;
                    DataTable dt = objDALPMC_MTP_Cases.Load(objDOPMC_MTP_Cases).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 2)//By MTP Date
                {

                    objDOPMC_MTP_Cases.MTPDate = dtpMTPDate.Value;
                    objDOPMC_MTP_Cases.Flag = 9;
                    DataTable dt = objDALPMC_MTP_Cases.Load(objDOPMC_MTP_Cases).Tables[0];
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
                  IPD.PMC.PMCReports.rptMTPCases cryRpt = new IPD.PMC.PMCReports.rptMTPCases();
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
                cryRpt.SetParameterValue("Patient_Name", cmbPatientName.Text);
                cryRpt.SetParameterValue("MTPDate", dtpMTPDate.Value);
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

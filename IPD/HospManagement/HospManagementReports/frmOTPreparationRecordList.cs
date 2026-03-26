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
    public partial class frmOTPreparationRecordList : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;
        public string Public_Flag_For_Rpt;

        DOSpecalistHospitalSystem.DOHospManagement_OTPreparationRecord objDOHospManagement_OTPreparationRecord;
        DALSpecalistHospitalSystem.DALHospManagement_OTPreparationRecord objDALHospManagement_OTPreparationRecord;

        public DataTable dt;
        
        public int IPDPId;

        public frmOTPreparationRecordList()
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
                Public_Flag_For_Rpt = "Between Date";

                lblFrom.Visible=true;
                dtpFromDate.Visible=true;
                lblTo.Visible=true;
                dtpToDate.Visible=true;

                lblSupervisorName.Visible = false;
                cmbSupervisorName.Visible = false;
                
                
            }
            else if (selectedby == 1)//By Disease Name
            {
                Public_Flag_For_Rpt = "By Supervisor Name";
                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblSupervisorName.Visible = true;
                cmbSupervisorName.Visible = true;
                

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


            objDOHospManagement_OTPreparationRecord = new DOSpecalistHospitalSystem.DOHospManagement_OTPreparationRecord();
            objDALHospManagement_OTPreparationRecord = new DALSpecalistHospitalSystem.DALHospManagement_OTPreparationRecord();
            objDOHospManagement_OTPreparationRecord.Flag = 6;
            DataTable dt = objDALHospManagement_OTPreparationRecord.Load(objDOHospManagement_OTPreparationRecord).Tables[0];
            cmbSupervisorName.DataSource = dt;
            cmbSupervisorName.DisplayMember = "SupervisedByName";
            //cmbDiseaseName.ValueMember = "PatientIPDID";
            dataGridView1.DataSource = null;
        }
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOHospManagement_OTPreparationRecord = new DOSpecalistHospitalSystem.DOHospManagement_OTPreparationRecord();
            objDALHospManagement_OTPreparationRecord = new DALSpecalistHospitalSystem.DALHospManagement_OTPreparationRecord();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//Between Dates
                {

                    objDOHospManagement_OTPreparationRecord.StartedAtDate = dtpFromDate.Value;
                    objDOHospManagement_OTPreparationRecord.FinishedAtDate = dtpToDate.Value;
                    objDOHospManagement_OTPreparationRecord.Flag = 7;
                    DataTable dt = objDALHospManagement_OTPreparationRecord.Load(objDOHospManagement_OTPreparationRecord).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 1)//By Supervisor Name
                {

                    objDOHospManagement_OTPreparationRecord.SupervisedByName = cmbSupervisorName.Text;
                    objDOHospManagement_OTPreparationRecord.Flag = 8;
                    DataTable dt = objDALHospManagement_OTPreparationRecord.Load(objDOHospManagement_OTPreparationRecord).Tables[0];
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
                  IPD.HospManagement.HospManagementReports.rptOTPreparationRecord cryRpt = new IPD.HospManagement.HospManagementReports.rptOTPreparationRecord();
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
                cryRpt.SetParameterValue("SupervisedByName", cmbSupervisorName.Text);                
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

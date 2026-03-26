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
    public partial class frmDeliveryRegisterReportList : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;
        public string Public_Flag_For_Rpt;

        DOSpecalistHospitalSystem.DODeliveryRegister objDODeliveryRegister;
        DALSpecalistHospitalSystem.DALDeliveryRegister objDALDeliveryRegister;

        public DataTable dt;
        
        public int IPDPId;

        public frmDeliveryRegisterReportList()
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
                lblDOCBirthDate.Visible = false;
                dtpDOCBirthDate.Visible = false;
                
            }
            else if (selectedby == 1)//By Patient Name
            {
                Public_Flag_For_Rpt = "Patient Name";
                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblPatientName.Visible = true;
                cmbPatientName.Visible = true;
                lblDOCBirthDate.Visible = false;
                dtpDOCBirthDate.Visible = false;

            }
            else//By DOC Date
            {
                Public_Flag_For_Rpt = "DOC Birth Date";

                lblFrom.Visible = false;
                dtpFromDate.Visible = false;
                lblTo.Visible = false;
                dtpToDate.Visible = false;

                lblPatientName.Visible = false;
                cmbPatientName.Visible = false;
                lblDOCBirthDate.Visible = true;
                dtpDOCBirthDate.Visible = true;
                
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
            dtpDOCBirthDate.Value = DateTime.Now;

            objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
            objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
            objDODeliveryRegister.Flag = 7;
            DataTable dt = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];
            cmbPatientName.DataSource = dt;
            cmbPatientName.DisplayMember = "PatientName";
            cmbPatientName.ValueMember = "PatientIPDID";
            dataGridView1.DataSource = null;
        }
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
            objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//Between Dates
                {
                    objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                    objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
                    objDODeliveryRegister.DOC_BirthDate = dtpFromDate.Value;
                    objDODeliveryRegister.BirthNotfc_Date = dtpToDate.Value;
                    objDODeliveryRegister.Flag = 8;
                    DataTable dt = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 1)//By Patient Name
                {
                    objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                    objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
                    objDODeliveryRegister.HusbandFullName = cmbPatientName.Text;
                    objDODeliveryRegister.Flag = 9;
                    DataTable dt = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];
                    dataGridView1.DataSource = dt;
                }
                else if (selectedby == 2)//By DOC Date
                {
                    objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                    objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
                    objDODeliveryRegister.DOC_BirthDate = dtpDOCBirthDate.Value;
                    objDODeliveryRegister.Flag = 10;
                    DataTable dt = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];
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
                  IPD.IPDReports.rptDeliveryReport cryRpt = new IPD.IPDReports.rptDeliveryReport();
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
                cryRpt.SetParameterValue("DOC_BirthDate", dtpDOCBirthDate.Value);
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

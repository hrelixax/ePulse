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
    public partial class frmFillIPD : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public DataTable dt;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;
        DOSpecalistHospitalSystem.DOROLE_MANAGEMENT objDOROLE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALROLE_MANAGEMENT objDALROLE_MANAGEMENT;
        public int IPDPId_Public;
        public int PatientId_Public;
        public DateTime DOAdmission;
        public string Public_PatientName;

        public frmFillIPD(int IPDID)
        {
            try
            {
                InitializeComponent();
                //Find user type using 
                objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
                objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
                objDOROLE_MANAGEMENT.Emp_ID = Properties.Settings.Default.LoginEmpID;
                objDOROLE_MANAGEMENT.Flag = 6;
                DataTable dtMasterRole = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
                if (dtMasterRole.Rows.Count > 0)
                {                    
                    int usertype = Convert.ToInt32(dtMasterRole.Rows[0]["PrimaryRole"]);
                    if (usertype == 1)//only for admin
                        btnUpdateAllTests.Visible = true;
                    else
                        btnUpdateAllTests.Visible = false;
                }
                IPDPId_Public = IPDID;
                Refresh_Totals();            //Refreshing Both Totals
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = IPDID;
                objDOPatientIPD.Flag = 8;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                PatientId_Public = Convert.ToInt32(dt.Rows[0]["PatientId"]);
                Public_PatientName = Convert.ToString(dt.Rows[0]["PatientName"]);

                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                DOAdmission = Convert.ToDateTime(dt.Rows[0]["AdmissionDate"]);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Refresh_Totals()
        {
            frmFillIPDBilling o = new frmFillIPDBilling(IPDPId_Public);
            decimal t = o.Total_Amount;
            decimal p = o.Total_Paid_Amount;
            label5.Text = t.ToString("0.00");
            label2.Text = p.ToString("0.00");
            //lblCurrentTotalAmount.Text = "Current Total Amount  : Rs." + t.ToString("0.00");
            //lblPaidAdvancedAmount.Text = "Paid Advance Amount : Rs." + p.ToString("0.00");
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

     


      

        private void frmFillIPD_Load(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.PatientIPDID = IPDPId_Public;
            objDOPatientIPD.Flag = 8;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;

               
        }

      
        private void btnLabTest_Click(object sender, EventArgs e)
        {
            frmLabTestForIPD o = new frmLabTestForIPD(dt);//OPDPatientId, Flag_Filling_Grid);
            o.Show();
            //frmLabTest o = new frmLabTest(OPDPatientId, Flag_Filling_Grid);
            //o.Show();
            //Lab_Amount = o.Lab_Amount;
            //lblLabCharges.Text = Lab_Amount.ToString();
            //Find_Total_Amount();

            Refresh_Totals();            //Refreshing Both Totals
        }

        private void btnHospProcedures_Click(object sender, EventArgs e)
        {
            frmHospProcesuresAndVisitsForIPD o = new frmHospProcesuresAndVisitsForIPD(dt);
            o.Show();
            //MessageBox.Show("HospProcedures Form Will Be Display");
            ///same as LAB Tests form
            ///replace tests with procedures
            Refresh_Totals();            //Refreshing Both Totals
        }

       

        private void btnPatientTransfer_Click(object sender, EventArgs e)
        {
            frmPatientTransfer o = new frmPatientTransfer(dt);
            o.Show(); 
            //this.Close();
            Refresh_Totals();            //Refreshing Both Totals
        }

        private void btnSurgicalProcedures_Click(object sender, EventArgs e)
        {
            frmSurgicalProceduresForIPD o = new frmSurgicalProceduresForIPD(dt);
            o.Show();
            Refresh_Totals();            //Refreshing Both Totals
        }

        private void btnECGAndRadiologyTests_Click(object sender, EventArgs e)
        {
            FrmAddAdvice o = new FrmAddAdvice(dt);
            o.Show();
            Refresh_Totals();            //Refreshing Both Totals
        }

        private void btnDrugsAndDisposables_Click(object sender, EventArgs e)
        {
            frmDrugsAndDisposables o = new frmDrugsAndDisposables(dt);
            o.Show();
            Refresh_Totals();            //Refreshing Both Totals
        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnShowAllTest_Click(object sender, EventArgs e)
        {
            try
            {

                #region
                //2 for Login to server                

                IPD.IPDReports.rptAllTestListForPatient cryRptShowAllTests = new SpecalistHospitalSystem.IPD.IPDReports.rptAllTestListForPatient();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTablesShowAllTests;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.ServerName = ".\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesShowAllTests = cryRptShowAllTests.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesShowAllTests)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                //report condition & parameters

                cryRptShowAllTests.SetParameterValue("PatientIPDID", IPDPId_Public);

                //objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                //objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                //objDOPatientIntro.PatientId = PatientId_Public;
                //objDOPatientIntro.Flag=12;
                //DataTable dt= objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                cryRptShowAllTests.SetParameterValue("PatientName", Public_PatientName);

                IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                obj.crystalReportViewer1.ReportSource = cryRptShowAllTests;
                obj.Refresh();
                obj.Show();

                //Printing directly.
                //cryRpt.PrintToPrinter(1, false, 1, 2);
                #endregion
            
}
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnUpdateAllTests_Click(object sender, EventArgs e)
        {
            frmUpdateAllTests obj = new frmUpdateAllTests(IPDPId_Public);
            obj.Show();
        }

        private void btnPrintReplacementList_Click(object sender, EventArgs e)
        {
            try
            {
                frmUpdateDrugList o = new frmUpdateDrugList(IPDPId_Public);//, Convert.ToInt32(cmbMainCategory.SelectedValue));
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintCertificate_Click(object sender, EventArgs e)
        {
            frmPrintIPDCertificate o = new frmPrintIPDCertificate(IPDPId_Public);
            o.Show();
        }

        private void frmFillIPD_Load_1(object sender, EventArgs e)
        {

        }

        private void btnAttachIPDReport_Click(object sender, EventArgs e)
        {
            try
            {
                frmAttachIPDReports o = new frmAttachIPDReports(IPDPId_Public);
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      
    }
}

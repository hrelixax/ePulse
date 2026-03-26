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
    public partial class frmMaster_RadiologyTests : Form
    {
        DOSpecalistHospitalSystem.DORadiologyTests objDORadiologyTests;
        DALSpecalistHospitalSystem.DALRadiologyTests objDALRadiologyTests;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMaster_RadiologyTests()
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

        public frmMaster_RadiologyTests(int ID,int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;

                objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
                objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();

                objDORadiologyTests.ID = ID_Public;
                objDORadiologyTests.Flag = 4;
                DataTable dt = objDALRadiologyTests.Load(objDORadiologyTests).Tables[0];
                txtTestName.Text = dt.Rows[0]["Name"].ToString();
                txtTestCharges.Text =dt.Rows[0]["Charges"].ToString();
            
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

        private void frmMaster_RadiologyTests_Load(object sender, EventArgs e)
        {
        
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
            objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();
            if (FLAG == 0)//add new 
            {
                objDORadiologyTests.ID = Convert.ToInt32(objDALRadiologyTests.GetMaxCount());
                objDORadiologyTests.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else
            {
                objDORadiologyTests.ID = ID_Public;
                objDORadiologyTests.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDORadiologyTests.Name = txtTestName.Text;
            objDORadiologyTests.Charges = Convert.ToDecimal(txtTestCharges.Text);
            objDORadiologyTests.MasterID = 4;
            
            objDALRadiologyTests.Load(objDORadiologyTests);
            MessageBox.Show(msg);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
                objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDORadiologyTests.Name = txtSearch.Text;
                        objDORadiologyTests.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDORadiologyTests.ID = Convert.ToInt32(txtSearch.Text);
                        objDORadiologyTests.Flag = 4;
                    }

                    DataTable dt = objDALRadiologyTests.Load(objDORadiologyTests).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchRadiologyTests o = new frmSearchRadiologyTests(dt);
                        o.Show();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Radiology_Test cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Radiology_Test();
            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;

            //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
            //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //crConnectionInfo.UserID = "SSH1";
            //crConnectionInfo.Password = "SSH1";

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
            //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            Reports.Master_Reports.frm_Report_Viewer_For_All_Masters obj = new SpecalistHospitalSystem.Reports.Master_Reports.frm_Report_Viewer_For_All_Masters();

            obj.crystalReportViewer1.ReportSource = cryRpt;
            obj.Refresh();
            obj.Show();
            //Printing directly.
            //cryRpt.PrintToPrinter(1, false, 1, 2);
        }
     
    }
}

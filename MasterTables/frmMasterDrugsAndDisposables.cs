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
    public partial class frmMasterDrugsAndDisposables : Form
    {
        DOSpecalistHospitalSystem.DODrugsAndDisposables objDODrugsAndDisposables;
        DALSpecalistHospitalSystem.DALDrugsAndDisposables objDALDrugsAndDisposables;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMasterDrugsAndDisposables()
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

        public frmMasterDrugsAndDisposables(int ID,int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;

                objDODrugsAndDisposables = new DOSpecalistHospitalSystem.DODrugsAndDisposables();
                objDALDrugsAndDisposables = new DALSpecalistHospitalSystem.DALDrugsAndDisposables();

                objDODrugsAndDisposables.ID = ID_Public;
                objDODrugsAndDisposables.Flag = 4;
                DataTable dt = objDALDrugsAndDisposables.Load(objDODrugsAndDisposables).Tables[0];
                txtDrugName.Text = dt.Rows[0]["Name"].ToString();
                txtDrugCharges.Text =dt.Rows[0]["Charges"].ToString();
            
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

        private void frmMasterDrugsAndDisposables_Load(object sender, EventArgs e)
        {
        
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDODrugsAndDisposables = new DOSpecalistHospitalSystem.DODrugsAndDisposables();
            objDALDrugsAndDisposables = new DALSpecalistHospitalSystem.DALDrugsAndDisposables();
            if (FLAG == 0)//add new 
            {
                objDODrugsAndDisposables.ID = Convert.ToInt32(objDALDrugsAndDisposables.GetMaxCount());
                objDODrugsAndDisposables.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else
            {
                objDODrugsAndDisposables.ID = ID_Public;
                objDODrugsAndDisposables.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDODrugsAndDisposables.Name = txtDrugName.Text;
            objDODrugsAndDisposables.Charges = Convert.ToDecimal(txtDrugCharges.Text);
            objDODrugsAndDisposables.MasterID = 5;
            
            objDALDrugsAndDisposables.Load(objDODrugsAndDisposables);
            MessageBox.Show(msg);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDODrugsAndDisposables = new DOSpecalistHospitalSystem.DODrugsAndDisposables();
                objDALDrugsAndDisposables = new DALSpecalistHospitalSystem.DALDrugsAndDisposables();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDODrugsAndDisposables.Name = txtSearch.Text;
                        objDODrugsAndDisposables.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDODrugsAndDisposables.ID = Convert.ToInt32(txtSearch.Text);
                        objDODrugsAndDisposables.Flag = 4;
                    }

                    DataTable dt = objDALDrugsAndDisposables.Load(objDODrugsAndDisposables).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchDrugsAndDisposables o = new frmSearchDrugsAndDisposables(dt);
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
            Reports.Master_Reports.rptMaster_Drugs_And_Disposable cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Drugs_And_Disposable();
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

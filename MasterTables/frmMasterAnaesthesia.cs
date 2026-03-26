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
    public partial class frmMasterAnaesthesia : Form
    {
        DOSpecalistHospitalSystem.DOAnaesthesia objDOAnaesthesia;
        DALSpecalistHospitalSystem.DALAnaesthesia objDALAnaesthesia;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMasterAnaesthesia()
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

        public frmMasterAnaesthesia(int ID,int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;

                objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
                objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();

                objDOAnaesthesia.ID = ID_Public;
                objDOAnaesthesia.Flag = 4;
                DataTable dt = objDALAnaesthesia.Load(objDOAnaesthesia).Tables[0];
                txtAnaesthesiaName.Text = dt.Rows[0]["Name"].ToString();
                txtAnaesthesiaCharges.Text =dt.Rows[0]["Charges"].ToString();
            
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

        private void frmMasterAnaesthesia_Load(object sender, EventArgs e)
        {
        
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
            objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();
            if (FLAG == 0)//add new 
            {
                objDOAnaesthesia.ID = Convert.ToInt32(objDALAnaesthesia.GetMaxCount());
                objDOAnaesthesia.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else
            {
                objDOAnaesthesia.ID = ID_Public;
                objDOAnaesthesia.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDOAnaesthesia.Name = txtAnaesthesiaName.Text;
            objDOAnaesthesia.Charges = Convert.ToDecimal(txtAnaesthesiaCharges.Text);
            
            objDALAnaesthesia.Load(objDOAnaesthesia);
            MessageBox.Show(msg);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
                objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOAnaesthesia.Name = txtSearch.Text;
                        objDOAnaesthesia.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDOAnaesthesia.ID = Convert.ToInt32(txtSearch.Text);
                        objDOAnaesthesia.Flag = 4;
                    }

                    DataTable dt = objDALAnaesthesia.Load(objDOAnaesthesia).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchAnaesthesia o = new frmSearchAnaesthesia(dt);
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
            Reports.Master_Reports.rptMaster_Anesthesia cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Anesthesia();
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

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
    public partial class frmMaster_AdmissionType : Form
    {
        DOSpecalistHospitalSystem.DOAdmission_Type objDOAdmission_Type;
        DALSpecalistHospitalSystem.DALAdmission_Type objDALAdmission_Type;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMaster_AdmissionType()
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

        public frmMaster_AdmissionType(int ID, int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;

                objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();

                objDOAdmission_Type.ID = ID_Public;
                objDOAdmission_Type.Flag = 5;
                DataTable dt = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                txtID.Text = dt.Rows[0]["ID"].ToString();
                txtName.Text = dt.Rows[0]["Name"].ToString();
                txtPercentage.Text = dt.Rows[0]["Percentage"].ToString();
            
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

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
            objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
            if (FLAG == 0)//add new 
            {
                objDOAdmission_Type.ID = Convert.ToInt32(objDALAdmission_Type.GetMaxCount());
                objDOAdmission_Type.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else
            {
                objDOAdmission_Type.ID = ID_Public;
                objDOAdmission_Type.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDOAdmission_Type.Name = txtName.Text;
            objDOAdmission_Type.Percentage = Convert.ToDecimal(txtPercentage.Text);
            

            objDALAdmission_Type.Load(objDOAdmission_Type);
            MessageBox.Show(msg);
            ClearAll();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOAdmission_Type.Name = txtSearch.Text;
                        objDOAdmission_Type.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDOAdmission_Type.ID = Convert.ToInt32(txtSearch.Text);
                        objDOAdmission_Type.Flag = 5;
                    }

                    DataTable dt = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchAdmission_Type o = new frmSearchAdmission_Type(dt);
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
            Reports.Master_Reports.rptMaster_AdmissionType cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_AdmissionType();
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

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
            objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
            txtID.Text = objDALAdmission_Type.GetMaxCount().ToString();
            FLAG = 0;
        }

        private void ClearAll()
        {
            txtID.Clear();
            txtName.Clear();
            txtPercentage.Clear();
            txtSearch.Clear();
        }
     
    }
}

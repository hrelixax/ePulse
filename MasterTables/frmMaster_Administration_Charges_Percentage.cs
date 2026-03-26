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
    public partial class frmMaster_Administration_Charges_Percentage : Form
    {
        DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage objDOMaster_Administration_Charges_Percentage;
        DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage objDALMaster_Administration_Charges_Percentage;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMaster_Administration_Charges_Percentage()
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

        public frmMaster_Administration_Charges_Percentage(int ID, int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;

                objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
                objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();

                objDOMaster_Administration_Charges_Percentage.ID = ID_Public;
                objDOMaster_Administration_Charges_Percentage.Flag = 4;
                DataTable dt = objDALMaster_Administration_Charges_Percentage.Load(objDOMaster_Administration_Charges_Percentage).Tables[0];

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
            objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
            objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();
            if (FLAG == 0)//add new 
            {
                objDOMaster_Administration_Charges_Percentage.ID = Convert.ToInt32(objDALMaster_Administration_Charges_Percentage.GetMaxCount());
                objDOMaster_Administration_Charges_Percentage.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else
            {
                objDOMaster_Administration_Charges_Percentage.ID = ID_Public;
                objDOMaster_Administration_Charges_Percentage.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDOMaster_Administration_Charges_Percentage.Name = txtName.Text;
            objDOMaster_Administration_Charges_Percentage.Percentage = Convert.ToDecimal(txtPercentage.Text);
            
            
            objDALMaster_Administration_Charges_Percentage.Load(objDOMaster_Administration_Charges_Percentage);
            MessageBox.Show(msg);
            ClearAll();
        }

        private void ClearAll()
        {
            txtID.Clear();
            txtName.Clear();
            txtPercentage.Clear();
            txtSearch.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
                objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOMaster_Administration_Charges_Percentage.Name = txtSearch.Text;
                        objDOMaster_Administration_Charges_Percentage.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDOMaster_Administration_Charges_Percentage.ID = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_Administration_Charges_Percentage.Flag = 4;
                    }

                    DataTable dt = objDALMaster_Administration_Charges_Percentage.Load(objDOMaster_Administration_Charges_Percentage).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchMaster_Administration_Charges_Percentage o = new frmSearchMaster_Administration_Charges_Percentage(dt);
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
            Reports.Master_Reports.rptMaster_Administration_Charges_Percentage cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Administration_Charges_Percentage();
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
            objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
            objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();
          
            ClearAll();
            txtID.Text = objDALMaster_Administration_Charges_Percentage.GetMaxCount().ToString();

            FLAG = 0;//for insert new 
        }
     
    }
}

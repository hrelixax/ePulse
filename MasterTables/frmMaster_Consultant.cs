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
    public partial class frmMaster_Consultant : Form
    {
        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        public frmMaster_Consultant()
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

        private void frmMaster_Consultant_Load(object sender, EventArgs e)
        {
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
            objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();

            refreshlbEmployeeNames();

          
        }

        private void refreshlbEmployeeNames()
        {
            objDOMaster_Employee.Flag = 8;
            DataTable dt = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
            lbEmployeeNames.DataSource = dt;
            lbEmployeeNames.DisplayMember = "Name";
            lbEmployeeNames.ValueMember = "EmpID";
        }

        private void btnShiftToConsultantNames_Click(object sender, EventArgs e)
        {

                lbConsultantNames.Items.Add(lbEmployeeNames.Text);

                int MaxCount = Convert.ToInt32(objDALMaster_Consultant.GetMaxCount());
                objDOMaster_Consultant.ConsultantID = MaxCount;
            
                objDOMaster_Consultant.EmployeeID=Convert.ToInt32(lbEmployeeNames.SelectedValue);
                objDOMaster_Consultant.CreatedDate=System.DateTime.Now;
                objDOMaster_Consultant.Flag = 1;
                objDALMaster_Consultant.Load(objDOMaster_Consultant);
                refreshlbEmployeeNames();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Consultant cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Consultant(); 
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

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
    public partial class frmConsultantVisitsSummary : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        
        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;
      

        public int selectedby;
        public DataTable dt1;
        
        

        public frmConsultantVisitsSummary()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      


        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                IPD.IPDReports.rptConsultantVisitSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptConsultantVisitSummary();
                //-----------------
                //2 for Login to server
              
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
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value.ToString());
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value.ToString());

                if (selectedby == 0)//By Between Dates
                {
                    cryRpt.SetParameterValue("ConsultantID", 0);
                    cryRpt.SetParameterValue("Flag", "By Between Dates");
                }
                else if (selectedby == 1)//By Consultant Name
                {
                    cryRpt.SetParameterValue("ConsultantID", Convert.ToInt32(cmbSelectName.SelectedValue));
                    cryRpt.SetParameterValue("Flag", "By Consultant Name");
                }


                
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);

                if (selectedby == 0)//By Between Dates
                {
                    lblSelectName.Visible = false;
                    cmbSelectName.Visible = false;
                    
                }
                else if (selectedby == 1)//By Consultant Name
                {

                    lblSelectName.Visible = true;
                    cmbSelectName.Visible = true;

                    objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                    objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();

                    //lblTo.Visible = false;
                    //dtpFromDate.Visible = false;
                    //dtpToDate.Visible = false;
                    //cmbCriteria.Visible = true;
                    //filling combo
                    objDOMaster_Consultant.Flag = 4;
                    DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                    //-------------------------
                    //adding SELECT

                    DataRow drr;
                    drr = dt.NewRow();
                    drr["ConsultantID"] = "0";
                    drr["Name"] = "Select Name";
                    dt.Rows.Add(drr);
                    dt.DefaultView.Sort = "ConsultantID asc";

                    //-------------------------
                    cmbSelectName.DataSource = dt;
                    cmbSelectName.DisplayMember = "Name";
                    cmbSelectName.ValueMember = "ConsultantID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }
    
    }
}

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
    public partial class frmSurgicalProceduresSummary : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        
        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public int selectedby;
        public string Public_Flag_For_Rpt;

        public frmSurgicalProceduresSummary()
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
                IPD.IPDReports.rptSurgicalProceduresSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptSurgicalProceduresSummary();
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

                
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value.ToString());
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value.ToString());
                cryRpt.SetParameterValue("Name", cmbCriteria.Text);//; Public_Flag_For_Rpt);
                cryRpt.SetParameterValue("Flag",cmbSearchBy.Text );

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
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                DataTable dt;
                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                VisibleOption();

                if (selectedby == 0)//By Surgeon Name With Dates
                {
                    
                    Public_Flag_For_Rpt=cmbCriteria.Text;

                    objDOPatientIPD.RelativeFName = "SurgeonName";
                    objDOPatientIPD.Flag = 18;
                    dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    cmbCriteria.DataSource = dt;
                    if (dt.Rows.Count > 0)
                        cmbCriteria.DisplayMember = "SurgeonName";
                  
                }
                else if (selectedby == 1)// By Anesthetist Name With Dates
                {
                    Public_Flag_For_Rpt = cmbCriteria.Text;

                    objDOPatientIPD.RelativeFName = "AnaesthesianName";
                    objDOPatientIPD.Flag = 19;
                    dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    cmbCriteria.DataSource = dt;
                    if(dt.Rows.Count>0)
                        cmbCriteria.DisplayMember = "AnaesthesianName";
                    
                   
                }
                else if (selectedby == 2)// By Between Dates
                {
                    Public_Flag_For_Rpt=cmbCriteria.Text;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        void VisibleOption()
        { 
            switch(selectedby)
            {
                case 0://By Surgeon Name
                    cmbCriteria.Visible=true;
                    //lblFrom.Visible=false;
                    //lblTo.Visible=false;
                    //dtpFromDate.Visible=false;
                    //dtpToDate.Visible=false;
                break;
                case 1:// By Anesthetist Name
                    cmbCriteria.Visible=true;
                    //lblFrom.Visible=false;
                    //lblTo.Visible=false;
                    //dtpFromDate.Visible=false;
                    //dtpToDate.Visible=false;
                break;
                case 2:// By Between Dates
                    cmbCriteria.Visible=false;
                    //lblFrom.Visible=true;
                    //lblTo.Visible = true;
                    //dtpFromDate.Visible = true;
                    //dtpToDate.Visible = true;
                break;
            }
        }

      
      

    }
}

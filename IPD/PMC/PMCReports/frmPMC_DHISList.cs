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
    public partial class frmPMC_DHISList : Form
    {
        private bool Is_Load ;

        DOSpecalistHospitalSystem.DOPMC_DHIS_Detail objDOPMC_DHIS_Detail;
        DALSpecalistHospitalSystem.DALPMC_DHIS_Detail objDALPMC_DHIS_Detail;
       
      

        public frmPMC_DHISList()
        {
            try
            {
                InitializeComponent();
                objDOPMC_DHIS_Detail = new DOSpecalistHospitalSystem.DOPMC_DHIS_Detail();
                objDALPMC_DHIS_Detail = new DALSpecalistHospitalSystem.DALPMC_DHIS_Detail();

                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;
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

      
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                  frmrptIPDSummary o = new frmrptIPDSummary();
                  
                //-----------------
                //2 for Login to server
                  IPD.PMC.PMCReports.rptPMC_DHIS cryRpt = new IPD.PMC.PMCReports.rptPMC_DHIS();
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
                cryRpt.SetParameterValue("@ID", 0);
                
                cryRpt.SetParameterValue("@Date", dtpFromDate.Value);
                cryRpt.SetParameterValue("@Name", dtpToDate.Value.ToString("dd/MM/yyyy"));

                cryRpt.SetParameterValue("Heading", "From " + dtpFromDate.Value.ToString("dd/MM/yyyy") + " To " + dtpToDate.Value.ToString("dd/MM/yyyy"));
                cryRpt.SetParameterValue("@Count", 0);
                cryRpt.SetParameterValue("@Flag", 6);

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                Fun_Search();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Fun_Search()
        {  
            try
            {
                if (Is_Load)
                {
                    objDOPMC_DHIS_Detail.Date = dtpFromDate.Value.Date;
                    objDOPMC_DHIS_Detail.Name = dtpToDate.Value.ToString("dd/MM/yyyy");
                    objDOPMC_DHIS_Detail.Flag = 6;
                    DataTable dt = objDALPMC_DHIS_Detail.Load(objDOPMC_DHIS_Detail).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("No Record Found.");

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                Fun_Search();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmPMC_DHISList_Load(object sender, EventArgs e)
        {

            Is_Load = true;
        }
      
    }
}

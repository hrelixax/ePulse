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
    public partial class frmOPDLABBalance : Form
    {

        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;


        public frmOPDLABBalance()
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
  

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
                objDOOPDBillingInfo.VisitingDate = dtpFromDate.Value;
                objDOOPDBillingInfo.ConcessionRemark = Convert.ToString(dtpToDate.Value);
                objDOOPDBillingInfo.Flag = 13;
                DataTable dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["PatientOPDId"].Visible = false;
                    //dataGridView1.Columns["OPDSrNo"].Visible = false;
                    //dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["PID"].Visible = false;
                }
                else
                {
                    btnRefresh_Click(sender,e);
                    MessageBox.Show("Records Not Found.");
                }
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
                //-----------------
                //2 for Login to server
                Reports.rptOPDBalance cryRpt = new Reports.rptOPDBalance();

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
                //-----------------

                cryRpt.SetParameterValue("@ID", 12);
                cryRpt.SetParameterValue("@OPDId", 12);
                cryRpt.SetParameterValue("@Amount", 12);
                cryRpt.SetParameterValue("@Balance", 12);
                cryRpt.SetParameterValue("@ConcessionAmount", 12);
                cryRpt.SetParameterValue("@ConcessionRemark",  Convert.ToString(dtpToDate.Value));
                cryRpt.SetParameterValue("@Status", 12);
                cryRpt.SetParameterValue("@Concession", 12);
                cryRpt.SetParameterValue("@VisitingDate",  dtpFromDate.Value);
                cryRpt.SetParameterValue("@Flag", 13);//selecting not paid any one [ OPD/LAB ] 
                cryRpt.SetParameterValue("Heading","From    "+dtpFromDate.Value.ToString("dd/MM/yyyy")+"    To    "+dtpToDate.Value.ToString("dd/MM/yyyy") );
                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRpt;
                obj.Refresh();
                obj.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

     
    
    }
}

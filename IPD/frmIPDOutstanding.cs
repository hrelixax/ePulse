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
    public partial class frmIPDOutstanding : Form
    {

        DOSpecalistHospitalSystem.DOPendingIPDAmount objDOPendingIPDAmount;
        DALSpecalistHospitalSystem.DALPendingIPDAmount objDALPendingIPDAmount;

        public int selectedby;
        private int Public_Flag_For_Rpt;

        public frmIPDOutstanding()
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
                objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
                objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
                objDOPendingIPDAmount.Remark1 = Convert.ToString(dtpFromDate.Value);
                objDOPendingIPDAmount.Remark2 = Convert.ToString(dtpToDate.Value);


                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                if (selectedby == 0)
                {
                    objDOPendingIPDAmount.Flag = 8;//between dates
                    Public_Flag_For_Rpt = 8;
                }
                else
                {
                    objDOPendingIPDAmount.Flag = 9;//with balance amount
                    Public_Flag_For_Rpt = 9;
                }

                DataTable dt = objDALPendingIPDAmount.Load(objDOPendingIPDAmount).Tables[0];
                if (dt.Rows.Count > 0)
                {

                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns["ID"].Visible = false;
                    dataGridView1.Columns["Date"].Visible = false;
                    dataGridView1.Columns["Remark1"].Visible = false;
                    dataGridView1.Columns["Remark2"].Visible = false;
                    dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["PatientIPDID"].Visible = false;

                }
                else
                {
                    btnRefresh_Click(sender, e);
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
                //2 for Login to server
                //Reports.rptLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.Reports.rptLabPaymentReceipt();
                IPD.IPDReports.rptIPDOutstandingNew cryRpt = new IPD.IPDReports.rptIPDOutstandingNew();


                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables ;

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

                CrTables = cryRpt.Database.Tables ;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }
                //-----------------
                
                cryRpt.SetParameterValue("@ID",0);
                cryRpt.SetParameterValue("@IPDID", 0);
                cryRpt.SetParameterValue("@TotalAmount",0);
                cryRpt.SetParameterValue("@BalanceAmount", 0);
                cryRpt.SetParameterValue("@LabTotalAmount",0);
                cryRpt.SetParameterValue("@LabBalanceAmount", 0);
                cryRpt.SetParameterValue("@Date", DateTime.Now);
                cryRpt.SetParameterValue("@Remark1", dtpFromDate.Value.ToString());
                cryRpt.SetParameterValue("@Remark2", dtpToDate.Value.ToString());
                cryRpt.SetParameterValue("@Flag", Public_Flag_For_Rpt);
                cryRpt.SetParameterValue("@ReceivedBy", 0);
                IPD.IPDReports.ReportViewerForm obj = new IPD.IPDReports.ReportViewerForm();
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

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);

                if (selectedby == 0)//Between Dates               
                    EnableDisable(true);
                else                //With Balance Amount
                    EnableDisable(false);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void EnableDisable(bool flag)
        {
            lblFrom.Visible = flag;
            lblTo.Visible = flag;
            dtpFromDate.Visible = flag;
            dtpToDate.Visible = flag;

        }
    
    }
}

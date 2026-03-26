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
    public partial class frmPrintLabTestBill : Form
    {

        DOSpecalistHospitalSystem.DOIPDLabBillingInfo objDOIPDLabBillingInfo;
        DALSpecalistHospitalSystem.DALIPDLabBillingInfo objDALIPDLabBillingInfo;

        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOIPDLabInstallment objDOIPDLabInstallment;
        DALSpecalistHospitalSystem.DALIPDLabInstallment objDALIPDLabInstallment;

        public int RefDocId;
        public DataTable dt;

        public frmPrintLabTestBill()
        {
            try
            {
                InitializeComponent();
                objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();
                              
                objDOIPDLabBillingInfo.Flag = 10;

                dt = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                dataGridView1.DataSource = dt;
                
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            #region //write code for printing receipt...

            //2 for Login to server
            IPD.IPDReports.rptIPDLabPaymentReceiptProvisional cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDLabPaymentReceiptProvisional();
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

            //assign condition and parameter values to report
          
            cryRpt.SetParameterValue("patientipdid", Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value));

            int n_InNumber = Convert.ToInt32(Convert.ToDecimal(dataGridView1.CurrentRow.Cells["TotalAmount"].Value));
            //DigitToFigure ob = new DigitToFigure(n_InNumber);
            //string N_InWord = ob.ToString();
            //cryRpt.SetParameterValue("AmountInWord", N_InWord);

            cryRpt.SetParameterValue("Total_Amount", Convert.ToDecimal(n_InNumber));

            cryRpt.SetParameterValue("PatientName", dataGridView1.CurrentRow.Cells["PatientName"].Value.ToString());

            cryRpt.SetParameterValue("TotalPaid_Amount", Convert.ToDecimal(dataGridView1.CurrentRow.Cells["TotalPaidAmount"].Value));
            
            IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            obj.crystalReportViewer1.ReportSource = cryRpt;
            obj.Refresh();
            obj.Show();

            #endregion

          

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

                objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                objDOIPDLabBillingInfo.Receipt_Status = txtSearch.Text;
                objDOIPDLabBillingInfo.Flag = 11;

                DataTable dt = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                dataGridView1.DataSource = dt;
           
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
            objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();


            objDOIPDLabBillingInfo.Flag = 10;

            DataTable dt = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];

            dataGridView1.DataSource = dt;
            txtSearch.Text = "";
        }

       

    
      

        
     
    }
}

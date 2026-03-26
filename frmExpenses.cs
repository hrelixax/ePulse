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
    public partial class frmExpenses : Form
    {
        DOSpecalistHospitalSystem.DOExpenses objDOExpenses;
        DALSpecalistHospitalSystem.DALExpenses objDALExpenses;

        DOSpecalistHospitalSystem.DOIncomeType objDOIncomeType;
        DALSpecalistHospitalSystem.DALIncomeType objDALIncomeType;

        public BindingSource bs1;
        private bool FlagNewRecord=false;//default [i.e.update]
        public frmExpenses()
        {
            InitializeComponent();
            fun_refresh();
        }
       
        private void fun_refresh()
        {
           

            objDOExpenses = new DOSpecalistHospitalSystem.DOExpenses();
            objDALExpenses = new DALSpecalistHospitalSystem.DALExpenses();
            objDOExpenses.Flag = 6;//selecting all

            DataTable dt = objDALExpenses.Load(objDOExpenses).Tables[0];
            if (dt.Rows.Count > 0)
            {
                bs1 = new BindingSource();
                bs1.DataSource = dt;
                dataGridView1.DataSource = dt;
                //dataGridView1.Columns["IncomeType"].Visible = false;
            }
            else
                dataGridView1.Enabled = false;

        }
       
       
         private void btnSave_Click(object sender, EventArgs e)
         {
             try
             {
                 //saving
                 objDOExpenses.ID = Convert.ToInt32(txtID.Text);
                 objDOExpenses.Date = dtpDate.Value;
                 objDOExpenses.ExpenseType = cmbExpenseType.Text;
                 objDOExpenses.Amount = Convert.ToDecimal(txtAmount.Text);
                 objDOExpenses.ModeOfReceipt = cmbModeOfExpense.Text;
                 objDOExpenses.Remark = txtRemark.Text;
                 if(FlagNewRecord)
                    objDOExpenses.Flag = 1;
                 else
                     objDOExpenses.Flag = 2;
                 objDALExpenses.Load(objDOExpenses);

                 MessageBox.Show("Record Saved Successfully!!!");


                 if (FlagNewRecord)
                 {
                     //printing receipt
                     //2 for Login to server
                     Reports.rptExpenses cryRpt = new Reports.rptExpenses();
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

                     cryRpt.SetParameterValue("ID", Convert.ToInt32(txtID.Text));
                     int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtAmount.Text).ToString("0"));
                     DigitToFigure ob = new DigitToFigure(n_InNumber);
                     string N_InWord = ob.ToString();
                     cryRpt.SetParameterValue("AmountInWord", N_InWord);
                     cryRpt.SetParameterValue("Date", dtpDate.Value);
                     cryRpt.SetParameterValue("IncomeType", cmbExpenseType.Text);
                     cryRpt.SetParameterValue("Amount", n_InNumber);
                     cryRpt.SetParameterValue("ModeOfReceipt", cmbModeOfExpense.Text);
                     cryRpt.SetParameterValue("Remark", txtRemark.Text);

                     IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                     obj.crystalReportViewer1.ReportSource = cryRpt;
                     obj.Refresh();
                     obj.Show();
                 }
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

         private void btnRefresh_Click(object sender, EventArgs e)
         {
             fun_refresh();
         }


         private void btnCreateNew_Click(object sender, EventArgs e)
         {             
             txtAmount.Clear();
             txtRemark.Clear();
             objDOExpenses = new DOSpecalistHospitalSystem.DOExpenses();
             objDALExpenses = new DALSpecalistHospitalSystem.DALExpenses();
             txtID.Text = objDALExpenses.GetMaxCount().ToString();
             FlagNewRecord = true;
         }
     
        
         private void dataGridView1_SelectionChanged(object sender, EventArgs e)
         {
             txtID.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
             dtpDate.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Date"].Value);
             cmbExpenseType.Text = dataGridView1.CurrentRow.Cells["DebitType"].Value.ToString();
             txtAmount.Text = dataGridView1.CurrentRow.Cells["Amount"].Value.ToString();
             cmbModeOfExpense.Text = dataGridView1.CurrentRow.Cells["ModeOfReceipt"].Value.ToString();
             txtRemark.Text = dataGridView1.CurrentRow.Cells["Remark"].Value.ToString();
         }

         private void frmAttachment_Receipt_Load(object sender, EventArgs e)
         {
             dtpDate.Value = System.DateTime.Now;
         }      
      
         }  
}

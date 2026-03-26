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
    public partial class frmAttachment_Receipt : Form
    {
        DOSpecalistHospitalSystem.DOAttachment_Receipt objDOAttachment_Receipt;
        DALSpecalistHospitalSystem.DALAttachment_Receipt objDALAttachment_Receipt;

        DOSpecalistHospitalSystem.DOIncomeType objDOIncomeType;
        DALSpecalistHospitalSystem.DALIncomeType objDALIncomeType;

        public BindingSource bs1;
        private bool FlagNewRecord=false;//default [i.e.update]
        public frmAttachment_Receipt()
        {
            InitializeComponent();
            fun_refresh();
        }      
        
        private void fun_refresh()
        {
            txtAmount.Clear();
            txtID.Clear();
            txtRemark.Clear();

            //cmbIncomeType
            objDOIncomeType = new DOSpecalistHospitalSystem.DOIncomeType();
            objDALIncomeType = new DALSpecalistHospitalSystem.DALIncomeType();
            objDOIncomeType.Flag = 4;
            DataTable DT = objDALIncomeType.Load(objDOIncomeType).Tables[0];
            cmbIncomeType.DataSource = DT;
            cmbIncomeType.DisplayMember = "Name";
            cmbIncomeType.ValueMember="ID";

            ////cmbIncomeType
            //DataRow drr;
            //drr = dt.NewRow();
            //drr["ID"] = "0";
            //drr["Name"] = "Select";
            //dt.Rows.Add(drr);
            //dt.DefaultView.Sort = "ID asc";
            //cmbModeOfReceipt.DataSource = dt;
            //cmbModeOfReceipt.DisplayMember = "Name";
            //cmbModeOfReceipt.ValueMember = "ID";


            objDOAttachment_Receipt = new DOSpecalistHospitalSystem.DOAttachment_Receipt();
            objDALAttachment_Receipt = new DALSpecalistHospitalSystem.DALAttachment_Receipt();
            objDOAttachment_Receipt.Flag = 8;//selecting all

            DataTable dt = objDALAttachment_Receipt.Load(objDOAttachment_Receipt).Tables[0];
            if (dt.Rows.Count > 0)
            {
                bs1 = new BindingSource();
                bs1.DataSource = dt;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["CreditType"].Visible = false;
            }
            else
                dataGridView1.Enabled = false;

        }
       
       
         private void btnSave_Click(object sender, EventArgs e)
         {
             try
             {
                 //saving
                 objDOAttachment_Receipt.ID = Convert.ToInt32(txtID.Text);
                 objDOAttachment_Receipt.Date = dtpDate.Value;
                 objDOAttachment_Receipt.IncomeType = Convert.ToInt32(cmbIncomeType.SelectedValue);
                 objDOAttachment_Receipt.Amount = Convert.ToDecimal(txtAmount.Text);
                 objDOAttachment_Receipt.ModeOfReceipt = cmbModeOfReceipt.Text;
                 objDOAttachment_Receipt.Remark = txtRemark.Text;
                 objDOAttachment_Receipt.ReceivedBy = Properties.Settings.Default.LoginEmpID;
                 if(FlagNewRecord)
                    objDOAttachment_Receipt.Flag = 1;
                 else
                     objDOAttachment_Receipt.Flag = 2;
                 objDALAttachment_Receipt.Load(objDOAttachment_Receipt);

                 MessageBox.Show("Record Saved Successfully!!!");


                 if (FlagNewRecord)
                 {
                     //printing receipt
                     //2 for Login to server
                     Reports.rptAttachment_Receipt cryRpt = new SpecalistHospitalSystem.Reports.rptAttachment_Receipt();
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
                     cryRpt.SetParameterValue("IncomeType", cmbIncomeType.Text);
                     cryRpt.SetParameterValue("Amount", n_InNumber);
                     cryRpt.SetParameterValue("ModeOfReceipt", cmbModeOfReceipt.Text);
                     cryRpt.SetParameterValue("Remark", txtRemark.Text);

                     IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                     obj.crystalReportViewer1.ReportSource = cryRpt;
                     obj.Refresh();
                     obj.Show();
                     this.Close();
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

      

         private void btnSaveIcon_Click(object sender, EventArgs e)
         {
             try
             {
                 
             }
             catch (Exception ex)
             {

                 MessageBox.Show(ex.ToString());
             }
         }

         private void btnCreateNew_Click(object sender, EventArgs e)
         {
             txtAmount.Clear();
             txtRemark.Clear();

             objDOAttachment_Receipt = new DOSpecalistHospitalSystem.DOAttachment_Receipt();
             objDALAttachment_Receipt = new DALSpecalistHospitalSystem.DALAttachment_Receipt();
             txtID.Text = objDALAttachment_Receipt.GetMaxCount().ToString();
             FlagNewRecord = true;
         }


        
         private void dataGridView1_SelectionChanged(object sender, EventArgs e)
         {
             txtID.Text = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();
             dtpDate.Value = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Date"].Value);
             cmbIncomeType.SelectedValue = Convert.ToInt32(dataGridView1.CurrentRow.Cells["CreditType"].Value);
             txtAmount.Text = dataGridView1.CurrentRow.Cells["Amount"].Value.ToString();
             cmbModeOfReceipt.Text = dataGridView1.CurrentRow.Cells["ModeOfReceipt"].Value.ToString();
             txtRemark.Text = dataGridView1.CurrentRow.Cells["Remark"].Value.ToString();
         }

         private void frmAttachment_Receipt_Load(object sender, EventArgs e)
         {
             dtpDate.Value = System.DateTime.Now;
         }      
      
         }  
}

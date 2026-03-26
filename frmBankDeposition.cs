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
using System.Collections;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmBankDeposition : Form
    {
        DOSpecalistHospitalSystem.DOBankDeposition objDOBankDeposition;
        DALSpecalistHospitalSystem.DALBankDeposition objDALBankDeposition;
        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;
        DOSpecalistHospitalSystem.DOBankAccount objDOBankAccount;
        DALSpecalistHospitalSystem.DALBankAccount objDALBankAccount;

        public frmBankDeposition()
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOBankDeposition = new DOSpecalistHospitalSystem.DOBankDeposition();
                objDALBankDeposition = new DALSpecalistHospitalSystem.DALBankDeposition();
                objDOBankDeposition.DepositionDate = dtpFromDate.Value;
                objDOBankDeposition.DepositedBy = dtpToDate.Value.ToString();
                objDOBankDeposition.Flag = 6;
                DataTable dt = objDALBankDeposition.Load(objDOBankDeposition).Tables[0];
                txtOPD.Text=dt.Rows[0][0].ToString();
                txtOPDLab.Text=dt.Rows[1][0].ToString();
                txtIPD.Text=dt.Rows[2][0].ToString();
                txtIPDLab.Text = dt.Rows[3][0].ToString();
                txtOtherAttachmentReceipt.Text = dt.Rows[4][0].ToString();
                txtPaidIPDPendingAMT.Text = dt.Rows[5][0].ToString();
                txtPaidIPDLabPendingAMT.Text = dt.Rows[6][0].ToString();
                txtReceiptedAMT.Text = "0";
                for (int i = 0; i < dt.Rows.Count;i++ )
                {
                    txtReceiptedAMT.Text = (Convert.ToDecimal(txtReceiptedAMT.Text) + Convert.ToDecimal(dt.Rows[i][0])).ToString();
                }
                

                //fill combo
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDOMaster_Employee.Flag = 10;
                DataTable dtEmployee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                dtEmployee.DefaultView.Sort = "Name asc";

                cmbDepositedBy.DataSource = dtEmployee;
                cmbDepositedBy.DisplayMember = "Name";
                cmbDepositedBy.ValueMember = "EmpID";
                

                objDOBankAccount = new DOSpecalistHospitalSystem.DOBankAccount();
                objDALBankAccount = new DALSpecalistHospitalSystem.DALBankAccount();
                objDOBankAccount.Flag = 6;
                DataTable dtBankAccount = objDALBankAccount.Load(objDOBankAccount).Tables[0];
                cmbBank.DataSource = dtBankAccount;
                cmbBank.DisplayMember = "BankName";
                //cmbBank.ValueMember = "ID";

             


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       


        private void txtDepositedAMT_Leave(object sender, EventArgs e)
        {
            try
            {                
                txtDiffAMT.Text = (Convert.ToDecimal(txtReceiptedAMT.Text) - Convert.ToDecimal(txtDepositedAMT.Text)).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objDOBankAccount = new DOSpecalistHospitalSystem.DOBankAccount();
                objDALBankAccount = new DALSpecalistHospitalSystem.DALBankAccount();
                objDOBankAccount.BankName = cmbBank.Text;
                objDOBankAccount.Flag = 7;
                DataTable dtAccountNumber = objDALBankAccount.Load(objDOBankAccount).Tables[0];
                cmbAccNo.DataSource = dtAccountNumber;
                cmbAccNo.DisplayMember = "AccountNumber";
                cmbAccNo.ValueMember = "ID";
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToDecimal(txtDepositedAMT.Text) > 0)
                {
                    objDOBankDeposition = new DOSpecalistHospitalSystem.DOBankDeposition();
                    objDALBankDeposition = new DALSpecalistHospitalSystem.DALBankDeposition();

                    objDOBankDeposition.ID = Convert.ToInt32(objDALBankDeposition.GetMaxCount());
                    objDOBankDeposition.DepositionDate = dtpDate.Value;
                   
                    objDOBankDeposition.DepositedAMT = Convert.ToDecimal(txtDepositedAMT.Text);
                    
                    objDOBankDeposition.Bank = cmbBank.Text;
                    objDOBankDeposition.AccNo = cmbAccNo.Text;                  
                    objDOBankDeposition.DepositedBy = cmbDepositedBy.Text;
                    objDOBankDeposition.Narration = txtNarration.Text;
                    
                    objDOBankDeposition.Flag = 1;
                    objDALBankDeposition.Load(objDOBankDeposition);
                    MessageBox.Show("Record Saved Successfully!!!");
                    this.Close();
                }
                else
                    MessageBox.Show("Enter Proper Amount.");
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
                //-----------------
                //2 for Login to server
                Reports.rptBankDeposition cryRpt = new Reports.rptBankDeposition();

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

              
                //cryRpt.SetParameterValue("PatientName", PatientName);

                //
           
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

        private void frmBankDeposition_Load(object sender, EventArgs e)
        {
            dtpDate.Value = System.DateTime.Now;
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

       
        
     
    }
}

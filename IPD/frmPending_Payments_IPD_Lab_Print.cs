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
    public partial class frmPending_Payments_IPD_Lab_Print : Form
    {
        DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print objDOPending_Payments_IPD_Lab_Print;
        DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print objDALPending_Payments_IPD_Lab_Print;

        DOSpecalistHospitalSystem.DOPendingIPDAmount objDOPendingIPDAmount;
        DALSpecalistHospitalSystem.DALPendingIPDAmount objDALPendingIPDAmount;

        private int Public_IPDID=0;
        private int Public_ReceiptNo=0;
        //default
        public frmPending_Payments_IPD_Lab_Print()
        {
            InitializeComponent();
       
        }
        public frmPending_Payments_IPD_Lab_Print(int IPDID)
        {
            InitializeComponent();
            dtpDate.Value = System.DateTime.Now;
            Public_IPDID = IPDID;

            objDOPending_Payments_IPD_Lab_Print = new DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print();
            objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
            objDOPending_Payments_IPD_Lab_Print.IPDID = Public_IPDID;
            objDOPending_Payments_IPD_Lab_Print.Flag = 8;
            DataTable dt_for_DGV = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
            if (dt_for_DGV.Rows.Count == 0)
                MessageBox.Show("Record Not Found...");
            else
            {
                dataGridView1.DataSource = dt_for_DGV;

                //disable...
                //dataGridView1.Columns["ID"].Visible = false;
                //dataGridView1.Columns["Date"].Visible = false;
                //dataGridView1.Columns["Remark2"].Visible = false;
                dataGridView1.Columns["IPDID"].Visible = false;

                #region Fill Textboxes...
                txtIPDTotalAmount.Text = dt_for_DGV.Rows[0]["IPDTotal"].ToString();
                txtIPDBalance.Text = dt_for_DGV.Rows[0]["IPDBalance"].ToString();
                txtLabTotalAmount.Text = dt_for_DGV.Rows[0]["LabTotal"].ToString();
                txtLabBalance.Text = dt_for_DGV.Rows[0]["LabBalance"].ToString();
                #endregion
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

       


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPaymentMode.SelectedIndex == -1)
                {
                    MessageBox.Show("Select Payment Mode.");
                    cmbPaymentMode.Focus();
                }
                else
                {
                    txtIPDBalance.Text = (Convert.ToDecimal(txtIPDBalance.Text) - Convert.ToDecimal(txtIPDPaid.Text)).ToString();
                    txtLabBalance.Text = (Convert.ToDecimal(txtLabBalance.Text) - Convert.ToDecimal(txtLabPaid.Text)).ToString();

                    #region Pending_Payments_IPD_Lab_Print for both (IPD & LAB)
                        objDOPending_Payments_IPD_Lab_Print = new DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print();
                        objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
                        Public_ReceiptNo = Convert.ToInt32(objDALPending_Payments_IPD_Lab_Print.GetMaxCount());
                        objDOPending_Payments_IPD_Lab_Print.ID = Public_ReceiptNo;
                        objDOPending_Payments_IPD_Lab_Print.IPDID = Public_IPDID;
                        objDOPending_Payments_IPD_Lab_Print.IPDPaidAmount = Convert.ToDecimal(txtIPDPaid.Text);
                        objDOPending_Payments_IPD_Lab_Print.LabPaidAmount = Convert.ToDecimal(txtLabPaid.Text);
                        objDOPending_Payments_IPD_Lab_Print.PaymentMode = cmbPaymentMode.Text;
                        objDOPending_Payments_IPD_Lab_Print.Date=dtpDate.Value;
                        objDOPending_Payments_IPD_Lab_Print.Remark1 = txtRemark.Text;
                        objDOPending_Payments_IPD_Lab_Print.Remark2 = "";
                        objDOPending_Payments_IPD_Lab_Print.ReceivedBy = Properties.Settings.Default.LoginEmpID;
                        objDOPending_Payments_IPD_Lab_Print.Flag = 1;
                        objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print);
                    #endregion

                    #region PendingIPDAmount
                        //find old data
                        objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
                        objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
                        objDOPendingIPDAmount.IPDID = Public_IPDID;
                        objDOPendingIPDAmount.Flag = 6;
                        DataTable dtPendingIPDAmount= objDALPendingIPDAmount.Load(objDOPendingIPDAmount).Tables[0];


                        objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
                        objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
                        
                        objDOPendingIPDAmount.ID = Convert.ToInt32(dtPendingIPDAmount.Rows[0]["ID"]);
                        objDOPendingIPDAmount.IPDID = Convert.ToInt32(dtPendingIPDAmount.Rows[0]["IPDID"]);
                        objDOPendingIPDAmount.TotalAmount = Convert.ToDecimal(dtPendingIPDAmount.Rows[0]["TotalAmount"]);
                        objDOPendingIPDAmount.BalanceAmount = Convert.ToDecimal(dtPendingIPDAmount.Rows[0]["BalanceAmount"])-Convert.ToDecimal(txtIPDPaid.Text);
                        objDOPendingIPDAmount.LabTotalAmount = Convert.ToDecimal(dtPendingIPDAmount.Rows[0]["LabTotalAmount"]);
                        objDOPendingIPDAmount.LabBalanceAmount = Convert.ToDecimal(dtPendingIPDAmount.Rows[0]["LabBalanceAmount"]) - Convert.ToDecimal(txtLabPaid.Text);
                        objDOPendingIPDAmount.Date = Convert.ToDateTime(dtPendingIPDAmount.Rows[0]["Date"]);
                        objDOPendingIPDAmount.Remark1 = Convert.ToString(dtPendingIPDAmount.Rows[0]["Remark1"]);
                        objDOPendingIPDAmount.Remark2 = Convert.ToString(dtPendingIPDAmount.Rows[0]["Remark2"]);
                     
                        objDOPendingIPDAmount.Flag = 2;
                        objDALPendingIPDAmount.Load(objDOPendingIPDAmount);
                    #endregion
                    if (txtIPDPaid.Text!="0")//txtIPDBalance.Text != "0")
                    {
                            btnPrintIPDBill_Click(sender, e);
                    }
                    if (txtLabPaid.Text!="0")//||txtLabBalance.Text != "0")
                    {
                        btnPrintLabBill_Click(sender,e);
                    }
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        
        }

        #region Printing... Change only "n_InNumber"
        private void btnPrintIPDBill_Click(object sender, EventArgs e)
        {
            try
            {
                #region
                //2 for Login to server
                    IPD.IPDReports.rptPendingIPDorLabReceipt cryRptProv = new IPD.IPDReports.rptPendingIPDorLabReceipt();
                    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                    Tables CrTablesProv;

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

                    CrTablesProv = cryRptProv.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesProv)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }

                    //report condition & parameters




                    #region PatientName
                    objDOPending_Payments_IPD_Lab_Print = new DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print();
                    objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
                    objDOPending_Payments_IPD_Lab_Print.IPDID = Public_IPDID;
                    objDOPending_Payments_IPD_Lab_Print.Flag = 10;
                    DataTable dtPatientName = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
                    cryRptProv.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                    #endregion
                  
                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtIPDPaid.Text).ToString("0"));
                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptProv.SetParameterValue("AmountInFigure", n_InNumber);
                    cryRptProv.SetParameterValue("AmountInWord", N_InWord);
                    cryRptProv.SetParameterValue("PatientIPDID", Public_IPDID);
                    cryRptProv.SetParameterValue("ReceiptNo", Public_ReceiptNo);
                    Public_ReceiptNo = Public_ReceiptNo + 1;
                    cryRptProv.SetParameterValue("Date", dtpDate.Value);
                    cryRptProv.SetParameterValue("PaymentMode", cmbPaymentMode.Text);

                    IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    obj.crystalReportViewer1.ReportSource = cryRptProv;
                    obj.Refresh();
                    obj.Show();

                    //Printing directly.
                    //cryRpt.PrintToPrinter(1, false, 1, 2);
                    #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintLabBill_Click(object sender, EventArgs e)
        {
            try
            {
                #region
                //2 for Login to server
                IPD.IPDReports.rptPendingIPDorLabReceipt cryRptProv1 = new IPD.IPDReports.rptPendingIPDorLabReceipt();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTablesProv1;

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

                CrTablesProv1 = cryRptProv1.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesProv1)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                //report condition & parameters

                #region PatientName
                objDOPending_Payments_IPD_Lab_Print = new DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print();
                objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
                objDOPending_Payments_IPD_Lab_Print.IPDID = Public_IPDID;
                objDOPending_Payments_IPD_Lab_Print.Flag = 10;
                DataTable dtPatientName = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
                cryRptProv1.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                #endregion

                int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtLabPaid.Text).ToString("0"));
                DigitToFigure ob = new DigitToFigure(n_InNumber);
                string N_InWord = ob.ToString();
                cryRptProv1.SetParameterValue("AmountInFigure", n_InNumber);
                cryRptProv1.SetParameterValue("AmountInWord", N_InWord);
                cryRptProv1.SetParameterValue("PatientIPDID", Public_IPDID);
                cryRptProv1.SetParameterValue("ReceiptNo", Public_ReceiptNo);
                cryRptProv1.SetParameterValue("Date", dtpDate.Value);
                cryRptProv1.SetParameterValue("PaymentMode", cmbPaymentMode.Text);

                IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                obj.crystalReportViewer1.ReportSource = cryRptProv1;
                obj.Refresh();
                obj.Show();

                //Printing directly.
                //cryRpt.PrintToPrinter(1, false, 1, 2);
                #endregion
          
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        #endregion
        private void txtIPDPaid_Leave(object sender, EventArgs e)
        {
            if (txtIPDPaid.Text == "")
                txtIPDPaid.Text = "0";
        }

        private void txtLabPaid_Leave(object sender, EventArgs e)
        {
            if (txtLabPaid.Text == "")
                txtLabPaid.Text = "0";
        }

        
     
    }
}

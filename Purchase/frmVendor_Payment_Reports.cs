using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Configuration;
namespace SpecalistHospitalSystem
{
    public partial class frmVendor_Payment_Reports : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DOVendor_Payment objDOVendor_Payment;
        DALSpecalistHospitalSystem.DALVendor_Payment objDALVendor_Payment;

        private bool isLoaded;
        private int Public_Flag_For_Report;
        private int Public_VendorID_For_Report;
        private string Public_Report_Name;

        public frmVendor_Payment_Reports()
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
                #region New...

                objDOVendor_Payment = new DOSpecalistHospitalSystem.DOVendor_Payment();
                objDALVendor_Payment = new DALSpecalistHospitalSystem.DALVendor_Payment();
                    if(cmbStatus.SelectedIndex==0&&cmbVendor.SelectedIndex==0)//all pending
                    {
                        objDOVendor_Payment.Flag = 8;                       

                        Public_VendorID_For_Report = 0;
                        Public_Flag_For_Report = 8;
                    }
                    else if (cmbStatus.SelectedIndex == 0 && cmbVendor.SelectedIndex != 0)//perticular pending
                    {
                        objDOVendor_Payment.VendorID = Convert.ToInt32(cmbVendor.SelectedValue);
                        objDOVendor_Payment.Flag = 9;

                        Public_VendorID_For_Report = Convert.ToInt32(cmbVendor.SelectedValue); 
                        Public_Flag_For_Report = 9;
                    }
                    else if (cmbStatus.SelectedIndex == 1 && cmbVendor.SelectedIndex == 0)//all paid
                    {
                        objDOVendor_Payment.Flag = 10;

                        Public_VendorID_For_Report = 0;
                        Public_Flag_For_Report = 10;
                    }
                    else if (cmbStatus.SelectedIndex == 1 && cmbVendor.SelectedIndex != 0)//perticular paid
                    {
                        objDOVendor_Payment.VendorID = Convert.ToInt32(cmbVendor.SelectedValue);
                        objDOVendor_Payment.Flag = 11;

                        Public_VendorID_For_Report = Convert.ToInt32(cmbVendor.SelectedValue);                        
                        Public_Flag_For_Report =11;
                    }
                    DataTable dtList = objDALVendor_Payment.Load(objDOVendor_Payment).Tables[0];
                    if (dtList.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtList;
                        dataGridView1.Columns["OrderNo"].Visible = false;
                        //dataGridView1.Columns["VendorID"].Visible = false;
                    }
                    else
                    {
                        MessageBox.Show("Record Not Present...");
                        dataGridView1.DataSource = null;
                    }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

     

     

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (isLoaded)
                {
                    objDOVendor_Payment = new DOSpecalistHospitalSystem.DOVendor_Payment();
                    objDALVendor_Payment = new DALSpecalistHospitalSystem.DALVendor_Payment();

                    if (cmbStatus.SelectedIndex == 0)
                    {
                        objDOVendor_Payment.Flag = 6;//Pending          
                        Public_Report_Name = "Outstanding";
                    }
                    else
                    {
                        objDOVendor_Payment.Flag = 7;//Paid
                        Public_Report_Name = "Paid";
                    }
                    DataTable dt = objDALVendor_Payment.Load(objDOVendor_Payment).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        DataRow drr;
                        drr = dt.NewRow();
                        drr["VendorID"] = "0";
                        drr["ProprietorName"] = "$$-----All-----$$";
                        dt.Rows.Add(drr);

                        dt.DefaultView.Sort = "ProprietorName asc";
                        cmbVendor.DataSource = dt;
                        cmbVendor.DisplayMember = "ProprietorName";
                        cmbVendor.ValueMember = "VendorID";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmVendor_Payment_Reports_Load(object sender, EventArgs e)
        {
            isLoaded = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                Purchase.rptVendor_Payment_Paid_Report cryRpt_Paid = new Purchase.rptVendor_Payment_Paid_Report();
                Purchase.rptVendor_Payment_Outstanding_Report cryRpt_Outstanding = new Purchase.rptVendor_Payment_Outstanding_Report();

                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;
                ////MY-PC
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


                if (Public_Report_Name == "Paid")
                {
                    CrTables = cryRpt_Paid.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }

                    cryRpt_Paid.SetParameterValue("@ID", 0);
                    cryRpt_Paid.SetParameterValue("@VendorID", Public_VendorID_For_Report);
                    cryRpt_Paid.SetParameterValue("@OrderNo", "");
                    cryRpt_Paid.SetParameterValue("@Bill_InvoiceNo", "");
                    cryRpt_Paid.SetParameterValue("@AmountAdj", 0);
                    cryRpt_Paid.SetParameterValue("@AmountAdjRemark", "");
                    cryRpt_Paid.SetParameterValue("@PaidAmount", 0);
                    cryRpt_Paid.SetParameterValue("@PaymentMode", "");
                    cryRpt_Paid.SetParameterValue("@PaymentRemark", "");
                    cryRpt_Paid.SetParameterValue("@PaymentDate", DateTime.Now);
                    cryRpt_Paid.SetParameterValue("@Flag", Public_Flag_For_Report);

                    o.crystalReportViewer1.ReportSource = cryRpt_Paid;
                    o.Show();
                }
                else
                {
                    CrTables = cryRpt_Outstanding.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }

                    cryRpt_Outstanding.SetParameterValue("@ID", 0);
                    cryRpt_Outstanding.SetParameterValue("@VendorID", Public_VendorID_For_Report);
                    cryRpt_Outstanding.SetParameterValue("@OrderNo", "");
                    cryRpt_Outstanding.SetParameterValue("@Bill_InvoiceNo", "");
                    cryRpt_Outstanding.SetParameterValue("@AmountAdj", 0);
                    cryRpt_Outstanding.SetParameterValue("@AmountAdjRemark", "");
                    cryRpt_Outstanding.SetParameterValue("@PaidAmount", 0);
                    cryRpt_Outstanding.SetParameterValue("@PaymentMode", "");
                    cryRpt_Outstanding.SetParameterValue("@PaymentRemark", "");
                    cryRpt_Outstanding.SetParameterValue("@PaymentDate", DateTime.Now);
                    cryRpt_Outstanding.SetParameterValue("@Flag", Public_Flag_For_Report);

                    o.crystalReportViewer1.ReportSource = cryRpt_Outstanding;
                    o.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
     
        }

        
     
    }
}

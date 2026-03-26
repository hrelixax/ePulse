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
    public partial class frmOPDAndIPDLABSummary : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOIPDLabBillingInfo objDOIPDLabBillingInfo;
        DALSpecalistHospitalSystem.DALIPDLabBillingInfo objDALIPDLabBillingInfo;

        //for LABreceiptno.
        DOSpecalistHospitalSystem.DOLABReceipt objDOLABReceipt;
        DALSpecalistHospitalSystem.DALLABReceipt objDALLABReceipt;
        public string Public_heading; 
        public DataTable dt1;

        private void fun_visible_controls()
        {
            lblFrom.Visible = false;
            lblTo.Visible = false;
            dtpFromDate.Visible = false;
            dtpToDate.Visible = false;

            txtSearch.Visible = false;
        }
        public frmOPDAndIPDLABSummary()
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
        public frmOPDAndIPDLABSummary(string heading)
        {
            try
            {
                InitializeComponent();
                //lblHeading.Text=heading;
                Public_heading = heading;
             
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
                #region//for OPD LAB Summary
                //if (Public_heading == "OPD LAB Summary")
                //{

                //    frmrptLABSummary o = new frmrptLABSummary();
                //    //-----------------
                //    //2 for Login to server
                //    Reports.rptLABSummary cryRpt = new SpecalistHospitalSystem.Reports.rptLABSummary();
                //    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                //    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                //    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                //    Tables CrTables;
                //    ////MY-PC
                //    ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //    ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    ////crConnectionInfo.UserID = "SSH1";
                //    ////crConnectionInfo.Password = "SSH1";

                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    //crConnectionInfo.UserID = "SSH2";
                //    //crConnectionInfo.Password = "SSH2";

                //    //crConnectionInfo.IntegratedSecurity = true;
                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //    crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //    crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //    CrTables = cryRpt.Database.Tables;
                //    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                //    {
                //        crtableLogoninfo = CrTable.LogOnInfo;
                //        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                //        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                //    }
                //    //-----------------

                //   // cryRpt.SetDataSource(dt1);
                //    cryRpt.SetParameterValue("@PatientOPDId",0);
                //    cryRpt.SetParameterValue("@PatientId", 0);
                //    if (cmbSearchBy.SelectedIndex == 0)//by name
                //    {
                //        cryRpt.SetParameterValue("@Summary", txtSearch.Text);
                //        cryRpt.SetParameterValue("@Treatement", "");
                //        cryRpt.SetParameterValue("@Flag", 25);
                //    }
                //    else
                //    {
                //        cryRpt.SetParameterValue("@Summary", dtpFromDate.Value.ToString());
                //        cryRpt.SetParameterValue("@Treatement", dtpToDate.Value.ToString());
                //        cryRpt.SetParameterValue("@Flag", 26);
                //    }

                    
                //    cryRpt.SetParameterValue("@ChargesId", 0);
                //    cryRpt.SetParameterValue("@ECG", 0);
                //    cryRpt.SetParameterValue("@XRAY", 0);
                //    cryRpt.SetParameterValue("@OPDSurgicalProcedureID", 0);
                //    cryRpt.SetParameterValue("@ConsultantID", 0);
                //    cryRpt.SetParameterValue("@ReferredId", 0);
                //    cryRpt.SetParameterValue("@VisitDate", DateTime.Now);
                //    cryRpt.SetParameterValue("@IsCheck", 0);
                //    cryRpt.SetParameterValue("@FollowUpDate", DateTime.Now);
                    
                //    o.crystalReportViewer1.ReportSource = cryRpt;
                //    o.Show();
                //}
                #endregion
                #region//for IPD LAB Summary
                //else
                //{
                //     frmrptLABSummary o = new frmrptLABSummary();
                //    //-----------------
                //    //2 for Login to server
                //    //Reports.rptLABSummary cryRpt = new SpecalistHospitalSystem.Reports.rptLABSummary();
                //     IPD.IPDReports.rptIPDLABSummary cryRpt = new IPD.IPDReports.rptIPDLABSummary();
                //    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                //    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                //    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                //    Tables CrTables;
                //    ////MY-PC
                //    ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //    ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    ////crConnectionInfo.UserID = "SSH1";
                //    ////crConnectionInfo.Password = "SSH1";

                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    //crConnectionInfo.UserID = "SSH2";
                //    //crConnectionInfo.Password = "SSH2";

                //    //crConnectionInfo.IntegratedSecurity = true;
                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //    crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //    crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //    CrTables = cryRpt.Database.Tables;
                //    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                //    {
                //        crtableLogoninfo = CrTable.LogOnInfo;
                //        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                //        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                //    }
                //    //-----------------

                //    cryRpt.SetDataSource(dt1);
                //    cryRpt.SetParameterValue("@ID", 0);
                //    cryRpt.SetParameterValue("@PatientIPDID", 0);
                //    cryRpt.SetParameterValue("@Amount", 0);
                //    cryRpt.SetParameterValue("@Date", DateTime.Now);
                //    if (cmbSearchBy.SelectedIndex == 0)//by name
                //    {
                //        cryRpt.SetParameterValue("@Receipt_Status", "");
                //        cryRpt.SetParameterValue("@Remark2", txtSearch.Text);
                //        cryRpt.SetParameterValue("@Flag", 14);
                //    }
                //    else
                //    {
                //        cryRpt.SetParameterValue("@Receipt_Status", dtpFromDate.Value.ToString());
                //        cryRpt.SetParameterValue("@Remark2", dtpToDate.Value.ToString());
                //        cryRpt.SetParameterValue("@Flag", 15);
                //    }

                //    cryRpt.SetParameterValue("@PaymentMode", "");
                   

                //    o.crystalReportViewer1.ReportSource = cryRpt;
                //    o.Show();
                //}
                #endregion
                #region//for OPD AND IPD LAB Summary
                frmrptLABSummary o = new frmrptLABSummary();
                //-----------------
                //2 for Login to server
                //Reports.rptLABSummary cryRpt = new SpecalistHospitalSystem.Reports.rptLABSummary();
                Reports.rptOPDAndIPDLABSummary cryRpt = new Reports.rptOPDAndIPDLABSummary();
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

                CrTables = cryRpt.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }
                //-----------------

                cryRpt.SetDataSource(dt1);
                cryRpt.SetParameterValue("@ID", 0);
                cryRpt.SetParameterValue("@PatientIPDID", 0);
                cryRpt.SetParameterValue("@Amount", 0);
                cryRpt.SetParameterValue("@Date", DateTime.Now);
                if (cmbSearchBy.SelectedIndex == 0)//by name
                {
                    cryRpt.SetParameterValue("@Receipt_Status", "");
                    cryRpt.SetParameterValue("@Remark2", txtSearch.Text);
                    cryRpt.SetParameterValue("@Flag", 18);
                }
                else
                {
                    cryRpt.SetParameterValue("@Receipt_Status", dtpFromDate.Value.ToString());
                    cryRpt.SetParameterValue("@Remark2", dtpToDate.Value.ToString());
                    cryRpt.SetParameterValue("@Flag", 19);
                }

                cryRpt.SetParameterValue("@PaymentMode", "");


                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
                #endregion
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
                
                #region//for OPD LAB Summary
                //if (Public_heading == "OPD LAB Summary")
                //{
                //    objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                //    objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

                //    if (cmbSearchBy.SelectedIndex == 0)//By Patient Name
                //    {
                //        objDOPatientOPD.Summary = txtSearch.Text;
                //        objDOPatientOPD.Flag = 25;
                //    }
                //    else//Between Test Date
                //    {
                //        string From_Date = dtpFromDate.Value.ToString();
                //        string To_Date = dtpToDate.Value.ToString();
                //        objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                //        objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date

                //        objDOPatientOPD.Flag = 26;
                //    }

                //    dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                //    if (dt1.Rows.Count != 0)
                //    {
                //        dataGridView1.DataSource = dt1;
                //        //for hiding PatientOPDId
                //        dataGridView1.Columns["PatientOPDId"].Visible = false;
                //        //for hiding PatientId
                //        dataGridView1.Columns["PatientId"].Visible = false;
                //    }
                //    else
                //        MessageBox.Show("Record Is Not Present!!!");
                //}
                #endregion
                #region//for IPD LAB Summary
                //else
                //{
                //    objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                //    objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                //    if (cmbSearchBy.SelectedIndex == 0)//by name
                //    {
                //        objDOIPDLabBillingInfo.Remark2 = txtSearch.Text;
                //        objDOIPDLabBillingInfo.Flag = 14;
                //    }
                //    else //between dates
                //    {
                //        objDOIPDLabBillingInfo.Receipt_Status = dtpFromDate.Value.ToString();
                //        objDOIPDLabBillingInfo.Remark2 = dtpToDate.Value.ToString();
                //        objDOIPDLabBillingInfo.Flag = 15;
                //    }
                    
                //    DataTable dtIPDLabSummary = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                //    if (dtIPDLabSummary.Rows.Count != 0)
                //    {
                //        dataGridView1.DataSource = dtIPDLabSummary;                       
                //    }
                //    else
                //        MessageBox.Show("Record Is Not Present!!!");
                //}
                #endregion
                #region//for ODP And IPD LAB Summary
                objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                if (cmbSearchBy.SelectedIndex == 0)//by name
                {
                    objDOIPDLabBillingInfo.Remark2 = txtSearch.Text;
                    objDOIPDLabBillingInfo.Flag = 18;
                }
                else //between dates
                {
                    objDOIPDLabBillingInfo.Receipt_Status = dtpFromDate.Value.ToString();
                    objDOIPDLabBillingInfo.Remark2 = dtpToDate.Value.ToString();
                    objDOIPDLabBillingInfo.Flag = 19;
                }

                DataTable dtIPDLabSummary = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                if (dtIPDLabSummary.Rows.Count != 0)
                {
                    dataGridView1.DataSource = dtIPDLabSummary;
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }     

     

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //try
            //{
            //    #region//for OPD LAB Summary
            //    if (Public_heading == "OPD LAB Summary")
            //    {
            //        frmrptPatientLabTests o = new frmrptPatientLabTests();


            //        //2 for Login to server
            //        Reports.rptPatientLabTests cryRpt = new SpecalistHospitalSystem.Reports.rptPatientLabTests();

            //        TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            //        TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            //        ConnectionInfo crConnectionInfo = new ConnectionInfo();
            //        Tables CrTables;

            //        ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
            //        ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //        ////crConnectionInfo.UserID = "SSH1";
            //        ////crConnectionInfo.Password = "SSH1";

            //        //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
            //        //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //        //crConnectionInfo.UserID = "SSH2";
            //        //crConnectionInfo.Password = "SSH2";

            //        //crConnectionInfo.IntegratedSecurity = true;
            //        //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
            //        crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
            //        crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //        crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
            //        crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

            //        CrTables = cryRpt.Database.Tables;
            //        foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            //        {
            //            crtableLogoninfo = CrTable.LogOnInfo;
            //            crtableLogoninfo.ConnectionInfo = crConnectionInfo;
            //            CrTable.ApplyLogOnInfo(crtableLogoninfo);
            //        }
            //        //-----------------
            //        cryRpt.RecordSelectionFormula = "{Patient_LabTest.OPDID}=" + Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);

            //        cryRpt.SetParameterValue("PatientId", Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value));
            //        cryRpt.SetParameterValue("PatientName", dataGridView1.CurrentRow.Cells["PatientName"].Value);
            //        cryRpt.SetParameterValue("Total_Amount", Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Fees"].Value));
            //        cryRpt.SetParameterValue("Balance_Amount", Convert.ToDecimal(dataGridView1.CurrentRow.Cells["Balance"].Value));

            //        frmrptPatientLabTests obj = new frmrptPatientLabTests();
            //        obj.crystalReportViewer1.ReportSource = cryRpt;
            //        obj.Show();
            //    }
            //    #endregion
            //    #region//for IPD LAB Summary
            //    else
            //    {

            //    }
            //    #endregion
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            fun_visible_controls();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if(cmbSearchBy.SelectedIndex==0)//by name
                {
                    lblFrom.Visible = false;
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;

                    txtSearch.Visible = true;
                }
                else
                {
                    lblFrom.Visible = true;
                    lblTo.Visible = true;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;

                    txtSearch.Visible = false;
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void frmLABSummary_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

       

     

     

         
    
    }
}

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
    public partial class frmDailyCollection : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        
        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;
      

        public int selectedby;
        public DataTable dt1;

        public frmDailyCollection()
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

        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                if(checkedListBox1.CheckedItems.Count>0)
                {
                frmrptIPDSummary o = new frmrptIPDSummary();
                
                //-----------------
                //2 for Login to server
                Reports.rptDailyCollection cryRpt = new SpecalistHospitalSystem.Reports.rptDailyCollection();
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

                
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value);
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value);
             
                #region old
                string s="";

                if (chkALL.Checked == true)
                    s = "ALL";

                else
                {
                    //for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    //    checkedListBox1.SetItemChecked(i, false);
                    foreach (string row in checkedListBox1.CheckedItems)
                    {
                        s = s + row.ToString() + ",";
                    }
                    s = s.Remove(s.Length - 1, 1);
                }
                #endregion
               

                cryRpt.SetParameterValue("Input_String", s);

                //cryRpt.SetParameterValue("Input_String", "ALL");
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();   
                }
                else
                {
                    MessageBox.Show("Select Type...");
                    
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

        private void frmDailyCollection_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
          
            if((e.CurrentValue==CheckState.Unchecked)  &&  (checkedListBox1.CheckedItems.Count==checkedListBox1.Items.Count-1))
                chkALL.Checked = true;

            if (e.CurrentValue != CheckState.Unchecked)
                chkALL.Checked = false;

            //try
            //{      
            //    if (e.Index==0 && e.CurrentValue==checked)                  
            //        {
            //            for (int i = 0; i < checkedListBox1.Items.Count1; i++)
            //                checkedListB
            //        }
            //        else
            //        {
            //            //for (int i = 0; i < checkedListBox1.Items.Count1; i++)
            //            //    checkedListBox1.SetItemChecked(i, false);
            //        }
               
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void chkALL_CheckedChanged(object sender, EventArgs e)
        {
            if (chkALL.Checked == true)
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                    checkedListBox1.SetItemChecked(i, true);
            }
            //else
            //{
            //    for (int i = 0; i < checkedListBox1.Items.Count; i++)
            //        checkedListBox1.SetItemChecked(i, false);
            //}

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPrintOPDSummary_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkedListBox2.CheckedItems.Count > 0)
                {
                    frmrptIPDSummary o = new frmrptIPDSummary();

                    //-----------------
                    //2 for Login to server
                    Reports.rptOPDDailyCollection cryRpt = new SpecalistHospitalSystem.Reports.rptOPDDailyCollection();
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


                    cryRpt.SetParameterValue("FromDate", dtpFromDate.Value);
                    cryRpt.SetParameterValue("ToDate", dtpToDate.Value);

                    #region old
                    string s = "";

                    if (chkALL2.Checked == true)
                        s = "ALL";

                    else
                    {
                        //for (int i = 0; i < checkedListBox1.Items.Count; i++)
                        //    checkedListBox1.SetItemChecked(i, false);
                        foreach (string row in checkedListBox2.CheckedItems)
                        {
                            s = s + row.ToString() + ",";
                        }
                        s = s.Remove(s.Length - 1, 1);
                    }
                    #endregion


                    cryRpt.SetParameterValue("Input_String", s);

                    //cryRpt.SetParameterValue("Input_String", "ALL");
                    o.crystalReportViewer1.ReportSource = cryRpt;
                    o.Show();
                }
                else
                {
                    MessageBox.Show("Select Type...");

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        
        }

        private void chkALL2_CheckedChanged(object sender, EventArgs e)
        {
            if (chkALL2.Checked == true)
            {
                for (int i = 0; i < checkedListBox2.Items.Count; i++)
                    checkedListBox2.SetItemChecked(i, true);
            }

        }

        private void btnIPDpending_Click(object sender, EventArgs e)
        {
            try
            {
                if (checkedListBox3.CheckedItems.Count > 0)
                {
                    frmrptIPDSummary o = new frmrptIPDSummary();

                    //-----------------
                    //2 for Login to server
                    Reports.rptIPDPendingDailyCollection cryRpt = new SpecalistHospitalSystem.Reports.rptIPDPendingDailyCollection();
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


                    cryRpt.SetParameterValue("FromDate", dtpFromDate.Value);
                    cryRpt.SetParameterValue("ToDate", dtpToDate.Value);

                    #region old
                    string s = "";

                    if (chkALL2.Checked == true)
                        s = "ALL";

                    else
                    {
                        //for (int i = 0; i < checkedListBox1.Items.Count; i++)
                        //    checkedListBox1.SetItemChecked(i, false);
                        foreach (string row in checkedListBox3.CheckedItems)
                        {
                            s = s + row.ToString() + ",";
                        }
                        s = s.Remove(s.Length - 1, 1);
                    }
                    #endregion


                    cryRpt.SetParameterValue("Input_String", s);

                    //cryRpt.SetParameterValue("Input_String", "ALL");
                    o.crystalReportViewer1.ReportSource = cryRpt;
                    o.Show();
                }
                else
                {
                    MessageBox.Show("Select Type...");

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        

        }

        private void chkALL3_CheckedChanged(object sender, EventArgs e)
        {
            if (chkALL3.Checked == true)
            {
                for (int i = 0; i < checkedListBox3.Items.Count; i++)
                    checkedListBox3.SetItemChecked(i, true);
            }

        }

     
    
    }
}

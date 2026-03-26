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
    public partial class frmPrintIPDCertificate : Form
    {
        
        public int Public_IPDID;        

        public frmPrintIPDCertificate(int IPDID)
        {
            try
            {
                InitializeComponent();
                           
                Public_IPDID = IPDID;
                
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
        
        private void btnHighRiskConsent_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                IPD.IPDReports.IPDCertificates.rptHighRiskConsent cryRptNew = new IPD.IPDReports.IPDCertificates.rptHighRiskConsent();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\IPD_" + Public_IPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\IPD_" + Public_IPDID);
                }
                string filepath = @path + @"\IPD_" + Public_IPDID + "\\HighRiskConsent.pdf";


                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRptNew.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnOTConsent_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                IPD.IPDReports.IPDCertificates.rptOTConsent cryRptNew = new IPD.IPDReports.IPDCertificates.rptOTConsent();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\IPD_" + Public_IPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\IPD_" + Public_IPDID);
                }
                string filepath = @path + @"\IPD_" + Public_IPDID + "\\OTConsent.pdf";


                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRptNew.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnMedicalCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                IPD.IPDReports.IPDCertificates.rptMedicalCertificate cryRptNew = new IPD.IPDReports.IPDCertificates.rptMedicalCertificate();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";

                //new 

                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString(); ;
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString(); ;


                //crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                Reports.Master_Reports.frm_Report_Viewer_For_All_Masters obj = new Reports.Master_Reports.frm_Report_Viewer_For_All_Masters();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                //obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\IPD_" + Public_IPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\IPD_" + Public_IPDID);
                }
                string filepath = @path + @"\IPD_" + Public_IPDID + "\\MedicalCertificate.pdf";


                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRptNew.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnMLC_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                IPD.IPDReports.IPDCertificates.rptMedicoLegalCertificate cryRptNew = new IPD.IPDReports.IPDCertificates.rptMedicoLegalCertificate();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }

                if (!System.IO.Directory.Exists(@path + @"\IPD_" + Public_IPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\IPD_" + Public_IPDID);
                }
                string filepath = @path + @"\IPD_" + Public_IPDID + "\\MLC.pdf";


                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRptNew.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnfrmc_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                IPD.IPDReports.rptform cryRptNew = new IPD.IPDReports.rptform();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

               
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }

                if (!System.IO.Directory.Exists(@path + @"\IPD_" + Public_IPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\IPD_" + Public_IPDID);
                }
                string filepath = @path + @"\IPD_" + Public_IPDID + "\\MLC.pdf";


                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRptNew.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

      
    }
}

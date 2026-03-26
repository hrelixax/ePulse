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
    public partial class frmPrintCertificate : Form
    {
        
        public int Public_OPDID;
        public int Public_PatientID;
      

        public frmPrintCertificate(int PatientID,int OPDID)
        {
            try
            {
                InitializeComponent();

                Public_PatientID = PatientID;
                Public_OPDID = OPDID;
                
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

     

      
       
        private void btnSickCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                Reports.rptSickCertificate cryRptNew = new Reports.rptSickCertificate();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();
                
                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\SickCertificate.pdf";
               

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

        private void btnPhysicalFitness_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                Reports.rptPhysicalFitness cryRptNew = new Reports.rptPhysicalFitness();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\PhysicalFitness.pdf";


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

        private void btnFitnessCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                Reports.rptFitnessCertificate cryRptNew = new Reports.rptFitnessCertificate();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                Reports.Master_Reports.frm_Report_Viewer_For_All_Masters obj = new Reports.Master_Reports.frm_Report_Viewer_For_All_Masters();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\FitnessCertificate.pdf";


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

        private void btnFitToTravelCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                Reports.rptFitToTravelCertificate cryRptNew = new Reports.rptFitToTravelCertificate();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }

                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\FitToTravelCertificate.pdf";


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
                Reports.rptMedicalCertificate_OPD cryRptNew = new Reports.rptMedicalCertificate_OPD();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }

                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\MedicalCertificate.pdf";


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
                Reports.rptMedicoLegalCertificate_OPD cryRptNew = new Reports.rptMedicoLegalCertificate_OPD();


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

                cryRptNew.SetParameterValue("PatientID", Public_PatientID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                #region export into pdf
                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString();

                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }

                if (!System.IO.Directory.Exists(@path + @"\OPD_" + Public_OPDID))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path + @"\OPD_" + Public_OPDID);
                }
                string filepath = @path + @"\OPD_" + Public_OPDID + "\\MLCCertificate.pdf";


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

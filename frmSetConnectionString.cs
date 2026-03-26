using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using CrystalDecisions.Shared;
using System.Configuration;
using CrystalDecisions.CrystalReports.Engine;
namespace SpecalistHospitalSystem
{
    public partial class frmSetConnectionString : Form
    {

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;
        DOSpecalistHospitalSystem.DOHospitalDetails objDOHospitalDetails;
        DALSpecalistHospitalSystem.DALHospitalDetails objDALHospitalDetails;


        public frmSetConnectionString()
        {
            InitializeComponent();
            txtConnectionString.Text = Properties.Settings.Default.ConnectionString;

            txtUsername.Text = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
            txtPassword.Text = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();
            txtServerName.Text = ConfigurationSettings.AppSettings["SreverName"].ToString();
            txtDatabaseName.Text = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //txtOldBillsPath.Text = Properties.Settings.Default.OldBillsPath;
            txtOldBillsPath.Text = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();
        }

     

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            frmLogin o = new frmLogin();
            o.Show();
            this.Close();
        }

        private void btnSaveOldBillsPath_Click(object sender, EventArgs e)
        {        
            Properties.Settings.Default.OldBillsPath = txtOldBillsPath.Text;

            Properties.Settings.Default.Save();

            //fun();
            //DBCommon.str = txtOldBillsPath.Text;
            MessageBox.Show("Old Bills Path Saved!!!");
        }

        private void btnSaveCrystalReportData_Click(object sender, EventArgs e)
        {

            string configPath = Path.Combine(System.Environment.CurrentDirectory, "SpecalistHospitalSystem.exe");
            Configuration config = ConfigurationManager.OpenExeConfiguration(configPath);

            config.AppSettings.Settings["SreverName"].Value = txtServerName.Text;
            config.AppSettings.Settings["DatabaseName"].Value = txtDatabaseName.Text;
            config.AppSettings.Settings["UsernameForReport"].Value = txtUsername.Text;
            config.AppSettings.Settings["PasswordForReport"].Value = txtPassword.Text;
            config.AppSettings.Settings["OldBillsPath"].Value = txtOldBillsPath.Text;

            config.Save();

            Properties.Settings.Default.Save();
            //fun();
            DBCommon.str = txtConnectionString.Text;
            MessageBox.Show("Crystal Report Data Saved!!!");
        }

        private void btnSaveConnectionString_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ConnectionString = txtConnectionString.Text;

            Properties.Settings.Default.Save();
            //fun();
            //DBCommon.str = txtConnectionString.Text;
            MessageBox.Show("Connecting String Saved!!!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string configPath = Path.Combine(System.Environment.CurrentDirectory, "SpecalistHospitalSystem.exe");
            Configuration config = ConfigurationManager.OpenExeConfiguration(configPath);

            config.AppSettings.Settings["SreverName"].Value = txtServerName.Text;
            config.AppSettings.Settings["DatabaseName"].Value = txtDatabaseName.Text;
            config.AppSettings.Settings["UsernameForReport"].Value = txtUsername.Text;
            config.AppSettings.Settings["PasswordForReport"].Value = txtPassword.Text;

            config.AppSettings.Settings["ConnectionString"].Value = txtConnectionString.Text;

            config.AppSettings.Settings["OldBillsPath"].Value = txtOldBillsPath.Text;

            config.Save(ConfigurationSaveMode.Modified, true);

            DBCommon.str = txtConnectionString.Text;
              Properties.Settings.Default.ConnectionString = txtConnectionString.Text;

            Properties.Settings.Default.Save();

        }

        

        private void LLClearLoginStatus_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                //Update Login Status               
                objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
                objDOLogin.Flag = 11;
                objDALLogin.Load(objDOLogin);
                MessageBox.Show("Status Saved !!!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnBrowseLogo_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog1.ShowDialog();
                byte[] arr = File.ReadAllBytes(openFileDialog1.FileName);
                //Save arr in Logo Column


                SqlConnection con;
                //con = new SqlConnection("Data Source=COMP-PC\SQLEXPRESS;Initial Catalog=Db_BNH;user id=sa;Password=123;");
                con = new SqlConnection(ConfigurationSettings.AppSettings["ConnectionString"].ToString());
                con.Open();

                SqlCommand cmd = new SqlCommand("SP_HospitalDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@HospitalName", SqlDbType.Text).Value = txtHospitalName.Text;
                cmd.Parameters.Add("@HospitalName1", SqlDbType.Text).Value = txtHospitalName1.Text;
                cmd.Parameters.Add("@HospitalAddress", SqlDbType.Text).Value = txtHospitalAddress.Text;
                cmd.Parameters.Add("@HospitalAddress1", SqlDbType.Text).Value = txtHospitalAddress1.Text;
                cmd.Parameters.Add("@Logo", SqlDbType.Image).Value = arr;
                cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = 3;

                cmd.ExecuteNonQuery();

                cmd = new SqlCommand("SP_HospitalDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@HospitalName", SqlDbType.Text).Value = txtHospitalName.Text;
                cmd.Parameters.Add("@HospitalName1", SqlDbType.Text).Value = txtHospitalName1.Text;
                cmd.Parameters.Add("@HospitalAddress", SqlDbType.Text).Value = txtHospitalAddress.Text;
                cmd.Parameters.Add("@HospitalAddress1", SqlDbType.Text).Value = txtHospitalAddress1.Text;
                cmd.Parameters.Add("@Logo", SqlDbType.Image).Value = arr;
                cmd.Parameters.Add("@Flag", SqlDbType.Int).Value = 1;

                cmd.ExecuteNonQuery();


                ////refresh Heading
                ////2 for Login to server                 
                //Reports.rptHeading cryRptNew = new Reports.rptHeading();


                //TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                //TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                //ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                //Tables CrTablesNew;

                ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                ////crConnectionInfo.DatabaseName = "Db_SSH";
                ////crConnectionInfo.UserID = "SSH1";
                ////crConnectionInfo.Password = "SSH1";

                ////crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                ////crConnectionInfo.DatabaseName = "Db_SSH";
                ////crConnectionInfo.UserID = "SSH2";
                ////crConnectionInfo.Password = "SSH2";

                ////crConnectionInfo.IntegratedSecurity = true;
                ////crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //CrTablesNew = cryRptNew.Database.Tables;
                //foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                //{
                //    crtableLogoninfoNew = CrTable.LogOnInfo;
                //    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                //    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                //}

                //cryRptNew.SetDatabaseLogon("sa", "123", "VIKAS-PC\\SERVER", "Db_BNH");
              

                //frmrptOPDPaper obj = new frmrptOPDPaper();
                ////frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                //obj.crystalReportViewer1.ReportSource = cryRptNew;
                //obj.Refresh();
                //obj.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


       
    }
}

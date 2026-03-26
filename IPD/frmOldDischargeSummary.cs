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
namespace SpecalistHospitalSystem
{
    public partial class frmOldDischargeSummary : Form
    {

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public frmOldDischargeSummary()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.AdmissionDate = dtpFromDate.Value;//fromdate
                objDOPatientIPD.DischargeDate = dtpToDate.Value;//todate
                objDOPatientIPD.Flag = 13;
                DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dt.DefaultView.Sort = "AdmissionDate desc";
                dataGridView1.DataSource = dt;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = null;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                #region old code
                /*
                //2 for Login to server
                IPD.IPDReports.rptDischargeSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptDischargeSummary();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                //crConnectionInfo.ServerName = "Clocalhost\SQLEXPRESS\SQLEXPRESS\SQLEXPRESS\\SQLEXPRESS";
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

                //report condition & parameters

                cryRpt.RecordSelectionFormula = "{PatientIPD_Discharge.IPDID}=" + Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);

                cryRpt.SetParameterValue("PatientIPDID", Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value));
                cryRpt.SetParameterValue("ConsultantName", dataGridView1.CurrentRow.Cells["ConsultantName"].Value.ToString());
                IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                obj.crystalReportViewer1.ReportSource = cryRpt;
                obj.Refresh();
                obj.Show();
                 */
                #endregion
                #region NEW CODE FOR PDF
                //frmViewPDF o = new frmViewPDF("D:\\SSH_OLD_BILLS\\OLD_DISCHARGE_SUMMARY\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
                //frmViewPDF o = new frmViewPDF(@"\\Clocalhost\SQLEXPRESS\SQLEXPRESS\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_DISCHARGE_SUMMARY\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");

              string path = @"" + Properties.Settings.Default.OldBillsPath;//Clocalhost\SQLEXPRESS\SQLEXPRESS\SQLEXPRESS\\D\SSH_OLD_BILLS
                frmViewPDF o = new frmViewPDF(@path + @"\OLD_DISCHARGE_SUMMARY\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
                o.Show();
               
                //frmOLDIPDReports o = new frmOLDIPDReports(Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value));
                //o.Show();
                #endregion

                
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
    
    }
}

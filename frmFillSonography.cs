using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

using SpecalistHospitalSystem;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmFillSonography : Form
    {
        #region //declaring objects
        DOSpecalistHospitalSystem.DOPatientIPD_Discharge objDOPatientIPD_Discharge;
        DALSpecalistHospitalSystem.DALPatientIPD_Discharge objDALPatientIPD_Discharge;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo; 

        DOSpecalistHospitalSystem.DOIPDInstallment objDOIPDInstallment;
        DALSpecalistHospitalSystem.DALIPDInstallment objDALIPDInstallment;

        DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment objDOIPDPatient_RoomSegment;
        DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment objDALIPDPatient_RoomSegment;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;

        DOSpecalistHospitalSystem.DOProfessionalCharges objDOProfessionalCharges;
        DALSpecalistHospitalSystem.DALProfessionalCharges objDALProfessionalCharges;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;

        DOSpecalistHospitalSystem.DOStandard_Discharge_Summary objDOStandard_Discharge_Summary;
        DALSpecalistHospitalSystem.DALStandard_Discharge_Summary objDALStandard_Discharge_Summary;
        #endregion

        #region //decleration of variables
        
        public int Public_OPDID;
        #endregion

        public frmFillSonography(int OPDID)
        {
            try
            {
                InitializeComponent();
                Public_OPDID = OPDID;
                dtpPart1LMP.Value = DateTime.Now;
                dtpPart1EDD.Value = DateTime.Now;
                dtpPart2LMP.Value = DateTime.Now;
                dtpPart2EDD.Value = DateTime.Now;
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

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            Reports.rptSonography cryRpt = new Reports.rptSonography();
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

            //report condition & parameters

            //Part 1
            cryRpt.SetParameterValue("OPDID", Public_OPDID);

            cryRpt.SetParameterValue("dtpPart1LMP", dtpPart1LMP.Value);
            cryRpt.SetParameterValue("dtpPart1EDD", dtpPart1EDD.Value);
            cryRpt.SetParameterValue("txtPart1Wks", txtPart1Wks.Text);
            cryRpt.SetParameterValue("txtPart1Days", txtPart1Days.Text);
            cryRpt.SetParameterValue("txtPart1NoOfFetus", txtPart1NoOfFetus.Text);

            cryRpt.SetParameterValue("txtPart1FetalHeartActivity", txtPart1FetalHeartActivity.Text);
            cryRpt.SetParameterValue("txtPart1Lie", txtPart1Lie.Text);
            cryRpt.SetParameterValue("txtPart1Presentation", txtPart1Presentation.Text);
            cryRpt.SetParameterValue("txtPart1AmnioticFluid", txtPart1AmnioticFluid.Text);
            cryRpt.SetParameterValue("txtPart1PlacentalSite", txtPart1PlacentalSite.Text);
            cryRpt.SetParameterValue("txtPart1Grade", txtPart1Grade.Text);

            cryRpt.SetParameterValue("txtPart1BPDmm", txtPart1BPDmm.Text);
            cryRpt.SetParameterValue("txtPart1BPDWks", txtPart1BPDWks.Text);
            cryRpt.SetParameterValue("txtPart1BPD6", txtPart1BPD6.Text);
            cryRpt.SetParameterValue("txtPart1BPDDays", txtPart1BPDDays.Text);

            cryRpt.SetParameterValue("txtPart1HCmm", txtPart1HCmm.Text);
            cryRpt.SetParameterValue("txtPart1HCWks", txtPart1HCWks.Text);
            cryRpt.SetParameterValue("txtPart1HC6", txtPart1HC6.Text);
            cryRpt.SetParameterValue("txtPart1HCDays", txtPart1HCDays.Text);

            cryRpt.SetParameterValue("txtPart1ACmm", txtPart1ACmm.Text);
            cryRpt.SetParameterValue("txtPart1ACWks", txtPart1ACWks.Text);
            cryRpt.SetParameterValue("txtPart1AC6", txtPart1AC6.Text);
            cryRpt.SetParameterValue("txtPart1ACDays", txtPart1ACDays.Text);

            cryRpt.SetParameterValue("txtPart1FLmm", txtPart1FLmm.Text);
            cryRpt.SetParameterValue("txtPart1FLWks", txtPart1FLWks.Text);
            cryRpt.SetParameterValue("txtPart1FL6", txtPart1FL6.Text);
            cryRpt.SetParameterValue("txtPart1FLDays", txtPart1FLDays.Text);

            cryRpt.SetParameterValue("txtPart1AvgGesMatWks", txtPart1AvgGesMatWks.Text);
            cryRpt.SetParameterValue("txtPart1AvgGesMatDays", txtPart1AvgGesMatDays.Text);
            cryRpt.SetParameterValue("txtPart1ImmpressionWks", txtPart1ImmpressionWks.Text);
            cryRpt.SetParameterValue("txtPart1ImmpressionDays", txtPart1ImmpressionDays.Text);

            //Part 2
            cryRpt.SetParameterValue("dtpPart2LMP", dtpPart2LMP.Value);
            cryRpt.SetParameterValue("txtPart2AmenorrheaWeeks", txtPart2AmenorrheaWeeks.Text);
            cryRpt.SetParameterValue("txtPart2AmenorrheaDays", txtPart2AmenorrheaDays.Text);
            cryRpt.SetParameterValue("dtpPart2EDD", dtpPart2EDD.Value);

            cryRpt.SetParameterValue("txtPart2GSaccms", txtPart2GSaccms.Text);
            cryRpt.SetParameterValue("txtPart2GSacWeeks", txtPart2GSacWeeks.Text);
            cryRpt.SetParameterValue("txtPart2GSacDays", txtPart2GSacDays.Text);
            cryRpt.SetParameterValue("txtPart2ImmpressionWks", txtPart2ImmpressionWks.Text);
            cryRpt.SetParameterValue("txtPart2ImmpressionDays", txtPart2ImmpressionDays.Text);

            IPD.IPDReports.ReportViewerForm objDis = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            objDis.crystalReportViewer1.ReportSource = cryRpt;
            objDis.Refresh();
            objDis.Show();
            #region export

            #region new before installation

            //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
            string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

            //MessageBox.Show(@"\\"+path);
            if (!System.IO.Directory.Exists(@path))
            {
                //step 1 : create on D
                //step 2 : share it


                System.IO.Directory.CreateDirectory(@path);
            }

            if (!System.IO.Directory.Exists(@path + @"\OLD_SONOGRAPHY"))
            {
                System.IO.Directory.CreateDirectory(@path + @"\OLD_SONOGRAPHY");
            }

            string filepath = @path + @"\OLD_SONOGRAPHY\SSH_SNGRPHY_" + Public_OPDID + ".pdf";
            #endregion

            if (System.IO.File.Exists(filepath))
            {
                System.IO.File.Delete(filepath);
            }
            cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
            #endregion

            //btnPrint.Enabled = true;
        }

        private void dtpPart1LMP_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dtpPart1EDD.Value = dtpPart1LMP.Value.AddDays(284);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpPart2LMP_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dtpPart2EDD.Value = dtpPart2LMP.Value.AddDays(284);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmFillSonography_Load(object sender, EventArgs e)
        {

        }

       
    }
}

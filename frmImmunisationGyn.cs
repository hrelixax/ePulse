using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Runtime.InteropServices;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmImmunisationGyn : Form
    {
        public int Public_OPDID;

        public int flag_update_checked;
        public DataTable dt;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOImmunization_ScheduleOPDGynecologist objDOImmunization_ScheduleOPDGynecologist;
        DALSpecalistHospitalSystem.DALImmunization_ScheduleOPDGynecologist objDALImmunization_ScheduleOPDGynecologist;
        public frmImmunisationGyn(DataTable dtDGV)
        {
            InitializeComponent();
            DGVPatientInfo.DataSource = dtDGV;
            //for hiding PatientOPDId
            DGVPatientInfo.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            DGVPatientInfo.Columns["PatientId"].Visible = false;
            Public_OPDID = Convert.ToInt32(dtDGV.Rows[0]["PatientOPDId"]);

            #region Fill Detail
            objDOImmunization_ScheduleOPDGynecologist = new DOSpecalistHospitalSystem.DOImmunization_ScheduleOPDGynecologist();
            objDALImmunization_ScheduleOPDGynecologist = new DALSpecalistHospitalSystem.DALImmunization_ScheduleOPDGynecologist();
            objDOImmunization_ScheduleOPDGynecologist.OPDID = Public_OPDID;
            objDOImmunization_ScheduleOPDGynecologist.Flag = 7;

            DataTable dtDetail = objDALImmunization_ScheduleOPDGynecologist.Load(objDOImmunization_ScheduleOPDGynecologist).Tables[0];


            DGVDetails.DataSource = dtDetail;
            DGVDetails.Columns["ID"].Visible = false;
            DGVDetails.Columns["Immnz_ID"].Visible = false;
            DGVDetails.Columns["OPDID"].Visible = false;

            DGVDetails.Columns["Age"].ReadOnly = true;
            DGVDetails.Columns["Vaccine"].ReadOnly = true;
            DGVDetails.Columns["Apprx_Date"].ReadOnly = true;

            #endregion
        }

        private void frmImmunisationGyn_Load(object sender, EventArgs e)
        {

        }

        private void dtpBCGDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < DGVDetails.Rows.Count; i++)
                {
                    switch (i)
                    {
                        case 0: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(1).Date; break;
                        case 1: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.Date; break;
                        case 2: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(2).Date; break;
                        case 3: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(2).Date; break;
                        case 4: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(3).Date; break;
                        case 5: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(3).Date; break;
                        case 6: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(4).Date; break;
                        case 7: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(4).Date; break;
                        case 8: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(5).Date; break;
                        case 9: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(5).Date; break;
                        case 10: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(6).Date; break;
                        case 11: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(7).Date; break;
                        case 12: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(9).Date; break;
                        case 13: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(15).Date; break;
                        case 14: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(18).Date; break;
                        case 15: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(24).Date; break;
                        case 16: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddYears(5).Date; break;
                        case 17: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(6).Date; break;
                        case 18: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(10).Date; break;
                        case 19: DGVDetails["Apprx_Date", i].Value = dtpBCGDate.Value.AddMonths(15).Date; break;

                        case 20: DGVDetails["Apprx_Date", i].Value = Convert.ToDateTime("01/01/2001"); break;
                        case 21: DGVDetails["Apprx_Date", i].Value = Convert.ToDateTime("01/01/2001"); break;
                        case 22: DGVDetails["Apprx_Date", i].Value = Convert.ToDateTime("01/01/2001"); break;
                        case 23: DGVDetails["Apprx_Date", i].Value = Convert.ToDateTime("01/01/2001"); break;
                        case 24: DGVDetails["Apprx_Date", i].Value = Convert.ToDateTime("01/01/2001"); break;
                    }
                }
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                #region save new

                objDOImmunization_ScheduleOPDGynecologist = new DOSpecalistHospitalSystem.DOImmunization_ScheduleOPDGynecologist();
                objDALImmunization_ScheduleOPDGynecologist = new DALSpecalistHospitalSystem.DALImmunization_ScheduleOPDGynecologist();
                objDOImmunization_ScheduleOPDGynecologist.OPDID = Public_OPDID;
                objDOImmunization_ScheduleOPDGynecologist.Flag = 8;
                DataTable dtOLD_DATA = objDALImmunization_ScheduleOPDGynecologist.Load(objDOImmunization_ScheduleOPDGynecologist).Tables[0];
             

                bool Is_Present;

                if (dtOLD_DATA.Rows.Count > 0)
                {
                    objDOImmunization_ScheduleOPDGynecologist.Flag = 2;
                     
                    Is_Present = true;
                }
                else
                {
                    objDOImmunization_ScheduleOPDGynecologist.Flag = 1;
                  
                    Is_Present = false;
                }



                for (int i = 0; i < DGVDetails.Rows.Count - 1; i++)
                {
                    if (Is_Present)
                    {
                        objDOImmunization_ScheduleOPDGynecologist.ID = Convert.ToInt32(DGVDetails["ID", i].Value);
                        objDOImmunization_ScheduleOPDGynecologist.Flag = 2;
                       
                    }
                    else
                    {
                        objDOImmunization_ScheduleOPDGynecologist.ID = objDALImmunization_ScheduleOPDGynecologist.GetMaxCount();
                        objDOImmunization_ScheduleOPDGynecologist.Flag = 1;
                     
                    }
                    objDOImmunization_ScheduleOPDGynecologist.OPDID = Public_OPDID;
                    objDOImmunization_ScheduleOPDGynecologist.Immnz_ID = Convert.ToInt32(DGVDetails["Immnz_ID", i].Value);

                    if (DGVDetails["Apprx_Date", i].Value == DBNull.Value || DGVDetails["Apprx_Date", i].Value == "")
                        objDOImmunization_ScheduleOPDGynecologist.Apprx_Date = Convert.ToDateTime("01/01/2001");
                    else
                        objDOImmunization_ScheduleOPDGynecologist.Apprx_Date = Convert.ToDateTime(Convert.ToString(DGVDetails["Apprx_Date", i].Value));

                    if (DGVDetails["Actual_Date", i].Value == DBNull.Value || DGVDetails["Actual_Date", i].Value == "")
                        objDOImmunization_ScheduleOPDGynecologist.Actual_Date = Convert.ToDateTime("01/01/2001");
                    else
                        objDOImmunization_ScheduleOPDGynecologist.Actual_Date = Convert.ToDateTime(Convert.ToString(DGVDetails["Actual_Date", i].Value));

                    if (DGVDetails["Weight", i].Value == DBNull.Value || DGVDetails["Weight", i].Value == "")
                        objDOImmunization_ScheduleOPDGynecologist.Weight = 0;
                    else
                        objDOImmunization_ScheduleOPDGynecologist.Weight = Convert.ToDecimal(DGVDetails["Weight", i].Value);

                    objDALImmunization_ScheduleOPDGynecologist.Load(objDOImmunization_ScheduleOPDGynecologist);

                    if (i == DGVDetails.Rows.Count - 2)
                        MessageBox.Show("Saved Successfully.");
                }
                btnPrint.Enabled = true;


                #endregion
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
                //2 for Login to server
                Reports.rptImmunisationScheduleOPDGyn cryRpt = new Reports.rptImmunisationScheduleOPDGyn();
               // Reports.rptImmunisationScheduleOPD cryRpt = new SpecalistHospitalSystem.Reports.rptImmunisationScheduleOPD();
                //  Reports.rptImmunisationSchedule cryRpt = new  Reports.rptImmunisationSchedule();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;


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

                cryRpt.SetParameterValue("PatientName", DGVPatientInfo.Rows[0].Cells["PatientName"].Value.ToString());
                cryRpt.SetParameterValue("@ID", 0);
                cryRpt.SetParameterValue("@OPDID", Public_OPDID);
                cryRpt.SetParameterValue("@Immnz_ID", 0);
                cryRpt.SetParameterValue("@Apprx_Date", DateTime.Now);
                cryRpt.SetParameterValue("@Actual_Date", DateTime.Now);
                cryRpt.SetParameterValue("@Weight", 0);
                cryRpt.SetParameterValue("@Flag", 7);
                IPD.IPDReports.ReportViewerForm objDis = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                objDis.crystalReportViewer1.ReportSource = cryRpt;
                objDis.Refresh();
                objDis.Show();
                #region export
                //#region old
                ////if (!System.IO.Directory.Exists("D:\\SSH_OLD_BILLS"))
                ////{
                ////    System.IO.Directory.CreateDirectory("D:\\SSH_OLD_BILLS");
                ////    if (!System.IO.Directory.Exists("D:\\SSH_OLD_BILLS\\OLD_DISCHARGE_SUMMARY"))
                ////    {
                ////        System.IO.Directory.CreateDirectory("D:\\SSH_OLD_BILLS\\OLD_DISCHARGE_SUMMARY");
                ////    }
                ////}
                ////string filepath = "D:\\SSH_OLD_BILLS\\OLD_DISCHARGE_SUMMARY\\SSH_" + Public_PatientIPDPId + ".pdf";
                //#endregion
                //#region new
                ////if (!System.IO.Directory.Exists(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS"))
                ////{
                ////    System.IO.Directory.CreateDirectory(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS");
                ////    if (!System.IO.Directory.Exists(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_DISCHARGE_SUMMARY"))
                ////    {
                ////        System.IO.Directory.CreateDirectory(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_DISCHARGE_SUMMARY");
                ////    }
                ////}
                ////string filepath = @"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_DISCHARGE_SUMMARY\SSH_" + Public_PatientIPDPId + ".pdf";
                //#endregion
                //#region new before installation

                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                ////MessageBox.Show(@"\\"+path);
                //if (!System.IO.Directory.Exists(@path))
                //{
                //    //step 1 : create on D
                //    //step 2 : share it


                //    System.IO.Directory.CreateDirectory(@path);
                //}

                //if (!System.IO.Directory.Exists(@path + @"\OLD_DISCHARGE_SUMMARY"))
                //{
                //    System.IO.Directory.CreateDirectory(@path + @"\OLD_DISCHARGE_SUMMARY");
                //}

                //string filepath = @path + @"\OLD_DISCHARGE_SUMMARY\SSH_" + Public_PatientIPDPId + ".pdf";
                //#endregion

                //if (System.IO.File.Exists(filepath))
                //{
                //    System.IO.File.Delete(filepath);
                //}
                //cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}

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

namespace SpecalistHospitalSystem
{
    public partial class frmFillANCRecord : Form
    {
        #region //declaring objects
        DOSpecalistHospitalSystem.DOANC_List objDOANC_List;
        DALSpecalistHospitalSystem.DALANC_List objDALANC_List;

        DOSpecalistHospitalSystem.DOANC_Visit_Details objDOANC_Visit_Details;
        DALSpecalistHospitalSystem.DALANC_Visit_Details objDALANC_Visit_Details;
        #endregion

        #region //decleration of variables
        private int Public_OPDID;
        private int Public_ID;
        private bool Public_Inserted_Into_ANC_List;
        private bool Public_Inserted_Into_ANC_Visit_Details;
        #endregion

        public frmFillANCRecord(int ID,string msg)//here ID may be Sr.No. or OPDID 
        {
            try
            {
                InitializeComponent();

                Public_Inserted_Into_ANC_List = false;
                Public_Inserted_Into_ANC_Visit_Details = false;

                if (msg == "OLD")//show old AND disable all
                {
                    Public_ID = ID;

                    #region Fill Old Data
                        objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                        objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                        objDOANC_List.ID = Public_ID;
                        objDOANC_List.Flag=4;
                        DataTable dtANC_Record = objDALANC_List.Load(objDOANC_List).Tables[0];

                        if(dtANC_Record.Rows.Count>0)
                        {
                            Public_OPDID = Convert.ToInt32(dtANC_Record.Rows[0]["OPDID"]);

                        #region fill Info Tab Data...
                            txtAmenorrhea.Text = Convert.ToString(dtANC_Record.Rows[0]["Amenorrhea"]);
                            txtCO.Text = Convert.ToString(dtANC_Record.Rows[0]["C/o."]);
                            txtMH.Text=Convert.ToString(dtANC_Record.Rows[0]["M/H"]);
                            dtpLMP.Value=Convert.ToDateTime(dtANC_Record.Rows[0]["LMP"]);
                            dtpEDD.Value=Convert.ToDateTime(dtANC_Record.Rows[0]["EDD"]);
                            txtOH.Text=Convert.ToString(dtANC_Record.Rows[0]["O/H"]);
                            txtSpecialRemarks.Text = Convert.ToString(dtANC_Record.Rows[0]["SpecialRemarks"]);
                        #endregion
                    
                        #region fill Investigation Tab Data...
                            txtHB.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Hb%"]);
                            txtTLC.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_TLC"]);

                            txtLC_N.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_N"]);
                            txtLC_B.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_B"]);
                            txtLC_L.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_L"]);
                            txtLC_F.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_F"]);

                            txtPBS.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_PBS"]);
                            txtBloodGroup.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Blood Group & Rh"]);
                            txtVDRL.Text=Convert.ToString(dtANC_Record.Rows[0]["Investigations_VDRL"]);
                            txtHIV.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_HIV"]);
                            txtHBS.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_HbsAg"]);
                            txtBSL.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_BSL"]);
                            txtUrine_Albumin.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Albumin"]);
                            txtUrine_Sugar.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Sugar"]);
                            txtUrine_Microscopy.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Microscopy"]);
                        #endregion

                        #region fill ANC Visit Details Tab Data...
                            objDOANC_Visit_Details = new DOSpecalistHospitalSystem.DOANC_Visit_Details();
                            objDALANC_Visit_Details = new DALSpecalistHospitalSystem.DALANC_Visit_Details();
                            objDOANC_Visit_Details.OPDID = Public_OPDID;
                            objDOANC_Visit_Details.Flag = 6;
                            DataTable dtVisit_Details = objDALANC_Visit_Details.Load(objDOANC_Visit_Details).Tables[0];
                            txtGA.Text = Convert.ToString(dtVisit_Details.Rows[0]["G.A."]);
                            txtWt.Text = Convert.ToString(dtVisit_Details.Rows[0]["Wt."]);
                            txtBP.Text = Convert.ToString(dtVisit_Details.Rows[0]["B.P."]);
                            txtOedema.Text = Convert.ToString(dtVisit_Details.Rows[0]["Oedema"]);
                            txtUtrine.Text = Convert.ToString(dtVisit_Details.Rows[0]["Utrine Ht. F.H.S."]);
                            txtPV.Text = Convert.ToString(dtVisit_Details.Rows[0]["P/V"]);
                            txtUSG.Text = Convert.ToString(dtVisit_Details.Rows[0]["U.S.G."]);
                            txtAdvRx.Text = Convert.ToString(dtVisit_Details.Rows[0]["Adv.&Rx."]);
                            txtFU.Text = Convert.ToString(dtVisit_Details.Rows[0]["F/U"]);
                            #endregion
                        }
                        //Disable all data
                        Enable_Disable_All_Fields(false);
                    #endregion
                }
                else //CREATE NEW AND INSERT IT
                {
                    Public_OPDID = ID;
                    //check opdid is present in ANC_List or not...
                    //if not present then insert into ANC_List
                    objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                    objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                    objDOANC_List.OPDID = Public_OPDID;
                    objDOANC_List.Flag = 6;

                    if (objDALANC_List.Load(objDOANC_List).Tables[0].Rows.Count == 0)
                    {
                        Public_Inserted_Into_ANC_List = false;
                    }
                    else
                    {
                        Public_Inserted_Into_ANC_List = true;
                        #region Fill Old Data
                        objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                        objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                        objDOANC_List.OPDID = Public_OPDID;
                        objDOANC_List.Flag=6;
                        DataTable dtANC_Record = objDALANC_List.Load(objDOANC_List).Tables[0];

                        if (dtANC_Record.Rows.Count > 0)
                        {
                            Public_OPDID = Convert.ToInt32(dtANC_Record.Rows[0]["OPDID"]);

                            #region fill Info Tab Data...
                            txtAmenorrhea.Text = Convert.ToString(dtANC_Record.Rows[0]["Amenorrhea"]);
                            txtCO.Text = Convert.ToString(dtANC_Record.Rows[0]["C/o."]);
                            txtMH.Text = Convert.ToString(dtANC_Record.Rows[0]["M/H"]);
                            dtpLMP.Value = Convert.ToDateTime(dtANC_Record.Rows[0]["LMP"]);
                            dtpEDD.Value = Convert.ToDateTime(dtANC_Record.Rows[0]["EDD"]);
                            txtOH.Text = Convert.ToString(dtANC_Record.Rows[0]["O/H"]);
                            txtSpecialRemarks.Text = Convert.ToString(dtANC_Record.Rows[0]["SpecialRemarks"]);
                            #endregion

                            #region fill Investigation Tab Data...
                            txtHB.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Hb%"]);
                            txtTLC.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_TLC"]);

                            txtLC_N.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_N"]);
                            txtLC_B.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_B"]);
                            txtLC_L.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_L"]);
                            txtLC_F.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_LC_F"]);

                            txtPBS.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_PBS"]);
                            txtBloodGroup.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Blood Group & Rh"]);
                            txtVDRL.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_VDRL"]);
                            txtHIV.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_HIV"]);
                            txtHBS.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_HbsAg"]);
                            txtBSL.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_BSL"]);
                            txtUrine_Albumin.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Albumin"]);
                            txtUrine_Sugar.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Sugar"]);
                            txtUrine_Microscopy.Text = Convert.ToString(dtANC_Record.Rows[0]["Investigations_Urine_Microscopy"]);
                            #endregion
                        }
                          #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Enable_Disable_All_Fields(bool Flag)
        {
            try
            {
                    #region fill Info Tab Data...
                            txtAmenorrhea.Enabled=Flag;
                            txtCO.Enabled=Flag;
                            txtMH.Enabled=Flag;
                            dtpLMP.Enabled=Flag;
                            dtpEDD.Enabled = Flag;
                            txtOH.Enabled=Flag;
                            txtSpecialRemarks.Enabled=Flag;
                        #endregion
                    #region fill ANC Visit Details Tab Data...
                            txtGA.Enabled=Flag;
                            txtWt.Enabled=Flag;
                            txtBP.Enabled=Flag;
                            txtOedema.Enabled=Flag;
                            txtUtrine.Enabled=Flag;
                            txtPV.Enabled=Flag;
                            txtUSG.Enabled=Flag;
                            txtAdvRx.Enabled=Flag;
                            txtFU.Enabled=Flag;
                        #endregion
                    #region fill Investigation Tab Data...
                            txtHB.Enabled=Flag;
                            txtTLC.Enabled=Flag;

                            txtLC_N.Enabled=Flag;
                            txtLC_B.Enabled=Flag;
                            txtLC_L.Enabled=Flag;
                            txtLC_F.Enabled=Flag;

                            txtPBS.Enabled=Flag;
                            txtBloodGroup.Enabled=Flag;
                            txtVDRL.Enabled=Flag;
                            txtHIV.Enabled=Flag;
                            txtHBS.Enabled=Flag;
                            txtBSL.Enabled=Flag;
                            txtUrine_Albumin.Enabled=Flag;
                            txtUrine_Sugar.Enabled=Flag;
                            txtUrine_Microscopy.Enabled=Flag;
                        #endregion
                    btnSave.Enabled = Flag;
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
                  frmAddedOn o=new frmAddedOn();
                  o.ShowDialog();//don't use o.show() here
                  if (o.Flag_Save == true)
                  {
                      dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

                      #region For ANC_List
                      objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                      objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();

                      if (Public_Inserted_Into_ANC_List == false)
                      {
                          Public_ID = objDALANC_List.GetMaxCount();
                          objDOANC_List.Flag = 1;
                          Public_Inserted_Into_ANC_List = true;
                      }
                      else
                      {
                          objDOANC_List.Flag = 2;
                      }
                      objDOANC_List.ID = Public_ID;
                      objDOANC_List.OPDID = Public_OPDID;                     
                      objDOANC_List.Investigations_Hb =  txtHB.Text;
                      objDOANC_List.Investigations_TLC =  txtTLC.Text;
                      objDOANC_List.Investigations_LC_N =  txtLC_N.Text;
                      objDOANC_List.Investigations_LC_B =  txtLC_B.Text;
                      objDOANC_List.Investigations_LC_L =  txtLC_L.Text;
                      objDOANC_List.Investigations_LC_F =  txtLC_F.Text;
                      objDOANC_List.Investigations_PBS =  txtPBS.Text;
                      objDOANC_List.Investigations_Blood_Group_Rh = txtBloodGroup.Text;
                      objDOANC_List.Investigations_VDRL =  txtVDRL.Text;
                      objDOANC_List.Investigations_HIV =  txtHIV.Text;
                      objDOANC_List.Investigations_HbsAg =  txtHBS.Text;
                      objDOANC_List.Investigations_BSL =  txtBSL.Text;
                      objDOANC_List.Investigations_Urine_Albumin =  txtUrine_Albumin.Text;
                      objDOANC_List.Investigations_Urine_Sugar =  txtUrine_Sugar.Text;
                      objDOANC_List.Investigations_Urine_Microscopy =  txtUrine_Microscopy.Text;
                      objDOANC_List.Amenorrhea = txtAmenorrhea.Text;
                      objDOANC_List.C_o = txtCO.Text;
                      objDOANC_List.M_H = txtMH.Text;
                      objDOANC_List.LMP = dtpLMP.Value;
                      objDOANC_List.EDD = dtpEDD.Value;
                      objDOANC_List.O_H = txtOH.Text;
                      objDOANC_List.SpecialRemarks = txtSpecialRemarks.Text;
                      objDALANC_List.Load(objDOANC_List);
                      #endregion
                      #region For ANC_Visit_Detail
                      objDOANC_Visit_Details = new DOSpecalistHospitalSystem.DOANC_Visit_Details();
                      objDALANC_Visit_Details = new DALSpecalistHospitalSystem.DALANC_Visit_Details();
                      if (Public_Inserted_Into_ANC_Visit_Details == false)
                      {
                          Public_ID = objDALANC_Visit_Details.GetMaxCount();
                          objDOANC_Visit_Details.Flag = 1;
                          Public_Inserted_Into_ANC_Visit_Details = true;
                      }
                      else
                      {
                          objDOANC_Visit_Details.Flag = 2;
                      }
                      objDOANC_Visit_Details.ID = Public_ID;
                      objDOANC_Visit_Details.OPDID = Public_OPDID;
                      objDOANC_Visit_Details.Date = dtpAddedOn.Value;
                      objDOANC_Visit_Details.GA = txtGA.Text;
                      objDOANC_Visit_Details.BP = txtBP.Text;
                      objDOANC_Visit_Details.Wt = txtWt.Text;
                      objDOANC_Visit_Details.Oedema = txtOedema.Text;
                      objDOANC_Visit_Details.Utrine_Ht_F_H_S = txtUtrine.Text;
                      objDOANC_Visit_Details.PV = txtPV.Text;
                      objDOANC_Visit_Details.USG = txtUSG.Text;
                      objDOANC_Visit_Details.Adv_Rx = txtAdvRx.Text;
                      objDOANC_Visit_Details.FU = txtFU.Text;
                      #endregion
                        
                      
                  }
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            //#region for update table PatientIPD_Discharge

            //objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
            //objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
            //objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
            //objDOPatientIPD_Discharge.Flag = 5;
            //DataTable dtPatientIPD_Discharge = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];

            //objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
            //objDOPatientIPD_Discharge.ID = Convert.ToInt32(dtPatientIPD_Discharge.Rows[0]["ID"]);
            //objDOPatientIPD_Discharge.Diagnosis = dtPatientIPD_Discharge.Rows[0]["Diagnosis"].ToString();
            //objDOPatientIPD_Discharge.ChiefComplaints = Convert.ToString(dtPatientIPD_Discharge.Rows[0]["ChiefComplaints"]);
            //objDOPatientIPD_Discharge.PastHistory = Convert.ToString(dtPatientIPD_Discharge.Rows[0]["PastHistory"]);
            //objDOPatientIPD_Discharge.PersonalHistory = dtPatientIPD_Discharge.Rows[0]["PersonalHistory"].ToString();
            //objDOPatientIPD_Discharge.FamilyHistory = dtPatientIPD_Discharge.Rows[0]["FamilyHistory"].ToString();
            //objDOPatientIPD_Discharge.DrugHistory = dtPatientIPD_Discharge.Rows[0]["DrugHistory"].ToString();
            //objDOPatientIPD_Discharge.ExaminationOnAdmission = dtPatientIPD_Discharge.Rows[0]["ExaminationOnAdmission"].ToString();
            //objDOPatientIPD_Discharge.CourseInHospital = dtPatientIPD_Discharge.Rows[0]["CourseInHospital"].ToString();
            //objDOPatientIPD_Discharge.SpecialEvents_Procedures_Done = dtPatientIPD_Discharge.Rows[0]["SpecialEvents_Procedures_Done"].ToString();
            //objDOPatientIPD_Discharge.ConditionOnDischarge = dtPatientIPD_Discharge.Rows[0]["ConditionOnDischarge"].ToString();



            //objDOPatientIPD_Discharge.TreatmentGiven = Convert.ToString(dtPatientIPD_Discharge.Rows[0]["TreatmentGiven"]);
            //objDOPatientIPD_Discharge.TreatmentOnDischarge = dtPatientIPD_Discharge.Rows[0]["TreatmentOnDischarge"].ToString();
            //objDOPatientIPD_Discharge.F_U = dtPatientIPD_Discharge.Rows[0]["F_U"].ToString();



            //objDOPatientIPD_Discharge.ConsultantID = Convert.ToInt32(dtPatientIPD_Discharge.Rows[0]["ConsultantID"]);
            //objDOPatientIPD_Discharge.Flag = 2;
            //objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge);
            //#endregion
            ////2 for Login to server
            //IPD.IPDReports.rptDischargeSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptDischargeSummary();
            //TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            //TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            //ConnectionInfo crConnectionInfo = new ConnectionInfo();
            //Tables CrTables;

            ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
            ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            ////crConnectionInfo.UserID = "SSH1";
            ////crConnectionInfo.Password = "SSH1";

            ////crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
            ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            ////crConnectionInfo.UserID = "SSH2";
            ////crConnectionInfo.Password = "SSH2";

            ////crConnectionInfo.IntegratedSecurity = true;
            ////crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
            //crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
            //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
            //crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

            //CrTables = cryRpt.Database.Tables;
            //foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
            //{
            //    crtableLogoninfo = CrTable.LogOnInfo;
            //    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
            //    CrTable.ApplyLogOnInfo(crtableLogoninfo);
            //}

            ////report condition & parameters

            //cryRpt.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
            //cryRpt.SetParameterValue("ConsultantName", dataGridView1.Rows[0].Cells["ConsultantName"].Value.ToString());
            //IPD.IPDReports.ReportViewerForm objDis = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            //objDis.crystalReportViewer1.ReportSource = cryRpt;
            //objDis.Refresh();
            //objDis.Show();
            //#region export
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
            //#endregion
            
            
        }

      

    }
}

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
    public partial class frmFillANCInfoAndInvestigations : Form
    {
        #region //declaring objects
        DOSpecalistHospitalSystem.DOANC_List objDOANC_List;
        DALSpecalistHospitalSystem.DALANC_List objDALANC_List;

        DOSpecalistHospitalSystem.DOANC_Visit_Details objDOANC_Visit_Details;
        DALSpecalistHospitalSystem.DALANC_Visit_Details objDALANC_Visit_Details;
        #endregion

        #region //decleration of variables
        private int Public_ID;
        private int Public_OPDID;
        private string Public_msg;
        private bool Public_Inserted_Into_ANC_List;
        #endregion

        public frmFillANCInfoAndInvestigations(int OPDID, string msg)
        {
            try
            {
                InitializeComponent();

                Public_OPDID = OPDID;
                Public_msg=msg;
                Public_Inserted_Into_ANC_List = false;
                if (msg == "UPDATE")//fill old data
                {                      
                   
                        objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                        objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                        objDOANC_List.OPDID = Public_OPDID;
                        objDOANC_List.Flag = 6;
                        DataTable dtANC_List= objDALANC_List.Load(objDOANC_List).Tables[0];
                        Public_ID = Convert.ToInt32(dtANC_List.Rows[0]["ID"]);
                        #region fill Info Tab Data...
                            txtAmenorrhea.Text = Convert.ToString(dtANC_List.Rows[0]["Amenorrhea"]);
                            txtCO.Text = Convert.ToString(dtANC_List.Rows[0]["C/o."]);
                            txtMH.Text = Convert.ToString(dtANC_List.Rows[0]["M/H"]);
                            dtpLMP.Value = Convert.ToDateTime(dtANC_List.Rows[0]["LMP"]);
                            dtpEDD.Value = Convert.ToDateTime(dtANC_List.Rows[0]["EDD"]);
                            txtOH.Text = Convert.ToString(dtANC_List.Rows[0]["O/H"]);
                            txtSpecialRemarks.Text = Convert.ToString(dtANC_List.Rows[0]["SpecialRemarks"]);
                            #endregion

                        #region fill Investigation Tab Data...
                            txtHB.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_Hb%"]);
                            txtTLC.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_TLC"]);

                            txtLC_N.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_LC_N"]);
                            txtLC_B.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_LC_B"]);
                            txtLC_L.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_LC_L"]);
                            txtLC_F.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_LC_F"]);

                            txtPBS.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_PBS"]);
                            txtBloodGroup.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_Blood Group & Rh"]);
                            txtVDRL.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_VDRL"]);
                            txtHIV.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_HIV"]);
                            txtHBS.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_HbsAg"]);
                            txtBSL.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_BSL"]);
                            txtUrine_Albumin.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_Urine_Albumin"]);
                            txtUrine_Sugar.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_Urine_Sugar"]);
                            txtUrine_Microscopy.Text = Convert.ToString(dtANC_List.Rows[0]["Investigations_Urine_Microscopy"]);
                            #endregion                      
                }
                else
                {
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

                      if (Public_Inserted_Into_ANC_List==false && Public_msg == "INSERT")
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
                      objDOANC_List.Investigations_Urine_Albumin = txtUrine_Albumin.Text;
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
                      MessageBox.Show("Record Saved!!!");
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

         
            //2 for Login to server
            Reports.rptANCInfoAndInvestigations cryRpt = new Reports.rptANCInfoAndInvestigations();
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

            cryRpt.SetParameterValue("OPDID", Public_OPDID);
            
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

        private void dtpLMP_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime dt = dtpLMP.Value;
                dt = dt.AddMonths(9);
                dt = dt.AddDays(14);
                dtpEDD.Value = dt;
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

      

    }
}

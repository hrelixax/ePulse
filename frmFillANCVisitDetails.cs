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
    public partial class frmFillANCVisitDetails : Form
    {
        #region //declaring objects
      
        DOSpecalistHospitalSystem.DOANC_Visit_Details objDOANC_Visit_Details;
        DALSpecalistHospitalSystem.DALANC_Visit_Details objDALANC_Visit_Details;
        #endregion

        #region //decleration of variables
        private int Public_ID;
        private int Public_OPDID;
        private bool Public_Inserted_Into_ANC_Visit_Details;
        private string Public_msg;
        
        #endregion

        public frmFillANCVisitDetails(int ID_Or_OPDID, string msg)
        {
            try
            {
                InitializeComponent();

                Public_msg = msg;
                

                if (msg == "UPDATE")//fill old data
                {                   
                        Public_ID=ID_Or_OPDID;
                        #region fill ANC Visit Details Tab Data...
                        objDOANC_Visit_Details = new DOSpecalistHospitalSystem.DOANC_Visit_Details();
                        objDALANC_Visit_Details = new DALSpecalistHospitalSystem.DALANC_Visit_Details();
                        objDOANC_Visit_Details.ID = Public_ID;
                        objDOANC_Visit_Details.Flag = 4;
                        DataTable dtVisit_Details = objDALANC_Visit_Details.Load(objDOANC_Visit_Details).Tables[0];
                        Public_OPDID = Convert.ToInt32(dtVisit_Details.Rows[0]["OPDID"]);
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
                        Enable_Disable_All_Fields(false);
             
                }
                else
                {
                        Public_OPDID = ID_Or_OPDID;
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

                    
                      #region For ANC_Visit_Detail
                      objDOANC_Visit_Details = new DOSpecalistHospitalSystem.DOANC_Visit_Details();
                      objDALANC_Visit_Details = new DALSpecalistHospitalSystem.DALANC_Visit_Details();
                      if (Public_Inserted_Into_ANC_Visit_Details==false && Public_msg == "INSERT")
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
                      objDALANC_Visit_Details.Load(objDOANC_Visit_Details);
                      #endregion
                      MessageBox.Show("Record Saved!!!");
                      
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
            Reports.rptANCVisitDetails cryRpt = new Reports.rptANCVisitDetails();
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
            //IPD.IPDReports.ReportViewerForm objDis = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            frmrptLABSummary objDis = new frmrptLABSummary();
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

      

    }
}

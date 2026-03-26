using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Configuration;
namespace SpecalistHospitalSystem
{
    public partial class frmPrint_Reprot : Form
    {

        #region declare all obj
        DOSpecalistHospitalSystem.DOMaster_Call_Entry objDOMaster_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Call_Entry objDALMaster_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Medical_Camp objDOMaster_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Medical_Camp objDALMaster_Medical_Camp;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOMaster_Type_Of_Call_For_Call_Entry objDOMaster_Type_Of_Call_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Type_Of_Call_For_Call_Entry objDALMaster_Type_Of_Call_For_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Purpose_Of_Call_For_Call_Entry objDOMaster_Purpose_Of_Call_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Purpose_Of_Call_For_Call_Entry objDALMaster_Purpose_Of_Call_For_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Call_Status_For_Call_Entry objDOMaster_Call_Status_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Call_Status_For_Call_Entry objDALMaster_Call_Status_For_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp objDOMaster_Camp_Components_For_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp objDALMaster_Camp_Components_For_Medical_Camp;
        #endregion
        public int ID;
        public int selectedby;
        public string Public_Camp_Components="";
        public frmPrint_Reprot(string s)
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
                dtpFromDateCallEntry.Value = System.DateTime.Now;
                dtpToDateCallEntry.Value = System.DateTime.Now;

                #region Cmb_Search_Doctor
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                objDOMaster_ReferredDoc.Flag = 4;
                DataTable dt = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];
                cmbSearch_Doctor.DataSource = dt;
                cmbSearch_Doctor.DisplayMember = "Name";
                cmbSearch_Doctor.ValueMember = "RefDocId";
                #endregion
                
                lblHeading.Text = s;  //this is for, which form should be display
                if (lblHeading.Text == "Call Entry")
                {
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    txtLocation.Visible = false;
                    lblSearchCriteriaForMedicalCamp.Visible = false;
                    btnSearchForMedicalCamp.Visible = false;
                    btnRefreshForMedicalCamp.Visible = false;
                    cmbSearchByForMedicalCamp.Visible = false;                    
                }
                else
                {
                    dtpFromDateCallEntry.Visible = false;
                    cmbSearchBy.Visible = false;
                    cmbSearch_Doctor.Visible = false;
                    lblSearch.Visible = false;
                    lblToCallEntry.Visible = false;
                    dtpFromDateCallEntry.Visible = false;
                    btnRefresh.Visible = false;
                    btnSearch.Visible = false;
                    lblTo.Visible = false;
                    txtLocation.Visible = false;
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
                objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
                objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();

                if (selectedby == 0)//by doctor
                {
                    objDOMaster_Call_Entry.Doctor_ID = Convert.ToInt32(cmbSearch_Doctor.SelectedValue);
                    objDOMaster_Call_Entry.Flag = 6;
                }
                else            //by date
                {

                    objDOMaster_Call_Entry.Call_Date = dtpFromDateCallEntry.Value;
                    objDOMaster_Call_Entry.Follow_Up_Date = dtpToDateCallEntry.Value;
                    objDOMaster_Call_Entry.Flag = 7;
                }
                DataTable dt = objDALMaster_Call_Entry.Load(objDOMaster_Call_Entry).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
         
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if (selectedby == 0)//by name
            {
                cmbSearch_Doctor.Visible = true;
                lblToCallEntry.Visible = false;
                dtpFromDateCallEntry.Visible = false;
                dtpToDateCallEntry.Visible = false;
            }
            else
            {
                cmbSearch_Doctor.Visible = false;
                lblToCallEntry.Visible = true;
                dtpFromDateCallEntry.Visible = true;
                dtpToDateCallEntry.Visible = true;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if(dataGridView1.Rows.Count<1)
                {
                    MessageBox.Show("No Data For Printing...");
                }
                else
                {
                
                frmrptIPDSummary o = new frmrptIPDSummary();

                //-----------------
                //2 for Login to server
               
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


                //-----------------
             
              
                #region Master_Call_Entry
                if (lblHeading.Text == "Call Entry")
                {
                   
                    PRO.rptMaster_Call_Entry cryRpt = new PRO.rptMaster_Call_Entry();
                    CrTables = cryRpt.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }
                   
                   
                    if (selectedby == 0)//search by doctor
                    {
                        cryRpt.SetParameterValue("Flag", 0);
                        cryRpt.SetParameterValue("Ref_Doc_Id", Convert.ToInt32(cmbSearch_Doctor.SelectedValue));
                        cryRpt.SetParameterValue("FromDate", System.DateTime.Now);
                        cryRpt.SetParameterValue("ToDate", System.DateTime.Now);
                    }
                    else //search by date
                    {
                        cryRpt.SetParameterValue("Flag", 1);
                        cryRpt.SetParameterValue("Ref_Doc_Id", 1);
                        cryRpt.SetParameterValue("FromDate", dtpFromDateCallEntry.Value);
                        cryRpt.SetParameterValue("ToDate", dtpToDateCallEntry.Value);
                    }
                   
                    o.crystalReportViewer1.ReportSource = cryRpt;
                }
                #endregion
                else
                #region Master_Medical_Camp
                {
                   
                    PRO.rptMaster_Medical_Camp cryRpt1 = new PRO.rptMaster_Medical_Camp();
                    CrTables = cryRpt1.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }
                   
                    if (selectedby == 0)//search by date
                    {
                        cryRpt1.SetParameterValue("@Flag", 8);
                        cryRpt1.SetParameterValue("@Date", dtpFromDate.Value);
                        cryRpt1.SetParameterValue("@Camp_Components", dtpToDate.Value.ToString());

                        cryRpt1.SetParameterValue("@Location_Of_Camp", "");
                    }
                    else //search by location
                    {
                        cryRpt1.SetParameterValue("@Flag", 9);     
                        cryRpt1.SetParameterValue("@Date",DateTime.Now);
                        cryRpt1.SetParameterValue("@Location_Of_Camp", txtLocation.Text);

                        cryRpt1.SetParameterValue("@Camp_Components", "");
                    }
                      cryRpt1.SetParameterValue("@ID", 0);
                      cryRpt1.SetParameterValue("@Type_Of_Call", 0);
                      cryRpt1.SetParameterValue("@Details_Of_Camp", "");                        
                      cryRpt1.SetParameterValue("@Attendance", 0);  
                      cryRpt1.SetParameterValue("@Overall_Response", 0);    
                      cryRpt1.SetParameterValue("@Remarks", "");
                    
                    cryRpt1.SetParameterValue("Camp_Components_Str", Public_Camp_Components);
                    o.crystalReportViewer1.ReportSource = cryRpt1;
                  
                    //cryRpt1.SetParameterValue("Camp_Components", Public_Camp_Components);
                    o.crystalReportViewer1.ReportSource = cryRpt1;
                }
                #endregion
                o.Show();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnSearchForMedicalCamp_Click(object sender, EventArgs e)
        {
            objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
            objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();

            if (cmbSearchByForMedicalCamp.Text == "By Camp Date")
            {

                objDOMaster_Medical_Camp.Date = dtpFromDate.Value;
                objDOMaster_Medical_Camp.Camp_Components = dtpToDate.Value.ToString();//used as ToDate
                objDOMaster_Medical_Camp.Flag = 8;

                DataTable dtM = objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                if (dtM.Rows.Count > 0)
                {
                    //assign data with Camp_Components Name
                    objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
                    objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();
                    objDOMaster_Medical_Camp.Date = dtpFromDate.Value;
                    objDOMaster_Medical_Camp.Camp_Components = dtpToDate.Value.ToString();//used as ToDate
                    objDOMaster_Medical_Camp.Flag = 8;
                    DataTable dtForDGV = objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                    #region Getting Camp Components Names
                    string Camp_Components;
                    Camp_Components = dtM.Rows[0]["Camp_Components"].ToString();
                    Public_Camp_Components = "";
                    foreach (string i in Camp_Components.Split(','))
                    {
                        objDOMaster_Camp_Components_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp();
                        objDALMaster_Camp_Components_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp();
                        objDOMaster_Camp_Components_For_Medical_Camp.ID = Convert.ToInt32(i);
                        objDOMaster_Camp_Components_For_Medical_Camp.Flag = 4;
                        DataTable dtFor_CC_Name = objDALMaster_Camp_Components_For_Medical_Camp.Load(objDOMaster_Camp_Components_For_Medical_Camp).Tables[0];
                        Public_Camp_Components = Public_Camp_Components + dtFor_CC_Name.Rows[0]["Name"].ToString() + ",";
                    }
                    #endregion
                    Public_Camp_Components = Public_Camp_Components.Substring(0, Public_Camp_Components.Length - 1);
                    //add Camp_cmponents Names here in dtForDGV
                    dtForDGV.Columns.Add("Camp Components");
                    dtForDGV.Rows[0]["Camp Components"] = Public_Camp_Components;

                    //arrange columns
                    dataGridView1.DataSource = dtForDGV;
                    dtForDGV.Columns["Camp Components"].SetOrdinal(3);
                    dataGridView1.Columns["Type_Of_Call"].Visible = false;
                    dataGridView1.Columns["Camp_Components"].Visible = false;
                    dataGridView1.Columns["Overall_Response"].Visible = false;


                }
                else
                {
                    btnRefresh_Click(sender, e);
                    MessageBox.Show("Record Is Not Present!!!");
                }
            }
            else//By Camp Location
            {                
                objDOMaster_Medical_Camp.Location_Of_Camp = txtLocation.Text;
                objDOMaster_Medical_Camp.Flag = 9;

                DataTable dtM = objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                if (dtM.Rows.Count > 0)
                {
                    //assign data with Camp_Components Name
                    objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
                    objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();
                    objDOMaster_Medical_Camp.Location_Of_Camp = txtLocation.Text;
                    objDOMaster_Medical_Camp.Flag = 9;
                    DataTable dtForDGV = objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                    #region Getting Camp Components Names
                    string Camp_Components;
                    Camp_Components = dtM.Rows[0]["Camp_Components"].ToString();
                    Public_Camp_Components = "";
                    foreach (string i in Camp_Components.Split(','))
                    {
                        objDOMaster_Camp_Components_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp();
                        objDALMaster_Camp_Components_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp();
                        objDOMaster_Camp_Components_For_Medical_Camp.ID = Convert.ToInt32(i);
                        objDOMaster_Camp_Components_For_Medical_Camp.Flag = 4;
                        DataTable dtFor_CC_Name = objDALMaster_Camp_Components_For_Medical_Camp.Load(objDOMaster_Camp_Components_For_Medical_Camp).Tables[0];
                        Public_Camp_Components = Public_Camp_Components + dtFor_CC_Name.Rows[0]["Name"].ToString() + ",";
                    }
                    #endregion
                    Public_Camp_Components = Public_Camp_Components.Substring(0, Public_Camp_Components.Length - 1);
                    //add Camp_cmponents Names here in dtForDGV
                    dtForDGV.Columns.Add("Camp Components");
                    dtForDGV.Rows[0]["Camp Components"] = Public_Camp_Components;

                    //arrange columns
                    dataGridView1.DataSource = dtForDGV;
                    dtForDGV.Columns["Camp Components"].SetOrdinal(3);
                    dataGridView1.Columns["Type_Of_Call"].Visible = false;
                    dataGridView1.Columns["Camp_Components"].Visible = false;
                    dataGridView1.Columns["Overall_Response"].Visible = false;

                }
                else
                {
                    btnRefresh_Click(sender, e);
                    MessageBox.Show("Record Is Not Present!!!");
                }
            }
        }

        private void btnRefreshForMedicalCamp_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
        }

        private void cmbSearchByForMedicalCamp_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedby = Convert.ToInt32(cmbSearchByForMedicalCamp.SelectedIndex);
                if (cmbSearchByForMedicalCamp.Text == "By Camp Date")
                {
                    txtLocation.Visible = false;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;
                    lblTo.Visible = true;
                }
                else//By Camp Location
                {
                    txtLocation.Visible = true;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    lblTo.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

      
     
    }
}

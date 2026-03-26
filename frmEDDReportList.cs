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
    public partial class frmEDDReportList : Form
    {
        DOSpecalistHospitalSystem.DOANC_List objDOANC_List;
        DALSpecalistHospitalSystem.DALANC_List objDALANC_List;                      
      
        public int selectedby;
        public int Public_Flag_For_SP;
        public DataTable dt1;

        public frmEDDReportList()
        {
            try
            {
                InitializeComponent();               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }     

        private void btnSearch_Click(object sender, EventArgs e)
        {           
            try
            {
                objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();

              
                if (cmbSearchBy.Text == "Select Here")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Patient Name
                    {
                        objDOANC_List.Amenorrhea = cmbCriteria.Text;//here @Amenorrhea is used as Patient	
                        objDOANC_List.Flag = 11;
                        if (Convert.ToInt32(cmbCriteria.SelectedValue) == 0)
                        {
                            MessageBox.Show("Please Select Name.");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            dt1 = objDALANC_List.Load(objDOANC_List).Tables[0];
                            if (dt1.Rows.Count != 0)
                            {
                                dataGridView1.DataSource = dt1;
                                ////for hiding PatientOPDId
                                //dataGridView1.Columns["PatientOPDId"].Visible = false;
                                ////for hiding PatientId
                                //dataGridView1.Columns["PatientId"].Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");
                                dataGridView1.DataSource = null;
                            }
                        }
                    }
                    else if (selectedby == 1)//By Referred Doctor Name
                    {
                        if (Convert.ToInt32(cmbCriteria.SelectedValue) == 0)
                        {
                            MessageBox.Show("Please Select Name.");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            objDOANC_List.Amenorrhea = cmbCriteria.Text;//here @Amenorrhea is used as RefDocName
                            objDOANC_List.Flag = 12;
                            dt1 = objDALANC_List.Load(objDOANC_List).Tables[0];
                            if (dt1.Rows.Count != 0)
                            {
                                dataGridView1.DataSource = dt1;
                                ////for hiding PatientId
                                //dataGridView1.Columns["PatientId"].Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");
                                dataGridView1.DataSource = null;
                            }
                        }
                    }
                    else if (selectedby == 2)//By Between EDD Dates
                    {
                       
                        
                        objDOANC_List.LMP =  dtpFromDate.Value;//here LMP is used as From_Date
                        objDOANC_List.EDD = dtpToDate.Value;//here EDD is used as To_Date
                        objDOANC_List.Flag = 10;
                        dt1 = objDALANC_List.Load(objDOANC_List).Tables[0];
                        if (dt1.Rows.Count != 0)
                        {
                            dataGridView1.DataSource = dt1;
                            ////for hiding PatientId
                            //dataGridView1.Columns["PatientId"].Visible = false;
                            //dataGridView1.Columns["PatientOPDId"].Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("Record Is Not Present!!!");
                            dataGridView1.DataSource = null;
                        }
                    }
                }        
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
                frmrptIPDSummary o = new frmrptIPDSummary();
                
                //-----------------
                //2 for Login to server
                Reports.rptEDDReport cryRpt = new Reports.rptEDDReport();
                //Reports.rptLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.Reports.rptLabPaymentReceipt();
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

                CrTables = cryRpt.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }
                //-----------------
                               //cryRpt.SetDataSource(dt1);
                cryRpt.SetParameterValue("@ID", 0);
                cryRpt.SetParameterValue("@OPDID",0);
                cryRpt.SetParameterValue("@Investigations_Hb", 0);
                cryRpt.SetParameterValue("@Investigations_TLC", 0);
                cryRpt.SetParameterValue("@Investigations_LC_N", 0);
                cryRpt.SetParameterValue("@Investigations_LC_B", 0);

                cryRpt.SetParameterValue("@Investigations_LC_L", 0);
                cryRpt.SetParameterValue("@Investigations_LC_F", 0);
                cryRpt.SetParameterValue("@Investigations_PBS", 0);
                cryRpt.SetParameterValue("@Investigations_Blood_Group_Rh","");
                cryRpt.SetParameterValue("@Investigations_VDRL", 0);
                cryRpt.SetParameterValue("@Investigations_HIV", 0);

                cryRpt.SetParameterValue("@Investigations_HbsAg", 0);
                cryRpt.SetParameterValue("@Investigations_BSL", 0);
                cryRpt.SetParameterValue("@Investigations_Urine_Albumin",0);
                cryRpt.SetParameterValue("@Investigations_Urine_Sugar",0);
                cryRpt.SetParameterValue("@Investigations_Urine_Microscopy",0);
                cryRpt.SetParameterValue("@Amenorrhea", cmbCriteria.Text);

                cryRpt.SetParameterValue("@C_o", "");
                cryRpt.SetParameterValue("@M_H", "");
                cryRpt.SetParameterValue("@LMP", dtpFromDate.Value);
                cryRpt.SetParameterValue("@EDD", dtpToDate.Value.ToString());
                cryRpt.SetParameterValue("@O_H", "");
                cryRpt.SetParameterValue("@SpecialRemarks", "");
                
                cryRpt.SetParameterValue("@Flag", Public_Flag_For_SP);

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            cmbSearchBy.Text = "Select Criteria Here";
            cmbCriteria.Text = "";
            lblTo.Visible = false;
            dtpFromDate.Visible = false;
            dtpToDate.Visible = false;
            cmbCriteria.Visible = true;

        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();

               

                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                if (selectedby == 0)//By Patient Name
                {
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    cmbCriteria.Visible = true;
                    //filling combo                    
                    objDOANC_List.Flag = 9;
                    Public_Flag_For_SP = 11;
                    DataTable dtPatientName = objDALANC_List.Load(objDOANC_List).Tables[0];
                    //-------------------------
                    //adding SELECT

                    DataRow drr;
                    drr = dtPatientName.NewRow();
                    drr["PatientOPDId"] = "0";
                    drr["PatientName"] = "Select Name";
                    dtPatientName.Rows.Add(drr);
                    dtPatientName.DefaultView.Sort = "PatientOPDId asc";

                    //-------------------------
                    cmbCriteria.DataSource = dtPatientName;
                    cmbCriteria.DisplayMember = "PatientName";
                    cmbCriteria.ValueMember = "PatientOPDId";
                }
                else if (selectedby == 1)//By Referred Doctor Name
                {
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    cmbCriteria.Visible = true;
                    //filling combo
                    
                    objDOANC_List.Flag = 9;
                    Public_Flag_For_SP = 12;
                    DataTable dtRefDocName = objDALANC_List.Load(objDOANC_List).Tables[0];
                    //-------------------------
                    //adding SELECT

                    DataRow drr;
                    drr = dtRefDocName.NewRow();
                    drr["PatientOPDId"] = "0";
                    drr["RefDocName"] = "Select Name";
                    dtRefDocName.Rows.Add(drr);
                    dtRefDocName.DefaultView.Sort = "PatientOPDId asc";
                    
                    //-------------------------
                    cmbCriteria.DataSource = dtRefDocName;
                    cmbCriteria.DisplayMember = "RefDocName";
                    cmbCriteria.ValueMember = "PatientOPDId";
                }
                else if (selectedby == 2)//By Between EDD Dates
                {
                    Public_Flag_For_SP = 10;
                    lblTo.Visible = true;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;
                    cmbCriteria.Visible = false;
                }
                
                   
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

       

        private void frmEDDReportList_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }        

      

     

         
    
    }
}

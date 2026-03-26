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
    public partial class frmLeave_Approved_Summary : Form
    {

        DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT objDOEMPLOYEE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT objDALEMPLOYEE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOMASTER_DEPT objDOMASTER_DEPT;
        DALSpecalistHospitalSystem.DALMASTER_DEPT objDALMASTER_DEPT;

        DOSpecalistHospitalSystem.DOMASTER_GRADE objDOMASTER_GRADE;
        DALSpecalistHospitalSystem.DALMASTER_GRADE objDALMASTER_GRADE;

        DOSpecalistHospitalSystem.DOMaster_Role objDOMaster_Role;
        DALSpecalistHospitalSystem.DALMaster_Role objDALMaster_Role;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOLEAVE_APPLICATION objDOLEAVE_APPLICATION;
        DALSpecalistHospitalSystem.DALLEAVE_APPLICATION objDALLEAVE_APPLICATION;


        private int IsLoaded = 0;
        private int Public_EmpID;
        private int  Public_Flag_For_rpt;
        private String Public_Heading_For_Report="";

        public frmLeave_Approved_Summary(int Emp_ID,int Flag)
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
                Public_EmpID = Emp_ID;
                IsLoaded = 1;
                

                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();    
                if(Flag==1)//selecting all where Status='Approved'&&Confirm=1
                {
                    objDOLEAVE_APPLICATION.Flag = 14;
                    Public_Flag_For_rpt = 14;

                    //Fun_Enable_Disable_Search_Criteria(true);
                }
                else //Flag==0
                {
                    objDOLEAVE_APPLICATION.EmpID =Public_EmpID ;
                    objDOLEAVE_APPLICATION.Flag =15 ;
                    Public_Flag_For_rpt = 15;

                    //Fun_Enable_Disable_Search_Criteria(true);
                }

                DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    dataGridView1.Columns["SrNo"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Fun_Enable_Disable_Search_Criteria(bool Status)
        {
            lblSearch.Visible = Status;
            lblFrom.Visible = Status;
            lblTo.Visible = Status;
            cmbSearchBy.Visible = Status;
            txtSearch.Visible = Status;
            dtpFromDate.Visible = Status;
            dtpToDate.Visible = Status;
            btnSearch.Visible = Status;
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
            try
            {
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();

                if (cmbSearchBy.SelectedIndex == 0)//search between dates
                {                   
                    objDOLEAVE_APPLICATION.DurationFrom = dtpFromDate.Value;
                    objDOLEAVE_APPLICATION.DurationTo = dtpToDate.Value;
                    objDOLEAVE_APPLICATION.Flag = 16;
                    Public_Flag_For_rpt = 16;
                    Public_Heading_For_Report = "From  " + dtpFromDate.Value + " To " + dtpToDate.Value;

                    DataTable dtListBetweenDates = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    if (dtListBetweenDates.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtListBetweenDates;
                        dataGridView1.Columns["SrNo"].Visible = false;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("Record Not Present...");                        
                    }
                }
                else //search by emp names
                {
                    objDOLEAVE_APPLICATION.TypeOfLeave = txtSearch.Text;//used as Emp Name in SP
                    objDOLEAVE_APPLICATION.Flag = 17;
                    Public_Flag_For_rpt = 17;
                    Public_Heading_For_Report="For Employee : ";

                    DataTable dtListByEmpName = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    if (dtListByEmpName.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtListByEmpName;
                        dataGridView1.Columns["SrNo"].Visible = false;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("Record Not Present...");                       
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsLoaded == 1)
            {                
                if (cmbSearchBy.SelectedIndex == 0)//search between dates
                {
                    txtSearch.Visible = false;
                    lblFrom.Visible = true;
                    lblTo.Visible = true;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;
                }
                else //search by emp names
                {
                    txtSearch.Visible = true;
                    lblFrom.Visible = false;
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                }
            }
        }

     

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

      
        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                HR.rptLeave_Approved_Summary cryRpt = new HR.rptLeave_Approved_Summary();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;
                ////MY-PC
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
             
                
                //parameters...   
                //pass only 5 main parameters [Public_EmpID, txtSearch.Text, dtpFromDate.Value, dtpToDate.Value, Public_Flag_For_rpt]

                  cryRpt.SetParameterValue("@ID", 0);
                  cryRpt.SetParameterValue("@EmpID", Public_EmpID);
                  cryRpt.SetParameterValue("@TypeOfLeave", txtSearch.Text);
                  cryRpt.SetParameterValue("@NoOfDays", 0);
                  cryRpt.SetParameterValue("@DurationFrom", dtpFromDate.Value);
                  cryRpt.SetParameterValue("@DurationTo", dtpToDate.Value);
                  cryRpt.SetParameterValue("@Reason", "");
                  cryRpt.SetParameterValue("@ArrangementForRelief", 0);
                  cryRpt.SetParameterValue("@ApprovingAuthority", 0);
                  cryRpt.SetParameterValue("@Status", "");
                  cryRpt.SetParameterValue("@UpdatedDate", DateTime.Now);
                  cryRpt.SetParameterValue("@Remaining_CL", 0);
                  cryRpt.SetParameterValue("@Remaining_PL", 0);
                  cryRpt.SetParameterValue("@Confirm", 0);
                  cryRpt.SetParameterValue("@Flag", Public_Flag_For_rpt);
                  
                  cryRpt.SetParameterValue("Heading", Public_Heading_For_Report);
                  //cryRpt.SetParameterValue("Heading", "head1");

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
         
      

        
     
    }
}

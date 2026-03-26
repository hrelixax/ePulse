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
    
    public partial class frmMasterLogin : Form
    {

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        public int single;
        public int selectedby;
        public int update=0;
        public int EmpId_Public;
        public DataTable dtLogin;
        public BindingSource bs1;

        public frmMasterLogin()
        {            
                InitializeComponent();
                fun_refresh();
        }
        
        private void btnExit_Click(object sender, EventArgs e)
        {          
                this.Close();          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(CheckPassword(txtPassword.Text))
                {
                    objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                    objDALLogin = new DALSpecalistHospitalSystem.DALLogin();

                    objDOLogin.LoginID=Convert.ToInt32(dataGridView1.CurrentRow.Cells["LoginId"].Value);
                    objDOLogin.EmpId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmpId"].Value);
                    objDOLogin.username = txtUsername.Text;
                    objDOLogin.password = txtPassword.Text;
                    objDOLogin.LoginStatus = dataGridView1.CurrentRow.Cells["LoginStatus"].Value.ToString();
                    objDOLogin.Flag = 2;
                    objDALLogin.Load(objDOLogin);
                    fun_refresh();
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
        private bool CheckPassword(string Str)
        {
            try
            {
                if (Str.Length-1 >= 5)//checking length...
                {
                    //check int and char in str...
                    bool Flag_Num=false;
                    bool Flag_Char = false;
                    bool Flag_Final = false;
                    
                    foreach (var ch in Str)
                    {
                        //if ((Flag_Num) && (char.IsNumber(ch)))
                        //{ 
                        //    Flag_Num=true;
                        //}
                        //if((Flag_Char)&&(char.IsLetter(ch)))
                        //{
                        //    Flag_Char=true;
                        //}
                        //if (Flag_Num && Flag_Char)
                        //{                            
                        //    Flag_Final =true;
                        //    break;
                        //}


                        if (char.IsNumber(ch))
                        {
                            Flag_Num = true;
                        }
                        if ((char.IsLetter(ch)))
                        {
                            Flag_Char = true;
                        }
                        if (Flag_Num && Flag_Char)
                        {
                            Flag_Final = true;
                            break;
                        }
                    }

                    if (Flag_Final)
                        return true;
                    else if(!Flag_Num)
                    {
                        MessageBox.Show("Use at least 1 number in password.");
                        return false;
                    }
                    else //if(!Flag_Char)
                    {
                        MessageBox.Show("Use at least 1 character in password.");
                        return false;
                    }
                    
                }
                else
                {
                    MessageBox.Show("Password must be at least 5 character.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }
        private void fun_refresh()
        {
            objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
            objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
            objDOLogin.Flag = 5;
            dtLogin = objDALLogin.Load(objDOLogin).Tables[0];
            bs1 = new BindingSource();
            bs1.DataSource = dtLogin;

            
            ////
            dataGridView1.DataSource = dtLogin;
            

            dataGridView1.Columns["LoginId"].Visible = false;
            //dataGridView1.Columns["EmpId"].Visible = false;
        }

       
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
                DataTable dt;
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//by Employee Name
                    {
                        objDOLogin.username = txtSearch.Text;//here username is used as Empname
                        objDOLogin.Flag = 7;
                        dt = objDALLogin.Load(objDOLogin).Tables[0];
                        //dataGridView1.DataSource = dt;

                    }
                    else//by Employee Id
                    {
                        objDOLogin.EmpId = Convert.ToInt32(txtSearch.Text);
                        objDOLogin.Flag = 6;
                        dt = objDALLogin.Load(objDOLogin).Tables[0];
                        //dataGridView1.DataSource = dt;

                    }
                    if (dt.Rows.Count == 0)//if there is no record found
                    {
                        MessageBox.Show("Record Is Not Present!!!");
                        dataGridView1.DataSource = null;
                    }
                    else //if there are 1 or more than 1 records found
                    {
                        dataGridView1.DataSource = dt;
                        dtLogin = dt;

                        dataGridView1.CurrentRow.Selected = true;
                        dataGridView1.Columns["LoginId"].Visible = false;
                        dataGridView1.Columns["EmpId"].Visible = false;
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
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }
        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            fun_refresh();
            
        }

        private void frmMasterLogin_Load(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            txtEmpName.Text = dataGridView1.CurrentRow.Cells["EmpName"].Value.ToString();           
            txtUsername.Text = dataGridView1.CurrentRow.Cells["username"].Value.ToString();
            txtPassword.Text = dataGridView1.CurrentRow.Cells["password"].Value.ToString(); 

        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Login cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Login();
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
            //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            Reports.Master_Reports.frm_Report_Viewer_For_All_Masters obj = new SpecalistHospitalSystem.Reports.Master_Reports.frm_Report_Viewer_For_All_Masters();
            
            obj.crystalReportViewer1.ReportSource = cryRpt;
            obj.Refresh();
            obj.Show();

            //Printing directly.
            //cryRpt.PrintToPrinter(1, false, 1, 2);
        }

     
      
    }
}

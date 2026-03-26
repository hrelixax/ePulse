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
    
    public partial class frmMaster_Employee : Form
    {
        
        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOMASTER_DEPT objDOMASTER_DEPT;
        DALSpecalistHospitalSystem.DALMASTER_DEPT objDALMASTER_DEPT;

        DOSpecalistHospitalSystem.DOMASTER_GRADE objDOMASTER_GRADE;
        DALSpecalistHospitalSystem.DALMASTER_GRADE objDALMASTER_GRADE;

        public int single;
        public int selectedby;
        public int update=0;
        public int EmpId_Public;
        private int IsLoaded;
      
        public frmMaster_Employee()
        {            
                InitializeComponent();
                FillCombo();
        }
        public frmMaster_Employee(int EmpId,int flag)//for update
        {
            try
            {
                InitializeComponent();
                FillCombo();
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                EmpId_Public = EmpId;
                update = flag;
                objDOMaster_Employee.EmpId = EmpId;
                objDOMaster_Employee.Flag = 5;
                DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];

                txtFName.Text=dtMaster_Employee.Rows[0]["EmpFName"].ToString();
                txtMName.Text = dtMaster_Employee.Rows[0]["EmpMName"].ToString();
                txtLName.Text = dtMaster_Employee.Rows[0]["EmpLName"].ToString();
                if (dtMaster_Employee.Rows[0]["JoiningDate"]!=DBNull.Value)
                    dtpJoiningDate.Value =  Convert.ToDateTime(dtMaster_Employee.Rows[0]["JoiningDate"]);
             
                dtpDOB.Value = Convert.ToDateTime( dtMaster_Employee.Rows[0]["DOB"]);
             //  txtAge.Text = dtMaster_Employee.Rows[0]["Age"].ToString();
                cmbSex.Text = dtMaster_Employee.Rows[0]["Sex"].ToString();
                cmbMaritalStatus.Text = dtMaster_Employee.Rows[0]["MaritalStatus"].ToString();

                if (dtMaster_Employee.Rows[0]["DOMarriage"] != DBNull.Value)
                    dtpDOMarriage.Value = Convert.ToDateTime( dtMaster_Employee.Rows[0]["DOMarriage"]);
                
                txtCurrentAddress.Text = dtMaster_Employee.Rows[0]["CurrentAddress"].ToString();
                txtParmanentAddress.Text = dtMaster_Employee.Rows[0]["PermanentAddress"].ToString();
                txtMobile.Text = dtMaster_Employee.Rows[0]["Mobile"].ToString();
                txtPhone.Text = dtMaster_Employee.Rows[0]["Phone"].ToString();
                cmbDepartment.SelectedValue = Convert.ToInt32(dtMaster_Employee.Rows[0]["DeptID"]);
                cmbGrade.SelectedValue = Convert.ToInt32(dtMaster_Employee.Rows[0]["Grade"]);
                if (Convert.ToInt32(dtMaster_Employee.Rows[0]["IsActive"]) == 1)
                    chkIsActive.CheckState = CheckState.Checked;
                else
                    chkIsActive.CheckState = CheckState.Unchecked;

                btnUpload.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FillCombo()
        {
            //filling combos
            objDOMASTER_DEPT = new DOSpecalistHospitalSystem.DOMASTER_DEPT();
            objDALMASTER_DEPT = new DALSpecalistHospitalSystem.DALMASTER_DEPT();
            objDOMASTER_DEPT.Flag = 4;//selecting all
            DataTable dtMASTER_DEPT = objDALMASTER_DEPT.Load(objDOMASTER_DEPT).Tables[0];
            cmbDepartment.DataSource = dtMASTER_DEPT;
            cmbDepartment.DisplayMember = "DeptName";
            cmbDepartment.ValueMember = "ID";

            objDOMASTER_GRADE = new DOSpecalistHospitalSystem.DOMASTER_GRADE();
            objDALMASTER_GRADE = new DALSpecalistHospitalSystem.DALMASTER_GRADE();
            objDOMASTER_GRADE.Flag = 4;//selecting all
            DataTable dtMASTER_GRADE = objDALMASTER_GRADE.Load(objDOMASTER_GRADE).Tables[0];
            cmbGrade.DataSource = dtMASTER_GRADE;
            cmbGrade.DisplayMember = "Grade";
            cmbGrade.ValueMember = "ID";
        }
        private void btnExit_Click(object sender, EventArgs e)
        {          
                this.Close();          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                //objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                string must = "";
                if (txtFName.Text == "")
                {
                    must = "FirstName";
                    txtFName.BackColor = Color.Salmon;
                }
                else
                    txtFName.BackColor = Color.White;

                //if (txtMName.Text == "")
                //{
                //    must += " MiddleName";
                //    txtMName.BackColor = Color.Salmon;
                //}
                //else
                //    txtMName.BackColor = Color.White;

                if (txtLName.Text == "")
                {
                    must += " LastName";
                    txtLName.BackColor = Color.Salmon;
                }
                else
                    txtLName.BackColor = Color.White;
                if (cmbSex.Text == "")
                {
                    must += " Sex";
                    cmbSex.BackColor = Color.Salmon;
                }
                else
                    cmbSex.BackColor = Color.White;
                if (cmbMaritalStatus.Text == "")
                {
                    must += " MaritalStatus";
                    cmbMaritalStatus.BackColor = Color.Salmon;
                }
                else
                    cmbMaritalStatus.BackColor = Color.White;
                //if (txtAge.Text == "")
                //{
                //    must += " Age";
                //    txtAge.BackColor = Color.Salmon;
                //}
                //else
                //    txtAge.BackColor = Color.White;
                if (txtCurrentAddress.Text == "")
                {
                    must += " CurrentAddress";
                    txtCurrentAddress.BackColor = Color.Salmon;
                }
                else
                    txtCurrentAddress.BackColor = Color.White;
                if (txtParmanentAddress.Text == "")
                {
                    must += " ParmanentAddress";
                    txtParmanentAddress.BackColor = Color.Salmon;
                }
                else
                    txtParmanentAddress.BackColor = Color.White;

                if (txtMobile.Text == "")
                {
                    must += " Mobile";
                    txtMobile.BackColor = Color.Salmon;
                }
                else
                    txtMobile.BackColor = Color.White;
                if (txtPhone.Text == "")
                {
                    must += " Phone";
                    txtPhone.BackColor = Color.Salmon;
                }
                else
                    txtPhone.BackColor = Color.White;
                if (must == "")
                {

                    objDOMaster_Employee.EmpFName = txtFName.Text;
                    objDOMaster_Employee.EmpMName = txtMName.Text;
                    objDOMaster_Employee.EmpLName = txtLName.Text;
                    objDOMaster_Employee.DOB = dtpDOB.Value;
                    //objDOMaster_Employee.Age = 0;// Convert.ToInt32(txtAge.Text);
                    objDOMaster_Employee.Sex = cmbSex.Text;
                    objDOMaster_Employee.CurrentAddress = txtCurrentAddress.Text;
                    objDOMaster_Employee.PermanentAddress = txtParmanentAddress.Text;
                    objDOMaster_Employee.Mobile = txtMobile.Text;
                    objDOMaster_Employee.Phone = txtPhone.Text;
                    objDOMaster_Employee.JoiningDate = dtpJoiningDate.Value;
                    objDOMaster_Employee.MaritalStatus = cmbMaritalStatus.Text;
                    if (single == 1)
                    {
                        objDOMaster_Employee.DOMarriage = Convert.ToDateTime("1 - 1 - 1977");                        
                    }
                    else
                        objDOMaster_Employee.DOMarriage = dtpDOMarriage.Value;

                    objDOMaster_Employee.DeptID = Convert.ToInt32(cmbDepartment.SelectedValue);
                    objDOMaster_Employee.Grade = Convert.ToInt32(cmbGrade.SelectedValue);
                    
                    //IsActive...
                    if (chkIsActive.CheckState == CheckState.Checked)
                        objDOMaster_Employee.IsActive = 1;
                    else
                        objDOMaster_Employee.IsActive = 0;

                    if (update == 1)
                    {
                        objDOMaster_Employee.EmpId = EmpId_Public;
                        objDOMaster_Employee.Flag = 2;
                        MessageBox.Show("Record Updated Successfully...");
                    }
                    else
                    {
                        //For Master_Employee Table
                        int MaxCountMaster_Employee  = Convert.ToInt32(objDALMaster_Employee.GetMaxCount());
                        objDOMaster_Employee.EmpId = MaxCountMaster_Employee;
                        objDOMaster_Employee.Flag = 1;

                        //For Login Table
                        objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                        objDALLogin = new DALSpecalistHospitalSystem.DALLogin();

                        int MaxCountLogin = Convert.ToInt32(objDALLogin.GetMaxCount());
                        objDOLogin.LoginID = MaxCountLogin;
                        objDOLogin.EmpId=MaxCountMaster_Employee;//for EmpID
                        objDOLogin.username = "";
                        objDOLogin.password = "";
                        objDOLogin.LoginStatus = "OFF";
                        objDOLogin.Flag = 1;
                        objDALLogin.Load(objDOLogin);
                        
                        MessageBox.Show("Record Added Successfully...");
                    }

                    objDALMaster_Employee.Load(objDOMaster_Employee);
                    ClearAll();
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
            }
              
        
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ClearAll()
        {
           //clear all fields
        }

        private void cmbMaritalStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaritalStatus.Text == "Single")
            {
                single = 1;
                dtpDOMarriage.Enabled = false;
                lblDOMarriage.Enabled = false;
            }
            else
            {
                dtpDOMarriage.Enabled = true;
                lblDOMarriage.Enabled = true;
            }
        }

        private void txtFName_Enter(object sender, EventArgs e)
        {
            txtFName.Clear();
        }

        private void txtMName_Enter(object sender, EventArgs e)
        {
            txtMName.Clear();
        }

        private void txtLName_Enter(object sender, EventArgs e)
        {
            txtLName.Clear();
        }

        private void txtFName_Leave(object sender, EventArgs e)
        {
            if (txtFName.Text != "")
            {
                char[] a = txtFName.Text.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                txtFName.Text = new string(a);
            }
        }

        private void txtMName_Leave(object sender, EventArgs e)
        {
            if (txtMName.Text != "")
            {
                char[] a = txtMName.Text.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                txtMName.Text = new string(a);
            }
        }

        private void txtLName_Leave(object sender, EventArgs e)
        {
            if (txtLName.Text != "")
            {
                char[] a = txtLName.Text.ToCharArray();
                a[0] = char.ToUpper(a[0]);
                txtLName.Text = new string(a);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)
                    {
                        objDOMaster_Employee.EmpFName = txtSearch.Text;
                        objDOMaster_Employee.Flag = 7;
                    }
                    else
                    {
                        objDOMaster_Employee.EmpId = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_Employee.Flag = 5;
                    }
                    DataTable dt = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchEmployee o = new frmSearchEmployee(dt);
                        o.Show();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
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

        private void frmMaster_Employee_Load(object sender, EventArgs e)
        {
            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();

            IsLoaded = 1;
        }

        private void txtResAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void cmbSex_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Employee cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Employee();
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

        private void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try   
            {
                if(IsLoaded==1)
                {
                    objDOMASTER_GRADE.DeptID = Convert.ToInt32(cmbDepartment.SelectedValue);
                    objDOMASTER_GRADE.Flag = 6;
                    DataTable dt = objDALMASTER_GRADE.Load(objDOMASTER_GRADE).Tables[0];
                    cmbGrade.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {

            try
            {
                openFileDialog1.Filter = "Office Files|*.doc;*.docx";
                if(openFileDialog1.ShowDialog()==DialogResult.OK)
                {
                   
                    string Biodata_Path = (openFileDialog1.FileName);

                    //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                    string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

                    //MessageBox.Show(@"\\"+path);
                    if (!System.IO.Directory.Exists(@path))
                    {                    
                        System.IO.Directory.CreateDirectory(@path);
                    }
                
                    if (!System.IO.Directory.Exists(@path + @"\BIODATA"))
                    {
                        System.IO.Directory.CreateDirectory(@path + @"\BIODATA");
                    }
                
               
                    string save_file_path = @path + @"\BIODATA\SSH_" + EmpId_Public + ".doc";
                    

                    if (System.IO.File.Exists(save_file_path))
                    {
                        System.IO.File.Delete(save_file_path);                        
                    }
                    System.IO.File.Copy(openFileDialog1.FileName, save_file_path);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
      
        }

      
      
    }
}

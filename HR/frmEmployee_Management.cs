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
    
    public partial class frmEmployee_Management : Form
    {
        
        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT objDOEMPLOYEE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT objDALEMPLOYEE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOMASTER_DEPT objDOMASTER_DEPT;
        DALSpecalistHospitalSystem.DALMASTER_DEPT objDALMASTER_DEPT;

        DOSpecalistHospitalSystem.DOMASTER_GRADE objDOMASTER_GRADE;
        DALSpecalistHospitalSystem.DALMASTER_GRADE objDALMASTER_GRADE;

        public int single;
        public int selectedby;
        public int update=0;
        public int Public_EmpID;
        public int Public_ID;
        private int IsLoaded;
       

        public frmEmployee_Management()
        {
            
                InitializeComponent();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                FillCombo();

                
        }
        public frmEmployee_Management(int EmpId)
        {
            try
            {
                InitializeComponent();
                FillCombo();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                Public_EmpID = EmpId;


                #region For Master Employee Data
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            
              
                objDOMaster_Employee.EmpId = Public_EmpID;
                objDOMaster_Employee.Flag = 5;
                DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                

                txtFName.Text=dtMaster_Employee.Rows[0]["EmpFName"].ToString();
                txtMName.Text = dtMaster_Employee.Rows[0]["EmpMName"].ToString();
                txtLName.Text = dtMaster_Employee.Rows[0]["EmpLName"].ToString();
                if (DBNull.Value == dtMaster_Employee.Rows[0]["JoiningDate"])
                    dtpJoiningDate.Value = DateTime.Now;
                else
                    dtpJoiningDate.Value =  Convert.ToDateTime(dtMaster_Employee.Rows[0]["JoiningDate"]);

                if (DBNull.Value == dtMaster_Employee.Rows[0]["DeptID"])
                    cmbDepartment.SelectedValue = 1;
                else
                    cmbDepartment.SelectedValue = Convert.ToInt32(dtMaster_Employee.Rows[0]["DeptID"]);
                if (DBNull.Value == dtMaster_Employee.Rows[0]["Grade"])
                    cmbGrade.SelectedValue = 1;
                else
                    cmbGrade.SelectedValue = Convert.ToInt32(dtMaster_Employee.Rows[0]["Grade"]);
                #endregion

                #region ForEmployee Management Date
                #region find emp is present in employee management table
                
                    objDOEMPLOYEE_MANAGEMENT=new DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT();
                    objDALEMPLOYEE_MANAGEMENT=new DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT();
                    objDOEMPLOYEE_MANAGEMENT.EmpId=Public_EmpID;
                    objDOEMPLOYEE_MANAGEMENT.Flag=6;
                    DataTable dtEMPLOYEE_MANAGEMENT=objDALEMPLOYEE_MANAGEMENT.Load(objDOEMPLOYEE_MANAGEMENT).Tables[0];
                #endregion
                    if (dtEMPLOYEE_MANAGEMENT.Rows.Count>0)
                    {
                        update=1;
                        Public_ID = Convert.ToInt32(dtEMPLOYEE_MANAGEMENT.Rows[0]["ID"]);

                        txtPL.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["PrevilegeLeave"].ToString();
                        txtCL.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["Casual/SickLeave"].ToString();
                        dtpUpdatedDate.Value = Convert.ToDateTime(dtEMPLOYEE_MANAGEMENT.Rows[0]["UpdatedDate"]);
                        txtBasicPay.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["BasicPay"].ToString();
                        txtHRA.Text=dtEMPLOYEE_MANAGEMENT.Rows[0]["HRA"].ToString();
                        txtConveyanceAllowance.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["ConveyanceAllowance"].ToString();
                        txtConsolidatedAllowance.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["ConsolidatedAllowance"].ToString();
                        
                        txtSecurityDeposit.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["SecurityDeposit"].ToString();
                        txtStaffAccomodationFee.Text = dtEMPLOYEE_MANAGEMENT.Rows[0]["StaffAccomodationFee"].ToString();
                     
                    }
                    else
                    {
                        txtPL.Text="0";
                        txtCL.Text="0";
                        dtpUpdatedDate.Value = DateTime.Now;
                        txtBasicPay.Text="0";
                        txtHRA.Text="0";
                        txtConveyanceAllowance.Text="0";
                        txtConsolidatedAllowance.Text="0";
                        txtSecurityDeposit.Text="0";
                        txtStaffAccomodationFee.Text="0";
                    }

                #endregion

                Enable__Disable_TextBoxes(true);

                Calculate_Net_Salary();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Enable__Disable_TextBoxes(bool flag)
        {
            txtBasicPay.Enabled=flag;
            txtConveyanceAllowance.Enabled = flag;
            txtConsolidatedAllowance.Enabled = flag;
            txtHRA.Enabled = flag;
            txtSecurityDeposit.Enabled = flag;
            txtStaffAccomodationFee.Enabled = flag;
        }

        private void FillCombo()
        {
            //filling combos
            objDOMASTER_DEPT = new DOSpecalistHospitalSystem.DOMASTER_DEPT();
            objDALMASTER_DEPT = new DALSpecalistHospitalSystem.DALMASTER_DEPT();
            objDOMASTER_DEPT.Flag = 4;//selecting all
            DataTable dtMASTER_DEPT = objDALMASTER_DEPT.Load(objDOMASTER_DEPT).Tables[0];
            dtMASTER_DEPT.DefaultView.Sort = "DeptName asc";
            cmbDepartment.DataSource = dtMASTER_DEPT;
            cmbDepartment.DisplayMember = "DeptName";
            cmbDepartment.ValueMember = "ID";

            objDOMASTER_GRADE = new DOSpecalistHospitalSystem.DOMASTER_GRADE();
            objDALMASTER_GRADE = new DALSpecalistHospitalSystem.DALMASTER_GRADE();
            objDOMASTER_GRADE.Flag = 4;//selecting all
            DataTable dtMASTER_GRADE = objDALMASTER_GRADE.Load(objDOMASTER_GRADE).Tables[0];
            dtMASTER_GRADE.DefaultView.Sort = "Grade asc";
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
                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here

                if (o.Flag_Save == true)
                {
                    #region Message
                    string must = "";
                    if (txtPL.Text == "")
                    {
                        must = "Previlege Leave";
                        txtPL.BackColor = Color.Salmon;
                    }
                    else
                        txtPL.BackColor = Color.White;

                    if (txtCL.Text == "")
                    {
                        must += " Casual/ Sick Leave";
                        txtCL.BackColor = Color.Salmon;
                    }
                    else
                        txtCL.BackColor = Color.White;

                    if (txtBasicPay.Text == "")
                    {
                        must += " Basic Pay";
                        txtBasicPay.BackColor = Color.Salmon;
                    }
                    else
                        txtBasicPay.BackColor = Color.White;
                    if (txtHRA.Text == "")
                    {
                        must += " HRA";
                        txtHRA.BackColor = Color.Salmon;
                    }
                    else
                        txtHRA.BackColor = Color.White;

                    if (txtConsolidatedAllowance.Text == "")
                    {
                        must += " Conveyance Allowance";
                        txtConsolidatedAllowance.BackColor = Color.Salmon;
                    }
                    else
                        txtConsolidatedAllowance.BackColor = Color.White;
                    if (txtConveyanceAllowance.Text == "")
                    {
                        must += " Consolidated Allowance";
                        txtConveyanceAllowance.BackColor = Color.Salmon;
                    }
                    else
                        txtConveyanceAllowance.BackColor = Color.White;
                    if (txtSecurityDeposit.Text == "")
                    {
                        must += " Security Deposit";
                        txtSecurityDeposit.BackColor = Color.Salmon;
                    }
                    else
                        txtSecurityDeposit.BackColor = Color.White;
                    if (txtStaffAccomodationFee.Text == "")
                    {
                        must += " Staff Accomodation Fee";
                        txtStaffAccomodationFee.BackColor = Color.Salmon;
                    }
                    else
                        txtStaffAccomodationFee.BackColor = Color.White;

                    #endregion Message
                    if (must == "")
                    {
                        objDOEMPLOYEE_MANAGEMENT = new DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT();
                        objDALEMPLOYEE_MANAGEMENT = new DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT();

                        string msg;
                        if (update == 1)
                        {
                            objDOEMPLOYEE_MANAGEMENT.ID = Public_ID;
                            objDOEMPLOYEE_MANAGEMENT.Flag = 2;//update
                            msg = "Record Updated Successfully...";
                        }
                        else
                        {
                            objDOEMPLOYEE_MANAGEMENT.ID = objDALEMPLOYEE_MANAGEMENT.GetMaxCount();
                            objDOEMPLOYEE_MANAGEMENT.Flag = 1;//insert
                            msg = "Record Added Successfully...";
                        }

                        //remaing values...
                        objDOEMPLOYEE_MANAGEMENT.EmpId = Public_EmpID;
                        objDOEMPLOYEE_MANAGEMENT.PrevilegeLeave = Convert.ToInt32(txtPL.Text);
                        objDOEMPLOYEE_MANAGEMENT.Casual_SickLeave = Convert.ToInt32(txtCL.Text);
                        objDOEMPLOYEE_MANAGEMENT.UpdatedDate = o.dtAddedOn;//dtpUpdatedDate.Value;
                        objDOEMPLOYEE_MANAGEMENT.BasicPay = Convert.ToDecimal(txtBasicPay.Text);
                        objDOEMPLOYEE_MANAGEMENT.HRA = Convert.ToDecimal(txtHRA.Text);
                        objDOEMPLOYEE_MANAGEMENT.ConveyanceAllowance = Convert.ToDecimal(txtConveyanceAllowance.Text);
                        objDOEMPLOYEE_MANAGEMENT.ConsolidatedAllowance = Convert.ToDecimal(txtConsolidatedAllowance.Text);
                        objDOEMPLOYEE_MANAGEMENT.Blank1 = 0;
                        objDOEMPLOYEE_MANAGEMENT.SecurityDeposit = Convert.ToDecimal(txtSecurityDeposit.Text);
                        objDOEMPLOYEE_MANAGEMENT.StaffAccomodationFee = Convert.ToDecimal(txtStaffAccomodationFee.Text);
                        objDOEMPLOYEE_MANAGEMENT.Blank111 = 0;
                        objDOEMPLOYEE_MANAGEMENT.Blank222 = 0;
                        objDOEMPLOYEE_MANAGEMENT.Blank333 = 0;
                        objDALEMPLOYEE_MANAGEMENT.Load(objDOEMPLOYEE_MANAGEMENT);
                        MessageBox.Show(msg);

                        ClearAll();
                        Enable__Disable_TextBoxes(false);
                    }
                    else
                        MessageBox.Show("Please fill the remaining values :- " + must);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtFName.Clear();
            txtMName.Clear();
            txtLName.Clear();
 	        txtPL.Clear();
            txtCL.Clear();
            dtpUpdatedDate.Value = DateTime.Now;
            txtBasicPay.Clear();
            txtHRA.Clear();
            txtConveyanceAllowance.Clear();
            txtConsolidatedAllowance.Clear();
            txtSecurityDeposit.Clear();
            txtStaffAccomodationFee.Clear();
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
                        frmSearchEmployeeInHR o = new frmSearchEmployeeInHR(dt,"Employee_Management");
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

     

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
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

        private void btnPrintALL_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                HR.rptEmployee_Management cryRpt = new HR.rptEmployee_Management();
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
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());  
            }
        }

        private void txtBasicPay_Leave(object sender, EventArgs e)
        {
            try
            {
                txtHRA.Text = (Convert.ToDecimal(txtBasicPay.Text)/2).ToString();
                Calculate_Net_Salary();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Calculate_Net_Salary()
        {
            try
            {
                decimal Earning=0;
                decimal Deduction = 0;
                Earning=Convert.ToDecimal(txtBasicPay.Text)+Convert.ToDecimal(txtConveyanceAllowance.Text)+Convert.ToDecimal(txtConsolidatedAllowance.Text)+Convert.ToDecimal(txtHRA.Text);
                Deduction=Convert.ToDecimal(txtSecurityDeposit.Text)+Convert.ToDecimal(txtStaffAccomodationFee.Text);
                txtNetSalary.Text = (Earning - Deduction).ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtConveyanceAllowance_Leave(object sender, EventArgs e)
        {
            Calculate_Net_Salary();
        }

        private void txtHRA_Leave(object sender, EventArgs e)
        {
            Calculate_Net_Salary();
        }

        private void txtConsolidatedAllowance_Leave(object sender, EventArgs e)
        {
            Calculate_Net_Salary();
        }

        private void txtSecurityDeposit_Leave(object sender, EventArgs e)
        {
            Calculate_Net_Salary();
        }

        private void txtStaffAccomodationFee_Leave(object sender, EventArgs e)
        {
            Calculate_Net_Salary();
        }

       
      
      
    }
}

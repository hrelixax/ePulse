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

namespace SpecalistHospitalSystem
{
    
    public partial class frmLeave_Approval : Form
    {

        DOSpecalistHospitalSystem.DOROLE_MANAGEMENT objDOROLE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALROLE_MANAGEMENT objDALROLE_MANAGEMENT;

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

        public int single;
        public int selectedby;
        public int update=0;
        public int Public_Emp_ID;
        public int Public_ID;
        private int IsLoaded;
        private int Total_PL;
        private int Total_CL;
        private string Public_TypeOfLeave;

        public frmLeave_Approval()
        {            
                InitializeComponent();
            
                dtpFrom.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;                
                dtpTo.Value = System.DateTime.Now;
                dtpJoiningDate.Value = System.DateTime.Now;

                FillCombo();
        }
        public frmLeave_Approval(int ID)
        {
            try
            {
                InitializeComponent();
                dtpFrom.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                dtpTo.Value = System.DateTime.Now;
                dtpJoiningDate.Value = System.DateTime.Now;
                FillCombo();
                Public_ID = ID;

                //Find EmpID
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();

                objDOLEAVE_APPLICATION.ID =ID;
                objDOLEAVE_APPLICATION.Flag = 5;
                DataTable dt = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                
                if (dt.Rows.Count > 0)
                {                      
                        Public_Emp_ID = Convert.ToInt32(dt.Rows[0]["EmpID"]);                        
                }
                else
                {
                        
                }

                #region For Master Employee Data
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();


                objDOMaster_Employee.EmpId = Public_Emp_ID;
                objDOMaster_Employee.Flag = 5;
                DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                

                txtFName.Text=dtMaster_Employee.Rows[0]["EmpFName"].ToString();
                txtMName.Text = dtMaster_Employee.Rows[0]["EmpMName"].ToString();
                txtLName.Text = dtMaster_Employee.Rows[0]["EmpLName"].ToString();

                #region For TotalCL,TotalPL

                    objDOEMPLOYEE_MANAGEMENT = new DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT();
                    objDALEMPLOYEE_MANAGEMENT = new DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT();
                    objDOEMPLOYEE_MANAGEMENT.EmpId = Public_Emp_ID;
                    objDOEMPLOYEE_MANAGEMENT.Flag = 6;
                    DataTable dtEMPPLCL = objDALEMPLOYEE_MANAGEMENT.Load(objDOEMPLOYEE_MANAGEMENT).Tables[0];
                    if (dtEMPPLCL.Rows.Count > 0)
                    {
                        Total_PL = Convert.ToInt32(dtEMPPLCL.Rows[0]["PrevilegeLeave"]);
                        Total_CL = Convert.ToInt32(dtEMPPLCL.Rows[0]["Casual/SickLeave"]);
                    }
                    else
                    {
                        Total_PL = 0;
                        Total_CL = 0;
                    }
                    txtTotalPL.Text = Total_PL.ToString(); 
                    txtTotalCL.Text = Total_CL.ToString();

                #endregion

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

                #region For remaining PL
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                objDOLEAVE_APPLICATION.EmpID = Public_Emp_ID;
                objDOLEAVE_APPLICATION.Flag = 7;
                DataTable dtPL = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtPL.Rows.Count > 0)
                {
                    txtRemainingPL.Text = Convert.ToString(Total_PL - Convert.ToInt32(dtPL.Rows[0]["PL"]));                    
                }
                else
                {
                    txtRemainingPL.Text = Total_PL.ToString();                    
                }
                #endregion

                #region For remaining CL
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                objDOLEAVE_APPLICATION.EmpID = Public_Emp_ID;
                objDOLEAVE_APPLICATION.Flag = 8;
                DataTable dtCL = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtCL.Rows.Count > 0)
                {                    
                    txtRemainingCL.Text = Convert.ToString(Total_CL - Convert.ToInt32(dtCL.Rows[0]["CL"]));
                }
                else
                {                    
                    txtRemainingCL.Text =Total_CL.ToString();
                }
                #endregion

                #region For Status and All...
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                objDOLEAVE_APPLICATION.ID = ID;
                objDOLEAVE_APPLICATION.Flag = 5;
                DataTable dtPresent = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtPresent.Rows.Count > 0)
                {
                 
                    #region For Type Of Leave
                            cmbTypeOfLeave.SelectedItem = Convert.ToString(dtPresent.Rows[0]["TypeOfLeave"]);
                            txtNo_Of_Days.Text = Convert.ToString(dtPresent.Rows[0]["NoOfDays"]);
                            dtpFrom.Value = Convert.ToDateTime(dtPresent.Rows[0]["DurationFrom"]);
                            dtpTo.Value = Convert.ToDateTime(dtPresent.Rows[0]["DurationTo"]);
                            txtReason.Text = Convert.ToString(dtPresent.Rows[0]["Reason"]); 
                            cmbArrangementForRelief.SelectedValue = Convert.ToInt32(dtPresent.Rows[0]["ArrangementForRelief"]);
                            cmbApprovingAuthority.SelectedValue = Convert.ToInt32(dtPresent.Rows[0]["ApprovingAuthority"]);
                            cmbStatus.SelectedItem = Convert.ToString(dtPresent.Rows[0]["Status"]);
                            dtpUpdatedDate.Value = Convert.ToDateTime(dtPresent.Rows[0]["UpdatedDate"]); 

                    #endregion
                }
               
                #endregion

              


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
           
            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            objDOMaster_Employee.Flag = 4;
            DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
            dtMaster_Employee.DefaultView.Sort = "Name asc";
            cmbArrangementForRelief.DataSource = dtMaster_Employee;
            cmbArrangementForRelief.DisplayMember = "Name";
            cmbArrangementForRelief.ValueMember = "EmpId";

            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            objDOMaster_Employee.Flag = 9;//selecting special employee
            DataTable dtAuthority = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
            dtAuthority.DefaultView.Sort = "Name asc";
            cmbApprovingAuthority.DataSource = dtAuthority;
            cmbApprovingAuthority.DisplayMember = "Name";
            cmbApprovingAuthority.ValueMember = "EmpId";

           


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
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();

                    objDOLEAVE_APPLICATION.ID = Public_ID;
                    objDOLEAVE_APPLICATION.EmpID = Public_Emp_ID;
                    objDOLEAVE_APPLICATION.TypeOfLeave = Convert.ToString(cmbTypeOfLeave.SelectedItem);
                    objDOLEAVE_APPLICATION.NoOfDays = Convert.ToInt32(txtNo_Of_Days.Text);
                    objDOLEAVE_APPLICATION.DurationFrom = dtpFrom.Value;
                    objDOLEAVE_APPLICATION.DurationTo = dtpTo.Value;
                    objDOLEAVE_APPLICATION.Reason = txtReason.Text;
                    objDOLEAVE_APPLICATION.ArrangementForRelief = Convert.ToInt32(cmbArrangementForRelief.SelectedValue);
                    objDOLEAVE_APPLICATION.ApprovingAuthority = Convert.ToInt32(cmbApprovingAuthority.SelectedValue);
                    objDOLEAVE_APPLICATION.Status = cmbStatus.SelectedItem.ToString();
                    objDOLEAVE_APPLICATION.UpdatedDate = o.dtAddedOn;//dtpUpdatedDate.Value;

                    objDOLEAVE_APPLICATION.Flag = 2;//update 
                    objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION);
                    MessageBox.Show("Record Updated Successfully...");

                    ClearAll();
                    this.Close();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            //txtFName.Clear();
            //txtMName.Clear();
            //txtLName.Clear();
            //txtPL.Clear();
            //txtCL.Clear();
            //dtpUpdatedDate.Value = DateTime.Now;
            //txtBasicPay.Clear();
            //txtHRA.Clear();
            //txtConveyanceAllowance.Clear();
            //txtConsolidatedAllowance.Clear();
            //txtSecurityDeposit.Clear();
            //txtStaffAccomodationFee.Clear();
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
                        frmSearchEmployeeInHR o = new frmSearchEmployeeInHR(dt,"Leave_Application");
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

        private void cmbTypeOfLeave_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTypeOfLeave.SelectedItem.ToString() == "Previlege Leave")
            {
                txtNo_Of_Days.Text = txtRemainingPL.Text;
                Public_TypeOfLeave = "PL";
            }
            else if (cmbTypeOfLeave.SelectedItem.ToString() == "Casual/Sick Leave")
            {
                txtNo_Of_Days.Text = txtRemainingCL.Text;
                Public_TypeOfLeave = "CL";
            }

        }

        private void txtNo_Of_Days_Leave(object sender, EventArgs e)
        {
            string msg="No. Of Days Should Be Less Than Or Equal To ";
            int flag=0;
            if (Public_TypeOfLeave == "PL")
            {
                if (Convert.ToInt32(txtNo_Of_Days.Text) > Convert.ToInt32(txtRemainingPL.Text))
                {
                    msg += "Remaining PL";
                    flag = 1;
                }
            }
            else if (Public_TypeOfLeave == "CL")
            {
                if (Convert.ToInt32(txtNo_Of_Days.Text) > Convert.ToInt32(txtRemainingCL.Text))
                {
                    msg += "Remaining CL";
                    flag = 1;
                }
            }
            if (flag == 1)
            {
                MessageBox.Show(msg);
                txtNo_Of_Days.Focus();
            }
        }

       
      
      
    }
}

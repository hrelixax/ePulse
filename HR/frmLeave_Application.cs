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
    
    public partial class frmLeave_Application : Form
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
        public int Public_EmpID;
        public int Public_ID;
        private int IsLoaded;
        private int Total_PL;
        private int Total_CL;
        private string Public_TypeOfLeave;
        private int Public_Leave_Application_ID;
        private DataTable dt_LEAVE_APPLICATION;
        public frmLeave_Application()
        {            
                InitializeComponent();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                dtpFrom.Value = System.DateTime.Now;
                dtpTo.Value = System.DateTime.Now;
        }
        public frmLeave_Application(int EmpId,int ID)
        {
            try
            {
                InitializeComponent();
                FillCombo();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                dtpFrom.Value = System.DateTime.Now;
                dtpTo.Value = System.DateTime.Now;

                Public_EmpID = EmpId;
                Public_Leave_Application_ID = ID;

                //Fill old Data...

                #region For Master Employee Data
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();


                objDOMaster_Employee.EmpId = Public_EmpID;
                objDOMaster_Employee.Flag = 5;
                DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];


                txtFName.Text = dtMaster_Employee.Rows[0]["EmpFName"].ToString();
                txtMName.Text = dtMaster_Employee.Rows[0]["EmpMName"].ToString();
                txtLName.Text = dtMaster_Employee.Rows[0]["EmpLName"].ToString();

                #region For TotalCL,TotalPL

                objDOEMPLOYEE_MANAGEMENT = new DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT();
                objDALEMPLOYEE_MANAGEMENT = new DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT();
                objDOEMPLOYEE_MANAGEMENT.EmpId = Public_EmpID;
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
                    dtpJoiningDate.Value = Convert.ToDateTime(dtMaster_Employee.Rows[0]["JoiningDate"]);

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
                objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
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
                objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                objDOLEAVE_APPLICATION.Flag = 8;
                DataTable dtCL = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtCL.Rows.Count > 0)
                {
                    txtRemainingCL.Text = Convert.ToString(Total_CL - Convert.ToInt32(dtCL.Rows[0]["CL"]));
                }
                else
                {
                    txtRemainingCL.Text = Total_CL.ToString();
                }
                #endregion

                if (ID == 0)//means insert new record...
                {
                    update = 0;
                    cmbTypeOfLeave.Text = "Previlege Leave";
                    cmbStatus.Text = "Applied";
                }
                else
                {           
                    update = 1;  
                
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                    objDOLEAVE_APPLICATION.ID = Public_Leave_Application_ID;
                    objDOLEAVE_APPLICATION.Flag = 5;
                    DataTable dt_LEAVE_APPLICATION = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];

                    cmbTypeOfLeave.Text = Convert.ToString(dt_LEAVE_APPLICATION.Rows[0]["TypeOfLeave"]);
                    dtpFrom.Value = Convert.ToDateTime(dt_LEAVE_APPLICATION.Rows[0]["DurationFrom"]);
                    dtpTo.Value = Convert.ToDateTime(dt_LEAVE_APPLICATION.Rows[0]["DurationTo"]);
                    txtNo_Of_Days.Text = Convert.ToString(dt_LEAVE_APPLICATION.Rows[0]["NoOfDays"]);
                    txtReason.Text = Convert.ToString(dt_LEAVE_APPLICATION.Rows[0]["Reason"]);
                    cmbArrangementForRelief.SelectedValue = Convert.ToInt32(dt_LEAVE_APPLICATION.Rows[0]["ArrangementForRelief"]);
                    cmbApprovingAuthority.SelectedValue = Convert.ToInt32(dt_LEAVE_APPLICATION.Rows[0]["ApprovingAuthority"]);
                    cmbStatus.SelectedItem = Convert.ToString(dt_LEAVE_APPLICATION.Rows[0]["Status"]);
                    if (cmbStatus.SelectedItem.ToString() == "Approved")
                    {
                        btnSave.Visible = false;
                        cmbTypeOfLeave.Enabled = false;
                        dtpFrom.Enabled = false;
                        dtpTo.Enabled = false;
                        txtReason.Enabled = false;
                        cmbApprovingAuthority.Enabled = false;
                        cmbArrangementForRelief.Enabled = false;
                        dtpUpdatedDate.Enabled = false;
                        btnPrint.Visible = true;
                    }
                    
                    dtpUpdatedDate.Value = Convert.ToDateTime(dt_LEAVE_APPLICATION.Rows[0]["UpdatedDate"]);
                    
                }
                  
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
            objDOMaster_Employee.Flag = 10;
            DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
            dtMaster_Employee.DefaultView.Sort = "Name asc";
            cmbArrangementForRelief.DataSource = dtMaster_Employee;
            cmbArrangementForRelief.DisplayMember = "Name";
            cmbArrangementForRelief.ValueMember = "EmpId";

            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            objDOMaster_Employee.Flag = 9;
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
        #region Checking CL PL count...
        string msgCheck = "No. Of Days Should Be Less Than Or Equal To ";
        int flag = 0;
        if (Public_TypeOfLeave == "PL")
        {
            if (Convert.ToInt32(txtNo_Of_Days.Text) > Convert.ToInt32(txtRemainingPL.Text))
            {
                msgCheck += "Remaining PL";
                flag = 1;
            }
        }
        else if (Public_TypeOfLeave == "CL")
        {
            if (Convert.ToInt32(txtNo_Of_Days.Text) > Convert.ToInt32(txtRemainingCL.Text))
            {
                msgCheck += "Remaining CL";
                flag = 1;
            }
        }
        #endregion
        if (flag == 1)
        {
            MessageBox.Show(msgCheck);
            txtNo_Of_Days.Focus();
        }
        else
        {
            #region Message
            string must = "";
            //if (txtPL.Text == "")
            //{
            //    must = "Previlege Leave";
            //    txtPL.BackColor = Color.Salmon;
            //}
            //else
            //    txtPL.BackColor = Color.White;



            #endregion Message
            if (must == "")
            {
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();

                string msg;
                if (update == 1)
                {
                    objDOLEAVE_APPLICATION.ID = Public_Leave_Application_ID;
                    objDOLEAVE_APPLICATION.Flag = 2;//update
                    msg = "Record Updated Successfully...";
                }
                else
                {
                    objDOLEAVE_APPLICATION.ID = objDALLEAVE_APPLICATION.GetMaxCount();
                    objDOLEAVE_APPLICATION.Flag = 1;//insert
                    msg = "Record Added Successfully...";
                }

                //remaing values...
                objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                objDOLEAVE_APPLICATION.TypeOfLeave = Convert.ToString(cmbTypeOfLeave.SelectedItem);
                objDOLEAVE_APPLICATION.NoOfDays = Convert.ToInt32(txtNo_Of_Days.Text);
                objDOLEAVE_APPLICATION.DurationFrom = dtpFrom.Value;
                objDOLEAVE_APPLICATION.DurationTo = dtpTo.Value;
                objDOLEAVE_APPLICATION.Reason = txtReason.Text;
                objDOLEAVE_APPLICATION.ArrangementForRelief = Convert.ToInt32(cmbArrangementForRelief.SelectedValue);
                objDOLEAVE_APPLICATION.ApprovingAuthority = Convert.ToInt32(cmbApprovingAuthority.SelectedValue);
                objDOLEAVE_APPLICATION.Status = cmbStatus.SelectedItem.ToString();
                objDOLEAVE_APPLICATION.UpdatedDate = o.dtAddedOn;//dtpUpdatedDate.Value;
                objDOLEAVE_APPLICATION.Remaining_CL = Convert.ToInt32(txtRemainingCL.Text);
                objDOLEAVE_APPLICATION.Remaining_PL = Convert.ToInt32(txtRemainingPL.Text);
                objDOLEAVE_APPLICATION.Confirm = 0;

                objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION);
                MessageBox.Show(msg);

                ClearAll();
                this.Close();
            }
            else
                MessageBox.Show("Please fill the remaining values :- " + must);
        }
    }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtFName.Clear();
            txtMName.Clear();
            txtLName.Clear();
          
            dtpUpdatedDate.Value = DateTime.Now;
            txtNo_Of_Days.Clear();
            txtReason.Clear();
            txtRemainingCL.Clear();
            txtRemainingPL.Clear();
            txtSearch.Clear();
            txtTotalCL.Clear();
            txtTotalPL.Clear();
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
                //txtNo_Of_Days.Text = txtRemainingPL.Text;
                Public_TypeOfLeave = "PL";
            }
            else if (cmbTypeOfLeave.SelectedItem.ToString() == "Casual/Sick Leave")
            {
                //txtNo_Of_Days.Text = txtRemainingCL.Text;
                Public_TypeOfLeave = "CL";
            }

        }

        private void txtNo_Of_Days_Leave(object sender, EventArgs e)
        {
           
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan ts = dtpTo.Value.Date - dtpFrom.Value.Date;
            txtNo_Of_Days.Text = Convert.ToString(ts.Days + 1);
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan ts = dtpTo.Value.Date - dtpFrom.Value.Date;
            txtNo_Of_Days.Text = Convert.ToString(ts.Days + 1);
        }

        private void dtpFrom_KeyPress(object sender, KeyPressEventArgs e)
        {
            TimeSpan ts = dtpTo.Value.Date - dtpFrom.Value.Date;
            txtNo_Of_Days.Text = Convert.ToString(ts.Days + 1);
        }

        private void dtpTo_KeyPress(object sender, KeyPressEventArgs e)
        {
            TimeSpan ts = dtpTo.Value.Date - dtpFrom.Value.Date;
            txtNo_Of_Days.Text = Convert.ToString(ts.Days + 1);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                #region Update Confirm Column to "1" & Remaining CL & Remaining PL in Table Leave_Application
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();


                objDOLEAVE_APPLICATION.ID = Public_Leave_Application_ID;
                objDOLEAVE_APPLICATION.Flag = 2;//update              

                //remaing values...
                objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                objDOLEAVE_APPLICATION.TypeOfLeave = Convert.ToString(cmbTypeOfLeave.SelectedItem);
                objDOLEAVE_APPLICATION.NoOfDays = Convert.ToInt32(txtNo_Of_Days.Text);
                objDOLEAVE_APPLICATION.DurationFrom = dtpFrom.Value;
                objDOLEAVE_APPLICATION.DurationTo = dtpTo.Value;
                objDOLEAVE_APPLICATION.Reason = txtReason.Text;
                objDOLEAVE_APPLICATION.ArrangementForRelief = Convert.ToInt32(cmbArrangementForRelief.SelectedValue);
                objDOLEAVE_APPLICATION.ApprovingAuthority = Convert.ToInt32(cmbApprovingAuthority.SelectedValue);
                objDOLEAVE_APPLICATION.Status = cmbStatus.SelectedItem.ToString();
                objDOLEAVE_APPLICATION.UpdatedDate = dtpUpdatedDate.Value;

                if (cmbTypeOfLeave.SelectedItem.ToString() == "Previlege Leave")
                {
                    objDOLEAVE_APPLICATION.Remaining_PL = Convert.ToInt32(txtRemainingPL.Text) - Convert.ToInt32(txtNo_Of_Days.Text);
                    objDOLEAVE_APPLICATION.Remaining_CL = Convert.ToInt32(txtRemainingCL.Text);
                }
                else if (cmbTypeOfLeave.SelectedItem.ToString() == "Casual/Sick Leave")
                {
                    objDOLEAVE_APPLICATION.Remaining_PL = Convert.ToInt32(txtRemainingPL.Text);
                    objDOLEAVE_APPLICATION.Remaining_CL = Convert.ToInt32(txtRemainingCL.Text) - Convert.ToInt32(txtNo_Of_Days.Text); ;
                }


                objDOLEAVE_APPLICATION.Confirm = 1;//only this field should change

                objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION);
                #endregion
             
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                HR.rptLeave_Slip cryRpt = new HR.rptLeave_Slip();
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
                int ID = Public_Leave_Application_ID;
                cryRpt.SetParameterValue("ID",ID);

                if (cmbTypeOfLeave.SelectedItem.ToString() == "Previlege Leave")
                {
                    cryRpt.SetParameterValue("Remaining_PL", Convert.ToInt32(txtRemainingPL.Text) - Convert.ToInt32(txtNo_Of_Days.Text));
                    cryRpt.SetParameterValue("Remaining_CL", Convert.ToInt32(txtRemainingCL.Text));
                }
                else if (cmbTypeOfLeave.SelectedItem.ToString() == "Casual/Sick Leave")
                {
                    cryRpt.SetParameterValue("Remaining_PL", Convert.ToInt32(txtRemainingPL.Text));
                    cryRpt.SetParameterValue("Remaining_CL", Convert.ToInt32(txtRemainingCL.Text) - Convert.ToInt32(txtNo_Of_Days.Text)); 
                }

                o.crystalReportViewer1.ReportSource = cryRpt;                
                o.Show();
          
                this.Close();
            }
            catch (Exception exx)
            {
                MessageBox.Show(exx.ToString());
            }
        }

        private void frmLeave_Application_Load(object sender, EventArgs e)
        {
            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();

            IsLoaded = 1;
        }

    

       
      
      
    }
}

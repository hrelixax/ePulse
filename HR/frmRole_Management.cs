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
    
    public partial class frmRole_Management : Form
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

        public int single;
        public int selectedby;
        public int update=0;
        public int Public_EmpID;
        public int Public_ID;
        private int IsLoaded;
       

        public frmRole_Management()
        {            
                InitializeComponent();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpNextAppraisalDue.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;

                FillCombo();
        }
        public frmRole_Management(int EmpId)
        {
            try
            {
                InitializeComponent();
                dtpJoiningDate.Value = System.DateTime.Now;
                dtpNextAppraisalDue.Value = System.DateTime.Now;
                dtpUpdatedDate.Value = System.DateTime.Now;
                FillCombo();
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

                #region ForEmployee Management Data
                #region find emp is present in role management table

                    objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
                    objDALROLE_MANAGEMENT=new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
                    objDOROLE_MANAGEMENT.Emp_ID = Public_EmpID;
                    objDOROLE_MANAGEMENT.Flag = 6;
                    DataTable dtROLE_MANAGEMENT = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
                #endregion
                    if (dtROLE_MANAGEMENT.Rows.Count > 0)
                    {
                        update=1;
                        Public_ID = Convert.ToInt32(dtROLE_MANAGEMENT.Rows[0]["ID"]);
                        if (DBNull.Value == dtROLE_MANAGEMENT.Rows[0]["PrimaryRole"])
                            cmbPrimaryRole.SelectedValue = 1;
                        else
                            cmbPrimaryRole.SelectedValue = Convert.ToInt32(dtROLE_MANAGEMENT.Rows[0]["PrimaryRole"]);

                        if (DBNull.Value == dtROLE_MANAGEMENT.Rows[0]["SecondaryRole"])
                            cmbSecondaryRole.SelectedValue = 1;
                        else
                            cmbSecondaryRole.SelectedValue = Convert.ToInt32(dtROLE_MANAGEMENT.Rows[0]["SecondaryRole"]);

                        txtODFunctions.Text = Convert.ToString(dtROLE_MANAGEMENT.Rows[0]["ODFunction"]);

                        if (DBNull.Value == dtROLE_MANAGEMENT.Rows[0]["ReportingTo"])
                            cmbReportingTo.SelectedValue = 1;
                        else
                        cmbReportingTo.SelectedValue = Convert.ToInt32(dtROLE_MANAGEMENT.Rows[0]["ReportingTo"]);

                        cmbAppraisalSchedule.SelectedItem = Convert.ToString(dtROLE_MANAGEMENT.Rows[0]["AppraisalSchedule"]);

                        if (DBNull.Value == dtROLE_MANAGEMENT.Rows[0]["NextApprisalDue"])
                            dtpNextAppraisalDue.Value = DateTime.Now;
                        else
                            dtpNextAppraisalDue.Value = Convert.ToDateTime(dtROLE_MANAGEMENT.Rows[0]["NextApprisalDue"]);

                        if (DBNull.Value == dtROLE_MANAGEMENT.Rows[0]["UpdatedDate"])
                            dtpUpdatedDate.Value = DateTime.Now;
                        else
                            dtpUpdatedDate.Value = Convert.ToDateTime(dtROLE_MANAGEMENT.Rows[0]["UpdatedDate"]);
                    }
                    else
                    {
                       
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

            objDOMaster_Role = new DOSpecalistHospitalSystem.DOMaster_Role();
            objDALMaster_Role = new DALSpecalistHospitalSystem.DALMaster_Role();
            objDOMaster_Role.Flag = 4;
            DataTable dtMasterRole = objDALMaster_Role.Load(objDOMaster_Role).Tables[0];
            dtMasterRole.DefaultView.Sort = "RoleName asc";
            cmbPrimaryRole.DataSource = dtMasterRole;
            cmbPrimaryRole.DisplayMember = "RoleName";
            cmbPrimaryRole.ValueMember = "RoleId";

            objDOMaster_Role = new DOSpecalistHospitalSystem.DOMaster_Role();
            objDALMaster_Role = new DALSpecalistHospitalSystem.DALMaster_Role();
            objDOMaster_Role.Flag = 4;
            DataTable dtMasterRole1 = objDALMaster_Role.Load(objDOMaster_Role).Tables[0];
            dtMasterRole1.DefaultView.Sort = "RoleName asc";
            cmbSecondaryRole.DataSource = dtMasterRole1;
            cmbSecondaryRole.DisplayMember = "RoleName";
            cmbSecondaryRole.ValueMember = "RoleId";

            objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
            objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
            objDOMaster_Employee.Flag = 10;
            DataTable dtMaster_Employee = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
            dtMaster_Employee.DefaultView.Sort = "Name asc";
            cmbReportingTo.DataSource = dtMaster_Employee;
            cmbReportingTo.DisplayMember = "Name";
            cmbReportingTo.ValueMember = "EmpId";


            cmbReportingTo.Text = "Sameer M Gaokar";
            cmbAppraisalSchedule.Text = "Annual";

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
            objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
            objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();

            string msg;
            if (update == 1)
            {
                objDOROLE_MANAGEMENT.ID = Public_ID;
                objDOROLE_MANAGEMENT.Flag = 2;//update
                msg = "Record Updated Successfully...";
            }
            else
            {
                objDOROLE_MANAGEMENT.ID = objDALROLE_MANAGEMENT.GetMaxCount();
                objDOROLE_MANAGEMENT.Flag = 1;//insert
                msg = "Record Added Successfully...";
            }

            //remaing values...
            objDOROLE_MANAGEMENT.Emp_ID = Public_EmpID;
            objDOROLE_MANAGEMENT.PrimaryRole = Convert.ToInt32(cmbPrimaryRole.SelectedValue);
            objDOROLE_MANAGEMENT.SecondaryRole = Convert.ToInt32(cmbSecondaryRole.SelectedValue);
            objDOROLE_MANAGEMENT.ODFunction = txtODFunctions.Text;
            objDOROLE_MANAGEMENT.ReportingTo = Convert.ToInt32(cmbReportingTo.SelectedValue);
            objDOROLE_MANAGEMENT.AppraisalSchedule = cmbAppraisalSchedule.SelectedItem.ToString();
            objDOROLE_MANAGEMENT.NextApprisalDue = dtpNextAppraisalDue.Value;
            objDOROLE_MANAGEMENT.UpdatedDate = o.dtAddedOn;// dtpUpdatedDate.Value;


            objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT);
            MessageBox.Show(msg);

            ClearAll();

        }
        else
            MessageBox.Show("Please fill the remaining values :- " + must);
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
            txtODFunctions.Clear();
            dtpJoiningDate.Value = DateTime.Now;
            dtpNextAppraisalDue.Value = DateTime.Now;
            dtpUpdatedDate.Value = DateTime.Now;
            FillCombo();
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
                        frmSearchEmployeeInHR o = new frmSearchEmployeeInHR(dt,"Role_Management");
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
                HR.rptRole_Management cryRpt = new HR.rptRole_Management();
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

       
      
      
    }
}

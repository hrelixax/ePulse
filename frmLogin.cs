using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using System.Configuration;
namespace SpecalistHospitalSystem
{
    public partial class frmLogin : Form
    {
        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOROLE_MANAGEMENT objDOROLE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALROLE_MANAGEMENT objDALROLE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOLogin_Emp_Details objDOLogin_Emp_Details;
        DALSpecalistHospitalSystem.DALLogin_Emp_Details objDALLogin_Emp_Details;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        public int Public_LoginID;
        
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    timer1.Enabled = true;                            
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}


            #region check Serial key
            string Input_SerialKey = ConfigurationSettings.AppSettings["SerialKey"];
            frmGetUniqueID obj = new frmGetUniqueID();
            string Machine_Key = obj.getUniqueID("C");
            //string Machine_Key = obj.GenerateMachineKey();

            string Calculated_SerialKey = obj.GetEncryptCode(Machine_Key);
            if (Input_SerialKey == Calculated_SerialKey)
            {
                //MessageBox.Show("OK");
                timer1.Enabled = true;
            }

            else
                MessageBox.Show("Update Serial Key.");


            #endregion
        }

        private void CheckLogin()
        {
            string username;
            string password;


            objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
            objDALLogin = new DALSpecalistHospitalSystem.DALLogin();


            username = txtUsername.Text;
            password = txtPassword.Text;
            int usertype;

            //NEW

            objDOLogin.username = username;
            objDOLogin.password = password;
            objDOLogin.Flag = 10;//loginstatus is added in this flag...
            
            DataTable dt = objDALLogin.Load(objDOLogin).Tables[0];
            int i = dt.Rows.Count;
            if (i == 1)
            {
                //used for all forms[i.e.public EmpId]
                Properties.Settings.Default.LoginEmpID = Convert.ToInt32(dt.Rows[0]["EmpId"]);
                Properties.Settings.Default.Save(); 

                //find Employee Name
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee.EmpId = Properties.Settings.Default.LoginEmpID;
                objDOMaster_Employee.Flag=6;
                DataTable dtMaster_Employee=objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                string Emp_Name=dtMaster_Employee.Rows[0]["Name"].ToString();

                Public_LoginID = Convert.ToInt32(dt.Rows[0]["LoginID"]);
                //for Login_Emp_Details table
                //inserting new entry
                objDOLogin_Emp_Details = new DOSpecalistHospitalSystem.DOLogin_Emp_Details();
                objDALLogin_Emp_Details = new DALSpecalistHospitalSystem.DALLogin_Emp_Details();

                int MaxCount = Convert.ToInt32(objDALLogin_Emp_Details.GetMaxCount());
                objDOLogin_Emp_Details.ID = MaxCount;
                objDOLogin_Emp_Details.LoginID = Convert.ToInt32(dt.Rows[0]["LoginID"]);
                objDOLogin_Emp_Details.LogInTime = System.DateTime.Now;
                objDOLogin_Emp_Details.LogOutTime = System.DateTime.Now;
                objDOLogin_Emp_Details.Flag = 1;
                objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details);

                //for main page

                //Find user type using 
                objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
                objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
                objDOROLE_MANAGEMENT.Emp_ID = Properties.Settings.Default.LoginEmpID;
                objDOROLE_MANAGEMENT.Flag = 6;
                DataTable dtMasterRole = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
                if (dtMasterRole.Rows.Count > 0)
                {
                    progressBar1.Visible = false;

                    usertype = Convert.ToInt32(dtMasterRole.Rows[0]["PrimaryRole"]);

                    UpdateLoginStatus(Public_LoginID,"ON");
                    //usertype = dt.Rows[0]["UserType"].ToString();
                    frmMain o = new frmMain(Public_LoginID, MaxCount, usertype, username, Emp_Name);//here MaxCount is used as ID of Login_Emp_Details table
                    o.Show();
                    
                }
                //this.Close();
                else
                {
                    MessageBox.Show("Primary or Secondary Role is not assign to you.");
                }
            }
            else
            {
                MessageBox.Show("Invalid Entry!!!");
                txtUsername.Focus();
            }

            txtUsername.Clear();
            txtPassword.Clear();
        }

        public void UpdateLoginStatus(int LOGIN_ID,string LoginStatus)
        {
            try
            {
                #region update LoginStatus in Login Table...
                objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
                objDOLogin.LoginID = LOGIN_ID;
                objDOLogin.Flag = 8;
                DataTable dt = objDALLogin.Load(objDOLogin).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (LoginStatus == "OFF" && dt.Rows[0]["LoginStatus"].ToString() == "OFF")
                    {

                    }
                    else
                    {
                        objDOLogin.LoginID = Convert.ToInt32(dt.Rows[0]["LoginID"]);
                        objDOLogin.EmpId = Convert.ToInt32(dt.Rows[0]["EmpId"]);
                        objDOLogin.username = (dt.Rows[0]["username"]).ToString();
                        objDOLogin.password = (dt.Rows[0]["password"]).ToString();
                        objDOLogin.LoginStatus = LoginStatus;
                        objDOLogin.Flag = 2;
                        objDALLogin.Load(objDOLogin);

                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            #region Auto Complete Property
            ArrayList ListArray = new ArrayList();
            objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
            objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
            objDOLogin.Flag = 9;
            DataTable dtL = objDALLogin.Load(objDOLogin).Tables[0];
            for (int i = 0; i < dtL.Rows.Count; i++)
                namesCollection.Add(dtL.Rows[i]["username"].ToString());
            
            txtUsername.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtUsername.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtUsername.AutoCompleteCustomSource = namesCollection;
            #endregion
            txtUsername.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value == 0)
                progressBar1.Visible = true;
            if (progressBar1.Value == 100)
            {
                timer1.Enabled = false;
                progressBar1.Visible = false;
                progressBar1.Value =0;
                CheckLogin();
            }
            else
                progressBar1.Value = progressBar1.Value + 5;    
        }

        private void lblHospitalName_Click(object sender, EventArgs e)
        {

        }

       

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)// OR use this --->if (e.KeyChar == (char)Keys.Return)                
            {
                btnLogin_Click(sender, e);
            }
        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Timer_SystemDateTime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = System.DateTime.Now.ToString();
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {            

                UpdateLoginStatus(Public_LoginID, "OFF");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LLClearLoginStatus_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void LLSetting_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            try 
	        {

                frmSetConnectionString o = new frmSetConnectionString();
                o.ShowDialog();

                //objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                //objDALLogin = new DALSpecalistHospitalSystem.DALLogin();


                //objDOLogin.username = txtUsername.Text;
                //objDOLogin.password = txtPassword.Text;
                //objDOLogin.Flag = 4;//loginstatus is added in this flag...

                //DataTable dt = objDALLogin.Load(objDOLogin).Tables[0];
                //int i = dt.Rows.Count;
                //int usertype = 0;
                //if (i == 1)
                //{
                //    int EmpID = Convert.ToInt32(dt.Rows[0]["EmpId"]);
                //    Public_LoginID = EmpID;
                //    //Find user type using 
                //    objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
                //    objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
                //    objDOROLE_MANAGEMENT.Emp_ID = EmpID;
                //    objDOROLE_MANAGEMENT.Flag = 6;
                //    DataTable dtMasterRole = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
                //    if (dtMasterRole.Rows.Count > 0)
                //    {
                //        usertype = Convert.ToInt32(dtMasterRole.Rows[0]["PrimaryRole"]);
                //    }
                //    if (usertype == 1 || usertype == 2)
                //    {
                //        frmSetConnectionString o = new frmSetConnectionString();
                //        o.ShowDialog();
                //    }
                //    else
                //    {
                //        MessageBox.Show("You are not authorised persion to change setting...");
                //    }
                //}
                //else
                //{
                //    MessageBox.Show("Invalid Login.");
                //}
	        }
	        catch (Exception ex)
	        {
		        MessageBox.Show(ex.ToString());
	        }
        
        
        }

        private void LLGetUniqueID_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmGetUniqueID o = new frmGetUniqueID();
            o.Show();
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

      
    

     
        

        

    }
}

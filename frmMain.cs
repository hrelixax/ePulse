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
using System.IO;
using System.Diagnostics;
using SpecalistHospitalSystem.MasterTables;
namespace SpecalistHospitalSystem
{
    public partial class frmMain : Form
    {
        DOSpecalistHospitalSystem.DOLogin_Emp_Details objDOLogin_Emp_Details;
        DALSpecalistHospitalSystem.DALLogin_Emp_Details objDALLogin_Emp_Details;

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DOROLE_MANAGEMENT objDOROLE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALROLE_MANAGEMENT objDALROLE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOImportant_Notes objDOImportant_Notes;
        DALSpecalistHospitalSystem.DALImportant_Notes objDALImportant_Notes;

        public int Public_LoginID;//for logout and changing password
        public int Public_Login_Emp_Details_ID;//for updation
        private int Public_Emp_ID;
        private int xPos;
        private int yPos;
        private string[] Month_Name;
        private int cc;
        private int intPosition;
        private int Scrolling_Count;

        public frmMain()
        {
            InitializeComponent();            
        }
        //old 
        public frmMain(int LoginID, int ID, int usertype, string username, string Emp_Name)//give access wrt usertype
        {       
            InitializeComponent();

            #region Month
            Month_Name=new string[13];
            Month_Name[1] = "January";
            Month_Name[2] = "February";
            Month_Name[3] = "March";
            Month_Name[4] = "April";
            Month_Name[5] = "May";
            Month_Name[6] = "June";
            Month_Name[7] = "July";
            Month_Name[8] = "August";
            Month_Name[9] = "September";
            Month_Name[10] = "October";
            Month_Name[11] = "November";
            Month_Name[12] = "December";

            cc = this.Width;

            #endregion

            this.Text = "Welcome : " + Emp_Name;

            Public_Emp_ID = Properties.Settings.Default.LoginEmpID;
            Public_LoginID = LoginID;
            Public_Login_Emp_Details_ID = ID;
            //Public_Login_Emp_Details_ID is used for btnLogOut_Click...

            ///wrt usertype give access to all tabs
            ///first make final list of usertype [i.e. primary role]


            #region Enable-Disable Modules Start
            if (usertype == 1 || usertype == 2)//for Admin Director OR Medical Director
            {
                //bydefault it is flase...
                linkLabelEdit.Visible = true;

                //keep all enable
            }
            else if (usertype == 3)
            {
                ttmRegistration.Enabled = true;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled=true;
                ttmAdmin.Enabled=true;
                   
                    ttmAdminReportMaster.Enabled = true;
                        ttmAdminReportMasterOPD.Enabled = false;
                        ttmAdminReportMasterIPD.Enabled = true;
                        ttmAdminReportMasterPRO.Enabled = false;
                        ttmAdminReportMasterBilling.Enabled = true;
                        ttmAdminReportMasterHR.Enabled = false;                   
                    ttmAdminMaster.Enabled = false;
                ttmHR.Enabled=true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled=true;
                ttmHelp.Enabled=true;
            }
            else if (usertype == 4)
            {
                ttmRegistration.Enabled = false;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled = true;
                    ttmBillingIPDBilling.Enabled = false;
                    ttmBillingPrintLabDetails.Enabled = true;
                    ttmBillingOldIPDBills.Enabled = false;
                    ttmBillingAttachmentReceipt.Enabled = false;
                    ttmBillingPendingIPDOrLabBillAmount.Enabled = false;
                    ttmBillingBankDeposition.Enabled = false;
                ttmAdmin.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;
            }
            else if (usertype == 5)
            {
                ttmRegistration.Enabled = false;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = false;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = true;
                  
                    ttmAdminReportMaster.Enabled = true;
                        ttmAdminReportMasterOPD.Enabled = false;
                        ttmAdminReportMasterIPD.Enabled = false;
                        ttmAdminReportMasterPRO.Enabled = true;
                        ttmAdminReportMasterBilling.Enabled = false;
                        ttmAdminReportMasterHR.Enabled = false;
                    ttmAdminMaster.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = true;
                ttmHelp.Enabled = true;
            }
            else if (usertype == 6)
            {
                ttmRegistration.Enabled = true;
                ttmOPD.Enabled = true;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = true;
                   
                    ttmAdminReportMaster.Enabled = true;
                        ttmAdminReportMasterOPD.Enabled = false;
                        ttmAdminReportMasterIPD.Enabled = false;
                        ttmAdminReportMasterPRO.Enabled = false;
                        ttmAdminReportMasterBilling.Enabled = false;
                        ttmAdminReportMasterHR.Enabled = true;
                    ttmAdminMaster.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = true;
                ttmHelp.Enabled = true;

            }
            else if (usertype == 7 || usertype == 8 || usertype == 9)
            {

                ttmRegistration.Enabled = false;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;

            }
            else if (usertype == 10)
            {
                ttmRegistration.Enabled = true;
                ttmOPD.Enabled = true;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;
            }
            else if (usertype == 11)
            {

                ttmRegistration.Enabled = false;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = false;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;
            }
            else if (usertype == 12)
            {
                ttmRegistration.Enabled = true;
                ttmOPD.Enabled = true;
                ttmIPD.Enabled = false;
                ttmBilling.Enabled = false;
                ttmAdmin.Enabled = true;
                    
                    ttmAdminReportMaster.Enabled = true;
                        ttmAdminReportMasterOPD.Enabled = true;                            
                        ttmAdminReportMasterIPD.Enabled = true;
                            ttmAdminReportMasterIPDIPDBillingSummary.Enabled = false;
                            ttmAdminReportMasterIPDDailyAdmissionReport.Enabled = false;
                            ttmAdminReportMasterIPDSurgicalProceduresSummary.Enabled = false;
                            ttmAdminReportMasterIPDConsultantVisitSummary.Enabled = false;
                            ttmAdminReportMasterIPDOPDAndIPDLabSummary.Enabled = false;
                            ttmAdminReportMasterIPDFollowUpDateReport.Enabled = true;
                            ttmAdminReportMasterIPDIPDOutstandingReport.Enabled = false;
                            ttmAdminReportMasterPRO.Enabled = false;
                            ttmAdminReportMasterBilling.Enabled = false;
                            ttmAdminReportMasterHR.Enabled = false;
                        ttmAdminMaster.Enabled = false;
                ttmHR.Enabled = true;
                        ttmHRLogin.Enabled = false;
                        ttmHREmployee.Enabled = false;
                        ttmHREmployeeManagement.Enabled = false;
                        ttmHRRoleManagement.Enabled = false;
                        ttmHRLeaveApplication.Enabled = true;
                        ttmHRLeaveApproval.Enabled = false;
                        
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;
            }
            else if (usertype == 13)
            {

                ttmRegistration.Enabled = true;
                ttmOPD.Enabled = false;
                ttmIPD.Enabled = true;
                ttmBilling.Enabled = true;
                ttmAdmin.Enabled = true;
                   
                    ttmAdminReportMaster.Enabled = true;
                        ttmAdminReportMasterOPD.Enabled = false;
                        ttmAdminReportMasterIPD.Enabled = true;
                        ttmAdminReportMasterPRO.Enabled = false;
                        ttmAdminReportMasterBilling.Enabled = true;
                        ttmAdminReportMasterHR.Enabled = false;
                    ttmAdminMaster.Enabled = false;
                ttmHR.Enabled = true;
                    ttmHRLogin.Enabled = false;
                    ttmHREmployee.Enabled = false;
                    ttmHREmployeeManagement.Enabled = false;
                    ttmHRRoleManagement.Enabled = false;
                    ttmHRLeaveApplication.Enabled = true;
                    ttmHRLeaveApproval.Enabled = false;
                    
                ttmPRO.Enabled = false;
                ttmHelp.Enabled = true;
            }
        }
            #endregion Enable-Disable Modules End


        private void ttmExit_Click(object sender, EventArgs e)
        {
            try
            {

                //for Login_Emp_Details table
                //updating old entry
                objDOLogin_Emp_Details = new DOSpecalistHospitalSystem.DOLogin_Emp_Details();
                objDALLogin_Emp_Details = new DALSpecalistHospitalSystem.DALLogin_Emp_Details();


                objDOLogin_Emp_Details.ID = Public_Login_Emp_Details_ID;
                objDOLogin_Emp_Details.Flag = 5;
                DataTable dtLogin_Emp_Details = objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details).Tables[0];


                objDOLogin_Emp_Details.LoginID = Convert.ToInt32(dtLogin_Emp_Details.Rows[0]["LoginID"]);
                objDOLogin_Emp_Details.LogInTime = Convert.ToDateTime(dtLogin_Emp_Details.Rows[0]["LogInTime"]);
                objDOLogin_Emp_Details.LogOutTime = System.DateTime.Now;
                objDOLogin_Emp_Details.Flag = 2;
                objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

 

        private void timer1_Tick(object sender, EventArgs e)
        {                           
                lblTime.Text = System.DateTime.Now.ToString();         
        }

      

        private void ttmRegistrationIntroduction_Click(object sender, EventArgs e)
        {
            try
            {
                //frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmRegistration o = new frmRegistration();           
                o.Show();
             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmRegistrationOPDBilling_Click(object sender, EventArgs e)
        {
            try
            {
                //frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmOPDBillingInfo o = new frmOPDBillingInfo();              
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmOPDOPD_Click(object sender, EventArgs e)
        {
              try
              {
                  // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                  //frmOPD o = new frmOPD();
                  frmOPDDoctor o = new frmOPDDoctor();
                  o.Show();
              }
              catch (Exception ex)
              {
                  MessageBox.Show(ex.ToString());
              }
        }

        private void ttmOPDOPDHistory_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmOPDHistory o = new frmOPDHistory();             
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmAdminReportMasterOPDOPDSUMMARY_Click(object sender, EventArgs e)
        {
             try
             {
                 // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                 frmOPDSummary o = new frmOPDSummary();              
                 o.Show();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
        }

      

        private void ttmAdminMasterReferredDoctors_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmMaster_ReferredDoc o = new frmMaster_ReferredDoc();              
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmAdminMasterConsultant_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmMaster_Consultant o = new frmMaster_Consultant();               
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmAdminMasterLabTests_Click(object sender, EventArgs e)
        {
            try
            {

                frmMaster_LabTests o = new frmMaster_LabTests();
                //frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;                
                o.Show();
             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       

        private void ttmAdminMasterProcedures_Click(object sender, EventArgs e)
        {
            frmMaster_Procedures o = new frmMaster_Procedures();     
            o.Show();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            try
            {
                //for Login_Emp_Details table
                //updating old entry
                objDOLogin_Emp_Details = new DOSpecalistHospitalSystem.DOLogin_Emp_Details();
                objDALLogin_Emp_Details = new DALSpecalistHospitalSystem.DALLogin_Emp_Details();

                objDOLogin_Emp_Details.ID = Public_Login_Emp_Details_ID;
                objDOLogin_Emp_Details.Flag = 5;
                DataTable dtLogin_Emp_Details = objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details).Tables[0];

                objDOLogin_Emp_Details.LoginID = Convert.ToInt32(dtLogin_Emp_Details.Rows[0]["LoginID"]);
                objDOLogin_Emp_Details.LogInTime = Convert.ToDateTime(dtLogin_Emp_Details.Rows[0]["LogInTime"]);
                objDOLogin_Emp_Details.LogOutTime = System.DateTime.Now;
                objDOLogin_Emp_Details.Flag = 2;
                objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details);

                this.Close();            
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

       
        private void ttmAdminMasterSurgicalProcedures_Click(object sender, EventArgs e)
        {
            frmMaster_SurgicalProcedures o = new frmMaster_SurgicalProcedures();   
            o.Show();
        }

        private void ttmAdminMasterRadiologyTests_Click(object sender, EventArgs e)
        {
            frmMaster_RadiologyTests o = new frmMaster_RadiologyTests();       
            o.Show();
        }

        private void ttmRegistrationOPDList_Click(object sender, EventArgs e)
        {
            frmOPDList o = new frmOPDList();          
            o.Show();
        }

        private void ttmAccountantIPDBilling_Click(object sender, EventArgs e)
        {
            frmIPDBilling o = new frmIPDBilling();          
            o.Show();
        }

        private void ttmSearchPatient_Click_1(object sender, EventArgs e)
        {
            frmSearchPatientForMasterForm o = new frmSearchPatientForMasterForm();       
            o.Show();
        }

        private void ttmIPDPatientInfo_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;

            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            frmSearchPatient o = new frmSearchPatient(dt, 1,"IPD","Patient Info");         
            o.Show();
            //IPD.frmIPDScreen obj = new IPD.frmIPDScreen();
            //obj.Show();
        }

        private void ttmIPDDailyProcedure_Click(object sender, EventArgs e)
        {
            frmIPDMain o = new frmIPDMain();           
            o.Show();
        }

        private void ttmAdminMasterDrugAndDisposable_Click(object sender, EventArgs e)
        {
            frmMasterDrugsAndDisposables o = new frmMasterDrugsAndDisposables();          
            o.Show();
        }

        private void ttmAdminMasterAnaesthesia_Click(object sender, EventArgs e)
        {
            frmMasterAnaesthesia o = new frmMasterAnaesthesia();         
            o.Show();
        }
       
        private void txtPassword_Enter(object sender, EventArgs e)
        {
            txtPassword.Clear();
        }       

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                LLChangePassword.Visible = false;
                LLLogout.Visible = false;               
                txtPassword.Visible = true;
                btnSave.Visible = true;
                btnCancel.Visible = true;
                txtPassword.Focus();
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
                if (Str.Length >= 5)//checking length...
                {
                    //check int and char in str...
                    bool Flag_Num = false;
                    bool Flag_Char = false;
                    bool Flag_Final = false;

                    foreach (var ch in Str)
                    {
                        if ((!Flag_Num) && (char.IsNumber(ch)))
                        {
                            Flag_Num = true;
                        }
                        if ((!Flag_Char) && (char.IsLetter(ch)))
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
                    else if (!Flag_Num)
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
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (CheckPassword(txtPassword.Text))
            {
                objDOLogin = new DOSpecalistHospitalSystem.DOLogin();
                objDALLogin = new DALSpecalistHospitalSystem.DALLogin();
                objDOLogin.LoginID = Public_LoginID;
                objDOLogin.Flag = 8;
                DataTable dtLogin = objDALLogin.Load(objDOLogin).Tables[0];
                objDOLogin.LoginID = Public_LoginID;
                objDOLogin.EmpId = Convert.ToInt32(dtLogin.Rows[0]["EmpId"]);
                objDOLogin.username = dtLogin.Rows[0]["username"].ToString();
                objDOLogin.password = txtPassword.Text;
                objDOLogin.Flag = 2;
                objDALLogin.Load(objDOLogin);

                LLChangePassword.Visible = true;
                LLLogout.Visible = true;

                txtPassword.Visible = false;
                btnSave.Visible = false;
                btnCancel.Visible = false;

                //btnChangePassword.Visible = true;
                //btnLogOut.Visible = true;        
            }
            else
            {

            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            LLChangePassword.Visible = true;
            LLLogout.Visible = true;

            //btnChangePassword.Visible = true;
            //btnLogOut.Visible = true;

            txtPassword.Visible = false;
            btnSave.Visible = false;
            btnCancel.Visible = false;
        }

        private void ttmIPDDischarge_Click(object sender, EventArgs e)
        {
            frmIPDDischarge o = new frmIPDDischarge();       
            o.Show();
        }

        private void ttmRegistrationIPDPatientInfo_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;

            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            frmSearchPatient o = new frmSearchPatient(dt, 1111,"Registration","IPD Patient Info");//Here 1111 means only showing grid data[i.e.No Updations]        
            o.Show();
        }

        private void ttmAdminMasterRoomSegment_Click(object sender, EventArgs e)
        {
            frmMaster_RoomSegment o = new frmMaster_RoomSegment();        
            o.Show();
        }

  

        private void ttmAdminReportMasterIPDDailyAdmissionReport_Click(object sender, EventArgs e)
        {
            frmDailyAdmissionReport o = new frmDailyAdmissionReport("DAILY ADMISSION REPORT");       
            o.Show();
        }

        private void ttmAdminReportMasterIPDSurgicalProceduresSummary_Click(object sender, EventArgs e)
        {
            frmSurgicalProceduresSummary o = new frmSurgicalProceduresSummary();         
            o.Show();
        }

        private void ttmAdminReportMasterIPDConsultantVisitSummary_Click(object sender, EventArgs e)
        {
            frmConsultantVisitsSummary o = new frmConsultantVisitsSummary();         
            o.Show();
        }

        private void ttmAdminMasterOPDSurgicalProcedures_Click(object sender, EventArgs e)
        {
            frmOPDSurgicalProcedures o = new frmOPDSurgicalProcedures();
       
            o.Show();
        }

        private void ttmAdminMasterEmergencyCharges_Click(object sender, EventArgs e)
        {
            frmMaster_Emergency_Charges o = new frmMaster_Emergency_Charges();
            o.Show();
        }

        private void ttmAdminMasterAdministration_Charges_Percentage_Click(object sender, EventArgs e)
        {
            frmMaster_Administration_Charges_Percentage o = new frmMaster_Administration_Charges_Percentage();
            o.Show();
        }

    
        private void ttmAccountantOldIPDBills_Click(object sender, EventArgs e)
        {
            frmOldIPDBills o = new frmOldIPDBills();
            o.Show();
        }


        private void ttmIPDOldDischargeSummary_Click(object sender, EventArgs e)
        {
            frmOldDischargeSummary o = new frmOldDischargeSummary();
            o.Show();
        }

        private void ttmAdminMasteVisitingConsultant_Click(object sender, EventArgs e)
        {
            frmMaster_VisitingConsultant o = new frmMaster_VisitingConsultant();
            o.Show();
        }

        private void ttmAdminMasteAdmissionType_Click(object sender, EventArgs e)
        {
            frmMaster_AdmissionType o = new frmMaster_AdmissionType();
            o.Show();
        }

        private void ttmRegistrationIPDRegistration_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 11;//this is only for not registered in IPD

            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            frmSearchPatient o = new frmSearchPatient(dt, 11, "Registration", " IPD Registration");//this is only for not registered in IPD        
            o.Show();
        }

        private void ttmAccountAttachment_Receipt_Click(object sender, EventArgs e)
        {          
            frmAttachment_Receipt o = new frmAttachment_Receipt();
            o.Show();
        }

        private void ttmAdminReportMasterIPDDailyProcedureSummary_Click(object sender, EventArgs e)
        {
            frmDailyAdmissionReport o = new frmDailyAdmissionReport("DAILY PROCEDURE SUMMARY REPORT");
            o.Show();
        }

        private void ttmAccountantBankDeposition_Click(object sender, EventArgs e)
        {
            frmBankDeposition o = new frmBankDeposition();
            o.Show();
        }

        private void ttmPROMedicalCamp_Click(object sender, EventArgs e)
        {            
            frmMaster_Medical_Camp o = new frmMaster_Medical_Camp();
            o.Show();
        }

        private void ttmPROCallEntry_Click(object sender, EventArgs e)
        {
            frmMaster_Call_Entry o = new frmMaster_Call_Entry();         
            o.Show();
        }     

        private void ttmAdminReportMasterPROCallSummary_Click(object sender, EventArgs e)
        {
            frmPrint_Reprot o = new frmPrint_Reprot("Call Entry");
            o.Show();
        }

        private void ttmAdminReportMasterPROMedicalCampSummary_Click(object sender, EventArgs e)
        {
            frmPrint_Reprot o = new frmPrint_Reprot("Medical Camp");
            o.Show();
        }

        private void ttmHRRoleManagement_Click(object sender, EventArgs e)
        {
            frmRole_Management o = new frmRole_Management();
            o.Show();
        }

     

        private void ttmAdminReportMasterOPDBalanceReport_Click(object sender, EventArgs e)
        {
            frmOPDLABBalance obj = new frmOPDLABBalance();
            obj.Show();
        }

      
      
        private void ttmAdminReportMasterAccountsBankDeposition_Click(object sender, EventArgs e)
        {
            frmrptBankDeposition o = new frmrptBankDeposition();
            o.Show();
        }

        private void ttmAdminReportMasterOPDFollowUpDateReport_Click(object sender, EventArgs e)
        {
            frmFollowUpDate o = new frmFollowUpDate("OPD");
            o.Show();
            
        }

        private void ttmAdminReportMasterIPDFollowUpDateReport_Click(object sender, EventArgs e)
        {
            frmFollowUpDate o = new frmFollowUpDate("IPD");
            o.Show();
        }

        private void ttmAdminReportMasterIPDIPDOutstandingReport_Click(object sender, EventArgs e)
        {
            frmIPDOutstanding o = new frmIPDOutstanding();
            o.Show();
        }

        private void AccountPendingIPDOrLabBillAmount_Click(object sender, EventArgs e)
        {
            frmPending_Payments_IPD_Lab_PrintFill o = new frmPending_Payments_IPD_Lab_PrintFill();
            o.Show();
        }

        private void ttmHREmployeeManagement_Click(object sender, EventArgs e)
        {
            frmEmployee_Management o = new frmEmployee_Management();
            o.Show();
        }

        private void ttmHRLeaveApplication_Click(object sender, EventArgs e)
        {
            frmLeave_Application_List o = new frmLeave_Application_List(Public_Emp_ID);
            o.Show();
        }

      

        private void ttmAdminReportMasterHRLeaveSummary_Click(object sender, EventArgs e)
        {
            objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
            objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
            objDOROLE_MANAGEMENT.Emp_ID = Public_Emp_ID;
            objDOROLE_MANAGEMENT.Flag = 7;
            DataTable dtROLE_MANAGEMENT = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
            if (dtROLE_MANAGEMENT.Rows.Count > 0)
            {
                frmLeave_Approved_Summary o = new frmLeave_Approved_Summary(Public_Emp_ID,1);//pass 1 for special EmpID
                o.Show();                                                                    //show all emp data
            }
            else
            {
                frmLeave_Approved_Summary o = new frmLeave_Approved_Summary(Public_Emp_ID, 0);//pass 0 for other EmpID
                o.Show();                                                                     //show limited data
            }

        }

    

       

        private void ttmHRLeaveApproval_Click(object sender, EventArgs e)
        {
            //if emp_ID is in (Admin Director,Medical Director)
            //then show "frmLeaveApprovalList"
            //else show "frmLeave_Approval"


            objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
            objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
            objDOROLE_MANAGEMENT.Emp_ID = Public_Emp_ID;
            objDOROLE_MANAGEMENT.Flag = 7;
            DataTable dtROLE_MANAGEMENT = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
            if (dtROLE_MANAGEMENT.Rows.Count > 0)
            {
                frmLeave_Approval_List o = new frmLeave_Approval_List(Public_Emp_ID);
                o.Show();
            }
            else
            {
                frmLeave_Approval o1 = new frmLeave_Approval(Public_Login_Emp_Details_ID);
                o1.Show();
            }
            
        }

        private void ttmAdminReportMasterIPDIPDBillingSummary_Click(object sender, EventArgs e)
        {
            frmIPDSummary o = new frmIPDSummary();       
            o.Show();
        }

        private void LLChangePassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                LLChangePassword.Visible = false;
                LLLogout.Visible = false;

                txtPassword.Visible = true;
                btnSave.Visible = true;
                btnCancel.Visible = true;
                //txtPassword.Text = "Click Here";
                //txtPassword.Focus();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LLLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                //for Login_Emp_Details table
                //updating old entry
                objDOLogin_Emp_Details = new DOSpecalistHospitalSystem.DOLogin_Emp_Details();
                objDALLogin_Emp_Details = new DALSpecalistHospitalSystem.DALLogin_Emp_Details();

                objDOLogin_Emp_Details.ID = Public_Login_Emp_Details_ID;
                objDOLogin_Emp_Details.Flag = 5;
                DataTable dtLogin_Emp_Details = objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details).Tables[0];

                objDOLogin_Emp_Details.LoginID = Convert.ToInt32(dtLogin_Emp_Details.Rows[0]["LoginID"]);
                objDOLogin_Emp_Details.LogInTime = Convert.ToDateTime(dtLogin_Emp_Details.Rows[0]["LogInTime"]);
                objDOLogin_Emp_Details.LogOutTime = System.DateTime.Now;
                objDOLogin_Emp_Details.Flag = 2;
                objDALLogin_Emp_Details.Load(objDOLogin_Emp_Details);
                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

     
        private void ttmAdminVendorManagement_Click(object sender, EventArgs e)
        {

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            Refresh_Scrolling_Text();
        }
        private void Refresh_Scrolling_Text()
        {
            objDOImportant_Notes = new DOSpecalistHospitalSystem.DOImportant_Notes();
            objDALImportant_Notes = new DALSpecalistHospitalSystem.DALImportant_Notes();

            objDOImportant_Notes.Month = Month_Name[DateTime.Now.Month];
            objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
            objDOImportant_Notes.Flag = 6;
            DataTable dt = objDALImportant_Notes.Load(objDOImportant_Notes).Tables[0];
            if (dt.Rows.Count > 0)
            {
                lblScrollingText.Text = dt.Rows[0]["Message"].ToString();
                txtScrollingText.Text = lblScrollingText.Text;
            }
            TimerForScrollingText.Start();
            xPos = this.Width;
            yPos = this.Height - 150;
        }
        private void ttmHREmployee_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmMaster_Employee o = new frmMaster_Employee();               
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmHRLogin_Click(object sender, EventArgs e)
        {
            frmMasterLogin o = new frmMasterLogin();          
            o.Show();
        }

        private void ttmAdminReportMasterBillingDailyCollection_Click(object sender, EventArgs e)
        {
            frmDailyCollection o = new frmDailyCollection();           
            o.Show();
        }

      
        private void ttmPurchaseMasterVendor_Click(object sender, EventArgs e)
        {
            frmMaster_Vendor_List o = new frmMaster_Vendor_List();
            o.Show();
        }

      

        private void ttmPurchaseProcurement_Click(object sender, EventArgs e)
        {
            frmProcurement_List o = new frmProcurement_List();
            o.Show();
        }

        private void TimerForScrollingText_Tick(object sender, EventArgs e)
        {
            Scrolling_Count++;
            if (Scrolling_Count == 5)
            {
                Refresh_Scrolling_Text();
            }
            if (xPos < -lblScrollingText.Text.Length * 5)
            {
                xPos = this.Width;
            }
            else
            {
                xPos = xPos - 5;
            }
            this.lblScrollingText.Location = new System.Drawing.Point(xPos, lblScrollingText.Location.Y); 
               
        }

        private void linkLabelForScrollingText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtScrollingText.Text = lblScrollingText.Text;

            linkLabelEdit.Visible = false;
            txtScrollingText.Visible = true;
            btnSaveScrollingText.Visible = true;
            btnCancelScrollingText.Visible = true;
        }

        private void btnSaveScrollingText_Click(object sender, EventArgs e)
        {
            try
            {
                objDOImportant_Notes = new DOSpecalistHospitalSystem.DOImportant_Notes();
                objDALImportant_Notes = new DALSpecalistHospitalSystem.DALImportant_Notes();
               
                objDOImportant_Notes.Month =Month_Name[DateTime.Now.Month] ;
                objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
                objDOImportant_Notes.Flag = 6;
                DataTable dt = objDALImportant_Notes.Load(objDOImportant_Notes).Tables[0];
                
                if (dt.Rows.Count > 0)
                {
                    objDOImportant_Notes.ID=Convert.ToInt32(dt.Rows[0]["ID"]);
                    objDOImportant_Notes.Flag = 2;
                }
                else
                {
                    objDOImportant_Notes.ID=objDALImportant_Notes.GetMaxCount();
                    objDOImportant_Notes.Flag = 1;
                }
                

                objDOImportant_Notes.Month = Month_Name[DateTime.Now.Month];
                objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
                objDOImportant_Notes.Message = txtScrollingText.Text;
                objDOImportant_Notes.Remark1 = "";
                objDOImportant_Notes.Remark2 = "";
                objDALImportant_Notes.Load(objDOImportant_Notes);


                lblScrollingText.Text = txtScrollingText.Text;

                linkLabelEdit.Visible = true;
                txtScrollingText.Visible = false;
                btnSaveScrollingText.Visible = false;
                btnCancelScrollingText.Visible = false;
                this.lblScrollingText.Location = new System.Drawing.Point(this.Width, lblScrollingText.Location.Y); 

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

           
        }

        private void btnCancelScrollingText_Click(object sender, EventArgs e)
        {

            linkLabelEdit.Visible = true;
            txtScrollingText.Visible = false;
            btnSaveScrollingText.Visible = false;
            btnCancelScrollingText.Visible = false;
        }

        private void ttmPurchaseVendorPayment_Click(object sender, EventArgs e)
        {
            frmVendor_Payment_List o = new frmVendor_Payment_List();
            o.Show();
        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ttmMasterMasterVendor_Click(object sender, EventArgs e)
        {
            frmMaster_Vendor_List o = new frmMaster_Vendor_List();
            o.Show();
        }

        private void ttmAdminReportMasterPurchaseVendorPaymentReport_Click(object sender, EventArgs e)
        {
            frmVendor_Payment_Reports o = new frmVendor_Payment_Reports();
            o.Show();
        }

   
        private void ttmAdminReportMasterPurchaseStockInventoryReport_Click(object sender, EventArgs e)
        {
            frmStock_Inventory_Report o = new frmStock_Inventory_Report();
            o.Show();
        }

     

        private void ttmPurchaseIssueAndCollection_Click(object sender, EventArgs e)
        {
            frmMaster_Issue_And_Collection_List o = new frmMaster_Issue_And_Collection_List();
            o.Show();
        }

        private void ttmPurchasePlaceDemand_Click(object sender, EventArgs e)
        {
            frmMaster_Demand_List o = new frmMaster_Demand_List();
            o.Show();       
        }

        private void ttmAdminReportMasterIPDOPDAndIPDLabSummary_Click(object sender, EventArgs e)
        {
            frmOPDAndIPDLABSummary o = new frmOPDAndIPDLABSummary("OPD And IPD Lab Summary");
            o.Show();
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                    frmLogin o = new frmLogin();
                    o.UpdateLoginStatus(Public_LoginID,"OFF");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmOPDUpdateANCRecords_Click(object sender, EventArgs e)
        {
            try
            {
                frmANCListOfOLDPatient o = new frmANCListOfOLDPatient();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmAdmin_Master_Login_Click(object sender, EventArgs e)
        {
            try
            {
                frmMasterLogin o = new frmMasterLogin();              
                o.Show();
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void ttmAdmin_Master_Employee_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmMaster_Employee o = new frmMaster_Employee();               
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmImmunisationRecord_Click(object sender, EventArgs e)
        {
            try
            {
                frmImmunisationList o = new frmImmunisationList();
                o.Show();
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void ttmHR_Click(object sender, EventArgs e)
        {

        }

       

        private void ttmAdminMasteStandardDischargeSummary_Click(object sender, EventArgs e)
        {
            frmStandardDischargeSummary o = new frmStandardDischargeSummary();
            o.Show();
        }

        private void ttmBillingManulIPDBilling_Click(object sender, EventArgs e)
        {
            frmManualIPDBillList o = new frmManualIPDBillList();
            o.Show();
        }

        private void ttmOPDOldSonographySummary_Click(object sender, EventArgs e)
        {
            frmOldSonographySummary o = new frmOldSonographySummary();
            o.Show();
        }

        private void ttmAdminMISReportIPDEDDReport_Click(object sender, EventArgs e)
        {
            frmEDDReportList o = new frmEDDReportList();
            o.Show();
        }

        private void ttmIPDUpdatePatientStatus_Click(object sender, EventArgs e)
        {
           
            frmUpdatePatientStatus o = new frmUpdatePatientStatus();          
            o.Show();
        }

        private void ttmHelp_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists("Help_ePULSE.chm"))
                    Process.Start("Help_ePULSE.chm");
                else
                    MessageBox.Show("File Not Exists. Contact Your Administrator.");
                //Process.Start(@"D:\Project_Docs\SSH_Docs\March_31\Revised.chm");               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmBillingPrintLabDetails_Click(object sender, EventArgs e)
        {
            frmPrintLabTestBill o = new frmPrintLabTestBill();
            o.Show();
        }

        private void ttmIPDDeliveryRegister_Click(object sender, EventArgs e)
        {
            frmDeliveryRegisterList o = new frmDeliveryRegisterList();
            o.Show();
        }

        private void ttmAdminMISReportIPDDeliveryReport_Click(object sender, EventArgs e)
        {
            frmDeliveryRegisterReportList o = new frmDeliveryRegisterReportList();
            o.Show();
        }

        private void ttmIPDPMCCommunicableDiseases_Click(object sender, EventArgs e)
        {
            frmPMC_CommunicableDiseasesModule o = new frmPMC_CommunicableDiseasesModule();
            o.Show();
        }

        private void ttmIPDPMCMTPCases_Click(object sender, EventArgs e)
        {
            frmPMC_MTP_Cases o = new frmPMC_MTP_Cases();
            o.Show();
        }

        private void ttmIPDHospitalManagementFumigationRecord_Click(object sender, EventArgs e)
        {
            frmHospManagement_FumigationRecord o = new frmHospManagement_FumigationRecord();
            o.Show();
        }

        private void ttmIPDHospitalManagementOTPreparationRecord_Click(object sender, EventArgs e)
        {
            frmHospManagement_OTPreparationRecord o = new frmHospManagement_OTPreparationRecord();
            o.Show();
        }

        private void ttmAdminMISReportsPMCCommunicableDieases_Click(object sender, EventArgs e)
        {
            frmCommunicableDiseasesList o = new frmCommunicableDiseasesList();
            o.Show();
        }

        private void ttmAdminMISReportsPMCMTPSummary_Click(object sender, EventArgs e)
        {
            frmMTPCasesReportList o = new frmMTPCasesReportList();
            o.Show();
        }

        private void ttmAdminReportMasterIPDFumigationRecord_Click(object sender, EventArgs e)
        {
            frmFumigationRecordList o = new frmFumigationRecordList();
            o.Show();
        }

        private void ttmAdminReportMasterIPDOTOperationRecord_Click(object sender, EventArgs e)
        {
            frmOTPreparationRecordList o = new frmOTPreparationRecordList();
            o.Show();
        }

        private void ttmRegistrationAttachOPDReports_Click(object sender, EventArgs e)
        {
            try
            {                
                frmAttachOPDReportsList o = new frmAttachOPDReportsList();                
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmOPDOldOPDReports_Click(object sender, EventArgs e)
        {
            try
            {
                frmOLDOPDReportsList o = new frmOLDOPDReportsList();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmRegistrationOldOPDAndLabReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                frmOldOPDAndLabReceipt o = new frmOldOPDAndLabReceipt();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmOPDOLDOPDCertificate_Click(object sender, EventArgs e)
        {
            frmOLD_OPD_Certificate_List o = new frmOLD_OPD_Certificate_List(); 
            o.Show();
        }

        private void ttmIPDOldIPDCertificate_Click(object sender, EventArgs e)
        {
            frmOLD_IPD_Certificate_List o = new frmOLD_IPD_Certificate_List();
            o.Show();
        }

        private void ttmBillingReferralConsultantPayment_Click(object sender, EventArgs e)
        {
            frmReferralPaymentModule o = new frmReferralPaymentModule();
            o.Show();
        }

        private void ttmBillingTDSDetails_Click(object sender, EventArgs e)
        {
            frmTDSDetails o = new frmTDSDetails();
            o.Show();
        }

        private void ttmAdminReportMasterBillingReferralConsultantPayment_Click(object sender, EventArgs e)
        {
            frmReferralPaymentSummaryList o = new frmReferralPaymentSummaryList();
            o.Show();
        }

        private void ttmAdminReportMasterBillingTDSDetails_Click(object sender, EventArgs e)
        {
            frmTDSDetailsSummaryList o = new frmTDSDetailsSummaryList();
            o.Show();
        }

        private void ttmAdminReportMasterBillingIPDExpenceSummary_Click(object sender, EventArgs e)
        {
            frmIPDExpenceSummary o = new frmIPDExpenceSummary();
            o.Show();
        }      

        private void ttmBillingDebitEntry_Click(object sender, EventArgs e)
        {
            frmExpenses o = new frmExpenses();
            o.Show();
        }
              

        private void ttmIPDPMCDHIS_Click(object sender, EventArgs e)
        {
            frmDHIS o = new frmDHIS();
            o.Show();
        }

        private void ttmAdminMISReportsPMCDHISSummary_Click(object sender, EventArgs e)
        {
            frmPMC_DHISList o = new frmPMC_DHISList();
            o.Show();
        }

        private void ttmAdminMasterDrugList_Click(object sender, EventArgs e)
        {
            try
            {
                //frmMaster_RoomSegment o = new frmMaster_RoomSegment();
                frmMaster_OPDDrugs o = new frmMaster_OPDDrugs();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void lblScrollingText_Click(object sender, EventArgs e)
        {

        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void ttmLab_Click(object sender, EventArgs e)
        {
            //try
            //{
                frmLab o = new frmLab();
                o.Show();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void ttmlabBilling_Click(object sender, EventArgs e)
        {
           

        }

        private void labBillingttm_Click(object sender, EventArgs e)
        {
            try
            {
                frmLabBillingInfo o = new frmLabBillingInfo();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btndashboardReg_Click(object sender, EventArgs e)
        {
            try
            {
                
                frmRegistration o = new frmRegistration();
                o.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDashboardConsultation_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                //frmOPD o = new frmOPD();
                frmOPDDoctor o = new frmOPDDoctor();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDashboardLabList_Click(object sender, EventArgs e)
        {
            try
            {
                frmLab o = new frmLab();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDashBoardOPDBilling_Click(object sender, EventArgs e)
        {
            try
            {
                //frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmOPDBillingInfo o = new frmOPDBillingInfo();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDashBoardLabBilling_Click(object sender, EventArgs e)
        {
            try
            {
                frmLabBillingInfo o = new frmLabBillingInfo();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void labSummaryReportMasterOPDLabSummary_Click(object sender, EventArgs e)
        {
            try
            {
                frmOPDLabSummary o = new frmOPDLabSummary();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ttmIPDPatientScreen_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 26;

            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            //frmSearchPatient o = new frmSearchPatient(dt, 1, "IPD", "Patient Info");
            //o.Show();
            IPD.frmIPDScreen obj = new IPD.frmIPDScreen();
            obj.Show();

        }

        private void ttmOPDScreen_Click(object sender, EventArgs e)
        {
            try
            {
                // frmMain.ActiveForm.WindowState = System.Windows.Forms.FormWindowState.Minimized;
                frmOPD o = new frmOPD();
               // frmOPDDoctor o = new frmOPDDoctor();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

       
      

      

       

      

      

     

   

     
    }
}

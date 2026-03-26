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
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmLicenceSchedule : Form
    {     
        public bool Public_Update=false;
     
       
        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
        DALSpecalistHospitalSystem.Validation objValidation;


        DOSpecalistHospitalSystem.DOLicenceSchedule objDOLicenceSchedule;
        DALSpecalistHospitalSystem.DALLicenceSchedule objDALLicenceSchedule;

        public void DeclareAllObj()
        {
            try
            {
                objDOLicenceSchedule = new DOSpecalistHospitalSystem.DOLicenceSchedule();
                objDALLicenceSchedule = new DALSpecalistHospitalSystem.DALLicenceSchedule();

                dtpLicenceIssueDate.Value = DateTime.Now;
                dtpLicenceValidDate.Value = DateTime.Now;
                dtpRenewalDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public frmLicenceSchedule()
        {
            try
            {
                InitializeComponent();
                DeclareAllObj();
                
                txtSearch.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }    
        }

        public frmLicenceSchedule(int ID)
        {
            try
            {
                InitializeComponent();

                Public_Update = true;
                DeclareAllObj();
                objDOLicenceSchedule.ID = ID;
                objDOLicenceSchedule.Flag =4;
                DataTable dt= objDALLicenceSchedule.Load(objDOLicenceSchedule).Tables[0];
                
                FillData(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void FillData(DataTable dt)
        {
            txtName.Text=dt.Rows[0]["Name"].ToString();
            txtOfficeOfIssuingAuthority.Text = dt.Rows[0]["OfficeOfIssuingAuthority"].ToString();
            txtIssuingOfficePost.Text = dt.Rows[0]["IssuingOfficePost"].ToString();
            txtIssuingOfficeAddress.Text = dt.Rows[0]["IssuingOfficeAddress"].ToString();
            txtCity.Text = dt.Rows[0]["City"].ToString();
            txtState.Text = dt.Rows[0]["State"].ToString();
            txtTeleNo1.Text = dt.Rows[0]["TeleNo1"].ToString();
            txtTeleNo2.Text = dt.Rows[0]["TeleNo2"].ToString();
            txtEmail.Text = dt.Rows[0]["Email"].ToString();
            dtpLicenceIssueDate.Value = Convert.ToDateTime(dt.Rows[0]["LicenceIssueDate"].ToString());
            dtpLicenceValidDate.Value = Convert.ToDateTime(dt.Rows[0]["LicenceValidDate"].ToString());
            dtpRenewalDate.Value = Convert.ToDateTime(dt.Rows[0]["RenewalDate"].ToString());
            txtRemark.Text = dt.Rows[0]["Remarks"].ToString();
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
                    objDOLicenceSchedule.Name = txtSearch.Text;
                    objDOLicenceSchedule.Flag = 6;

                    DataTable dt = objDALLicenceSchedule.Load(objDOLicenceSchedule).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmLicenceScheduleList o = new frmLicenceScheduleList(dt);
                        o.Show();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                         #region //for messagebox text [ i.e. "must" ]
                         string must = "";
                         if (txtName.Text == "")
                         {
                             must = "Name";
                             txtName.BackColor = Color.Salmon;
                         }
                         else
                             txtName.BackColor = Color.White;

                         //if (txtMName.Text == "")
                         //{
                         //    must += " MiddleName";
                         //    txtMName.BackColor = Color.Salmon;
                         //}
                         //else
                         //    txtMName.BackColor = Color.White;

                         if (txtOfficeOfIssuingAuthority.Text == "")
                         {
                             must += " Office Of Issuing Authority";
                             txtOfficeOfIssuingAuthority.BackColor = Color.Salmon;
                         }
                         else
                             txtOfficeOfIssuingAuthority.BackColor = Color.White;

                         if (txtIssuingOfficeAddress.Text == "")
                         {
                             must += " Issuing Office Address";
                             txtIssuingOfficeAddress.BackColor = Color.Salmon;
                         }
                         else
                             txtIssuingOfficeAddress.BackColor = Color.White;
                         
                       
                         if (txtIssuingOfficeAddress.Text == "")
                         {
                             must += " Issuing Office Address";
                             txtIssuingOfficeAddress.BackColor = Color.Salmon;
                         }
                         else
                             txtIssuingOfficeAddress.BackColor = Color.White;

                         if (txtCity.Text == "")
                         {
                             must += " City";
                             txtCity.BackColor = Color.Salmon;
                         }
                         else
                             txtCity.BackColor = Color.White;

                         if (txtState.Text == "")
                         {
                             must += " State";
                             txtState.BackColor = Color.Salmon;
                         }
                         else
                             txtState.BackColor = Color.White;

                         if (txtTeleNo1.Text == "")
                         {
                             must += " Tele No. 1";
                             txtTeleNo1.BackColor = Color.Salmon;
                         }
                         else
                             txtTeleNo1.BackColor = Color.White;

                         if (txtTeleNo2.Text == "")
                         {
                             must += " Tele No. 2";
                             txtTeleNo2.BackColor = Color.Salmon;
                         }
                         else
                             txtTeleNo2.BackColor = Color.White;

                       
                     

                         #endregion
                         if (must == "")
                         {

                             string msg = "Record Added Successfully...";
                             //For PatientIntro Table
                             //objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                             //objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();


                             objDOLicenceSchedule.Name = txtName.Text;
                             objDOLicenceSchedule.OfficeOfIssuingAuthority = txtOfficeOfIssuingAuthority.Text;
                             objDOLicenceSchedule.IssuingOfficePost = txtIssuingOfficePost.Text;
                             objDOLicenceSchedule.IssuingOfficeAddress = txtIssuingOfficeAddress.Text;
                             objDOLicenceSchedule.City = txtCity.Text;
                             objDOLicenceSchedule.State = txtState.Text;
                             objDOLicenceSchedule.TeleNo1 = txtTeleNo1.Text;
                             objDOLicenceSchedule.TeleNo2 = txtTeleNo2.Text;
                             
                             objDOLicenceSchedule.Email = txtEmail.Text;

                             objDOLicenceSchedule.LicenceIssueDate = dtpLicenceIssueDate.Value;
                             objDOLicenceSchedule.LicenceValidDate = dtpLicenceValidDate.Value;
                             objDOLicenceSchedule.RenewalDate = dtpRenewalDate.Value;
                             objDOLicenceSchedule.Remarks = txtRemark.Text;

                             if (Public_Update)
                             {
                                 msg = "Record Updated Successfully...";                                 
                                 objDOLicenceSchedule.Flag = 2;//for update                  
                             }
                             else
                             {
                                 int MaxCount = Convert.ToInt32(objDALLicenceSchedule.GetMaxCount());
                                 objDOLicenceSchedule.ID = MaxCount;                                 
                                 objDOLicenceSchedule.Flag = 1;//for insert
                             }
                          
                             //Load
                             objDALLicenceSchedule.Load(objDOLicenceSchedule);
                             
                             MessageBox.Show(msg);
                         
                         }
                         else
                             MessageBox.Show("Please fill the remaining values :- " + must);
                     
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }          
     
   
        private void txtName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtName.Text != "")
                {
                    char[] a = txtName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtOfficeOfIssuingAuthority_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtOfficeOfIssuingAuthority.Text != "")
                {
                    char[] a = txtOfficeOfIssuingAuthority.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtOfficeOfIssuingAuthority.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtIssuingOfficePost_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtIssuingOfficePost.Text != "")
                {
                    char[] a = txtIssuingOfficePost.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtIssuingOfficePost.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtIssuingOfficeAddress_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtIssuingOfficeAddress.Text != "")
                {
                    char[] a = txtIssuingOfficeAddress.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtIssuingOfficeAddress.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtCity_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtCity.Text != "")
                {
                    char[] a = txtCity.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtCity.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtState_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtState.Text != "")
                {
                    char[] a = txtState.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtState.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtRemark_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtRemark.Text != "")
                {
                    char[] a = txtRemark.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtRemark.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmLicenceSchedule_Load(object sender, EventArgs e)
        {
           
        }
     
        private void btnPrintList_Click(object sender, EventArgs e)
        {
            try
            {

                //2 for Login to server
                //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
                Reports.Master_Reports.rptLicenceSchedule cryRpt = new Reports.Master_Reports.rptLicenceSchedule();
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

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            try
            {
                Public_Update = false;

                txtName.Text = "";
                txtOfficeOfIssuingAuthority.Text = "";
                txtIssuingOfficePost.Text = "";
                txtIssuingOfficeAddress.Text = "";
                txtCity.Text = "Pune";
                txtState.Text = "Maharashtra";
                txtTeleNo1.Text = "";
                txtTeleNo2.Text = "";
                txtEmail.Text = "";
                dtpLicenceIssueDate.Value = DateTime.Now;
                dtpLicenceValidDate.Value = DateTime.Now;
                dtpRenewalDate.Value = DateTime.Now;
                txtRemark.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


    }
}

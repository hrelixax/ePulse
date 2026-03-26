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
    public partial class frmMaster_VisitingConsultant : Form
    {
        DOSpecalistHospitalSystem.DOVisitingConsultant objDOVisitingConsultant;
        DALSpecalistHospitalSystem.DALVisitingConsultant objDALVisitingConsultant;


        DOSpecalistHospitalSystem.DOVisitingConsultantType objDOVisitingConsultantType;
        DALSpecalistHospitalSystem.DALVisitingConsultantType objDALVisitingConsultantType;


        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public void FillCombo()
        {
            //fill combo
            objDOVisitingConsultantType = new DOSpecalistHospitalSystem.DOVisitingConsultantType();
            objDALVisitingConsultantType = new DALSpecalistHospitalSystem.DALVisitingConsultantType();
            objDOVisitingConsultantType.Flag = 5;
            DataTable dt = objDALVisitingConsultantType.Load(objDOVisitingConsultantType).Tables[0];
            cmbVisitingConsultantType.DataSource = dt;
            cmbVisitingConsultantType.DisplayMember = "VisitingConsultantTypeName";
            cmbVisitingConsultantType.ValueMember = "VisitingConsultantTypeId";
        }
        public void ClearAll()
        {
            txtVisitingConsultantID.Text = "";
            txtFName.Text = "";
            txtMName.Text = "";
            txtLName.Text = "";
            txtAddress.Text = "";
            txtMobile.Text = "";
            txtVisitingCharges.Text = "";
        }

        public frmMaster_VisitingConsultant()
        {
            try
            {
                InitializeComponent();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public frmMaster_VisitingConsultant(int ID,int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag; //this is for update
                FillCombo();


                //write code for loading all values
                objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
                objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();
                objDOVisitingConsultant.VisitingConsultantId = ID_Public;
                objDOVisitingConsultant.Flag = 4;
                DataTable dtVisitingConsultant = objDALVisitingConsultant.Load(objDOVisitingConsultant).Tables[0];
                txtVisitingConsultantID.Text = Convert.ToString(dtVisitingConsultant.Rows[0]["VisitingConsultantId"]);
                cmbVisitingConsultantType.SelectedValue = Convert.ToInt32(dtVisitingConsultant.Rows[0]["VisitingConsultantTypeId"]);
                txtFName.Text = dtVisitingConsultant.Rows[0]["VisitingConsultantFName"].ToString();
                txtMName.Text = dtVisitingConsultant.Rows[0]["VisitingConsultantMName"].ToString();
                txtLName.Text = dtVisitingConsultant.Rows[0]["VisitingConsultantLName"].ToString();
                txtAddress.Text = dtVisitingConsultant.Rows[0]["Address"].ToString();
                txtMobile.Text = dtVisitingConsultant.Rows[0]["Mobile"].ToString();
                txtVisitingCharges.Text = dtVisitingConsultant.Rows[0]["VisitingCharges"].ToString();
                txtPAN.Text = dtVisitingConsultant.Rows[0]["PAN"].ToString();
                if (Convert.ToInt32(dtVisitingConsultant.Rows[0]["IsActive"]) == 1)
                    chkIsActive.CheckState = CheckState.Checked;
                else
                    chkIsActive.CheckState = CheckState.Unchecked;
            
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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

        private void frmMaster_VisitingConsultant_Load(object sender, EventArgs e)
        {
        
          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
            objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();

            objDOVisitingConsultant.VisitingConsultantId = Convert.ToInt32(txtVisitingConsultantID.Text);
            objDOVisitingConsultant.VisitingConsultantTypeId = Convert.ToInt32(cmbVisitingConsultantType.SelectedValue);
            objDOVisitingConsultant.VisitingConsultantFName = txtFName.Text;
            objDOVisitingConsultant.VisitingConsultantMName = txtMName.Text;
            objDOVisitingConsultant.VisitingConsultantLName = txtLName.Text;
            objDOVisitingConsultant.Address = txtAddress.Text;
            objDOVisitingConsultant.Mobile = txtMobile.Text;
            //IsActive...
            if (chkIsActive.CheckState == CheckState.Checked)
                objDOVisitingConsultant.IsActive = 1;
            else
                objDOVisitingConsultant.IsActive = 0;

            objDOVisitingConsultant.PAN = txtPAN.Text;
            objDOVisitingConsultant.VisitingCharges = Convert.ToDecimal(txtVisitingCharges.Text);
            if (FLAG == 0)//add new 
            {
              
                objDOVisitingConsultant.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else //update
            {
                objDOVisitingConsultant.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDALVisitingConsultant.Load(objDOVisitingConsultant);
            MessageBox.Show(msg);
            ClearAll();
            FillCombo();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
                objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOVisitingConsultant.VisitingConsultantFName = txtSearch.Text;
                        objDOVisitingConsultant.Flag = 8;
                    }
                    else//By PatientId
                    {
                        objDOVisitingConsultant.VisitingConsultantId = Convert.ToInt32(txtSearch.Text);
                        objDOVisitingConsultant.Flag = 4;
                    }

                    DataTable dt = objDALVisitingConsultant.Load(objDOVisitingConsultant).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchVisitingConsultant o = new frmSearchVisitingConsultant(dt);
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

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Visiting_Consultant cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Visiting_Consultant();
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

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            //fill combo
            FillCombo();

            ClearAll();
            //
            FLAG = 0;

            //find new ID
            objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
            objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();            
            txtVisitingConsultantID.Text= Convert.ToInt32(objDALVisitingConsultant.GetMaxCount()).ToString();

           
        }

        private void txtFName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtFName.Text != "")
                {
                    char[] a = txtFName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtFName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtMName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtFName.Text != "")
                {
                    char[] a = txtMName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtMName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtLName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtFName.Text != "")
                {
                    char[] a = txtLName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtLName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Check_Is_Number(txtMobile.Text, "Mobile");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void Check_Is_Number(string str, string Field_Name)
        {
            try
            {
                if (str.Length - 1 > 0)//checking length...
                {
                    foreach (var ch in str)
                    {
                        if (!char.IsNumber(ch))
                        {
                            MessageBox.Show("Enter Numbers Only In " + Field_Name + " Field.");
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
     
    }
}

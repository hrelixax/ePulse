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
    
    public partial class frmMaster_ReferredDoc : Form
    {
        
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        public int single;
        public int selectedby;
        public int update=0;
        public int RefDocId_Public;

        public frmMaster_ReferredDoc()
        {            
                InitializeComponent();            
        }
        public frmMaster_ReferredDoc(int RefDocId,int flag)//for update
        {
            try
            {
                InitializeComponent();
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                RefDocId_Public = RefDocId;
                update = flag;
                objDOMaster_ReferredDoc.RefDocId = RefDocId;
                objDOMaster_ReferredDoc.Flag = 5;
                DataTable dtMaster_ReferredDoc = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                txtFName.Text=dtMaster_ReferredDoc.Rows[0]["RefDocFName"].ToString();
                txtMName.Text = dtMaster_ReferredDoc.Rows[0]["RefDocMName"].ToString();
                txtLName.Text = dtMaster_ReferredDoc.Rows[0]["RefDocLName"].ToString();
                //dtpJoiningDate.Value =  Convert.ToDateTime(dtMaster_ReferredDoc.Rows[0]["JoiningDate"]);
                txtQualification.Text = dtMaster_ReferredDoc.Rows[0]["Qualification"].ToString();
                cmbAssociationStatus.Text = dtMaster_ReferredDoc.Rows[0]["Qualification"].ToString();
                if (dtMaster_ReferredDoc.Rows[0]["DOB"] == DBNull.Value)
                    dtpDOB.Value = DateTime.Now;
                else
                    dtpDOB.Value = Convert.ToDateTime( dtMaster_ReferredDoc.Rows[0]["DOB"]);

                //txtAge.Text = dtMaster_ReferredDoc.Rows[0]["Age"].ToString();
                cmbSex.Text = dtMaster_ReferredDoc.Rows[0]["Sex"].ToString();
                cmbMaritalStatus.Text = dtMaster_ReferredDoc.Rows[0]["MaritalStatus"].ToString();

                dtpDOMarriage.Value = Convert.ToDateTime( dtMaster_ReferredDoc.Rows[0]["DOMarriage"]);
                txtOPDAddress.Text = dtMaster_ReferredDoc.Rows[0]["OPDAddress"].ToString();
                txtResAddress.Text = dtMaster_ReferredDoc.Rows[0]["ResAddress"].ToString();
                txtMobile.Text = dtMaster_ReferredDoc.Rows[0]["Mobile"].ToString();
                txtPhone1.Text = dtMaster_ReferredDoc.Rows[0]["Phone1"].ToString();
                //txtPhone2.Text = dtMaster_ReferredDoc.Rows[0]["Phone2"].ToString();
                dtpAddedOn.Value = Convert.ToDateTime(dtMaster_ReferredDoc.Rows[0]["AddedOn"]);
                txtPAN.Text = dtMaster_ReferredDoc.Rows[0]["PAN"].ToString();
                if (Convert.ToInt32(dtMaster_ReferredDoc.Rows[0]["IsActive"]) == 1)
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
                this.Close();          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
                //objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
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
                //if (txtOPDAddress.Text == "")
                //{
                //    must += " OPDAddress";
                //    txtOPDAddress.BackColor = Color.Salmon;
                //}
                //else
                //    txtOPDAddress.BackColor = Color.White;
                //if (txtResAddress.Text == "")
                //{
                //    must += " ResAddress";
                //    txtResAddress.BackColor = Color.Salmon;
                //}
                //else
                //    txtResAddress.BackColor = Color.White;
                //if (cmbSex.Text == "")
                //{
                //    must += " Sex";
                //    cmbSex.BackColor = Color.Salmon;
                //}
                //else
                //    cmbSex.BackColor = Color.White;
                //if (cmbMaritalStatus.Text == "")
                //{
                //    must += " MaritalStatus";
                //    cmbSex.BackColor = Color.Salmon;
                //}
                //else
                //    cmbSex.BackColor = Color.White;
                //if (txtQualification.Text == "")
                //{
                //    must += " Qualification";
                //    txtQualification.BackColor = Color.Salmon;
                //}
                //else
                //    txtMobile.BackColor = Color.White;
                //if (txtMobile.Text == "")
                //{
                //    must += " Mobile";
                //    txtMobile.BackColor = Color.Salmon;
                //}
                //else
                //    txtMobile.BackColor = Color.White;
                //if (txtPhone1.Text == "")
                //{
                //    must += " Phone1";
                //    txtPhone1.BackColor = Color.Salmon;
                //}
                //else
                //    txtPhone1.BackColor = Color.White;
                if (must == "")
                {

                    //objDOMaster_ReferredDoc.RefDocId = 1;
                    objDOMaster_ReferredDoc.RefDocFName = txtFName.Text;
                    objDOMaster_ReferredDoc.RefDocMName = txtMName.Text;
                    objDOMaster_ReferredDoc.RefDocLName = txtLName.Text;
                    objDOMaster_ReferredDoc.JoiningDate = Convert.ToDateTime("1 - 1 - 1977"); //dtpJoiningDate.Value;
                    objDOMaster_ReferredDoc.Qualification = txtQualification.Text;
                    objDOMaster_ReferredDoc.DOB = dtpDOB.Value;
                    objDOMaster_ReferredDoc.Age = 0;// Convert.ToInt32(txtAge.Text);
                    objDOMaster_ReferredDoc.Sex = cmbSex.Text;
                    objDOMaster_ReferredDoc.MaritalStatus = cmbMaritalStatus.Text;
                    if (single == 1)
                    {
                        objDOMaster_ReferredDoc.DOMarriage = Convert.ToDateTime("1 - 1 - 1977");
                    }
                    else
                        objDOMaster_ReferredDoc.DOMarriage = dtpDOMarriage.Value;

                    objDOMaster_ReferredDoc.OPDAddress = txtOPDAddress.Text;
                    objDOMaster_ReferredDoc.ResAddress = txtResAddress.Text;
                    objDOMaster_ReferredDoc.Mobile = txtMobile.Text;
                    objDOMaster_ReferredDoc.Phone1 = txtPhone1.Text;
                    objDOMaster_ReferredDoc.Phone2 = "";// txtPhone2.Text;
                    objDOMaster_ReferredDoc.AddedBy = 0;
                    objDOMaster_ReferredDoc.AddedOn = dtpAddedOn.Value;
                    objDOMaster_ReferredDoc.PAN = txtPAN.Text;
                    //IsActive...
                    if (chkIsActive.CheckState == CheckState.Checked)
                        objDOMaster_ReferredDoc.IsActive = 1;
                    else
                        objDOMaster_ReferredDoc.IsActive = 0;


                    if (update == 1)
                    {
                        objDOMaster_ReferredDoc.RefDocId = RefDocId_Public;
                        objDOMaster_ReferredDoc.Flag = 2;
                        MessageBox.Show("Record Updated Successfully!!!");
                    }
                    else
                    {
                        int MaxCount = Convert.ToInt32(objDALMaster_ReferredDoc.GetMaxCount());
                        objDOMaster_ReferredDoc.RefDocId = MaxCount;

                        objDOMaster_ReferredDoc.Flag = 1;
                        MessageBox.Show("Record Saved Successfully!!!");
                    }
                    objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc);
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
            txtFName.Clear();
            txtMName.Clear();
            txtLName.Clear();
            txtOPDAddress.Clear();
            txtResAddress.Clear();
            txtQualification.Clear();
            txtPhone1.Clear();
            txtMobile.Clear();
            chkIsActive.CheckState = CheckState.Checked;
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
                        objDOMaster_ReferredDoc.RefDocFName = txtSearch.Text;
                        objDOMaster_ReferredDoc.Flag = 7;
                    }
                    else
                    {
                        objDOMaster_ReferredDoc.RefDocId = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_ReferredDoc.Flag = 5;
                    }
                    DataTable dt = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchDoctor o = new frmSearchDoctor(dt);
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

        private void frmMaster_ReferredDoc_Load(object sender, EventArgs e)
        {
            objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
            objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();

        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Referred_Doc cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Referred_Doc();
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
            try
            {
                ClearAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       
      
    }
}

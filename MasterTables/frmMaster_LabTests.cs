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
    public partial class frmMaster_LabTests : Form
    {
        DOSpecalistHospitalSystem.DOMaster_LabTestType objDOMaster_LabTestType;
        DALSpecalistHospitalSystem.DALMaster_LabTestType objDALMaster_LabTestType;

        DOSpecalistHospitalSystem.DOMaster_LabTest objDOMaster_LabTest;
        DALSpecalistHospitalSystem.DALMaster_LabTest objDALMaster_LabTest;

        public int selectedby;
        public int update = 0;
        public int LabTestId_Public;

        public frmMaster_LabTests()
        {
            try
            {
                InitializeComponent();
                fillcombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void fillcombo()
        {

            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();
            objDOMaster_LabTestType.Flag = 5;
            DataTable dtMaster_LabTestType = objDALMaster_LabTestType.Load(objDOMaster_LabTestType).Tables[0];
            cmbTestType.DataSource = dtMaster_LabTestType;
            cmbTestType.DisplayMember = "LabTestTypeName";
            cmbTestType.ValueMember = "LabTestTypeId";
        }
        public frmMaster_LabTests(int LabTestId, int flag)//for update
        {
            try
            {
                InitializeComponent();
                fillcombo();

                objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
                objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();

                LabTestId_Public = LabTestId;
                update = flag;
                objDOMaster_LabTest.LabTestId = LabTestId;
                objDOMaster_LabTest.Flag = 4;
                DataTable dtMaster_LabTest = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
                //cmbTestType.DataBindings.Add("Text", dtMaster_LabTest, "LabTestTypeId");
                cmbTestType.SelectedValue = Convert.ToInt32(dtMaster_LabTest.Rows[0]["LabTestTypeId"]);
                txtTestCode.Text = dtMaster_LabTest.Rows[0]["TestCode"].ToString();
                txtTestName.Text = dtMaster_LabTest.Rows[0]["LabTestName"].ToString();
                txtTestDetails.Text = dtMaster_LabTest.Rows[0]["LabTestDetails"].ToString();
                txtTestCharge.Text = dtMaster_LabTest.Rows[0]["LabTestCharge"].ToString();
                txtHospCharge.Text = dtMaster_LabTest.Rows[0]["HospCharge"].ToString();
                txtReportTAT.Text = dtMaster_LabTest.Rows[0]["ReportTAT"].ToString();
                dtpAddedOn.Text = dtMaster_LabTest.Rows[0]["AddedOn"].ToString();
             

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

        private void frmMaster_LabTests_Load(object sender, EventArgs e)
        {
            try
            {
               
                objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
                objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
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
                string must = "";
                if (cmbTestType.Text == "")
                {
                    must += " TestType";
                    cmbTestType.BackColor = Color.Salmon;
                }
                else
                    cmbTestType.BackColor = Color.White;

                if (txtTestCode.Text == "")
                {
                    must += " TestCode";
                    txtTestCode.BackColor = Color.Salmon;
                }
                else
                    txtTestCode.BackColor = Color.White;
                if (txtTestName.Text == "")
                {
                    must += " TestName";
                    txtTestName.BackColor = Color.Salmon;
                }
                else
                    txtTestName.BackColor = Color.White;
                //if (txtTestDetails.Text == "")
                //{
                //    must += " TestDetails";
                //    txtTestDetails.BackColor = Color.Salmon;
                //}
                //else
                //    txtTestDetails.BackColor = Color.White;
                if (txtTestCharge.Text == "")
                {
                    must += " TestCharge";
                    txtTestCharge.BackColor = Color.Salmon;
                }
                else
                    txtTestCharge.BackColor = Color.White;
                if (txtHospCharge.Text == "")
                {
                    must += " HospCharge";
                    txtHospCharge.BackColor = Color.Salmon;
                }
                else
                    txtHospCharge.BackColor = Color.White;

                if (must == "")
                {
                    objDOMaster_LabTest.LabTestTypeId = Convert.ToInt32(cmbTestType.SelectedValue);
                    objDOMaster_LabTest.TestCode = txtTestCode.Text;
                    objDOMaster_LabTest.LabTestName = txtTestName.Text;
                    objDOMaster_LabTest.LabTestDetails = txtTestDetails.Text;
                    objDOMaster_LabTest.LabTestCharge =  Convert.ToDecimal(txtTestCharge.Text);
                    objDOMaster_LabTest.HospCharge = Convert.ToDecimal(txtHospCharge.Text);
                    objDOMaster_LabTest.ReportTAT = 0;//Convert.ToInt32(txtReportTAT.Text);
                    objDOMaster_LabTest.AddedOn = System.DateTime.Now;

                    if (update == 1)
                    {
                        objDOMaster_LabTest.LabTestId = LabTestId_Public;
                        objDOMaster_LabTest.Flag = 2;
                        MessageBox.Show("Record Updated Successfully...");
                    }
                    else
                    {
                        int MaxCount = Convert.ToInt32(objDALMaster_LabTest.GetMaxCount());
                        objDOMaster_LabTest.LabTestId = MaxCount;
                        objDOMaster_LabTest.Flag = 1;
                        MessageBox.Show("Record Added Successfully...");
                    }


                    objDALMaster_LabTest.Load(objDOMaster_LabTest);
                    ClearAll();
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtTestCode.Clear();
            txtTestName.Clear();
            txtHospCharge.Clear();
            //clear all fields
        }
        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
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
                        objDOMaster_LabTest.LabTestName = txtSearch.Text;
                        objDOMaster_LabTest.Flag = 7;
                    }
                    else
                    {
                        objDOMaster_LabTest.LabTestId = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_LabTest.Flag = 4;
                    }
                    DataTable dt = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchLabTests o = new frmSearchLabTests(dt);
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

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Lab_Test cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Lab_Test();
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

      

       

       

      
     
    }
}

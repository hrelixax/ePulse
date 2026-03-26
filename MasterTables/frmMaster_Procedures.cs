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
    public partial class frmMaster_Procedures : Form
    {

        DOSpecalistHospitalSystem.DOMaster_ProcedureType objDOMaster_ProcedureType;
        DALSpecalistHospitalSystem.DALMaster_ProcedureType objDALMaster_ProcedureType;

        DOSpecalistHospitalSystem.DOMaster_Procedures objDOMaster_Procedures;
        DALSpecalistHospitalSystem.DALMaster_Procedures objDALMaster_Procedures;

        public int FLAG = 0;
        public int ID_Public;
        public int selectedby;

        public frmMaster_Procedures()
        {
            try
            {
                InitializeComponent();
                objDOMaster_ProcedureType = new DOSpecalistHospitalSystem.DOMaster_ProcedureType();
                objDALMaster_ProcedureType = new DALSpecalistHospitalSystem.DALMaster_ProcedureType();
                objDOMaster_ProcedureType.Flag = 4;
                DataTable dt= objDALMaster_ProcedureType.Load(objDOMaster_ProcedureType).Tables[0];
                cmbProcedureType.DataSource = dt;
                cmbProcedureType.DisplayMember = "ProcedureTypeName";
                cmbProcedureType.ValueMember = "ProcedureTypeId";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public frmMaster_Procedures(int ID,int flag)//for update
        {
            try
            {
                InitializeComponent();


                objDOMaster_ProcedureType = new DOSpecalistHospitalSystem.DOMaster_ProcedureType();
                objDALMaster_ProcedureType = new DALSpecalistHospitalSystem.DALMaster_ProcedureType();
                objDOMaster_ProcedureType.Flag = 4;
                DataTable dt = objDALMaster_ProcedureType.Load(objDOMaster_ProcedureType).Tables[0];
                cmbProcedureType.DataSource = dt;
                cmbProcedureType.DisplayMember = "ProcedureTypeName";
                cmbProcedureType.ValueMember = "ProcedureTypeId";

                ID_Public = ID;
                FLAG = flag;

                objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                objDOMaster_Procedures.ProcedureId = ID_Public;
                objDOMaster_Procedures.Flag = 5;

                DataTable dtnew = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
                //cmbProcedureType.DataBindings.Add("Text", dtnew, "ProcedureTypeId");
                cmbProcedureType.SelectedValue=dtnew.Rows[0]["ProcedureTypeId"].ToString();
                txtProcedureName.DataBindings.Add("Text", dtnew, "ProcedureName");
                txtProcedureDetails.DataBindings.Add("Text", dtnew, "ProcedureDetails");
                txtProcedureCharge.DataBindings.Add("Text", dtnew, "ProcedureCharge");
                txtHospCharge.DataBindings.Add("Text", dtnew, "HospCharge");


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

        private void frmMaster_Procedures_Load(object sender, EventArgs e)
        {
            try
            {
               
                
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

                if (txtProcedureName.Text == "")
                {
                    must += " ProcedureName";
                    txtProcedureName.BackColor = Color.Salmon;
                }
                else
                    txtProcedureName.BackColor = Color.White;
               /* if (txtProcedureDetails.Text == "")
                {
                    must += " ProcedureDetails";
                    txtProcedureDetails.BackColor = Color.Salmon;
                }
                else
                    txtProcedureDetails.BackColor = Color.White;
                */
                if (txtProcedureCharge.Text == "")
                {
                    must += " ProcedureCharge";
                    txtProcedureCharge.BackColor = Color.Salmon;
                }
                else
                    txtProcedureCharge.BackColor = Color.White;
                if (txtHospCharge.Text == "")
                {
                    must += " HospCharge";
                    txtHospCharge.BackColor = Color.Salmon;
                }
                else
                    txtHospCharge.BackColor = Color.White;

                if (must == "")
                {

                    string msg;
                    objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                    objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                    if (FLAG == 1)//for update
                    {
                        objDOMaster_Procedures.ProcedureId= ID_Public;
                        objDOMaster_Procedures.Flag = 2;
                        msg="Record Updated Successfully...";
                    }
                    else
                    {
                        int MaxCount = Convert.ToInt32(objDALMaster_Procedures.GetMaxCount());
                        objDOMaster_Procedures.ProcedureId = MaxCount;
                        objDOMaster_Procedures.Flag = 1;
                        msg="Record Added Successfully...";
                    }

                    objDOMaster_Procedures.ProcedureTypeId = Convert.ToInt32(cmbProcedureType.SelectedValue);
                    objDOMaster_Procedures.ProcedureName = txtProcedureName.Text;
                    objDOMaster_Procedures.ProcedureDetails = txtProcedureDetails.Text;
                    objDOMaster_Procedures.ProcedureCharge = Convert.ToDecimal(txtProcedureCharge.Text);
                    objDOMaster_Procedures.HospCharge = Convert.ToDecimal(txtHospCharge.Text);
                    objDOMaster_Procedures.AddedOn = System.DateTime.Now;
                    
                    objDALMaster_Procedures.Load(objDOMaster_Procedures);
                    MessageBox.Show(msg);
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);




                //OLD
                //if (cmbProcedureType.Text == "")
                //{
                //    must += " TestType";
                //    cmbProcedureType.BackColor = Color.Salmon;
                //}
                //else
                //    cmbProcedureType.BackColor = Color.White;

                //if (txtProcedureName.Text == "")
                //{
                //    must += " TestCode";
                //    txtProcedureName.BackColor = Color.Salmon;
                //}
                //else
                //    txtProcedureName.BackColor = Color.White;
                //if (txtTestName.Text == "")
                //{
                //    must += " TestName";
                //    txtTestName.BackColor = Color.Salmon;
                //}
                //else
                //    txtTestName.BackColor = Color.White;
                ////if (txtTestDetails.Text == "")
                ////{
                ////    must += " TestDetails";
                ////    txtTestDetails.BackColor = Color.Salmon;
                ////}
                ////else
                ////    txtTestDetails.BackColor = Color.White;
                //if (txtProcedureCharge.Text == "")
                //{
                //    must += " TestCharge";
                //    txtProcedureCharge.BackColor = Color.Salmon;
                //}
                //else
                //    txtProcedureCharge.BackColor = Color.White;
                //if (txtHospCharge.Text == "")
                //{
                //    must += " HospCharge";
                //    txtHospCharge.BackColor = Color.Salmon;
                //}
                //else
                //    txtHospCharge.BackColor = Color.White;

                //if (must == "")
                //{
                //    objDOMaster_LabTest.LabTestTypeId = Convert.ToInt32(cmbProcedureType.SelectedValue);
                //    objDOMaster_LabTest.TestCode = txtProcedureName.Text;
                //    objDOMaster_LabTest.LabTestName = txtTestName.Text;
                //    objDOMaster_LabTest.LabTestDetails = txtProcedureDetails.Text;
                //    objDOMaster_LabTest.LabTestCharge =  Convert.ToDecimal(txtProcedureCharge.Text);
                //    objDOMaster_LabTest.HospCharge = Convert.ToDecimal(txtHospCharge.Text);
                //    objDOMaster_LabTest.ReportTAT = 0;//Convert.ToInt32(txtReportTAT.Text);
                //    objDOMaster_LabTest.AddedOn = System.DateTime.Now;

                //    if (update == 1)
                //    {
                //        objDOMaster_LabTest.LabTestId = LabTestId_Public;
                //        objDOMaster_LabTest.Flag = 2;
                //        MessageBox.Show("Record Updated Successfully...");
                //    }
                //    else
                //    {
                //        int MaxCount = Convert.ToInt32(objDALMaster_LabTest.GetMaxCount());
                //        objDOMaster_LabTest.LabTestId = MaxCount;
                //        objDOMaster_LabTest.Flag = 1;
                //        MessageBox.Show("Record Added Successfully...");
                //    }


                //    objDALMaster_LabTest.Load(objDOMaster_LabTest);
                //    ClearAll();
                //}
                //else
                //    MessageBox.Show("Please fill the remaining values :- " + must);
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
                objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOMaster_Procedures.ProcedureName = txtSearch.Text;
                        objDOMaster_Procedures.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDOMaster_Procedures.ProcedureId = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_Procedures.Flag = 5;
                    }
                    DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchProcedures o = new frmSearchProcedures(dt);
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

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Procedure cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Procedure();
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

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
    public partial class frmMaster_SurgicalProcedures : Form
    {

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure objDOMaster_SurgicalProcedure;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure objDALMaster_SurgicalProcedure;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureSubType objDOMaster_SurgicalProcedureSubType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureSubType objDALMaster_SurgicalProcedureSubType;

        DOSpecalistHospitalSystem.DOSurgicalAdmin objDOSurgicalAdmin;
        DALSpecalistHospitalSystem.DALSurgicalAdmin objDALSurgicalAdmin;

        DOSpecalistHospitalSystem.DOStandard_Discharge_Summary objDOStandard_Discharge_Summary;
        DALSpecalistHospitalSystem.DALStandard_Discharge_Summary objDALStandard_Discharge_Summary;

        public int selectedby;
        public int FLAG = 0;
        public int ID_Public;

        public frmMaster_SurgicalProcedures()
        {
            try
            {
                InitializeComponent();

                objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
                objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();

                objDOMaster_SurgicalProcedureType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType();
                objDALMaster_SurgicalProcedureType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType();

                objDOMaster_SurgicalProcedureSubType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureSubType();
                objDALMaster_SurgicalProcedureSubType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureSubType();

                objDOMaster_SurgicalProcedureType.Flag = 5;
                DataTable dt= objDALMaster_SurgicalProcedureType.Load(objDOMaster_SurgicalProcedureType).Tables[0];
                cmbMainCategory.DataSource = dt;
                cmbMainCategory.DisplayMember = "Name";
                cmbMainCategory.ValueMember = "ID";

                objDOMaster_SurgicalProcedureSubType.Flag = 5;
                DataTable DTsub = objDALMaster_SurgicalProcedureSubType.Load(objDOMaster_SurgicalProcedureSubType).Tables[0];
                cmbSubCategory.DataSource = DTsub;
                cmbSubCategory.DisplayMember = "Name";
                cmbSubCategory.ValueMember = "ID";

                  //SurgicalAdim
                objDOSurgicalAdmin = new DOSpecalistHospitalSystem.DOSurgicalAdmin();
                objDALSurgicalAdmin = new DALSpecalistHospitalSystem.DALSurgicalAdmin();

                objDOSurgicalAdmin.ID = 1;
                objDOSurgicalAdmin.Flag = 4;

                DataTable dtSurgicalAdmin = objDALSurgicalAdmin.Load(objDOSurgicalAdmin).Tables[0];
                txtSurgicalAdmin.Text = dtSurgicalAdmin.Rows[0]["Percentage"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public frmMaster_SurgicalProcedures(int ID, int flag)//for update
        {
            try
            {
                InitializeComponent();

                ID_Public = ID;
                FLAG = flag;


                objDOMaster_SurgicalProcedureType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType();
                objDALMaster_SurgicalProcedureType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType();

                objDOMaster_SurgicalProcedureSubType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureSubType();
                objDALMaster_SurgicalProcedureSubType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureSubType();

                objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
                objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();

                objDOMaster_SurgicalProcedureType.Flag = 5;
                DataTable DTmain = objDALMaster_SurgicalProcedureType.Load(objDOMaster_SurgicalProcedureType).Tables[0];
                cmbMainCategory.DataSource = DTmain;
                cmbMainCategory.DisplayMember = "Name";
                cmbMainCategory.ValueMember = "ID";

                objDOMaster_SurgicalProcedureSubType.Flag = 5;
                DataTable DTsub = objDALMaster_SurgicalProcedureSubType.Load(objDOMaster_SurgicalProcedureSubType).Tables[0];
                cmbSubCategory.DataSource = DTsub;
                cmbSubCategory.DisplayMember = "Name";
                cmbSubCategory.ValueMember = "ID";


                objDOMaster_SurgicalProcedure.ID = ID_Public;
                objDOMaster_SurgicalProcedure.Flag = 4;
                DataTable dt = objDALMaster_SurgicalProcedure.Load(objDOMaster_SurgicalProcedure).Tables[0];

                //for combo
                cmbMainCategory.SelectedValue = dt.Rows[0]["ProcedureTypeID"].ToString();
                cmbSubCategory.SelectedValue = dt.Rows[0]["ProcedureSubTypeID"].ToString();

                
                txtSurgeryName.Text = dt.Rows[0]["Name"].ToString();
                txtSurgeryDuration.Text = dt.Rows[0]["Duration"].ToString();
                txtSurgeryDetails.Text = dt.Rows[0]["Details"].ToString();
                txtSurgeon.Text = dt.Rows[0]["SurgeonCharges"].ToString();
                
                txtTheatreRent.Text = dt.Rows[0]["TheatreRentCharges"].ToString();
                txtOutsideOTWithoutAnaestheasia.Text = dt.Rows[0]["OutsideOTWithoutAnesthesia"].ToString();
                txtPediatricianFees.Text = dt.Rows[0]["PediatricianFees"].ToString();
                txtOTAssistant.Text = dt.Rows[0]["OTAssistantCharges"].ToString();
                txtOTInstruments.Text = dt.Rows[0]["OTInstrumentsCharges"].ToString();
                lblTotalCharges.Text = dt.Rows[0]["TotalCharges"].ToString();
                lblHospCharges.Text = dt.Rows[0]["HospCharges"].ToString();


                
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

        private void frmMaster_SurgicalProcedures_Load(object sender, EventArgs e)
        {
            try
            {
                //SurgicalAdim
                objDOSurgicalAdmin = new DOSpecalistHospitalSystem.DOSurgicalAdmin();
                objDALSurgicalAdmin = new DALSpecalistHospitalSystem.DALSurgicalAdmin();

                objDOSurgicalAdmin.ID = 1;
                objDOSurgicalAdmin.Flag = 4;

                DataTable dtSurgicalAdmin = objDALSurgicalAdmin.Load(objDOSurgicalAdmin).Tables[0];
                txtSurgicalAdmin.Text = dtSurgicalAdmin.Rows[0]["Percentage"].ToString();
                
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
                if (txtSurgeryName.Text == "")
                {
                    must += " SurgeryName";
                    txtSurgeryName.BackColor = Color.Salmon;
                }
                else
                    txtSurgeryName.BackColor = Color.White;


                if (txtSurgeryDuration.Text == "")
                {
                    must += " SurgeryDuration";
                    txtSurgeryDuration.BackColor = Color.Salmon;
                }
                else
                    txtSurgeryDuration.BackColor = Color.White;
                if (txtSurgeryDetails.Text == "")
                {
                    must += " SurgeryDetails";
                    txtSurgeryDetails.BackColor = Color.Salmon;
                }
                else
                    txtSurgeryDetails.BackColor = Color.White;
                if (txtSurgeon.Text == "")
                {
                    must += " SurgeonCharges";
                    txtSurgeon.BackColor = Color.Salmon;
                }
                else
                    txtSurgeon.BackColor = Color.White;
                
                if (txtTheatreRent.Text == "")
                {
                    must += " TheatreRent";
                    txtTheatreRent.BackColor = Color.Salmon;
                }
                else
                    txtTheatreRent.BackColor = Color.White;
                if (txtLabourRoomCharges.Text == "")
                {
                    must += " txtLabourRoomCharges";
                    txtLabourRoomCharges.BackColor = Color.Salmon;
                }
                else
                    txtLabourRoomCharges.BackColor = Color.White;
                if (txtPediatricianFees.Text == "")
                {
                    must += " PediatricianFees";
                    txtPediatricianFees.BackColor = Color.Salmon;
                }
                else
                    txtPediatricianFees.BackColor = Color.White;

                if (txtOTAssistant.Text == "")
                {
                    must += " OTAssistantCharges";
                    txtOTAssistant.BackColor = Color.Salmon;
                }
                else
                    txtOTAssistant.BackColor = Color.White;
                if (txtOTInstruments.Text == "")
                {
                    must += " OTInstrumentsCharges";
                    txtOTInstruments.BackColor = Color.Salmon;
                }
                else
                    txtOTInstruments.BackColor = Color.White;
                if (txtOutsideOTWithoutAnaestheasia.Text == "")
                {
                    must += " txtOutsideOTWithoutAnaestheasia";
                    txtOutsideOTWithoutAnaestheasia.BackColor = Color.Salmon;
                }
                else
                    txtOutsideOTWithoutAnaestheasia.BackColor = Color.White;

                if (must == "")
                {
                    objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
                    objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();
                    
                    objDOStandard_Discharge_Summary = new DOSpecalistHospitalSystem.DOStandard_Discharge_Summary();
                    objDALStandard_Discharge_Summary = new DALSpecalistHospitalSystem.DALStandard_Discharge_Summary();

                    string msg;
                    if (FLAG == 1)//for update
                    {
                        #region //Standard_Discharge_Summary
                        //finding old data
                        //start
                        objDOStandard_Discharge_Summary = new DOSpecalistHospitalSystem.DOStandard_Discharge_Summary();
                        objDALStandard_Discharge_Summary = new DALSpecalistHospitalSystem.DALStandard_Discharge_Summary();
                        objDOStandard_Discharge_Summary.ID = ID_Public;
                        objDOStandard_Discharge_Summary.Flag = 4;

                        DataTable dtStandard_Discharge_Summary = objDALStandard_Discharge_Summary.Load(objDOStandard_Discharge_Summary).Tables[0];
                        //end

                        //insert new 
                        objDOStandard_Discharge_Summary.ID = ID_Public;
                        objDOStandard_Discharge_Summary.SurgeryTypeID = Convert.ToInt32(dtStandard_Discharge_Summary.Rows[0]["SurgeryTypeID"]);
                        objDOStandard_Discharge_Summary.Diagnosis = dtStandard_Discharge_Summary.Rows[0]["Diagnosis"].ToString();
                       // objDOStandard_Discharge_Summary.Follow_Up_On = dtStandard_Discharge_Summary.Rows[0]["Follow_Up_On"].ToString();
                        objDOStandard_Discharge_Summary.History_Clinical_Finding = dtStandard_Discharge_Summary.Rows[0]["History_Clinical_Finding"].ToString();
                       // objDOStandard_Discharge_Summary.Ultrasonography = dtStandard_Discharge_Summary.Rows[0]["Ultrasonography"].ToString();
                       // objDOStandard_Discharge_Summary.ECG = dtStandard_Discharge_Summary.Rows[0]["ECG"].ToString();
                       // objDOStandard_Discharge_Summary.Radiology = dtStandard_Discharge_Summary.Rows[0]["Radiology"].ToString();
                       // objDOStandard_Discharge_Summary.Echo = dtStandard_Discharge_Summary.Rows[0]["2D_Echo"].ToString();
                       // objDOStandard_Discharge_Summary.Special_Investigation = dtStandard_Discharge_Summary.Rows[0]["Special_Investigation"].ToString();
                        objDOStandard_Discharge_Summary.Treatment_On_Admission = dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Admission"].ToString();
                        objDOStandard_Discharge_Summary.Treatment_On_Discharge = dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Discharge"].ToString();                      

                        objDALStandard_Discharge_Summary.Load(objDOStandard_Discharge_Summary);
                        #endregion

                        objDOMaster_SurgicalProcedure.ID = ID_Public;
                        objDOMaster_SurgicalProcedure.Flag = 2;
                        msg = "Record Updated Successfully.";

                    }
                    else
                    {
                        #region //Standard_Discharge_Summary       
                        //finding old data
                        objDOStandard_Discharge_Summary.ID = ID_Public;
                        objDOStandard_Discharge_Summary.SurgeryTypeID = ID_Public;
                        objDOStandard_Discharge_Summary.Diagnosis = "";
                       // objDOStandard_Discharge_Summary.Follow_Up_On = "";
                        objDOStandard_Discharge_Summary.History_Clinical_Finding = "";
                       // objDOStandard_Discharge_Summary.Ultrasonography = "";
                        //objDOStandard_Discharge_Summary.ECG = "";
                        //objDOStandard_Discharge_Summary.Radiology = "";
                        //objDOStandard_Discharge_Summary.Echo = "";
                      //  objDOStandard_Discharge_Summary.Special_Investigation = "";
                        objDOStandard_Discharge_Summary.Treatment_On_Admission = "";
                        objDOStandard_Discharge_Summary.Treatment_On_Discharge = "";
                        objDOStandard_Discharge_Summary.Flag = 1;

                        objDALStandard_Discharge_Summary.Load(objDOStandard_Discharge_Summary);
                        #endregion
                        objDOMaster_SurgicalProcedure.ID = Convert.ToInt32(objDALMaster_SurgicalProcedure.GetMaxCount());
                        objDOMaster_SurgicalProcedure.Flag = 1;
                        msg = "Record Added Successfully.";
                    }
                    
                    objDOMaster_SurgicalProcedure.ProcedureTypeID = Convert.ToInt32(cmbMainCategory.SelectedValue);
                    objDOMaster_SurgicalProcedure.ProcedureSubTypeID = Convert.ToInt32(cmbSubCategory.SelectedValue);
                    objDOMaster_SurgicalProcedure.Name = txtSurgeryName.Text;
                    objDOMaster_SurgicalProcedure.Duration = Convert.ToInt32(txtSurgeryDuration.Text);
                    objDOMaster_SurgicalProcedure.Details = txtSurgeryDetails.Text;
                    objDOMaster_SurgicalProcedure.SurgeonCharges = Convert.ToDecimal(txtSurgeon.Text);
                    objDOMaster_SurgicalProcedure.LabourRoomCharges = Convert.ToDecimal(txtLabourRoomCharges.Text);
                    objDOMaster_SurgicalProcedure.TheatreRentCharges = Convert.ToDecimal(txtTheatreRent.Text);
                    objDOMaster_SurgicalProcedure.OutsideOTWithoutAnesthesia = Convert.ToDecimal(txtOutsideOTWithoutAnaestheasia.Text);
                    objDOMaster_SurgicalProcedure.PediatricianFees = Convert.ToDecimal(txtPediatricianFees.Text);
                    objDOMaster_SurgicalProcedure.OTAssistantCharges = Convert.ToDecimal(txtOTAssistant.Text);
                    objDOMaster_SurgicalProcedure.OTInstrumentsCharges = Convert.ToDecimal(txtOTInstruments.Text);
                    objDOMaster_SurgicalProcedure.TotalCharges = Convert.ToDecimal(lblTotalCharges.Text);
                    objDOMaster_SurgicalProcedure.HospCharges = Convert.ToDecimal(lblHospCharges.Text);

                    //not needed
                    //objDOMaster_SurgicalProcedure.SurgicalAdmin = Convert.ToDecimal(txtSurgicalAdmin.Text);
                    
                   
                    objDALMaster_SurgicalProcedure.Load(objDOMaster_SurgicalProcedure);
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
      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
            objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//By Name
                {
                    objDOMaster_SurgicalProcedure.Name = txtSearch.Text;
                    objDOMaster_SurgicalProcedure.Flag = 6;
                }
                else//By PatientId
                {
                    objDOMaster_SurgicalProcedure.ID = Convert.ToInt32(txtSearch.Text);
                    objDOMaster_SurgicalProcedure.Flag = 4;
                }
                DataTable dt = objDALMaster_SurgicalProcedure.Load(objDOMaster_SurgicalProcedure).Tables[0];
                if (dt.Rows.Count != 0)
                {
                    frmSearchSurgicalProcedures o = new frmSearchSurgicalProcedures(dt);
                    o.Show();
                    this.Close();
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void lblTotalCharges_TextChanged(object sender, EventArgs e)
        {
            //Not needed

            //////////may be change,
            //////////create new field for %
            //////////lblHospCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) * Convert.ToDecimal(1.10)).ToString();
            
            //////////New 1 Jan 2012
            ////////lblHospCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) * Convert.ToDecimal(txtSurgicalAdmin.Text)).ToString();
        }

        private void txtSurgeon_Enter(object sender, EventArgs e)
        {
            txtSurgeon.Clear();
        }


        private void txtTheatreRent_Enter(object sender, EventArgs e)
        {
            txtTheatreRent.Clear();
        }

       

        private void txtOTGas_Enter(object sender, EventArgs e)
        {
            txtPediatricianFees.Clear();
        }

        private void txtOTAssistant_Enter(object sender, EventArgs e)
        {
            txtOTAssistant.Clear();
        }

        private void txtOTInstruments_Enter(object sender, EventArgs e)
        {
            txtOTInstruments.Clear();
        }

        private void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            lblTotalCharges.Text = (Convert.ToDecimal(txtSurgeon.Text) + 
                Convert.ToDecimal(txtTheatreRent.Text) + Convert.ToDecimal(txtLabourRoomCharges.Text)+
                Convert.ToDecimal(txtPediatricianFees.Text) + Convert.ToDecimal(txtOTAssistant.Text)+
                Convert.ToDecimal(txtOTInstruments.Text) + Convert.ToDecimal(txtOutsideOTWithoutAnaestheasia.Text)).ToString();
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void txtLabourRoomCharges_Enter(object sender, EventArgs e)
        {
            txtLabourRoomCharges.Clear();
        }

        private void txtOutsideOTWithoutAnaestheasia_Enter(object sender, EventArgs e)
        {
            txtOutsideOTWithoutAnaestheasia.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Surgical_Procedure cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Surgical_Procedure();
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                //update SurgicalAdmin Table
                objDOSurgicalAdmin = new DOSpecalistHospitalSystem.DOSurgicalAdmin();
                objDALSurgicalAdmin = new DALSpecalistHospitalSystem.DALSurgicalAdmin();

                objDOSurgicalAdmin.Percentage = Convert.ToDecimal(txtSurgicalAdmin.Text);
                objDOSurgicalAdmin.Date = System.DateTime.Now;
                objDOSurgicalAdmin.ID = 1;
                objDOSurgicalAdmin.Flag = 2;

                objDALSurgicalAdmin.Load(objDOSurgicalAdmin);
                MessageBox.Show("Surgical Admin Percentage Updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

     


     
     
    }
}

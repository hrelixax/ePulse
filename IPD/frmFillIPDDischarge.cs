using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

using SpecalistHospitalSystem;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using SpecalistHospitalSystem.IPD;

namespace SpecalistHospitalSystem
{
    public partial class frmFillIPDDischarge : Form
    {
        #region //declaring objects
        DOSpecalistHospitalSystem.DOPatientIPD_Discharge objDOPatientIPD_Discharge;
        DALSpecalistHospitalSystem.DALPatientIPD_Discharge objDALPatientIPD_Discharge;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOIPDInstallment objDOIPDInstallment;
        DALSpecalistHospitalSystem.DALIPDInstallment objDALIPDInstallment;

        DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment objDOIPDPatient_RoomSegment;
        DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment objDALIPDPatient_RoomSegment;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;

        DOSpecalistHospitalSystem.DOProfessionalCharges objDOProfessionalCharges;
        DALSpecalistHospitalSystem.DALProfessionalCharges objDALProfessionalCharges;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;

        DOSpecalistHospitalSystem.DOStandard_Discharge_Summary objDOStandard_Discharge_Summary;
        DALSpecalistHospitalSystem.DALStandard_Discharge_Summary objDALStandard_Discharge_Summary;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;
        #endregion

        #region //decleration of variables
        public DataTable dt;
        public int Public_PatientIPDPId;
        public decimal AdministrationCharges;
        public decimal RegistrationCharges;
        public decimal RoomCharges;
        public decimal a;
        public decimal ProfessionalCharges;
        public decimal LabTestCharges;
        public decimal HospProceduresAndVisitsCharges;
        public decimal SurgicalProceduresCharges;
        public decimal ECGAndRadiologyTestsCharges;
        public decimal DrugsAndDisposablesCharges;
        public decimal Total_Amount;
        public decimal Total_Paid_Amount;
        public int FLAG_For_Update;
        public DataTable dtIPD_Discharge;
        public bool Isloaded;
        public int Public_ID;
        public DataTable dtPatientinfo;
        #endregion

        public frmFillIPDDischarge(int PatientIPDID)
        {
            try
            {
                InitializeComponent();
                dtpDischargeDate.Value = System.DateTime.Now;
                dtpFollowUpDate.Value = System.DateTime.Now;

                objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                objDOProfessionalCharges = new DOSpecalistHospitalSystem.DOProfessionalCharges();
                objDALProfessionalCharges = new DALSpecalistHospitalSystem.DALProfessionalCharges();

                Public_PatientIPDPId = PatientIPDID;
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = PatientIPDID;
                objDOPatientIPD.Flag = 8;
                DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dtPatientinfo = dt;
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;


                //for Approved By ComboBox
                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                objDOMaster_Consultant.Flag = 6;
                DataTable dtMaster_Consultant = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                cmbApprovedBy.DataSource = dtMaster_Consultant;
                cmbApprovedBy.DisplayMember = "Name";
                cmbApprovedBy.ValueMember = "ConsultantID";

                #region //for loading saved data if patient is present in Discharge table
                objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
                objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
                objDOPatientIPD_Discharge.Flag = 5;
                dtIPD_Discharge = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];
                if (dtIPD_Discharge.Rows.Count > 0)
                {
                    //this is for saving i.e. checking patient is present or not
                    FLAG_For_Update = 1;

                    
                    cmbApprovedBy.SelectedValue = Convert.ToInt32(dtIPD_Discharge.Rows[0]["ConsultantID"]);

                    txtDiagnosis.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["Diagnosis"]);

                  
                    txtHistory_Clinical_Finding.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["History_Clinical_Finding"]);
                   
                  txtInvestigation.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["Investigation"]);
                  txtProgress_In_Hospital.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["Progress_In_Hospital"]);
                    txtTreatmentOnAdmission.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["Treatment_On_Admission"]);
                    txtPatientConditionAtDischargeTime.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["PatientConditionAtDischargeTime"]);
                    txt_TreatmentOnDischarge.Text = Convert.ToString(dtIPD_Discharge.Rows[0]["Treatment_On_Discharge"]);

                    


                }
                else
                    FLAG_For_Update = 0;
                #endregion

                objDOMaster_SurgicalProcedureType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType();
                objDALMaster_SurgicalProcedureType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType();
                objDOMaster_SurgicalProcedureType.Flag = 5;
                DataTable DTmain = objDALMaster_SurgicalProcedureType.Load(objDOMaster_SurgicalProcedureType).Tables[0];
                cmbMainCategory.DataSource = DTmain;
                cmbMainCategory.DisplayMember = "Name";
                cmbMainCategory.ValueMember = "ID";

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

        private void btnSave_Click(object sender, EventArgs e)
        {
            frmAddedOn o = new frmAddedOn();
            o.ShowDialog();//don't use o.show() here
            if (o.Flag_Save == true)
            {
                dtpDischargeDate.Value = Convert.ToDateTime(o.dtAddedOn);
                objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();

                //getting old information
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 4;
                DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                string msg = "";
                #region//Check Insert or update condition
                objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
                objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
                objDOPatientIPD_Discharge.Flag = 5;
                DataTable dtIPDDischarge = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];
                if (dtIPDDischarge.Rows.Count == 0)
                {
                    //if (FLAG_For_Update == 0)
                    // {
                    objDOPatientIPD_Discharge.ID = Convert.ToInt32(objDALPatientIPD_Discharge.GetMaxCount());
                    objDOPatientIPD_Discharge.Flag = 1;
                    msg = "Record Added Successfully.";
                }
                else
                {
                    objDOPatientIPD_Discharge.ID = Convert.ToInt32(dtIPDDischarge.Rows[0]["ID"]);
                    objDOPatientIPD_Discharge.Flag = 2;
                    msg = "Record Updated Successfully.";
                }
                objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
                objDOPatientIPD_Discharge.ConsultantID = Convert.ToInt32(cmbApprovedBy.SelectedValue);
                objDOPatientIPD_Discharge.Diagnosis = txtDiagnosis.Text;
                //objDOPatientIPD_Discharge.HC = txtHC.Text;
               // objDOPatientIPD_Discharge.L = txtL.Text;
               // objDOPatientIPD_Discharge.Weight_On_Discharge_Date = txtWeightOnDischargeDate.Text;
                // objDOPatientIPD_Discharge.Follow_Up_On=

                objDOPatientIPD_Discharge.History_Clinical_Finding = txtHistory_Clinical_Finding.Text;
                objDOPatientIPD_Discharge.Investigation = txtInvestigation.Text;

                objDOPatientIPD_Discharge.Treatment_On_Admission = txtTreatmentOnAdmission.Text;
                objDOPatientIPD_Discharge.Progress_In_Hospital = txtProgress_In_Hospital.Text;
                objDOPatientIPD_Discharge.PatientConditionAtDischargeTime = txtPatientConditionAtDischargeTime.Text;
                objDOPatientIPD_Discharge.Treatment_On_Discharge = txt_TreatmentOnDischarge.Text;



                objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge);
                MessageBox.Show(msg);
                #endregion
                //update PatientIPD ,dicharge date.

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 4;
                DataTable dtPatientIPD1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                objDOPatientIPD.PatientId = Convert.ToInt32(dtPatientIPD1.Rows[0]["PatientId"]);
                objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatientIPD1.Rows[0]["AdmissionDate"]);
                objDOPatientIPD.DischargeDate = dtpDischargeDate.Value;//----------------------------------------//only this field is updated
                objDOPatientIPD.RelativeFName = dtPatientIPD1.Rows[0]["RelativeFName"].ToString();
                objDOPatientIPD.RelativeMName = dtPatientIPD1.Rows[0]["RelativeMName"].ToString();
                objDOPatientIPD.RelativeLName = dtPatientIPD1.Rows[0]["RelativeLName"].ToString();
                objDOPatientIPD.RelativeTeleNo = dtPatientIPD1.Rows[0]["RelativeTeleNo"].ToString();
                objDOPatientIPD.Relation = dtPatientIPD1.Rows[0]["Relation"].ToString();
                objDOPatientIPD.AdmissionType = Convert.ToInt32(dtPatientIPD1.Rows[0]["AdmissionType"]);
                objDOPatientIPD.RoomSegmentID = Convert.ToInt32(dtPatientIPD1.Rows[0]["RoomSegmentID"]);
                objDOPatientIPD.BedNo = Convert.ToInt32(dtPatientIPD1.Rows[0]["BedNo"]);
                objDOPatientIPD.ConsultantID = Convert.ToInt32(dtPatientIPD1.Rows[0]["ConsultantID"]);
                objDOPatientIPD.PatientIPDIDWithSr = Convert.ToString(dtPatientIPD1.Rows[0]["PatientIPDIDWithSr"]);
                objDOPatientIPD.Mediclaim = Convert.ToString(dtPatientIPD1.Rows[0]["Mediclaim"]);
                objDOPatientIPD.IsCheck = 0;
                objDOPatientIPD.FollowUpDate = dtpFollowUpDate.Value;

                objDOPatientIPD.Flag = 2;
                objDALPatientIPD.Load(objDOPatientIPD);


                //update IPDPatient_RoomSegment
                //first finding old id
                objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                objDOIPDPatient_RoomSegment.IPDId = Convert.ToString(Public_PatientIPDPId);
                objDOIPDPatient_RoomSegment.Flag = 7;
                DataTable dtNEWDischargeDate = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                //DateTime NEWdischargedate = Convert.ToDateTime(dtNEWDischargeDate.Rows[0]["ToDate"]);

                //now update it
                objDOIPDPatient_RoomSegment.ID = Convert.ToInt32(dtNEWDischargeDate.Rows[0]["ID"]);
                objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(dtNEWDischargeDate.Rows[0]["RoomSegmentId"]);
                objDOIPDPatient_RoomSegment.RoomNo = Convert.ToInt32(dtNEWDischargeDate.Rows[0]["RoomNo"]);
                objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(dtNEWDischargeDate.Rows[0]["BedNo"]);
                objDOIPDPatient_RoomSegment.IPDId = Convert.ToString(dtNEWDischargeDate.Rows[0]["IPDId"]);
                objDOIPDPatient_RoomSegment.FromDate = Convert.ToDateTime(dtNEWDischargeDate.Rows[0]["FromDate"]);
                //objDOIPDPatient_RoomSegment.ToDate = NEWdischargedate;
                objDOIPDPatient_RoomSegment.ToDate = Convert.ToDateTime(dtpDischargeDate.Value);
                objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToInt32(dtNEWDischargeDate.Rows[0]["AppliedRoomCharges"]);
                objDOIPDPatient_RoomSegment.Flag = 2;
                objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment);

                btnPrintDischargeSummary.Enabled = true;
            }
        }

        public void btnPrintDischargeSummary_Click(object sender, EventArgs e)
        {

            #region for update table PatientIPD_Discharge
    
            objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
            objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
            objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
            objDOPatientIPD_Discharge.Flag = 5;
            DataTable dtPatientIPD_Discharge = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];

                objDOPatientIPD_Discharge.ID = Convert.ToInt32(dtPatientIPD_Discharge.Rows[0]["ID"]);
                objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;                
                objDOPatientIPD_Discharge.ConsultantID = Convert.ToInt32(dtPatientIPD_Discharge.Rows[0]["ConsultantID"]);
                objDOPatientIPD_Discharge.Diagnosis = dtPatientIPD_Discharge.Rows[0]["Diagnosis"].ToString();

              
                objDOPatientIPD_Discharge.History_Clinical_Finding = dtPatientIPD_Discharge.Rows[0]["History_Clinical_Finding"].ToString();
                objDOPatientIPD_Discharge.Investigation = dtPatientIPD_Discharge.Rows[0]["Investigation"].ToString(); 
                objDOPatientIPD_Discharge.Treatment_On_Admission = dtPatientIPD_Discharge.Rows[0]["Treatment_On_Admission"].ToString();
                objDOPatientIPD_Discharge.Progress_In_Hospital = dtPatientIPD_Discharge.Rows[0]["Progress_In_Hospital"].ToString();
                objDOPatientIPD_Discharge.PatientConditionAtDischargeTime = dtPatientIPD_Discharge.Rows[0]["PatientConditionAtDischargeTime"].ToString();
                objDOPatientIPD_Discharge.Treatment_On_Discharge = dtPatientIPD_Discharge.Rows[0]["Treatment_On_Discharge"].ToString();

               
                objDOPatientIPD_Discharge.Flag = 2;
                objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge);
            #endregion
                //2 for Login to server
                IPD.IPDReports.rptDischargeSummary cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptDischargeSummary();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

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

                //report condition & parameters

                cryRpt.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
                cryRpt.SetParameterValue("ConsultantName", dataGridView1.Rows[0].Cells["ConsultantName"].Value.ToString());

                IPD.IPDReports.ReportViewerForm objDis = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                objDis.crystalReportViewer1.ReportSource = cryRpt;
                objDis.Refresh();
                objDis.Show();
                #region export
                
              
                #region new before installation

                //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();
                
                //MessageBox.Show(@"\\"+path);
                if (!System.IO.Directory.Exists(@path))
                {
                    //step 1 : create on D
                    //step 2 : share it


                    System.IO.Directory.CreateDirectory(@path);
                }
                
                if (!System.IO.Directory.Exists(@path + @"\OLD_DISCHARGE_SUMMARY"))
                {
                    System.IO.Directory.CreateDirectory(@path + @"\OLD_DISCHARGE_SUMMARY");
                }
                
                string filepath = @path + @"\OLD_DISCHARGE_SUMMARY\SSH_" + Public_PatientIPDPId + ".pdf";
                #endregion

                if (System.IO.File.Exists(filepath))
                {
                    System.IO.File.Delete(filepath);
                }
                cryRpt.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                #endregion
            
            
        }

        private void cmbMainCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Isloaded)
                {
                    objDOStandard_Discharge_Summary = new DOSpecalistHospitalSystem.DOStandard_Discharge_Summary();
                    objDALStandard_Discharge_Summary = new DALSpecalistHospitalSystem.DALStandard_Discharge_Summary();

                    objDOStandard_Discharge_Summary.SurgeryTypeID = Convert.ToInt32(cmbMainCategory.SelectedValue);
                    objDOStandard_Discharge_Summary.Flag = 5;
                    DataTable dtStandard_Discharge_Summary = objDALStandard_Discharge_Summary.Load(objDOStandard_Discharge_Summary).Tables[0];
                     Public_ID = Convert.ToInt32(dtStandard_Discharge_Summary.Rows[0]["ID"].ToString());

                        //load old data


                        
                        txtDiagnosis.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Diagnosis"]);

                        
                        txtHistory_Clinical_Finding.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["History_Clinical_Finding"]);

                      
                        txtInvestigation.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Investigation"]);

                        txtTreatmentOnAdmission.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Admission"]);

                        txtProgress_In_Hospital.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Progress_In_Hospital"]);
                        txtPatientConditionAtDischargeTime.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["PatientConditionAtDischargeTime"]);
                        txt_TreatmentOnDischarge.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Discharge"]);
                        //txtPatientConditionAtDischargeTime.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Discharge"]);

                        
                    

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        


        private void frmFillIPDDischarge_Load(object sender, EventArgs e)
        {
            dtpDischargeDate.Value = System.DateTime.Now;
            Isloaded = true;
        }

        private void LLAttachIPDReport_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //try
            //{
            //    frmAttachIPDReports o = new frmAttachIPDReports(dtPatientinfo, Public_PatientIPDPId);
            //    o.Show();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAssignDrugs_Click(object sender, EventArgs e)
        {
            try
            {
                frmAssignIPDDrugs o = new frmAssignIPDDrugs(Public_PatientIPDPId);
                o.Show();
            }      
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
    }
}

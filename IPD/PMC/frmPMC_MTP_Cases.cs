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

namespace SpecalistHospitalSystem
{
    public partial class frmPMC_MTP_Cases : Form
    {

        DOSpecalistHospitalSystem.DOPMC_MTP_Cases objDOPMC_MTP_Cases;
        DALSpecalistHospitalSystem.DALPMC_MTP_Cases objDALPMC_MTP_Cases;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        public int Public_IPDID;
        public int Public_ID;
        public int Public_Update;

        public frmPMC_MTP_Cases()
        {
            try
            {
                InitializeComponent();
                Public_Update = 0;

                Fill_Consultant_Combo();
                #region old
                //Public_IPDID = IPDID;

                //#region Fill General Information Of Patient

                //     objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                //     objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                //     objDOPatientIPD.PatientIPDID = Public_IPDID;
                //     objDOPatientIPD.Flag = 9;
                //     DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                //     txtPatientName.Text = dtPatientIPD.Rows[0]["PatientName"].ToString();
                //     txtAddress.Text = dtPatientIPD.Rows[0]["PatientAddress"].ToString();
                //     txtAge.Text = dtPatientIPD.Rows[0]["Age"].ToString();
                //     dtpDOAdmission.Value = Convert.ToDateTime(dtPatientIPD.Rows[0]["AdmissionDate"]);
                //     dtpDODischarge.Value = Convert.ToDateTime(dtPatientIPD.Rows[0]["DischargeDate"]);
                //     txtCity.Text=dtPatientIPD.Rows[0]["City"].ToString();
                //     txtState.Text = dtPatientIPD.Rows[0]["State"].ToString(); 

                //#endregion

                //objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                //objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
                //objDODeliveryRegister.RegNo_IPDID = Public_IPDID;
                //objDODeliveryRegister.Flag = 6;
                //DataTable dtOLDENTRY = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];

                //if (dtOLDENTRY.Rows.Count > 0)
                //{
                //    Public_Update = 1;
                //    Public_ID = Convert.ToInt32(dtOLDENTRY.Rows[0]["ID"]);
                //    txtID.Text = dtOLDENTRY.Rows[0]["RegNo_IPDID"].ToString();
                //    txtTeleNo.Text = dtOLDENTRY.Rows[0]["HusbandFullName"].ToString();
                //    txtIdentificationNo.Text = dtOLDENTRY.Rows[0]["HusbandAge"].ToString();
                //    txtDiseaseName.Text = dtOLDENTRY.Rows[0]["HusbandEducation"].ToString();
                //    txtOHMale.Text = dtOLDENTRY.Rows[0]["OH_Male"].ToString();
                //    txtOHFemale.Text = dtOLDENTRY.Rows[0]["OH_Female"].ToString();
                //    txtOHAbortion.Text = dtOLDENTRY.Rows[0]["OH_Abortion"].ToString();
                //    txtOHRemarks.Text = dtOLDENTRY.Rows[0]["OH_Remarks"].ToString();

                //    dtpDOC_BirthDate.Value = Convert.ToDateTime(dtOLDENTRY.Rows[0]["DOC_BirthDate"]);
                //    cmbDOCDay.Text = dtOLDENTRY.Rows[0]["DOC_Day"].ToString();
                //    cmbDOCSex.Text = dtOLDENTRY.Rows[0]["DOC_Sex"].ToString();
                //    txtDOCWeight.Text = dtOLDENTRY.Rows[0]["DOC_Weight"].ToString();

                //    txtDOCOE.Text = dtOLDENTRY.Rows[0]["OE"].ToString();
                //    txtDOCBloodGroup.Text = dtOLDENTRY.Rows[0]["BloodGroup"].ToString();
                //    txtDOCApgarScore.Text = dtOLDENTRY.Rows[0]["ApgarScore"].ToString();
                //    txtDOCTypeOfDeliveryAndIndication.Text = dtOLDENTRY.Rows[0]["DeleveryType_Indi_Intrv"].ToString();

                //    txtBirthNotfc_FormNo.Text = dtOLDENTRY.Rows[0]["BirthNotfc_FormNo"].ToString();
                //    dtpBirthNotfc_Date.Value = Convert.ToDateTime(dtOLDENTRY.Rows[0]["BirthNotfc_Date"]);
                //    txtMotherAddl_Religion.Text = dtOLDENTRY.Rows[0]["MotherAddl_Religion"].ToString(); ;
                //    txtMotherAddl_Education.Text = dtOLDENTRY.Rows[0]["MotherAddl_Education"].ToString(); ;
                //    txtMotherAddl_BloodGroup.Text = dtOLDENTRY.Rows[0]["MotherAddl_BloodGroup"].ToString(); ;

                //}
                //else
                //{
                //    Public_Update = 0;
                //    txtID.Text = Public_IPDID.ToString(); ;
                //}
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void Fill_Consultant_Combo()
        {
            objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
            objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
            objDOMaster_Consultant.Flag = 6;
            DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];           
            dt.DefaultView.Sort = "Name asc";

            cmbMTPDrName.DataSource = dt;
            cmbMTPDrName.DisplayMember = "Name";
            cmbMTPDrName.ValueMember = "ConsultantID";
            dt.DefaultView.Sort = "Name asc";

            cmbOpinionDrName.DataSource = dt;
            cmbOpinionDrName.DisplayMember = "Name";
            cmbOpinionDrName.ValueMember = "ConsultantID";
            dt.DefaultView.Sort = "Name asc";
        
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
            try
            {
                string msg = "";
                objDOPMC_MTP_Cases = new DOSpecalistHospitalSystem.DOPMC_MTP_Cases();
                objDALPMC_MTP_Cases = new DALSpecalistHospitalSystem.DALPMC_MTP_Cases();


                if (Public_Update == 1)
                {
                    objDOPMC_MTP_Cases.ID = Public_ID;
                    objDOPMC_MTP_Cases.Flag = 2;
                    msg = "Record Updated Successfully.";
                }
                else
                {
                    objDOPMC_MTP_Cases.ID = objDALPMC_MTP_Cases.GetMaxCount();
                    objDOPMC_MTP_Cases.Flag = 1;
                    msg = "Record Added Successfully.";
                }



                //objDOPMC_MTP_Cases.ID = Convert.ToInt32(txtID.Text);
                objDOPMC_MTP_Cases.AdmissionDate = dtpDOAdmission.Value;
                objDOPMC_MTP_Cases.DischargeDate = dtpDODischarge.Value;
                objDOPMC_MTP_Cases.PatientName = txtPatientName.Text;
                objDOPMC_MTP_Cases.Wife_DaughterOf = txtWife_DaughterOf.Text;
                objDOPMC_MTP_Cases.AgeGroup = cmbAgeGroup.Text;
                objDOPMC_MTP_Cases.Religion = cmbReligion.Text;

                objDOPMC_MTP_Cases.Address = txtAddress.Text;
                objDOPMC_MTP_Cases.City = txtCity.Text;
                objDOPMC_MTP_Cases.State = txtState.Text;
                objDOPMC_MTP_Cases.TeleNo = txtTeleNo.Text;

                objDOPMC_MTP_Cases.PregnancyDuration = cmbPregnancyDuration.Text;
                objDOPMC_MTP_Cases.SexOfFoetus = cmbSexOfFoetus.Text;
                objDOPMC_MTP_Cases.ReasonsForMTP = cmbReasonsForMTP.Text;
                objDOPMC_MTP_Cases.MTPDate = dtpMTPDate.Value;
                objDOPMC_MTP_Cases.OpinionDrName = cmbOpinionDrName.Text;
                objDOPMC_MTP_Cases.MTPDrName = cmbMTPDrName.Text;
                objDOPMC_MTP_Cases.TerminationWith = cmbTerminationWith.Text;
                objDOPMC_MTP_Cases.NoDeathsReported = cmbNoDeathsReported.Text;
                objDOPMC_MTP_Cases.FamilyWelfareProgram = cmbFamilyWelfareProgram.Text;
                objDOPMC_MTP_Cases.PC_PNDT_Act2003 = cmbPC_PNDT_Act2003.Text;
                objDOPMC_MTP_Cases.MTP_by_MedicalMethods = cmbMTP_by_MedicalMethods.Text;


                objDALPMC_MTP_Cases.Load(objDOPMC_MTP_Cases);
                
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }     
    }
}

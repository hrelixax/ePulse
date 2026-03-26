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
    public partial class frmPMC_CommunicableDiseasesModule : Form
    {

        DOSpecalistHospitalSystem.DOPMC_CommunicableDiseasesModule objDOPMC_CommunicableDiseasesModule;
        DALSpecalistHospitalSystem.DALPMC_CommunicableDiseasesModule objDALPMC_CommunicableDiseasesModule;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
     

        public int Public_IPDID;
        public int Public_ID;
        public int Public_Update;

        public frmPMC_CommunicableDiseasesModule()
        {
            try
            {
                InitializeComponent();
                Public_Update = 0;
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
                objDOPMC_CommunicableDiseasesModule = new DOSpecalistHospitalSystem.DOPMC_CommunicableDiseasesModule();
                objDALPMC_CommunicableDiseasesModule= new DALSpecalistHospitalSystem.DALPMC_CommunicableDiseasesModule();


                if (Public_Update == 1)
                {
                    objDOPMC_CommunicableDiseasesModule.ID = Public_ID;
                    objDOPMC_CommunicableDiseasesModule.Flag = 2;
                    msg = "Record Updated Successfully.";
                }
                else
                {
                    objDOPMC_CommunicableDiseasesModule.ID = objDALPMC_CommunicableDiseasesModule.GetMaxCount();
                    objDOPMC_CommunicableDiseasesModule.Flag = 1;
                    msg = "Record Added Successfully.";
                }



               // objDOPMC_CommunicableDiseasesModule.ID = Convert.ToInt32(txtID.Text);
                objDOPMC_CommunicableDiseasesModule.AdmissionDate = dtpDOAdmission.Value;
                objDOPMC_CommunicableDiseasesModule.DischargeDate = dtpDODischarge.Value;
                objDOPMC_CommunicableDiseasesModule.PatientName = txtPatientName.Text;
                objDOPMC_CommunicableDiseasesModule.Age = Convert.ToInt32(txtAge.Text);
                objDOPMC_CommunicableDiseasesModule.Address = txtAddress.Text;
                objDOPMC_CommunicableDiseasesModule.City = txtCity.Text;
                objDOPMC_CommunicableDiseasesModule.State = txtState.Text;
                objDOPMC_CommunicableDiseasesModule.TeleNo = txtTeleNo.Text;
                objDOPMC_CommunicableDiseasesModule.IdentificationNumber = txtIdentificationNo.Text;
                objDOPMC_CommunicableDiseasesModule.DiseaseName = txtDiseaseName.Text;
                objDOPMC_CommunicableDiseasesModule.DiseaseName=txtDiseaseName.Text;
                objDOPMC_CommunicableDiseasesModule.TreatmentInitiationDate = dtpTreatmentInitiationDate.Value;
                
                objDALPMC_CommunicableDiseasesModule.Load(objDOPMC_CommunicableDiseasesModule);
                
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }     
    }
}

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
    public partial class frmHospManagement_FumigationRecord : Form
    {

        DOSpecalistHospitalSystem.DOHospManagement_FumigationRecord objDOHospManagement_FumigationRecord;
        DALSpecalistHospitalSystem.DALHospManagement_FumigationRecord objDALHospManagement_FumigationRecord;
        
     

        public int Public_IPDID;
        public int Public_ID;
        public int Public_Update;

        public frmHospManagement_FumigationRecord()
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
                objDOHospManagement_FumigationRecord = new DOSpecalistHospitalSystem.DOHospManagement_FumigationRecord();
                objDALHospManagement_FumigationRecord = new DALSpecalistHospitalSystem.DALHospManagement_FumigationRecord();


                if (Public_Update == 1)
                {
                    objDOHospManagement_FumigationRecord.ID = Public_ID;
                    objDOHospManagement_FumigationRecord.Flag = 2;
                    msg = "Record Updated Successfully.";
                }
                else
                {
                    objDOHospManagement_FumigationRecord.ID = objDALHospManagement_FumigationRecord.GetMaxCount();
                    objDOHospManagement_FumigationRecord.Flag = 1;
                    msg = "Record Added Successfully.";
                }



                //objDOHospManagement_FumigationRecord.ID = Convert.ToInt32(txtID.Text);
                objDOHospManagement_FumigationRecord.EventDate = dtpEventDate.Value;
                objDOHospManagement_FumigationRecord.OT_Number = txtOT_Number.Text;
                objDOHospManagement_FumigationRecord.Method = cmbMethod.Text;
                objDOHospManagement_FumigationRecord.StartedByName = txtStartedByName.Text;
                objDOHospManagement_FumigationRecord.StartedAtDate = dtpStartedAtDate.Value;
                objDOHospManagement_FumigationRecord.FinishedAtDate = dtpFinishedAtDate.Value;
                objDOHospManagement_FumigationRecord.SupervisedByName = txtSupervisedByName.Text;
                objDOHospManagement_FumigationRecord.Remarks = txtRemarks.Text;

                objDALHospManagement_FumigationRecord.Load(objDOHospManagement_FumigationRecord);
                
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }     
    }
}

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

namespace SpecalistHospitalSystem
{
    public partial class frmStandardDischargeSummary : Form
    {
        #region //declaring objects

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;

        DOSpecalistHospitalSystem.DOStandard_Discharge_Summary objDOStandard_Discharge_Summary;
        DALSpecalistHospitalSystem.DALStandard_Discharge_Summary objDALStandard_Discharge_Summary;
        #endregion

        #region //decleration of variables
       
       
     
        public bool Isloaded;
        public int Public_ID;
        
        #endregion

        public frmStandardDischargeSummary()
        {
            try
            {
                InitializeComponent();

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
            try
            {
                objDOStandard_Discharge_Summary = new DOSpecalistHospitalSystem.DOStandard_Discharge_Summary();
                objDALStandard_Discharge_Summary = new DALSpecalistHospitalSystem.DALStandard_Discharge_Summary();

                objDOStandard_Discharge_Summary.ID = Public_ID;
                objDOStandard_Discharge_Summary.SurgeryTypeID = Convert.ToInt32( cmbMainCategory.SelectedValue);
                objDOStandard_Discharge_Summary.Diagnosis = txtDiagnosis.Text;
                objDOStandard_Discharge_Summary.History_Clinical_Finding = txtHistory_Clinical_Finding.Text;
                objDOStandard_Discharge_Summary.Investigation = txtInvestigation.Text;
                
                objDOStandard_Discharge_Summary.Treatment_On_Admission = txtTreatmentOnAdmission.Text;
                objDOStandard_Discharge_Summary.Progress_In_Hospital = txtProgressInHospital.Text;
                objDOStandard_Discharge_Summary.PatientConditionAtDischargeTime = txtPatientConditionAtDischargeTime.Text;
                objDOStandard_Discharge_Summary.Treatment_On_Discharge = txtTreatmentOnDischarge.Text;
                objDOStandard_Discharge_Summary.Flag = 2;

                objDALStandard_Discharge_Summary.Load(objDOStandard_Discharge_Summary);
                MessageBox.Show("Record Added sucessfully...");

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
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
                    txtProgressInHospital.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Progress_In_Hospital"]);
                    txtPatientConditionAtDischargeTime.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["PatientConditionAtDischargeTime"]);
                    txtTreatmentOnDischarge.Text = Convert.ToString(dtStandard_Discharge_Summary.Rows[0]["Treatment_On_Discharge"]);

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

        


        private void frmStandardDischargeSummary_Load(object sender, EventArgs e)
        {
           
            Isloaded = true;
        }           

    }
}

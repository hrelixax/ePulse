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
    public partial class frmDeliveryRegister : Form
    {

        DOSpecalistHospitalSystem.DODeliveryRegister objDODeliveryRegister;
        DALSpecalistHospitalSystem.DALDeliveryRegister objDALDeliveryRegister;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
     

        public int Public_IPDID;
        public int Public_ID;
        public int Public_Update;

        public frmDeliveryRegister(int IPDID)
        {
            try
            {
                InitializeComponent();
                Public_IPDID = IPDID;

                #region Fill General Information Of Patient

                     objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                     objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                     objDOPatientIPD.PatientIPDID = Public_IPDID;
                     objDOPatientIPD.Flag = 9;
                     DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                     txtPatientName.Text = dtPatientIPD.Rows[0]["PatientName"].ToString();
                     txtAddress.Text = dtPatientIPD.Rows[0]["PatientAddress"].ToString();
                     txtAge.Text = dtPatientIPD.Rows[0]["AgeYear"].ToString();
                     dtpDOAdmission.Value = Convert.ToDateTime(dtPatientIPD.Rows[0]["AdmissionDate"]);
                     dtpDODischarge.Value = Convert.ToDateTime(dtPatientIPD.Rows[0]["DischargeDate"]);
                     txtCity.Text=dtPatientIPD.Rows[0]["City"].ToString();
                     txtState.Text = dtPatientIPD.Rows[0]["State"].ToString(); 

                #endregion

                objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();
                objDODeliveryRegister.RegNo_IPDID = Public_IPDID;
                objDODeliveryRegister.Flag = 6;
                DataTable dtOLDENTRY = objDALDeliveryRegister.Load(objDODeliveryRegister).Tables[0];

                if (dtOLDENTRY.Rows.Count > 0)
                {
                    Public_Update = 1;
                    Public_ID = Convert.ToInt32(dtOLDENTRY.Rows[0]["ID"]);
                    txtRegNo.Text = dtOLDENTRY.Rows[0]["RegNo_IPDID"].ToString();
                    txtHusbandFullName.Text = dtOLDENTRY.Rows[0]["HusbandFullName"].ToString();
                    txtHusbandAge.Text = dtOLDENTRY.Rows[0]["HusbandAge"].ToString();
                    txtHusbandEducation.Text = dtOLDENTRY.Rows[0]["HusbandEducation"].ToString();
                    txtOHMale.Text = dtOLDENTRY.Rows[0]["OH_Male"].ToString();
                    txtOHFemale.Text = dtOLDENTRY.Rows[0]["OH_Female"].ToString();
                    txtOHAbortion.Text = dtOLDENTRY.Rows[0]["OH_Abortion"].ToString();
                    txtOHRemarks.Text = dtOLDENTRY.Rows[0]["OH_Remarks"].ToString();

                    dtpDOC_BirthDate.Value = Convert.ToDateTime(dtOLDENTRY.Rows[0]["DOC_BirthDate"]);
                    cmbDOCDay.Text = dtOLDENTRY.Rows[0]["DOC_Day"].ToString();
                    cmbDOCSex.Text = dtOLDENTRY.Rows[0]["DOC_Sex"].ToString();
                    txtDOCWeight.Text = dtOLDENTRY.Rows[0]["DOC_Weight"].ToString();

                    txtDOCOE.Text = dtOLDENTRY.Rows[0]["OE"].ToString();
                    txtDOCBloodGroup.Text = dtOLDENTRY.Rows[0]["BloodGroup"].ToString();
                    txtDOCApgarScore.Text = dtOLDENTRY.Rows[0]["ApgarScore"].ToString();
                    txtDOCTypeOfDeliveryAndIndication.Text = dtOLDENTRY.Rows[0]["DeleveryType_Indi_Intrv"].ToString();

                    txtBirthNotfc_FormNo.Text = dtOLDENTRY.Rows[0]["BirthNotfc_FormNo"].ToString();
                    dtpBirthNotfc_Date.Value = Convert.ToDateTime(dtOLDENTRY.Rows[0]["BirthNotfc_Date"]);
                    txtMotherAddl_Religion.Text = dtOLDENTRY.Rows[0]["MotherAddl_Religion"].ToString(); ;
                    txtMotherAddl_Education.Text = dtOLDENTRY.Rows[0]["MotherAddl_Education"].ToString(); ;
                    txtMotherAddl_BloodGroup.Text = dtOLDENTRY.Rows[0]["MotherAddl_BloodGroup"].ToString(); ;

                }
                else
                {
                    Public_Update = 0;
                    txtRegNo.Text = Public_IPDID.ToString(); ;
                }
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
                objDODeliveryRegister = new DOSpecalistHospitalSystem.DODeliveryRegister();
                objDALDeliveryRegister = new DALSpecalistHospitalSystem.DALDeliveryRegister();


                if (Public_Update == 1)
                {
                    objDODeliveryRegister.ID = Public_ID;
                    objDODeliveryRegister.Flag = 2;
                    msg = "Record Updated Successfully.";
                }
                else
                {
                    objDODeliveryRegister.ID = objDALDeliveryRegister.GetMaxCount();
                    objDODeliveryRegister.Flag = 1;
                    msg = "Record Added Successfully.";
                }
                

                
                objDODeliveryRegister.RegNo_IPDID = Convert.ToInt32(txtRegNo.Text);
                objDODeliveryRegister.HusbandFullName = txtHusbandFullName.Text;
                objDODeliveryRegister.HusbandAge = Convert.ToInt32(txtHusbandAge.Text);
                objDODeliveryRegister.HusbandEducation = txtHusbandEducation.Text;
                objDODeliveryRegister.OH_Male=Convert.ToInt32(txtOHMale.Text);
                objDODeliveryRegister.OH_Female = Convert.ToInt32(txtOHFemale.Text);
                objDODeliveryRegister.OH_Abortion = Convert.ToInt32(txtOHAbortion.Text);
                objDODeliveryRegister.OH_Remarks = txtOHRemarks.Text;
                objDODeliveryRegister.DOC_BirthDate = dtpDOC_BirthDate.Value;

                objDODeliveryRegister.DOC_Day = cmbDOCDay.Text;
                objDODeliveryRegister.DOC_Sex = cmbDOCSex.Text;
                objDODeliveryRegister.DOC_Weight = Convert.ToDecimal(txtDOCWeight.Text);

                objDODeliveryRegister.OE = Convert.ToInt32(txtDOCOE.Text);
                objDODeliveryRegister.BloodGroup=txtDOCBloodGroup.Text;
                objDODeliveryRegister.ApgarScore=txtDOCApgarScore.Text;
                objDODeliveryRegister.DeleveryType_Indi_Intrv=txtDOCTypeOfDeliveryAndIndication.Text;
                objDODeliveryRegister.BirthNotfc_FormNo=Convert.ToInt32(txtBirthNotfc_FormNo.Text);
                objDODeliveryRegister.BirthNotfc_Date=dtpBirthNotfc_Date.Value;
                objDODeliveryRegister.MotherAddl_Religion=txtMotherAddl_Religion.Text;

                objDODeliveryRegister.MotherAddl_Education=txtMotherAddl_Education.Text;
                objDODeliveryRegister.MotherAddl_BloodGroup = txtMotherAddl_BloodGroup.Text;
              
                objDALDeliveryRegister.Load(objDODeliveryRegister);
                MessageBox.Show(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintBirthCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                //2 for Login to server                 
                Reports.rptBirthCertificate cryRptNew = new Reports.rptBirthCertificate();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "Clocalhost\SQLEXPRESS\SQLEXPRESS\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_SSH";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("IPDID", Public_IPDID);

                frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

          
    }
}

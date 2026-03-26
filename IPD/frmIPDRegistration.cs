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
using System.IO;
using System.Diagnostics;

namespace SpecalistHospitalSystem
{
    public partial class frmIPDRegistration : Form
    {
        public int PatientId_Public;
        public int selectedby;
        public int PatientIPDId_Public;
        public string cryDist;

        private int IsLoaded;

        #region declaration of all objects
        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOROLE_MANAGEMENT objDOROLE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALROLE_MANAGEMENT objDALROLE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOAdmission_Type objDOAdmission_Type;
        DALSpecalistHospitalSystem.DALAdmission_Type objDALAdmission_Type;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;

        DOSpecalistHospitalSystem.DOMaster_Bed objDOMaster_Bed;
        DALSpecalistHospitalSystem.DALMaster_Bed objDALMaster_Bed;

        DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment objDOIPDPatient_RoomSegment;
        DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment objDALIPDPatient_RoomSegment;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOMaster_Emergency_Charges objDOMaster_Emergency_Charges;
        DALSpecalistHospitalSystem.DALMaster_Emergency_Charges objDALMaster_Emergency_Charges;


        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DALSpecalistHospitalSystem.Validation objValidation;
        #endregion

        public int FLAG;

        //default 
        public frmIPDRegistration(int PatientId, int cmbAdmissionIndex, DateTime AdmissionDate)
        {
            try
            {
                InitializeComponent();
                dtpDOAdmission.Value = System.DateTime.Now;
                dtpDODischarge.Value = System.DateTime.Now;

                dtpDOAdmission.Value = AdmissionDate;
                //filling DGV
                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                objDOPatientIntro.PatientId = PatientId;
                objDOPatientIntro.Flag = 5;
                DataTable DT = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                dataGridView1.DataSource = DT;
                PatientId_Public = PatientId;// Convert.ToInt32(DT.Rows[0]["PatientId"]);
                //hiding
                /*Address, Age, Sex, City, State, 
                     Phone, PurposeId, ReferredId, ConsultantId, Reason, AddedBy, AddedOn*/
                //dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView1.Columns["AgeYear"].Visible = false;
                dataGridView1.Columns["AgeMonth"].Visible = false;
                dataGridView1.Columns["Sex"].Visible = false;
                dataGridView1.Columns["State"].Visible = false;
                dataGridView1.Columns["PurposeId"].Visible = false;
                dataGridView1.Columns["ReferredId"].Visible = false;
                dataGridView1.Columns["ConsultantId"].Visible = false;
                dataGridView1.Columns["Reason"].Visible = false;
                dataGridView1.Columns["AddedBy"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;


                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant.Flag = 6;
                DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                dt.DefaultView.Sort = "Name asc";
                cmbConsultant.DataSource = dt;
                cmbConsultant.DisplayMember = "Name";
                cmbConsultant.ValueMember = "ConsultantID";
                dt.DefaultView.Sort = "Name asc";

                objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                objDORoomSegment.Flag = 4;
                DataTable dt1 = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                dt1.DefaultView.Sort = "Name asc";
                cmbRoomSegment.DataSource = dt1;
                cmbRoomSegment.DisplayMember = "Name";
                cmbRoomSegment.ValueMember = "ID";
                dt1.DefaultView.Sort = "Name asc";

                objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                objDOAdmission_Type.Flag = 4;
                DataTable dt2 = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                dt2.DefaultView.Sort = "Name asc";
                cmbTypeOfAdmission.DataSource = dt2;
                cmbTypeOfAdmission.DisplayMember = "Name";
                cmbTypeOfAdmission.ValueMember = "ID";
                dt2.DefaultView.Sort = "Name asc";

                cmbTypeOfAdmission.SelectedIndex = cmbAdmissionIndex;

                IsLoaded = 1;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public frmIPDRegistration(int PatientIPDId, int flag)//for updation
        {
            try
            {

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                InitializeComponent();

                //cmbTypeOfAdmission.Enabled = false;
                dtpDODischarge.Enabled = false;

                PatientIPDId_Public = PatientIPDId;
                //txtIPDNo.Text = "IMax/IPD/" + PatientIPDId_Public;

                #region //this is for IPD registration only
                if (flag == 11)
                {
                    //write code for filling whole form

                    FLAG = 1;//for updation in SAVE button

                    //1]Filling DGV:
                    objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);//for filling DGV

                    //filling DGV
                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;
                    objDOPatientIntro.Flag = 5;
                    DataTable DT = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    dataGridView1.DataSource = DT;
                    PatientId_Public = PatientId;// Convert.ToInt32(DT.Rows[0]["PatientId"]);
                    //hiding
                    /*Address, Age, Sex, City, State, 
                         Phone, PurposeId, ReferredId, ConsultantId, Reason, AddedBy, AddedOn*/
                    dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["AgeYear"].Visible = false;
                    dataGridView1.Columns["AgeMonth"].Visible = false;
                    dataGridView1.Columns["Sex"].Visible = false;
                    dataGridView1.Columns["State"].Visible = false;
                    dataGridView1.Columns["PurposeId"].Visible = false;
                    dataGridView1.Columns["ReferredId"].Visible = false;
                    dataGridView1.Columns["ConsultantId"].Visible = false;
                    dataGridView1.Columns["Reason"].Visible = false;
                    dataGridView1.Columns["AddedBy"].Visible = false;
                    dataGridView1.Columns["AddedOn"].Visible = false;
                    //dataGridView1.Columns["PatientIdWithSr"].Visible = false;

                    //2]Filling Combos:
                    objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                    objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                    objDOMaster_Consultant.Flag = 4;
                    DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                    cmbConsultant.DataSource = dt;
                    cmbConsultant.DisplayMember = "Name";
                    cmbConsultant.ValueMember = "ConsultantID";
                    dt.DefaultView.Sort = "Name asc";
                    cmbConsultant.SelectedValue = Convert.ToInt32(dtPatientIPD.Rows[0]["ConsultantID"]);


                    objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                    objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                    objDORoomSegment.Flag = 4;
                    DataTable dt1 = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                    cmbRoomSegment.DataSource = dt1;
                    cmbRoomSegment.DisplayMember = "Name";
                    cmbRoomSegment.ValueMember = "ID";


                    objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                    objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                    objDOAdmission_Type.Flag = 4;
                    DataTable dt2 = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                    cmbTypeOfAdmission.DataSource = dt2;
                    cmbTypeOfAdmission.DisplayMember = "Name";
                    cmbTypeOfAdmission.ValueMember = "ID";

                    //testing
                    cmbTypeOfAdmission.SelectedValue = 1;
                    //cmbTypeOfAdmission.SelectedValue = dtPatientIPD.Rows[0]["AdmissionType"].ToString();

                    //get admission date from main page
                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    dtpDOAdmission.Value = Convert.ToDateTime(dtt.Rows[0]["AdmissionDate"]);
                    txtIPDNo.Text = dtt.Rows[0]["PatientIPDIDWithSr"].ToString();
                    forrefdoc();
                }
                #endregion
                else
                {
                    #region Else part
                    if (flag == 1)
                        FLAG = 1;//for updation


                    //find PatientId

                    objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);//for filling DGV

                    //now assign all values
                    dtpDOAdmission.DataBindings.Add("Text", dtPatientIPD, "AdmissionDate");
                    dtpDODischarge.DataBindings.Add("Text", dtPatientIPD, "DischargeDate");


                    txtFName.DataBindings.Add("Text", dtPatientIPD, "RelativeFName");
                    txtMName.DataBindings.Add("Text", dtPatientIPD, "RelativeMName");
                    txtLName.DataBindings.Add("Text", dtPatientIPD, "RelativeLName");
                    txtRelation.DataBindings.Add("Text", dtPatientIPD, "Relation");
                    txtRelativeTeleNo.DataBindings.Add("Text", dtPatientIPD, "RelativeTeleNo");
                    cmbMediclaim.DataBindings.Add("Text", dtPatientIPD, "Mediclaim");
                    //combo are filling at last after assigning datasource

                    //filling DGV
                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;
                    objDOPatientIntro.Flag = 5;
                    DataTable DT = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    dataGridView1.DataSource = DT;
                    PatientId_Public = PatientId;// Convert.ToInt32(DT.Rows[0]["PatientId"]);
                    //hiding
                    /*Address, Age, Sex, City, State, 
                         Phone, PurposeId, ReferredId, ConsultantId, Reason, AddedBy, AddedOn*/
                    dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["AgeYear"].Visible = false;
                    dataGridView1.Columns["AgeMonth"].Visible = false;
                    dataGridView1.Columns["Sex"].Visible = false;
                    dataGridView1.Columns["State"].Visible = false;
                    dataGridView1.Columns["PurposeId"].Visible = false;
                    dataGridView1.Columns["ReferredId"].Visible = false;
                    dataGridView1.Columns["ConsultantId"].Visible = false;
                    dataGridView1.Columns["Reason"].Visible = false;
                    dataGridView1.Columns["AddedBy"].Visible = false;
                    dataGridView1.Columns["AddedOn"].Visible = false;


                    objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                    objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                    objDOMaster_Consultant.Flag = 4;
                    DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                    cmbConsultant.DataSource = dt;
                    cmbConsultant.DisplayMember = "Name";
                    cmbConsultant.ValueMember = "ConsultantID";
                    dt.DefaultView.Sort = "Name asc";

                    objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                    objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                    objDORoomSegment.Flag = 4;
                    DataTable dt1 = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                    cmbRoomSegment.DataSource = dt1;
                    cmbRoomSegment.DisplayMember = "Name";
                    cmbRoomSegment.ValueMember = "ID";


                    objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                    objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                    objDOAdmission_Type.Flag = 4;
                    DataTable dt2 = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                    cmbTypeOfAdmission.DataSource = dt2;
                    cmbTypeOfAdmission.DisplayMember = "Name";
                    cmbTypeOfAdmission.ValueMember = "ID";

                    //assigning old/retrieve values to combos
                    cmbTypeOfAdmission.SelectedValue = dtPatientIPD.Rows[0]["AdmissionType"].ToString();
                    cmbRoomSegment.SelectedValue = dtPatientIPD.Rows[0]["RoomSegmentID"].ToString();

                   

                    //cmbBedNo.SelectedValue = dtPatientIPD.Rows[0]["BedNo"].ToString();
                    cmbBedNo.Text = dtPatientIPD.Rows[0]["BedNo"].ToString();

                    cmbConsultant.SelectedValue = dtPatientIPD.Rows[0]["ConsultantId"].ToString();
                    txtIPDNo.Text = dtPatientIPD.Rows[0]["PatientIPDIDWithSr"].ToString();
                    //disable
                    //dtpDOAdmission.Enabled = false;
                    //cmbTypeOfAdmission.Enabled = false;
                    cmbRoomSegment.Enabled = false;
                    cmbBedNo.Enabled = false;

                    //cmbConsultant.Enabled = false;
                    //end disable------------------------

                    Fun_Upload_Files1("PatientPhoto");
                    //Find user type using 
                    objDOROLE_MANAGEMENT = new DOSpecalistHospitalSystem.DOROLE_MANAGEMENT();
                    objDALROLE_MANAGEMENT = new DALSpecalistHospitalSystem.DALROLE_MANAGEMENT();
                    objDOROLE_MANAGEMENT.Emp_ID = Properties.Settings.Default.LoginEmpID;
                    objDOROLE_MANAGEMENT.Flag = 6;
                    DataTable dtMasterRole = objDALROLE_MANAGEMENT.Load(objDOROLE_MANAGEMENT).Tables[0];
                    int usertype = 0;
                    if (dtMasterRole.Rows.Count > 0)
                    {
                        usertype = Convert.ToInt32(dtMasterRole.Rows[0]["PrimaryRole"]);
                    }

                    if (usertype == 1 || usertype == 2)
                        cmbRefferedBy.Enabled = true;
                    else
                        cmbRefferedBy.Enabled = false;
                    #endregion


                }
                forrefdoc();
            }//end of try block
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void Fun_Upload_Files1(string File_Name)
        {
            try
            {
                

                string File_Path = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public + "_" + File_Name;

                string S = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public;

                if (Directory.Exists(S))
                {
                    string[] sArr = Directory.GetFiles(S, File_Name + "*");

                    if (sArr.Length == 1)
                    {
                         string filefullpath = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public + "\\" + File_Name +".jpg";
                        imageFile.Image = Image.FromFile(filefullpath);
                    }
                    
                }
                btnUploadPhoto.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void forrefdoc()
        {
            //-------------------------
            //adding SELF
            objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
            objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
            objDOMaster_ReferredDoc.Flag = 4;
            DataTable dtA = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

            DataRow drr;
            drr = dtA.NewRow();
            drr["RefDocId"] = "0";
            drr["Name"] = "Self";
            dtA.Rows.Add(drr);
            dtA.DefaultView.Sort = "Name asc";

            //-------------------------

            cmbRefferedBy.DataSource = dtA;
            cmbRefferedBy.DisplayMember = "Name";
            cmbRefferedBy.ValueMember = "RefDocId";
            IsLoaded = 1;//this is for above both cases

            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            objDOPatientIntro.PatientId = PatientId_Public;
            objDOPatientIntro.Flag = 5;
            DataTable dtch = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
            cmbRefferedBy.SelectedValue = Convert.ToInt32(dtch.Rows[0]["ReferredId"]);
        }

        private void btnCheckBedIsCheck_Click(object sender, EventArgs e)
        {

        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                #region //for messagebox text [ i.e. "must" ]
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
                if (txtRelation.Text == "")
                {
                    must += " Relation";
                    txtRelation.BackColor = Color.Salmon;
                }
                else
                    txtRelation.BackColor = Color.White;
                if (txtRelativeTeleNo.Text == "")
                {
                    must += " RelativeTeleNo";
                    txtRelativeTeleNo.BackColor = Color.Salmon;
                }
                else
                    txtRelativeTeleNo.BackColor = Color.White;
                if (cmbTypeOfAdmission.Text == "")
                {
                    must += " TypeOfAdmission";
                    cmbTypeOfAdmission.BackColor = Color.Salmon;
                }
                else
                    cmbTypeOfAdmission.BackColor = Color.White;
                if (cmbRoomSegment.Text == "")
                {
                    must += " RoomSegment";
                    cmbRoomSegment.BackColor = Color.Salmon;
                }
                else
                    cmbRoomSegment.BackColor = Color.White;
                if (cmbBedNo.Text == "")
                {
                    must += " BedNo.";
                    cmbBedNo.BackColor = Color.Salmon;
                }
                else
                    cmbBedNo.BackColor = Color.White;
                if (cmbConsultant.Text == "")
                {
                    must += " Consultant";
                    cmbConsultant.BackColor = Color.Salmon;
                }
                else
                    cmbConsultant.BackColor = Color.White;
                if (cmbMediclaim.Text == "")
                {
                    must += "Mediclaim";
                    cmbMediclaim.BackColor = Color.Salmon;
                }
                else
                    cmbMediclaim.BackColor = Color.White;

                #endregion
                if (must == "")
                {
                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                    string msg;

                    objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                    objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();

                    #region Main Part
                    //Assign only PatientIPDID to object[old or new]
                    if (FLAG == 1)//for update
                    {
                        objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                        objDOPatientIPD.Flag = 2;
                        msg = "Record Updated Successfully...";

                        #region// For IPDBillingInfo table

                        //find whether it is present or not
                        objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                        objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();


                        objDOIPDBillingInfo.PatientIPDID = PatientIPDId_Public;
                        objDOIPDBillingInfo.Flag = 6;
                        DataTable dtpresent = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

                        //------------------------------------------------
                        #region//for Emergency_Charges
                        objDOMaster_Emergency_Charges = new DOSpecalistHospitalSystem.DOMaster_Emergency_Charges();
                        objDALMaster_Emergency_Charges = new DALSpecalistHospitalSystem.DALMaster_Emergency_Charges();

                        if (cmbRoomSegment.Text == "ICU")
                        {
                            //assign ID of ICU from Emergency_Charges
                            objDOMaster_Emergency_Charges.ID = 1;
                        }
                        else
                            objDOMaster_Emergency_Charges.ID = 2;

                        objDOMaster_Emergency_Charges.From_Time = dtpDOAdmission.Value.Hour;
                        objDOMaster_Emergency_Charges.Flag = 5;
                        DataTable dttt = objDALMaster_Emergency_Charges.Load(objDOMaster_Emergency_Charges).Tables[0];
                        if (dttt.Rows.Count > 0)//satisfied Emergency_Charges Condition
                        {
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dttt.Rows[0]["Charges"]);
                        }
                        else //Not satisfied Emergency_Charges Condition
                        {
                            objDOIPDBillingInfo.Emergency_Charges = 0;
                        }
                        #endregion
                        //------------------------------------------------
                        if (dtpresent.Rows.Count == 1)
                        {
                            objDOIPDBillingInfo.ID = Convert.ToInt32(dtpresent.Rows[0]["ID"]);
                            objDOIPDBillingInfo.PatientIPDID = Convert.ToInt32(dtpresent.Rows[0]["PatientIPDID"]);
                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtpresent.Rows[0]["RoomCharges"]);
                            objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtpresent.Rows[0]["LabTestCharges"]);
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtpresent.Rows[0]["HospProceduresAndVisitsCharges"]);
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtpresent.Rows[0]["SurgicalProceduresCharges"]);
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtpresent.Rows[0]["ECGAndRadiologyTestsCharges"]);
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtpresent.Rows[0]["DrugsAndDisposablesCharges"]);
                            objDOIPDBillingInfo.RoomDiscount = Convert.ToDecimal(dtpresent.Rows[0]["RoomDiscount"]);
                            objDOIPDBillingInfo.ProfessionalDiscount = Convert.ToDecimal(dtpresent.Rows[0]["ProfessionalDiscount"]);

                            objDOIPDBillingInfo.Flag = 2;
                        }
                        else
                        {
                            objDOIPDBillingInfo.ID = Convert.ToInt32(objDALIPDBillingInfo.GetMaxCount());
                            objDOIPDBillingInfo.PatientIPDID = PatientIPDId_Public;
                            objDOIPDBillingInfo.RoomCharges = 0;
                            objDOIPDBillingInfo.LabTestCharges = 0;
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = 0;
                            objDOIPDBillingInfo.SurgicalProceduresCharges = 0;
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = 0;
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = 0;
                            objDOIPDBillingInfo.RoomDiscount = 0;
                            objDOIPDBillingInfo.ProfessionalDiscount = 0;
                            objDOIPDBillingInfo.Flag = 1;
                        }
                        objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
                        #endregion
                    }
                    else//only PatientIPDID for inserting new[i.e. New IPD Registration]
                    {
                        int MaxCountIPD = Convert.ToInt32(objDALPatientIPD.GetMaxCount());
                        if (MaxCountIPD == 1)
                            MaxCountIPD = 763;

                        objDOPatientIPD.PatientIPDID = MaxCountIPD;
                        PatientIPDId_Public = MaxCountIPD;
                        objDOPatientIPD.Flag = 1;
                        msg = "Record Added Successfully...";

                    }
                    #endregion


                    #region//for PatientIPD table //This is for both [insert & update]

                    objDOPatientIPD.PatientId = PatientId_Public;
                    objDOPatientIPD.AdmissionDate = dtpDOAdmission.Value;
                    objDOPatientIPD.DischargeDate = dtpDODischarge.Value;
                    objDOPatientIPD.RelativeFName = txtFName.Text;
                    objDOPatientIPD.RelativeMName = txtMName.Text;
                    objDOPatientIPD.RelativeLName = txtLName.Text;
                    objDOPatientIPD.RelativeTeleNo = txtRelativeTeleNo.Text;
                    objDOPatientIPD.Relation = txtRelation.Text;
                    objDOPatientIPD.AdmissionType = Convert.ToInt32(cmbTypeOfAdmission.SelectedValue);
                    objDOPatientIPD.RoomSegmentID = Convert.ToInt32(cmbRoomSegment.SelectedValue);
                    objDOPatientIPD.BedNo = Convert.ToInt32(cmbBedNo.Text);
                    objDOPatientIPD.ConsultantID = Convert.ToInt32(cmbConsultant.SelectedValue);
                    objDOPatientIPD.IsCheck = 0;
                    objDOPatientIPD.Mediclaim = cmbMediclaim.Text;
                    objDOPatientIPD.FollowUpDate = DateTime.Now;

                    objDOPatientIPD.PatientIPDIDWithSr = txtIPDNo.Text;
                    //if(FLAG==1)
                    //   objDOPatientIPD.Flag= 2;
                    //else
                    //    objDOPatientIPD.Flag = 1;
                    objDALPatientIPD.Load(objDOPatientIPD);

                    #endregion

                    #region//for MasterBed table  //This is for both [insert & update]

                    int BedNo = Convert.ToInt32(cmbBedNo.Text);
                    objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                    objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                    int RoomSegment = Convert.ToInt32(cmbRoomSegment.SelectedValue);
                    objDOMaster_Bed.BedNo = BedNo;

                    objDOMaster_Bed.Flag = 9;
                    DataTable dt = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];

                    //here "for loop" is because of same bed is used as multiple ward
                    for (int item = 0; item < dt.Rows.Count; item++)
                    {
                        objDOMaster_Bed.ID = Convert.ToInt32(dt.Rows[item]["ID"]);
                        objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dt.Rows[item]["RoomSegmentID"]);
                        objDOMaster_Bed.BedNo = Convert.ToInt32(dt.Rows[item]["BedNo"]);
                        objDOMaster_Bed.IsVacant = 1;//assign here, that it is not vacant
                        objDOMaster_Bed.Flag = 2;
                        objDALMaster_Bed.Load(objDOMaster_Bed);
                    }
                    #endregion
                    MessageBox.Show(msg);

                    #region//updating table IPDPatient_WardType //This is for both [insert & update] with one condition

                    //find "first ID" from IPDPatient_RoomSegment table for this IPD_Patient
                    objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                    objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                    objDOIPDPatient_RoomSegment.IPDId = PatientIPDId_Public.ToString();


                    objDOIPDPatient_RoomSegment.Flag = 11;



                    DataTable dtID = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];

                    //now insert/update here
                    objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                    objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                    if (dtID.Rows.Count > 0)//Update 
                    {
                        objDOIPDPatient_RoomSegment.ID = Convert.ToInt32(dtID.Rows[0]["ID"]);
                        objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(dtID.Rows[0]["RoomSegmentId"]);
                        objDOIPDPatient_RoomSegment.RoomNo = Convert.ToInt32(dtID.Rows[0]["RoomNo"]); ;
                        objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(dtID.Rows[0]["BedNo"]);
                        objDOIPDPatient_RoomSegment.IPDId = Convert.ToString(dtID.Rows[0]["IPDId"]);
                        objDOIPDPatient_RoomSegment.FromDate = dtpDOAdmission.Value;
                        objDOIPDPatient_RoomSegment.ToDate = Convert.ToDateTime(dtID.Rows[0]["ToDate"]);
                        objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToDecimal(dtID.Rows[0]["AppliedRoomCharges"]);

                        objDOIPDPatient_RoomSegment.Flag = 2;
                    }
                    else //Insert New row
                    {
                        int NewID = objDALIPDPatient_RoomSegment.GetMaxCount();
                        objDOIPDPatient_RoomSegment.ID = NewID;
                        objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(cmbRoomSegment.SelectedValue);
                        objDOIPDPatient_RoomSegment.RoomNo = 0;
                        objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(cmbBedNo.Text);
                        objDOIPDPatient_RoomSegment.IPDId = PatientIPDId_Public.ToString();
                        objDOIPDPatient_RoomSegment.FromDate = dtpDOAdmission.Value;
                        objDOIPDPatient_RoomSegment.ToDate = dtpDODischarge.Value;
                        #region//finding current bed charges for perticular bed
                        objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                        objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                        objDORoomSegment.ID = Convert.ToInt32(cmbRoomSegment.SelectedValue);
                        objDORoomSegment.Flag = 5;
                        DataTable dtRoomSegment = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                        objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToDecimal(dtRoomSegment.Rows[0]["Charge"]);
                        #endregion
                        objDOIPDPatient_RoomSegment.Flag = 1;
                    }

                    objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment);

                    #endregion

                    #region //Update PatientIntro only ref doc name
                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId_Public;
                    objDOPatientIntro.Flag = 5;
                    DataTable dtUPDATEpIntro = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];

                    objDOPatientIntro.PatientId = PatientId_Public;
                    objDOPatientIntro.PatientFName = dtUPDATEpIntro.Rows[0]["PatientFName"].ToString();
                    objDOPatientIntro.PatientMName = dtUPDATEpIntro.Rows[0]["PatientMName"].ToString();
                    objDOPatientIntro.PatientLName = dtUPDATEpIntro.Rows[0]["PatientLName"].ToString();
                    objDOPatientIntro.Address = dtUPDATEpIntro.Rows[0]["Address"].ToString();
                    objDOPatientIntro.AgeYear = Convert.ToInt32(dtUPDATEpIntro.Rows[0]["AgeYear"]);
                    objDOPatientIntro.AgeMonth = Convert.ToInt32(dtUPDATEpIntro.Rows[0]["AgeMonth"]);
                    objDOPatientIntro.Sex = dtUPDATEpIntro.Rows[0]["Sex"].ToString();
                    objDOPatientIntro.Taluka = dtUPDATEpIntro.Rows[0]["Taluka"].ToString();
                    objDOPatientIntro.City = dtUPDATEpIntro.Rows[0]["City"].ToString();
                    objDOPatientIntro.District = dtUPDATEpIntro.Rows[0]["District"].ToString();
                    objDOPatientIntro.State = dtUPDATEpIntro.Rows[0]["State"].ToString();
                    objDOPatientIntro.Phone = dtUPDATEpIntro.Rows[0]["Phone"].ToString();
                    objDOPatientIntro.PurposeId = Convert.ToInt32(dtUPDATEpIntro.Rows[0]["PurposeId"]);
                    //objDOPatientIntro.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                    objDOPatientIntro.ConsultantId = Convert.ToInt32(dtUPDATEpIntro.Rows[0]["ConsultantId"]);
                    objDOPatientIntro.Reason = dtUPDATEpIntro.Rows[0]["Reason"].ToString();
                    objDOPatientIntro.AddedBy = Convert.ToInt32(dtUPDATEpIntro.Rows[0]["AddedBy"]);
                    objDOPatientIntro.AddedOn = Convert.ToDateTime(dtUPDATEpIntro.Rows[0]["AddedOn"]);
                    objDOPatientIntro.PatientIdWithSr = Convert.ToString(dtUPDATEpIntro.Rows[0]["PatientIdWithSr"]);
                    objDOPatientIntro.Weight = Convert.ToDecimal(dtUPDATEpIntro.Rows[0]["Weight"]);
                   
                    if (cmbRefferedBy.Text == "Self")
                        objDOPatientIntro.ReferredId = 0;
                    else
                        objDOPatientIntro.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);

                    objDOPatientIntro.Flag = 2;//for update                  
                    //Load
                    objDALPatientIntro.Load(objDOPatientIntro);


                    #endregion
                    //this.Close();
                    #region Enable Print IPD Paper and Consent Form Buttons...
                    //btnPrintIPDPaper.Enabled = true;
                    //btnPrintConsentForm.Enabled = true;
                    btnPrintIPDPaper_Click(sender, e);
                    btnPrintConsentForm_Click(sender, e);
                    #endregion
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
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

        private void cmbRoomSegment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsLoaded == 1)
            {
                objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(cmbRoomSegment.SelectedValue);
                objDOMaster_Bed.Flag = 6;
                DataTable dt3 = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];
                cmbBedNo.DataSource = dt3;
                cmbBedNo.DisplayMember = "BedNo";
                cmbBedNo.ValueMember = "ID";
            }
        }

        private void txtFName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtFName.Text != "")
                {
                    char[] a = txtFName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtFName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtMName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtMName.Text != "")
                {
                    char[] a = txtMName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtMName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtLName_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtLName.Text != "")
                {
                    char[] a = txtLName.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtLName.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtRelation_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtFName.Text != "")
                {
                    char[] a = txtRelation.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtRelation.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtRelativeTeleNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Check_Is_Number(txtRelativeTeleNo.Text, "Relative Tele No.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void Check_Is_Number(string str, string Field_Name)
        {
            try
            {
                if (str.Length - 1 > 0)//checking length...
                {
                    foreach (var ch in str)
                    {
                        if (!char.IsNumber(ch))
                        {
                            MessageBox.Show("Enter Numbers Only In " + Field_Name + " Field.");
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtRelativeTeleNo_Leave(object sender, EventArgs e)
        {
            try
            {
                objValidation = new DALSpecalistHospitalSystem.Validation();
                if (!objValidation.Is_Number(txtRelativeTeleNo.Text))
                    MessageBox.Show("Enter Numbers Only In Relative Tele No. Field.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintIPDPaper_Click(object sender, EventArgs e)
        {
            try
            {

                //2 for Login to server                 
                IPD.IPDReports.rptIPDPaper cryRptNew = new IPD.IPDReports.rptIPDPaper();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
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

                cryRptNew.SetParameterValue("IPDID", PatientIPDId_Public);

                frmrptOPDPaper obj = new frmrptOPDPaper();
                //frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintConsentForm_Click(object sender, EventArgs e)
        {
            try
            {

                //2 for Login to server                 
                IPD.IPDReports.rptConsentForm cryRptNew = new IPD.IPDReports.rptConsentForm();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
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

                cryRptNew.SetParameterValue("IPDID", PatientIPDId_Public);

                frmrptOPDPaper obj = new frmrptOPDPaper();
                //frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                objDOPatientIPD.Flag = 3;
                objDALPatientIPD.Load(objDOPatientIPD);

                MessageBox.Show("Patient Registration Canceled.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmIPDRegistration_Load(object sender, EventArgs e)
        {
            //cmbMediclaim.SelectedIndex = 1;
        }

        private void btnUploadPhoto_Click(object sender, EventArgs e)
        {

           

             try
            {
                Fun_Upload_Files("PatientPhoto");
                   
            }
           

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Fun_Upload_Files(string File_Name)
        {
            try
            {
                string imageLocation = "";
                OpenFileDialog open = new OpenFileDialog();
                // image filters
                open.Filter = "Image Files (*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    imageLocation = open.FileName;
                    imageFile.ImageLocation = imageLocation;
                    txtFilePath.Text = open.FileName;
                }


                //openFileDialog1.ShowDialog();
                //String Src_File_Path = openFileDialog1.FileName;
                string ext = Path.GetExtension(imageLocation);
                string Dest_File_Path = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public + "\\" + File_Name + ext;

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString()))
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString());

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public))
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public);

                //delete old files
                string S = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + PatientIPDId_Public;
                string[] sArr = Directory.GetFiles(S, File_Name + "*");
                if (sArr.Length > 0)
                {
                    for (int i = 0; i < sArr.Length; i++)
                        File.Delete(sArr[i]);
                }

                //copy new file

                File.Copy(imageLocation, Dest_File_Path, true);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    }
}

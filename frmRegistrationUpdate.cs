using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmRegistrationUpdate : Form
    {
        public int selectedby;
        public bool update = false;
        public int Patient_ID_Public;
        public int PatientIPDId_Public;

        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
        DALSpecalistHospitalSystem.Validation objValidation;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;


        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        DOSpecalistHospitalSystem.DOMaster_Purpose objDOMaster_Purpose;
        DALSpecalistHospitalSystem.DALMaster_Purpose objDALMaster_Purpose;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        public void DeclareAllObj()
        {
            try
            {
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();

                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();

                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();

                objDALMaster_Purpose = new DALSpecalistHospitalSystem.DALMaster_Purpose();
                objDOMaster_Purpose = new DOSpecalistHospitalSystem.DOMaster_Purpose();

                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();

                //objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                //objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public void FillCombo(bool update)
        {

            try
            {
                int Consultant_Flag = 0;

                if (update == true)
                    Consultant_Flag = 4;

                else
                    Consultant_Flag = 6;

                objDOMaster_Consultant.Flag = Consultant_Flag;
                DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                cmbConsultant.DataSource = dt;
                dt.DefaultView.Sort = "Name asc";
                cmbConsultant.DisplayMember = "Name";
                cmbConsultant.ValueMember = "ConsultantID";
                DataRow drr;
                drr = dt.NewRow();
                drr["ConsultantID"] = "0";
                drr["Name"] = "$---Select---$";
                dt.Rows.Add(drr);
                dt.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbConsultant.DataSource = dt;
                cmbConsultant.DisplayMember = "Name";
                cmbConsultant.ValueMember = "ConsultantID";
                cmbConsultant.Text = "$---Select---$";

                objDOMaster_Purpose.Flag = 4;
                DataTable dt1 = objDALMaster_Purpose.Load(objDOMaster_Purpose).Tables[0];
                dt1.DefaultView.Sort = "PurposeName asc";
                cmbPurpose.DataSource = dt1;
                cmbPurpose.DisplayMember = "PurposeName";
                cmbPurpose.ValueMember = "PurposeId";

                int Consultant_Flag1 = 0;

                if (update == true)
                    Consultant_Flag1 = 4;

                else
                    Consultant_Flag1 = 8;
                //objDOMaster_ReferredDoc.Flag = 8;
                objDOMaster_ReferredDoc.Flag = Consultant_Flag1;
                //objDOMaster_Consultant.Flag = Consultant_Flag;
                DataTable dt2 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                //-------------------------
                //adding SELF

                DataRow drr1;
                drr1 = dt2.NewRow();
                drr1["RefDocId"] = "0";
                drr1["Name"] = "Self";
                dt2.Rows.Add(drr1);
                dt2.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbRefferedBy.DataSource = dt2;
                cmbRefferedBy.DisplayMember = "Name";
                cmbRefferedBy.ValueMember = "RefDocId";
                cmbRefferedBy.Text = "Self";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        public frmRegistrationUpdate()
        {
            try
            {

                InitializeComponent();

                DeclareAllObj();
                FillCombo(false);
                txtSearch.Focus();

                cmbMrMrs.SelectedIndex = 0;
                cmbPurpose.SelectedIndex = 0;
                cmbSex.SelectedIndex = 0;
                cmbSearchBy.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public frmRegistrationUpdate(int PatientId, bool flag)
        {
            try
            {
                update = flag;//For update patient intro


                //newer
                InitializeComponent();

                DeclareAllObj();
                FillCombo(true);
                Patient_ID_Public = PatientId;
                objDOPatientIntro.PatientId = Patient_ID_Public;
                objDOPatientIntro.Flag = 5;

                DataTable dt = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];

                //Binding
                cmbMrMrs.DataBindings.Add("Text", dt, "MRMS");
                cmbMrMrs.Text = dt.Rows[0]["MRMS"].ToString();
                txtFName.DataBindings.Add("Text", dt, "PatientFName");
                txtMName.DataBindings.Add("Text", dt, "PatientMName");
                txtLName.DataBindings.Add("Text", dt, "PatientLName");
                cmbAddress.DataBindings.Add("Text", dt, "Address");
                txtAgeYear.DataBindings.Add("Text", dt, "AgeYear");
                txtAgeMonth.DataBindings.Add("Text", dt, "AgeMonth");
                cmbSex.DataBindings.Add("Text", dt, "Sex");
                cmbTaluka.DataBindings.Add("Text", dt, "Taluka");
                txtDistrict.DataBindings.Add("Text", dt, "District");
                txtCity.DataBindings.Add("Text", dt, "City");
                txtState.DataBindings.Add("Text", dt, "State");
                txtPhone.DataBindings.Add("Text", dt, "Phone");
                txtDays.DataBindings.Add("Text", dt, "Days");

                txtRemark.DataBindings.Add("Text", dt, "Reason");
                //addedby
                dtpAddedOn.DataBindings.Add("Text", dt, "AddedOn");
                txtEmailID.DataBindings.Add("Text", dt, "EmailID");

                cmbPurpose.SelectedValue = dt.Rows[0]["PurposeId"].ToString();
                cmbRefferedBy.SelectedValue = dt.Rows[0]["ReferredId"].ToString();
                cmbConsultant.SelectedValue = dt.Rows[0]["ConsultantId"].ToString();

                txtPatientIdWithSr.Text = dt.Rows[0]["PatientIdWithSr"].ToString();
                txtWeight.Text = dt.Rows[0]["Weight"].ToString();

               

                btnSavePatientInfo.Enabled = true;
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
                    if (selectedby == 0)//
                    {

                        objDOPatientIntro.PatientFName = txtSearch.Text;
                        objDOPatientIntro.Flag = 6;

                        DataTable dt = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                        if (dt.Rows.Count != 0)
                        {
                            frmSearchPatient o = new frmSearchPatient(dt, "Registration");
                            o.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Record Is Not Present!!!");

                        }
                    }
                    else if (selectedby == 1)//By PatientID
                    {
                        objDOPatientIntro.PatientId = Convert.ToInt32(txtSearch.Text);
                        objDOPatientIntro.Flag = 5;

                        if (Convert.ToInt32(cmbSearchBy.SelectedValue) == 1)
                        {
                            MessageBox.Show("Please Select Name.");

                        }
                        else
                        {
                            DataTable dt = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                            if (dt.Rows.Count != 0)
                            {
                                frmSearchPatient o = new frmSearchPatient(dt, "Registration");
                                o.Show();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");

                            }
                        }
                    }
                    else if (selectedby == 2)//By Phone no
                    {
                        objDOPatientIntro.Phone = Convert.ToString(txtSearch.Text);
                        objDOPatientIntro.Flag = 19;
                        if (Convert.ToInt32(cmbSearchBy.SelectedValue) == 2)
                        {
                            MessageBox.Show("Please Select Phone.");

                        }
                        else
                        {
                            DataTable dt = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                            if (dt.Rows.Count != 0)
                            {
                                frmSearchPatient o = new frmSearchPatient(dt, "Registration");
                                o.Show();
                                this.Close();
                            }

                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");

                            }
                        }
                    }
                }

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

                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here
                if (o.Flag_Save == true)
                {
                    dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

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
                    if (cmbAddress.Text == "")
                    {
                        must += " Address";
                        cmbAddress.BackColor = Color.Salmon;
                    }
                    else
                        cmbAddress.BackColor = Color.White;

                    if (cmbTaluka.Text == "")
                    {
                        must += " Taluka";
                        cmbTaluka.BackColor = Color.Salmon;
                    }
                    else
                        cmbTaluka.BackColor = Color.White;

                    //if (txtCity.Text == "")
                    //{
                    //    must += " City";
                    //    txtCity.BackColor = Color.Salmon;
                    //}
                    //else
                    //    txtCity.BackColor = Color.White;

                    if (txtState.Text == "")
                    {
                        must += " State";
                        txtState.BackColor = Color.Salmon;
                    }
                    else
                        txtState.BackColor = Color.White;
                    if (txtAgeYear.Text == "")
                    {
                        must += " AgeYear";
                        txtAgeYear.BackColor = Color.Salmon;
                    }
                    else
                        txtAgeYear.BackColor = Color.White;
                    if (txtAgeMonth.Text == "")
                    {
                        must += " AgeMonth";
                        txtAgeMonth.BackColor = Color.Salmon;
                    }
                    else
                        txtAgeMonth.BackColor = Color.White;
                    //if (txtPhone.Text == "")
                    //{
                    //    must += " Phone";
                    //    txtPhone.BackColor = Color.Salmon;
                    //}
                    //else
                    //    txtPhone.BackColor = Color.White;
                    if (cmbPurpose.Text == "")
                    {
                        must += " Purpose";
                        cmbPurpose.BackColor = Color.Salmon;
                    }
                    else
                        cmbPurpose.BackColor = Color.White;
                    if (cmbRefferedBy.Text == "")
                    {
                        must += " RefferedBy";
                        cmbRefferedBy.BackColor = Color.Salmon;
                    }
                    else
                        cmbRefferedBy.BackColor = Color.White;
                    if (cmbConsultant.Text == "")
                    {
                        must += " Consultant";
                        cmbConsultant.BackColor = Color.Salmon;
                    }
                    else
                        cmbConsultant.BackColor = Color.White;
                    if (txtRemark.Text == "")
                    {

                    }
                    if (cmbSex.Text == "")
                    {
                        must += " Sex";
                        cmbSex.BackColor = Color.Salmon;
                    }
                    else
                        cmbSex.BackColor = Color.White;
                    #endregion
                    if (must == "")
                    {

                        string msg = "Record Added Successfully...";
                        //For PatientIntro Table
                        //objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                        //objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();

                        objDOPatientIntro.MRMS = cmbMrMrs.Text;
                        objDOPatientIntro.PatientFName = txtFName.Text;
                        objDOPatientIntro.PatientMName = txtMName.Text;
                        objDOPatientIntro.PatientLName = txtLName.Text;
                        objDOPatientIntro.Address = cmbAddress.Text;
                        objDOPatientIntro.AgeYear = Int32.Parse(txtAgeYear.Text);
                        objDOPatientIntro.AgeMonth = Int32.Parse(txtAgeMonth.Text);
                        objDOPatientIntro.Sex = cmbSex.Text;
                        objDOPatientIntro.Taluka = cmbTaluka.Text;
                        objDOPatientIntro.District = txtDistrict.Text;
                        objDOPatientIntro.City = "";// txtCity.Text;
                        objDOPatientIntro.State = txtState.Text;
                        objDOPatientIntro.Phone = txtPhone.Text;

                        objDOPatientIntro.PurposeId = Convert.ToInt32(cmbPurpose.SelectedValue);

                        if (cmbRefferedBy.Text == "Self")
                            objDOPatientIntro.ReferredId = 0;
                        else
                            objDOPatientIntro.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);

                        objDOPatientIntro.ConsultantId = Convert.ToInt32(cmbConsultant.SelectedValue);
                        objDOPatientIntro.Reason = txtRemark.Text;
                        objDOPatientIntro.AddedBy = Properties.Settings.Default.LoginEmpID;

                        objDOPatientIntro.AddedOn = dtpAddedOn.Value;//System.DateTime.Now;
                        objDOPatientIntro.EmailID = txtEmailID.Text;
                        objDOPatientIntro.Weight = Convert.ToDecimal(txtWeight.Text);
                        objDOPatientIntro.Days = Int32.Parse(txtDays.Text);
                        if (update)
                        {
                            msg = "Record Updated Successfully...";
                            objDOPatientIntro.PatientIdWithSr = txtPatientIdWithSr.Text;
                            objDOPatientIntro.PatientId = Patient_ID_Public;
                            objDOPatientIntro.Flag = 2;//for update                  
                        }
                        else
                        {
                            int MaxCount = Convert.ToInt32(objDALPatientIntro.GetMaxCount());
                            objDOPatientIntro.PatientId = MaxCount;


                            #region Find Sr. No.
                            objDOPatientIntro.Flag = 14;
                            DataTable DTSR = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                            objDOPatientIntro.PatientIdWithSr = DTSR.Rows[0]["SR"].ToString() + objDOPatientIntro.PatientId.ToString();
                            #endregion

                            Patient_ID_Public = MaxCount;
                            objDOPatientIntro.Flag = 1;//for insert
                        }

                        #region//For PatientOPD Table
                        //only for insertion
                        //if (Convert.ToInt32(cmbPurpose.SelectedValue) != 2 && update == false)//For OPD,CheckUp,Dignostic
                        if (Convert.ToInt32(cmbPurpose.SelectedValue) != 2)// && update == true)//For OPD,CheckUp,Dignostic
                        {

                            //objDOPatientOPD.ChargesId = 0;//default
                            int MaxCountOPD = Convert.ToInt32(objDALPatientOPD.GetMaxCount());
                            objDOPatientOPD.PatientOPDId = MaxCountOPD;

                            #region Find Sr. No.
                            objDOPatientOPD.Flag = 36;
                            DataTable DTSR_OPD = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                            objDOPatientOPD.PatientOPDIdWithSr = DTSR_OPD.Rows[0]["SR"].ToString() + MaxCountOPD.ToString();
                            #endregion

                            objDOPatientOPD.PatientId = Patient_ID_Public;
                            if (cmbRefferedBy.Text == "Self")
                                objDOPatientOPD.ReferredId = 0;
                            else
                                objDOPatientOPD.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);

                            objDOPatientOPD.ConsultantID = Convert.ToInt32(cmbConsultant.SelectedValue);


                            //new
                            objDOPatientOPD.VisitDate = dtpAddedOn.Value;
                            objDOPatientOPD.Flag = 1;
                            objDALPatientOPD.Load(objDOPatientOPD);

                        }
                        #endregion
                        //Load
                        objDALPatientIntro.Load(objDOPatientIntro);


                        #region update PatientOPD for refDoctor//On feb_28
                        //if (Convert.ToInt32(cmbPurpose.SelectedValue) != 2 && update == true)//For OPD,CheckUp,Dignostic
                        //{
                        //    //find OPDID
                        //    objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                        //    objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                        //    objDOPatientOPD.PatientId = Patient_ID_Public;
                        //    objDOPatientOPD.Flag = 23; //selecting all wrt PatientID
                        //    DataTable dtPatientOPDID = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

                        //    //now update here
                        //    objDOPatientOPD.PatientOPDId = Convert.ToInt32(dtPatientOPDID.Rows[0]["PatientOPDId"]);
                        //    objDOPatientOPD.PatientId = Convert.ToInt32(dtPatientOPDID.Rows[0]["PatientId"]);
                        //    objDOPatientOPD.Summary = Convert.ToString(dtPatientOPDID.Rows[0]["Summary"]);
                        //    objDOPatientOPD.Treatement = Convert.ToString(dtPatientOPDID.Rows[0]["Treatement"]);
                        //    objDOPatientOPD.ChargesId = Convert.ToInt32(dtPatientOPDID.Rows[0]["ECG"]);
                        //    objDOPatientOPD.ECG = Convert.ToInt32(dtPatientOPDID.Rows[0]["XRAY"]);
                        //    objDOPatientOPD.XRAY = Convert.ToInt32(dtPatientOPDID.Rows[0]["PatientOPDId"]);
                        //    objDOPatientOPD.OPDSurgicalProcedureID = Convert.ToInt32(dtPatientOPDID.Rows[0]["OPDSurgicalProcedureID"]);
                        //    objDOPatientOPD.ConsultantID = Convert.ToInt32(dtPatientOPDID.Rows[0]["ConsultantID"]);
                        //    objDOPatientOPD.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);//only this should be update
                        //    objDOPatientOPD.VisitDate = Convert.ToDateTime(dtPatientOPDID.Rows[0]["VisitDate"]);
                        //    objDOPatientOPD.IsCheck = Convert.ToInt32(dtPatientOPDID.Rows[0]["IsCheck"]);
                        //    objDOPatientOPD.Flag = 2;
                        //    objDALPatientOPD.Load(objDOPatientOPD);
                        //}
                        #endregion

                        //MessageBox.Show(msg);
                        if (Convert.ToInt32(cmbPurpose.SelectedValue) == 2 && update == false)//For IPD
                        {

                            #region //add patient without showing IPD Registration Form
                            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                            int MaxCountIPD = Convert.ToInt32(objDALPatientIPD.GetMaxCount());
                            objDOPatientIPD.PatientIPDID = MaxCountIPD;
                            PatientIPDId_Public = MaxCountIPD;

                            #region Find Sr. No.
                            objDOPatientIPD.Flag = 22;
                            DataTable DTSR = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                            objDOPatientIPD.PatientIPDIDWithSr = DTSR.Rows[0]["SR"].ToString() + objDOPatientIPD.PatientIPDID.ToString();
                            #endregion

                            objDOPatientIPD.Flag = 1;
                            msg = "Record Added Successfully to IPD...";



                            //
                            objDOPatientIPD.PatientId = Patient_ID_Public;
                            objDOPatientIPD.AdmissionDate = dtpAddedOn.Value;
                            objDOPatientIPD.DischargeDate = System.DateTime.Now;
                            objDOPatientIPD.RelativeFName = "";
                            objDOPatientIPD.RelativeMName = "";
                            objDOPatientIPD.RelativeLName = "";
                            objDOPatientIPD.RelativeTeleNo = "";
                            objDOPatientIPD.Relation = "";

                            //testing
                            //objDOPatientIPD.AdmissionType = 2;//this is for "For IPD"
                            objDOPatientIPD.AdmissionType = 1;

                            objDOPatientIPD.RoomSegmentID = 0;
                            objDOPatientIPD.BedNo = 0;
                            objDOPatientIPD.ConsultantID = Convert.ToInt32(cmbConsultant.SelectedValue);

                            objDALPatientIPD.Load(objDOPatientIPD);
                            // MessageBox.Show(msg);
                            #endregion
                        }
                        MessageBox.Show(msg);
                        btnPrintPaper.Enabled = true;
                        //this.Close();
                    }
                    else
                        MessageBox.Show("Please fill the remaining values :- " + must);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Focus();
                dtpAddedOn.Value = System.DateTime.Now;

                #region Auto Complete Property
                ArrayList ListArray = new ArrayList();
                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                objDOPatientIntro.Flag = 4;
                DataTable dtL = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                for (int i = 0; i < dtL.Rows.Count; i++)
                    namesCollection.Add(dtL.Rows[i]["PatientName"].ToString());

                txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtSearch.AutoCompleteCustomSource = namesCollection;
                #endregion


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtRemark_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtRemark.Text != "")
                {
                    char[] a = txtRemark.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtRemark.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSavePatientInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (update == true)
                {
                    objDOPatientOPD.PatientId = Patient_ID_Public;
                    objDOPatientOPD.ConsultantID = Convert.ToInt32(cmbConsultant.SelectedValue);
                    //if (cmbRefferedBy.Text == "Self")
                    //    objDOPatientOPD.ReferredId = 0;
                    //else
                    objDOPatientOPD.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                    objDOPatientOPD.Flag = 38;//for update 
                    objDALPatientOPD.Load(objDOPatientOPD);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            try
            {


                if (update == true)
                {
                    objDOPatientIntro.PatientId = Patient_ID_Public;
                    objDOPatientIntro.MRMS = cmbMrMrs.Text;
                    objDOPatientIntro.PatientFName = txtFName.Text;
                    objDOPatientIntro.PatientMName = txtMName.Text;
                    objDOPatientIntro.PatientLName = txtLName.Text;
                    objDOPatientIntro.Address = cmbAddress.Text;
                    objDOPatientIntro.AgeYear = Int32.Parse(txtAgeYear.Text);
                    objDOPatientIntro.AgeMonth = Int32.Parse(txtAgeMonth.Text);
                    objDOPatientIntro.Sex = cmbSex.Text;
                    objDOPatientIntro.Taluka = cmbTaluka.Text;
                    objDOPatientIntro.District = txtDistrict.Text;
                    objDOPatientIntro.City = "";// txtCity.Text;
                    objDOPatientIntro.State = txtState.Text;
                    objDOPatientIntro.Phone = txtPhone.Text;


                    objDOPatientIntro.PurposeId = Convert.ToInt32(cmbPurpose.SelectedValue);

                    if (cmbRefferedBy.Text == "Self")
                        objDOPatientIntro.ReferredId = 0;
                    else
                        objDOPatientIntro.ReferredId = Convert.ToInt32(cmbRefferedBy.SelectedValue);

                    objDOPatientIntro.ConsultantId = Convert.ToInt32(cmbConsultant.SelectedValue);
                  
                    objDOPatientIntro.Reason = txtRemark.Text;
                    objDOPatientIntro.AddedBy = Properties.Settings.Default.LoginEmpID;
                    objDOPatientIntro.AddedOn = dtpAddedOn.Value;//System.DateTime.Now;
                    objDOPatientIntro.EmailID = txtEmailID.Text;
                    objDOPatientIntro.Weight = Convert.ToDecimal(txtWeight.Text);
                    objDOPatientIntro.Days = Int32.Parse(txtDays.Text);
                    objDOPatientIntro.PatientIdWithSr = Convert.ToString(txtPatientIdWithSr.Text);
                    objDOPatientIntro.ReferredId = objDOPatientIntro.ReferredId;
                   
                    objDOPatientIntro.Flag = 2;//for update                        
                    objDALPatientIntro.Load(objDOPatientIntro);
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
            MessageBox.Show("Record Updated Successfully.");
        }

        private void txtFName_Enter(object sender, EventArgs e)
        {
            try
            {
                txtFName.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtMName_Enter(object sender, EventArgs e)
        {
            try
            {
                txtMName.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtLName_Enter(object sender, EventArgs e)
        {
            try
            {
                txtLName.Clear();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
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

        private void txtCity_Leave(object sender, EventArgs e)
        {
            try
            {
                if (txtCity.Text != "")
                {
                    char[] a = txtCity.Text.ToCharArray();
                    a[0] = char.ToUpper(a[0]);
                    txtCity.Text = new string(a);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtAge_Leave(object sender, EventArgs e)
        {
            try
            {
                objValidation = new DALSpecalistHospitalSystem.Validation();
                if (!objValidation.Is_Number(txtAgeYear.Text))
                    MessageBox.Show("Enter Numbers Only In Age Field.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtPhone_Leave(object sender, EventArgs e)
        {
            try
            {
                objValidation = new DALSpecalistHospitalSystem.Validation();
                if (!objValidation.Is_Number(txtPhone.Text))
                    MessageBox.Show("Enter Numbers Only In Phone Field.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintPaper_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(cmbPurpose.SelectedValue) != 2)//for other than IPD
                {
                    //2 for Login to server                 
                    Reports.rptOPDPaper cryRptNew = new Reports.rptOPDPaper();


                    TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                    Tables CrTablesNew;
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

                    //string ashishRegistration = "I-43536-A-1";
                    //string smitaRegistration = "I-48372-A";
                    //string potnisRegistration = "59393";

                    //if (cmbPurpose.SelectedText.Contains("Dr.Ashish"))
                    //{
                    //    cryRptNew.SetParameterValue("RegNoAshish", ashishRegistration);
                    //}
                    //else if (cmbPurpose.SelectedText.Contains("Dr.Smita"))
                    //{
                    //    cryRptNew.SetParameterValue("RegNoSmita", smitaRegistration);
                    //}
                    //else if (cmbPurpose.SelectedText.Contains("Potnis"))
                    //{
                    //    cryRptNew.SetParameterValue("RegNoPotnis", potnisRegistration);
                    //}


                    cryRptNew.SetParameterValue("PatientID", Patient_ID_Public);

                    frmrptOPDPaper obj = new frmrptOPDPaper();
                   
                    obj.crystalReportViewer1.ReportSource = cryRptNew;
                    obj.Refresh();
                    obj.Show();

                    this.Close();
                }
                if (Convert.ToInt32(cmbPurpose.SelectedValue) == 2)//for IPD
                {
                    btnPrintPaper.Enabled = false;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

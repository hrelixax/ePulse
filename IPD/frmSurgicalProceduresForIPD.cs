using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using System.Runtime.InteropServices;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmSurgicalProceduresForIPD : Form
    {
        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureSubType objDOMaster_SurgicalProcedureSubType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureSubType objDALMaster_SurgicalProcedureSubType;

        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure objDOMaster_SurgicalProcedure;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure objDALMaster_SurgicalProcedure;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOAnaesthesia objDOAnaesthesia;
        DALSpecalistHospitalSystem.DALAnaesthesia objDALAnaesthesia;

        DOSpecalistHospitalSystem.DOVisitingConsultant objDOVisitingConsultant;
        DALSpecalistHospitalSystem.DALVisitingConsultant objDALVisitingConsultant;

        DOSpecalistHospitalSystem.DOSurgicalAdmin objDOSurgicalAdmin;
        DALSpecalistHospitalSystem.DALSurgicalAdmin objDALSurgicalAdmin;

        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOPatient_Surgical_Details objDOPatient_Surgical_Details;
        DALSpecalistHospitalSystem.DALPatient_Surgical_Details objDALPatient_Surgical_Details;


        public int ProcedureId;
        public int verify = 0;
        
        public int PublicTestID;
        
        public int IPDPatientId_Public;
        public int PatientId_Public;
        bool check;
        int flag1 ;
        decimal fee = 0;
        public int i=0;
        public int Flag_IPDForm;
        DataTable dt;
        decimal test_total;
        public decimal Public_Percentage;

        public bool Isloaded;
        private int PublicTestIDForDetails;
        private int PublicTypeID;

        //This is for IPD
        public frmSurgicalProceduresForIPD(DataTable dtt)
        {
            try
            {
                InitializeComponent();
                dtpAddedOn.Value = System.DateTime.Now;

                DGVPAtient.DataSource = dtt;
                dt = dtt;
                DGVPAtient.Columns["PatientIPDID"].Visible = false;
                DGVPAtient.Columns["PatientId"].Visible = false;
                IPDPatientId_Public=Convert.ToInt32(dt.Rows[0]["PatientIPDID"]);
                PatientId_Public = Convert.ToInt32(dt.Rows[0]["PatientId"]);

                //For Anaesthesia Combobox
                objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
                objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();
                objDOAnaesthesia.Flag=5;

                DataTable dtAnaesthesia =objDALAnaesthesia.Load(objDOAnaesthesia).Tables[0];
                dtAnaesthesia.DefaultView.Sort = "Name asc";
                cmbAnaesthesiaCharges.DataSource = dtAnaesthesia;
                cmbAnaesthesiaCharges.DisplayMember = "Name";
                cmbAnaesthesiaCharges.ValueMember = "ID";

                //For Anaesthesian Combobox
                objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
                objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();
                objDOVisitingConsultant.Flag = 6;
                DataTable dtAnaesthesian = objDALVisitingConsultant.Load(objDOVisitingConsultant).Tables[0];
                dtAnaesthesian.DefaultView.Sort = "Name asc";
                cmbAnaesthesian.DataSource = dtAnaesthesian;
                cmbAnaesthesian.DisplayMember = "Name";
                cmbAnaesthesian.ValueMember = "VisitingConsultantId";
                cmbAnaesthesiaCharges.Enabled = true;
                
                //For Surgeon Name combobox
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant.Flag = 6;
                DataTable dtSurgeonNames1= objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                //1.
                dtSurgeonNames1.DefaultView.Sort = "Name asc";
                cmbSurgeonName1.DataSource = dtSurgeonNames1;
                cmbSurgeonName1.DisplayMember = "Name";
                cmbSurgeonName1.ValueMember = "ConsultantID";

                DataTable dtSurgeonNames2 = dtSurgeonNames1.Copy();
                //2.
                dtSurgeonNames2.DefaultView.Sort = "Name asc";
                cmbSurgeonName2.DataSource = dtSurgeonNames2;
                cmbSurgeonName2.DisplayMember = "Name";
                cmbSurgeonName2.ValueMember = "ConsultantID";


                //For assistant combobox
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee.Flag = 8;//only employee not consultant
                DataTable dtAssistantNames1 = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                dtAssistantNames1.DefaultView.Sort = "Name asc";
                cmbAssistantName1.DataSource = dtAssistantNames1;
                cmbAssistantName1.DisplayMember = "Name";
                cmbAssistantName1.ValueMember = "EmpId";

                DataTable dtAssistantNames2 = dtAssistantNames1.Copy();
                dtAssistantNames2.DefaultView.Sort = "Name asc";
                cmbAssistantName2.DataSource = dtAssistantNames2;
                cmbAssistantName2.DisplayMember = "Name";
                cmbAssistantName2.ValueMember = "EmpId";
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
        private void frmSurgicalProceduresForIPD_Load(object sender, EventArgs e)
        {

            try
            {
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

                //adding SELECT
                DataRow dr1;
                dr1 = DTmain.NewRow();
                dr1["Name"] = "Select Main Category";
                dr1["ID"] = 0;
                DTmain.Rows.Add(dr1);
                DTmain.DefaultView.Sort = "ID";

                objDOMaster_SurgicalProcedureSubType.Flag = 5;
                DataTable DTsub = objDALMaster_SurgicalProcedureSubType.Load(objDOMaster_SurgicalProcedureSubType).Tables[0];
                cmbSubCategory.DataSource = DTsub;
                cmbSubCategory.DisplayMember = "Name";
                cmbSubCategory.ValueMember = "ID";

                //adding SELECT
                DataRow dr2;
                dr2 = DTsub.NewRow();
                dr2["Name"] = "Select Sub Category";
                dr2["ID"] = 0;
                DTsub.Rows.Add(dr2);
                DTsub.DefaultView.Sort = "ID";
                cmbAnaesthesiaCharges.Enabled = true;

                //SurgicalAdim
                objDOSurgicalAdmin = new DOSpecalistHospitalSystem.DOSurgicalAdmin();
                objDALSurgicalAdmin = new DALSpecalistHospitalSystem.DALSurgicalAdmin();

                objDOSurgicalAdmin.ID = 1;
                objDOSurgicalAdmin.Flag = 4;

                DataTable dtSurgicalAdmin = objDALSurgicalAdmin.Load(objDOSurgicalAdmin).Tables[0];
                txtSurgicalAdmin.Text = dtSurgicalAdmin.Rows[0]["Percentage"].ToString();

                dtpAddedOn.Value = System.DateTime.Now;
                Isloaded = true;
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
                if (verify == 1)
                {
                    frmAddedOn o = new frmAddedOn();
                    o.ShowDialog();//don't use o.show() here
                    if (o.Flag_Save == true)
                    {
                        dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();


                        int flag;

                        //1] For Patient_LabTest Table
                        //find test_procedure_id here   

                        //decimal Charges = Convert.ToDecimal(lblTotalCharges.Text);//from verify button

                        PublicTestIDForDetails = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                        objDOPatientIPDTests_Procedures.ID = PublicTestIDForDetails;
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                        objDOPatientIPDTests_Procedures.MasterHead = 3;//for SurgicalProcedures
                        objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead


                        objDOPatientIPDTests_Procedures.Test_ProceduresID = PublicTestID;//this is assign after selecting subcategory
                        //i.e. 'ID' from MasterSurgicalProcedure

                        //objDOPatientIPDTests_Procedures.Charges = Charges;
                        objDOPatientIPDTests_Procedures.Charges = test_total;//from verify button
                        objDOPatientIPDTests_Procedures.OtherCharges = Convert.ToDecimal(txtOtherCharges.Text);
                        objDOPatientIPDTests_Procedures.PercentageForSurgical = Public_Percentage;
                        objDOPatientIPDTests_Procedures.Remark = txtRemark.Text;
                        objDOPatientIPDTests_Procedures.SurgeryName = txtSurgeryName.Text;
                        //find Anaesthesia Charges
                        #region //this is for outside ot without anesthesia is checked or not
                        if (Convert.ToBoolean(DGVInfo["Assign", 6].EditedFormattedValue) == true)
                        {
                            objDOPatientIPDTests_Procedures.Anaesthesia = 0;//outside ot without anesthesia
                            objDOPatientIPDTests_Procedures.Anaesthesian = 0;//outside ot without anesthesia
                        }
                        else
                        {
                            objDOPatientIPDTests_Procedures.Anaesthesia = Convert.ToInt32(cmbAnaesthesiaCharges.SelectedValue);
                            objDOPatientIPDTests_Procedures.Anaesthesian = Convert.ToInt32(cmbAnaesthesian.SelectedValue);
                        }


                        #endregion


                        #region//SurgeonName & AssistanceName
                        objDOPatientIPDTests_Procedures.SurgeonID1 = Convert.ToInt32(cmbSurgeonName1.SelectedValue);
                        objDOPatientIPDTests_Procedures.SurgeonID2 = Convert.ToInt32(cmbSurgeonName2.SelectedValue);
                        objDOPatientIPDTests_Procedures.AssistantID1 = Convert.ToInt32(cmbAssistantName1.SelectedValue);
                        objDOPatientIPDTests_Procedures.AssistantID2 = Convert.ToInt32(cmbAssistantName2.SelectedValue);
                        #endregion
                        objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                        objDOPatientIPDTests_Procedures.TotalChargesWithPercentage = Convert.ToDecimal(lblTotalCharges.Text);
                        objDOPatientIPDTests_Procedures.Flag = 1;
                        objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);

                        #region For IPDBillingInfo table

                        objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                        objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();

                        //find old record
                        objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                        objDOIPDBillingInfo.Flag = 6;
                        DataTable dtIPDBillingInfo = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

                        objDOIPDBillingInfo.ID = Convert.ToInt32(dtIPDBillingInfo.Rows[0]["ID"]);
                        objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                        objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]) + 0;
                        objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]) + 0;
                        objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]) + 0;
                        objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) + Convert.ToDecimal(lblTotalCharges.Text);
                        objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]) + 0;
                        objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]) + 0;
                        objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]) + 0;
                        objDOIPDBillingInfo.Flag = 2;
                        objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
                        #endregion

                        #region For Surgery Details

                        objDOPatient_Surgical_Details = new DOSpecalistHospitalSystem.DOPatient_Surgical_Details();
                        objDALPatient_Surgical_Details = new DALSpecalistHospitalSystem.DALPatient_Surgical_Details();
                        objDOPatient_Surgical_Details.ID = objDALPatient_Surgical_Details.GetMaxCount();
                        objDOPatient_Surgical_Details.IPDID = IPDPatientId_Public;
                        objDOPatient_Surgical_Details.TestProcID = PublicTestID;// PublicTestIDForDetails;
                        for (int i = 0; i < DGVInfo.Rows.Count; i++)
                        {

                            if (DGVInfo["Name", i].Value.ToString() == "SurgeonCharges")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.SurgeonCharges=Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.SurgeonCharges = 0;

                            if (DGVInfo["Name", i].Value.ToString() == "TheatreRentCharges")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.TheatreRentCharges = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.TheatreRentCharges =0;

                            if (DGVInfo["Name", i].Value.ToString() == "LabourRoomCharges")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.LabourRoomCharges = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.LabourRoomCharges = 0;

                            if (DGVInfo["Name", i].Value.ToString() == "PediatricianFees")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.PediatricianFees = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.PediatricianFees = 0;

                            if (DGVInfo["Name", i].Value.ToString() == "OTAssistantCharges")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.OTAssistantCharges = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.OTAssistantCharges = 0;

                            if (DGVInfo["Name", i].Value.ToString() == "OTInstrumentsCharges")
                                if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                    objDOPatient_Surgical_Details.OTInstrumentsCharges = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                else
                                    objDOPatient_Surgical_Details.OTInstrumentsCharges = 0;

                            if (DGVInfo["Name", i].Value.ToString() == "Anesthesia")
                                objDOPatient_Surgical_Details.OutsideOTWithoutAnesthesia = Convert.ToDecimal(DGVInfo["Charges", i].Value);

                                //if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))
                                //    objDOPatient_Surgical_Details.OutsideOTWithoutAnesthesia = Convert.ToDecimal(DGVInfo["Charges", i].Value);
                                //else 
                                //    objDOPatient_Surgical_Details.OutsideOTWithoutAnesthesia=Convert.ToDecimal(cmbAnaesthesiaCharges.SelectedValue);

                        }
                        objDOPatient_Surgical_Details.Flag = 1;
                        objDALPatient_Surgical_Details.Load(objDOPatient_Surgical_Details);
                        #endregion
                        MessageBox.Show("Record Added Successfully...");

                        this.Close();
                    }
                    else
                        MessageBox.Show("Click On Verify Button First.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }        

        private void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                //Here calculate Total Charges with percentage

                verify = 1;

                test_total = 0;
                for (int i = 0; i < DGVInfo.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(DGVInfo["Assign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
                    {
                        test_total = Convert.ToDecimal(test_total) + Convert.ToDecimal(DGVInfo["Charges", i].Value);
                    }
                }

            #region //this is for outside ot without anesthesia is checked or not
                decimal AnaesthesiaCharges;
                if (Convert.ToBoolean(DGVInfo["Assign", 6].EditedFormattedValue) == true)
                    AnaesthesiaCharges=0;
                else
                {
                    //find Anaesthesia Charges
                    objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
                    objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();
                    objDOAnaesthesia.ID = Convert.ToInt32(cmbAnaesthesiaCharges.SelectedValue);
                    objDOAnaesthesia.Flag = 4;
                    DataTable dtana = objDALAnaesthesia.Load(objDOAnaesthesia).Tables[0];
                    AnaesthesiaCharges = Convert.ToInt32(dtana.Rows[0]["Charges"]);
                    
                }

            #endregion

                //code for SurgicalAdmin
                objDOSurgicalAdmin = new DOSpecalistHospitalSystem.DOSurgicalAdmin();
                objDALSurgicalAdmin = new DALSpecalistHospitalSystem.DALSurgicalAdmin();
                objDOSurgicalAdmin.ID = 1;
                objDOSurgicalAdmin.Flag = 4;
                DataTable dtSurgicalAdmin = objDALSurgicalAdmin.Load(objDOSurgicalAdmin).Tables[0];
                Public_Percentage = Convert.ToDecimal(dtSurgicalAdmin.Rows[0]["Percentage"]);

                //test_total = ((test_total) * (100 + Percentage) / 100);

                lblTotalCharges.Text = (test_total + AnaesthesiaCharges + Convert.ToDecimal(txtOtherCharges.Text)).ToString();                
                lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) * (100 + Public_Percentage) / 100).ToString();
                //test_total = Convert.ToDecimal(lblTotalCharges.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }        

        private void cmbSubCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            if (!Isloaded)
            {

            }
            else
           {
                objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
                objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();

                
                objDOMaster_SurgicalProcedure.ProcedureTypeID = Convert.ToInt32(cmbMainCategory.SelectedValue);
                objDOMaster_SurgicalProcedure.ProcedureSubTypeID = Convert.ToInt32(cmbSubCategory.SelectedValue);
                objDOMaster_SurgicalProcedure.Flag = 8;
                DataTable dtInfo = objDALMaster_SurgicalProcedure.Load(objDOMaster_SurgicalProcedure).Tables[0];
                //if(dtInfo.Rows.Count>0)
                PublicTestID = Convert.ToInt32(dtInfo.Rows[0]["ID"]);
                //interchange rows and columns
                DataTable newtable = new DataTable();
                for (int i = 0; i <= dtInfo.Rows.Count; i++)
                {
                    newtable.Columns.Add(Convert.ToString(i));
                }
                newtable.Columns[0].ColumnName = "Name";
                newtable.Columns[1].ColumnName = "Charges";

                DataRow r;
              

                //this is for charges columns only
                for (int k = 6; k <= 12; k++)
                {
                    r = newtable.NewRow();
                    if (dtInfo.Columns[k].ToString() == "OutsideOTWithoutAnesthesia")
                        r[0] = "Anesthesia";
                    else
                        r[0] = dtInfo.Columns[k].ToString();
                    for (int j = 1; j <= dtInfo.Rows.Count; j++)
                    {
                        r[j] = dtInfo.Rows[j - 1][k];

                    }
                    newtable.Rows.Add(r);
                }
                
                DGVInfo.DataSource = newtable;

                //assign checked for all
                for (int i = 0; i < DGVInfo.Rows.Count; i++)
                {
                    DGVInfo["Assign", i].Value = true;
                   
                }
                cmbAnaesthesiaCharges.Enabled = false;
            }
        }

        private void cmbName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbName.SelectedIndex == 0)
                {

                }
                else
                {
                    objDOMaster_SurgicalProcedure = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedure();
                    objDALMaster_SurgicalProcedure = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedure();

                    //PublicTestID = Convert.ToInt32(cmbName.SelectedValue);
                    objDOMaster_SurgicalProcedure.ID = PublicTestID;
                    objDOMaster_SurgicalProcedure.Flag = 4;
                    DataTable dtInfo = objDALMaster_SurgicalProcedure.Load(objDOMaster_SurgicalProcedure).Tables[0];

                    //interchange rows and columns
                    DataTable newtable = new DataTable();
                    for (int i = 0; i <= dtInfo.Rows.Count; i++)
                    {
                        newtable.Columns.Add(Convert.ToString(i));
                    }
                    newtable.Columns[0].ColumnName = "Name";
                    newtable.Columns[1].ColumnName = "Charges";

                    DataRow r;
                  

                    //this is for charges columns only
                    for (int k = 6; k <= 12; k++)
                    {
                        r = newtable.NewRow();
                        r[0] = dtInfo.Columns[k].ToString();
                        for (int j = 1; j <= dtInfo.Rows.Count; j++)
                        {
                            r[j] = dtInfo.Rows[j - 1][k];
                        }
                        newtable.Rows.Add(r);
                    }
                    DGVInfo.DataSource = newtable;

                    //assign checked for all
                    for (int i = 0; i < DGVInfo.Rows.Count; i++)
                    {
                        DGVInfo["Assign", i].Value = true;
                      
                    }
                    cmbAnaesthesiaCharges.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtOtherCharges_Enter(object sender, EventArgs e)
        {          
                txtOtherCharges.Text = "";            
        }

        private void txtOtherCharges_Leave(object sender, EventArgs e)
        {
            if (txtOtherCharges.Text == "")
                txtOtherCharges.Text = "0";
        }

        private void DGVInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            #region copied code
            if (Convert.ToBoolean(DGVInfo["Assign", 6].EditedFormattedValue))
            {
                cmbAnaesthesiaCharges.Enabled = false;
                cmbAnaesthesian.Enabled = false;
            }
            else
            {
                cmbAnaesthesiaCharges.Enabled = true;
                cmbAnaesthesian.Enabled = true;
            }
            #endregion
        }

        private void btnPrintList_Click(object sender, EventArgs e)
        {
            try
            {
                 #region //write code for printing list...

            //2 for Login to server
            IPD.IPDReports.rptDrugsReplacementList cryRpt = new IPD.IPDReports.rptDrugsReplacementList();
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

            //assign condition and parameter values to report

            cryRpt.SetParameterValue("TypeID", PublicTypeID);
            //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            frmrptIPDSummary obj = new frmrptIPDSummary();
            obj.crystalReportViewer1.ReportSource = cryRpt;

            obj.Refresh();
            obj.Show();

            #endregion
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
                if (!Isloaded)
                {
                    
                }
                else
                {
                    PublicTypeID= Convert.ToInt32(cmbMainCategory.SelectedValue);
                    //if (cmbMainCategory.Text == "MTP")
                    //{
                    //    PublicTypeID = 1;
                    //    btnPrintList.Enabled=true;
                    //}
                    //else if (cmbMainCategory.Text == "OS Tightening")
                    //{
                    //    PublicTypeID = 2;
                    //    btnPrintList.Enabled = true;
                    //}
                    //else if (cmbMainCategory.Text == "Hysterectomy")
                    //{
                    //    PublicTypeID = 3;
                    //    btnPrintList.Enabled = true;
                    //}
                    //else if (cmbMainCategory.Text == "Delivery")
                    //{
                    //    PublicTypeID = 4;
                    //    btnPrintList.Enabled = true;
                    //}
                    //else if (cmbMainCategory.Text == "L.S.C.S")
                    //{
                    //    PublicTypeID = 5;
                    //    btnPrintList.Enabled = true;
                    //}
                    //else
                    //    btnPrintList.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void cmbAnaesthesiaCharges_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!Isloaded)
                {

                }
                else
                {
                    objDOAnaesthesia = new DOSpecalistHospitalSystem.DOAnaesthesia();
                    objDALAnaesthesia = new DALSpecalistHospitalSystem.DALAnaesthesia();
                    objDOAnaesthesia.ID = Convert.ToInt32(cmbAnaesthesiaCharges.SelectedValue);
                    objDOAnaesthesia.Flag = 4;
                    DataTable dtana = objDALAnaesthesia.Load(objDOAnaesthesia).Tables[0];

                    DGVInfo["Charges", 6].Value = Convert.ToInt32(dtana.Rows[0]["Charges"]);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
               
        }

        private void btnDrugList_Click(object sender, EventArgs e)
        {
            try
            {
                //frmUpdateDrugList o = new frmUpdateDrugList(IPDPatientId_Public, Convert.ToInt32(cmbMainCategory.SelectedValue));
                //o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      
     
}
    }


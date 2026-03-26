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
    public partial class frmFillOPD : Form
    {
        #region //variable declaration
            public decimal Lab_Amount;
            public int Public_PatientID;
            public int flag_for_ShiftToIPD=0;
            
            public int ECG = 0;
            public  int XRAY = 0;
            public int Sonography = 0;
            private decimal Total_OPD_Amount;
            

            public decimal Total_OPD_Amount1
            {
                get { return Total_OPD_Amount; }
               
            }
            public int Flag_Filling_Grid;
            public int PatientIPDId_Public;
            public int FLAGForVierify = 0;
            DataTable dtDGVOPDProc;
            DataTable dtDGVOPDMedication;
            DataTable dtPatientIntro;
            DataTable dtDGVOPDWaxination;
            public int OPDPId;
            public DataTable dtfind;
            public DataTable dtAll;
            public int FLAG_For_Update;
            public int PaticularPatientOPDID;
            public int ConsultantId;
            public string OPDIDString;
            public string PatientOpdBilling="";
        #endregion

            #region //declare object

            DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
            DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

            DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
            DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;

            DOSpecalistHospitalSystem.DOOPDPaper objDOOPDPaper;
            DALSpecalistHospitalSystem.DALOPDPaper objDALOPDPaper;

            DOSpecalistHospitalSystem.DOMaster_Charges objDOMaster_Charges;
            DALSpecalistHospitalSystem.DALMaster_Charges objDALMaster_Charges;

            DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
            DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

            DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
            DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

            DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
            DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;
            
            DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
            DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
            DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
            DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

            DOSpecalistHospitalSystem.DOOPDSurgicalProcedures objDOOPDSurgicalProcedures;
            DALSpecalistHospitalSystem.DALOPDSurgicalProcedures objDALOPDSurgicalProcedures;

            DOSpecalistHospitalSystem.DOSonographyType objDOSonographyType;
            DALSpecalistHospitalSystem.DALSonographyType objDALSonographyType;

            DOSpecalistHospitalSystem.DOSonographyCenter objDOSonographyCenter;
            DALSpecalistHospitalSystem.DALSonographyCenter objDALSonographyCenter;

            DOSpecalistHospitalSystem.DOSonographyDetails objDOSonographyDetails;
            DALSpecalistHospitalSystem.DALSonographyDetails objDALSonographyDetails;

            DOSpecalistHospitalSystem.DOOPD_Medication objDOOPD_Medication;
            DALSpecalistHospitalSystem.DALOPD_Medication objDALOPD_Medication;

            DOSpecalistHospitalSystem.DOOPDBillingInfoDetail objDOOPDBillingInfoDetail;
            DALSpecalistHospitalSystem.DALOPDBillingInfoDetail objDALOPDBillingInfoDetail;


            DOSpecalistHospitalSystem.DOOPDVaccination objDOOPDVaccination;
            DALSpecalistHospitalSystem.DALVaccination objDALOPDVaccination;
            #endregion

        public void UpdateTable(DataTable dtd)
        {
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            objDOPatientOPD.PatientOPDId=Convert.ToInt32(dtd.Rows[0]["PatientOPDId"]);
            objDOPatientOPD.PatientId = Convert.ToInt32(dtd.Rows[0]["PatientId"]);
            objDOPatientOPD.Summary = dtd.Rows[0]["Summary"].ToString();
            objDOPatientOPD.Treatement = dtd.Rows[0]["Treatement"].ToString();
            objDOPatientOPD.ChargesId = Convert.ToInt32(dtd.Rows[0]["ChargesId"]);
            objDOPatientOPD.ECG = Convert.ToInt32(dtd.Rows[0]["ECG"]);
            objDOPatientOPD.XRAY = Convert.ToInt32(dtd.Rows[0]["XRAY"]);
            objDOPatientOPD.OPDSurgicalProcedureID = Convert.ToInt32(dtd.Rows[0]["OPDSurgicalProcedureID"]);
            objDOPatientOPD.ReferredId = Convert.ToInt32(dtd.Rows[0]["ReferredId"]);
            objDOPatientOPD.ConsultantID = Convert.ToInt32(dtd.Rows[0]["ConsultantID"]);
            //check date here
            objDOPatientOPD.VisitDate = Convert.ToDateTime(dtd.Rows[0]["VisitDate"]);
            objDOPatientOPD.IsCheck = Convert.ToInt32(dtd.Rows[0]["IsCheck"]);
            objDOPatientOPD.FollowUpDate = Convert.ToString(dtd.Rows[0]["FollowUpDate"]);
            objDOPatientOPD.Sonography = Convert.ToInt32(dtd.Rows[0]["Sonography"]);
            objDOPatientOPD.PatientOPDIdWithSr = Convert.ToString(dtd.Rows[0]["PatientOPDIdWithSr"]);
            objDOPatientOPD.Flag = 2;
            objDALPatientOPD.Load(objDOPatientOPD);

        }

        
        //use for selecting charges combobox
        public bool flag;
        public bool flag1;
        public void DeclareAllobj()
        {
            try
            {
                objDOMaster_Charges = new DOSpecalistHospitalSystem.DOMaster_Charges();
                objDALMaster_Charges = new DALSpecalistHospitalSystem.DALMaster_Charges();

                objDOOPDSurgicalProcedures = new DOSpecalistHospitalSystem.DOOPDSurgicalProcedures();
                objDALOPDSurgicalProcedures = new DALSpecalistHospitalSystem.DALOPDSurgicalProcedures();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void FillCombo()
        {
            try
            {
                #region Filling Combo of main OPD
                objDOMaster_Charges.Flag = 4;
                DataTable dt = objDALMaster_Charges.Load(objDOMaster_Charges).Tables[0];
                cmbCharges.DataSource = dt;
                cmbCharges.DisplayMember = "ChargesName";
                cmbCharges.ValueMember = "ChargesId";

                //-------------------------
                //adding SELF

                DataRow drr;
                drr = dt.NewRow();
                drr["ChargesId"] = "0";
                drr["ChargesName"] = "Select";
                dt.Rows.Add(drr);
                dt.DefaultView.Sort = "ChargesId asc";
                //-------------------------
                #endregion

                #region//Filling DGVTests
                //objDOOPDSurgicalProcedures = new DOSpecalistHospitalSystem.DOOPDSurgicalProcedures();
                //objDALOPDSurgicalProcedures = new DALSpecalistHospitalSystem.DALOPDSurgicalProcedures();
                //objDOOPDSurgicalProcedures.Flag = 4;
                //dtDGV = objDALOPDSurgicalProcedures.Load(objDOOPDSurgicalProcedures).Tables[0];
                //DGVTests.DataSource = dtDGV;


                objDOOPDSurgicalProcedures = new DOSpecalistHospitalSystem.DOOPDSurgicalProcedures();
                objDALOPDSurgicalProcedures = new DALSpecalistHospitalSystem.DALOPDSurgicalProcedures();
                objDOOPDSurgicalProcedures.Flag = 4;
                dtDGVOPDProc = objDALOPDSurgicalProcedures.Load(objDOOPDSurgicalProcedures).Tables[0];
                DGVOPDProc.DataSource = dtDGVOPDProc;

                objDOOPD_Medication = new DOSpecalistHospitalSystem.DOOPD_Medication();
                objDALOPD_Medication = new DALSpecalistHospitalSystem.DALOPD_Medication();
                objDOOPD_Medication.Flag = 4;
                dtDGVOPDMedication = objDALOPD_Medication.Load(objDOOPD_Medication).Tables[0];
                DGVOPDMedication.DataSource = dtDGVOPDMedication;

                objDOOPDVaccination = new DOSpecalistHospitalSystem.DOOPDVaccination();
                objDALOPDVaccination = new DALSpecalistHospitalSystem.DALVaccination();
                objDOOPDVaccination.Flag = 4;
                dtDGVOPDWaxination = objDALOPDVaccination.Load(objDOOPDVaccination).Tables[0];
                DGVWAX.DataSource = dtDGVOPDWaxination;

                #endregion
                #region Pending Amount Details 
                
                #endregion
                #region filling Sonography
                //objDOSonographyType = new DOSpecalistHospitalSystem.DOSonographyType();
                //objDALSonographyType = new DALSpecalistHospitalSystem.DALSonographyType();

                //objDOSonographyCenter = new DOSpecalistHospitalSystem.DOSonographyCenter();
                //objDALSonographyCenter = new DALSpecalistHospitalSystem.DALSonographyCenter();

                //objDOSonographyDetails = new DOSpecalistHospitalSystem.DOSonographyDetails();
                //objDALSonographyDetails = new DALSpecalistHospitalSystem.DALSonographyDetails();

                //objDOSonographyType.Flag = 4;
                //DataTable dtSonographyType = objDALSonographyType.Load(objDOSonographyType).Tables[0];
                //DataRow dr;
                //dr = dtSonographyType.NewRow();
                //dr["ID"] = "0";
                //dr["SonographyTypeName"] = "$---Select---$";
                //dtSonographyType.Rows.Add(dr);
                //dtSonographyType.DefaultView.Sort = "SonographyTypeName asc";
                //cmbSonographyType.DataSource = dtSonographyType;
                //cmbSonographyType.DisplayMember = "SonographyTypeName";
                //cmbSonographyType.ValueMember = "ID";
               

                //objDOSonographyCenter.Flag = 4;
                //DataTable dtSonographyCenter = objDALSonographyCenter.Load(objDOSonographyCenter).Tables[0];
                //dr = dtSonographyCenter.NewRow();
                //dr["ID"] = "0";
                //dr["CenterName"] = "$---Select---$";
                //dtSonographyCenter.Rows.Add(dr);
                //dtSonographyCenter.DefaultView.Sort = "CenterName asc";
                //cmbSonographyCenter.DataSource = dtSonographyCenter;
                //cmbSonographyCenter.DisplayMember = "CenterName";
                //cmbSonographyCenter.ValueMember = "ID";
                
               

                #endregion
            }             
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }   
        //default 
         public frmFillOPD()
         {
             try
             {
                 InitializeComponent();
                 DeclareAllobj();
                 FillCombo();
                 
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

        //for perticular patient
         public int Public_OPDID;
         public frmFillOPD(int OPDPId,int flag_update_checked)
         {
             try
             {
                 InitializeComponent();
                 DeclareAllobj();
                 FillCombo();
                 Public_OPDID = OPDPId;
                 #region//start to find PID
                 objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                 objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                 objDOPatientOPD.PatientOPDId = OPDPId;
                 objDOPatientOPD.Flag = 10;
                 DataTable Pdt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];                 
                  Public_PatientID = Convert.ToInt32(Pdt.Rows[0]["PatientId"]);//for labcharges find PatientId as PID
                  //End
                  #endregion

                  #region  //assign all old data here
                  if (flag_update_checked == 1)
                 {
                    
                     objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                     objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                     //fill combobox first
                     objDOPatientOPD.PatientOPDId = OPDPId;
                     objDOPatientOPD.Flag = 10;
                     DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                     cmbCharges.SelectedValue=Convert.ToInt32(dt.Rows[0]["ChargesId"]);
                     int PID = Convert.ToInt32(dt.Rows[0]["PatientId"]);//for labcharges find PatientId as PID
                     Public_PatientID = PID;
                     //assign LAB Charges
                     //objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
                     //objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
                     //objDOLabBillingInfo.PatientId = PID;
                     //objDOLabBillingInfo.Flag=7;
                     //DataTable dtLabBillingInfo = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];
                     //if (dtLabBillingInfo.Rows.Count != 0)
                     //    lblLabCharges.Text = dtLabBillingInfo.Rows[0]["Amount"].ToString();
                     //else
                     //    lblLabCharges.Text = "0.00";


                     //from PatientOPD table
                     //objDOPatientOPD.PatientOPDId = OPDPId;
                     //objDOPatientOPD.Flag = 10;
                     //DataTable dtOPD = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                     ////lblOPDCharges.Text = dtOPD.Rows[0]["Amount"].ToString();
                     ////assign old dataGridView1 here
                     ////MessageBox.Show(dtOPD.Rows[0]["ECG"].ToString());
                     ////MessageBox.Show(dtOPD.Rows[0]["XRAY"].ToString());
                     //if (dtOPD.Rows[0]["ECG"].ToString() == "True")
                     //{
                     //    chkboxECG.Checked = true;
                     //    //lblECGCharges.Text = "200";
                     //    //lblOPDCharges.Text = (Convert.ToDecimal(lblOPDCharges.Text) - 200).ToString();
                     //}
                     //else
                     //{
                     //    chkboxECG.Checked = false;
                     //    //lblECGCharges.Text = "0";
                     //}
                     //if (dtOPD.Rows[0]["XRAY"].ToString() == "True")
                     //{
                     //    chkboxXray.Checked = true;
                     //    //lblXrayCharges.Text = "150";
                     //    //lblOPDCharges.Text = (Convert.ToDecimal(lblXrayCharges.Text) - 150).ToString();
                     //}
                     //else
                     //{
                     //    chkboxXray.Checked = false;
                     //    //lblXrayCharges.Text = "0";
                     //}

                     //if (dtOPD.Rows[0]["Sonography"].ToString() == "True")
                     //{
                     //    chkBoxSonography.Checked = true;
                     //    //lblXrayCharges.Text = "150";
                     //    //lblOPDCharges.Text = (Convert.ToDecimal(lblXrayCharges.Text) - 150).ToString();
                     //}
                     //else
                     //{
                     //    chkBoxSonography.Checked = false;
                     //    //lblXrayCharges.Text = "0";
                     //}
                     //txtIllness.Text = dtOPD.Rows[0]["Summary"].ToString();
                     //txtTreatment.Text = dtOPD.Rows[0]["Treatement"].ToString();
                     //int ChargesId=Convert.ToInt32(dtOPD.Rows[0]["ChargesId"]);
                     //cmbCharges.SelectedValue = ChargesId;
                     //dtpFollowUpDate.Value = Convert.ToDateTime(dtOPD.Rows[0]["FollowUpDate"]);
                     //from OPDBillingInfo table
                     objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                     objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
                     objDOOPDBillingInfo.OPDId = OPDPId.ToString();
                     objDOOPDBillingInfo.Flag = 5;
                     DataTable dtoOPDBillingInfo = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
                     lblOPDCharges.Text = dtoOPDBillingInfo.Rows[0]["Amount"].ToString();
                     lblOPDCharges.Text =(Convert.ToDecimal(lblOPDCharges.Text)- Convert.ToDecimal(lblECGCharges.Text) - Convert.ToDecimal(lblXrayCharges.Text)).ToString();



                     Flag_Filling_Grid = 22;//flag for [SP_PatientOPD]
                 }
                 else
                     Flag_Filling_Grid = 7;//flag for [SP_PatientOPD]
             #endregion

                  #region // Pending Amount For Patient OPD / Patient LAB
                  objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                  objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                  objDOPatientOPD.PatientId = Public_PatientID;
                  objDOPatientOPD.Flag = 43;
                  DataTable dtPendingAmount = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                  var PendingAmount = dtPendingAmount.AsEnumerable().Sum(dr => dr.Field<Decimal>("OPDBalance"));
                      lblOPDPending.Text=Convert.ToString(PendingAmount);


                      objDOPatientOPD.Flag = 44;
                      DataTable dtPendingLab = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                      var PendingOPDLabAmount = dtPendingLab.AsEnumerable().Sum(dr => dr.Field<Decimal>("LabBalance"));
                      lblOPDLabPending.Text =Convert.ToString(PendingOPDLabAmount);
                    
                  #endregion


                 #region IPDPending /IPDLabPending
                 objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                 objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                 objDOPatientIntro.Flag = 20;
                 objDOPatientIntro.PatientId=Public_PatientID;
                 DataTable dtt1 = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];

                 var PendingAmountIPD = dtt1.AsEnumerable().Sum(dr => dr.Field<Decimal>("BalanceAmount"));
                 lblIPDPending.Text =Convert.ToString(PendingAmountIPD);
                 var PendingAmountIPDLab = dtt1.AsEnumerable().Sum(dr => dr.Field<Decimal>("LabBalanceAmount"));
                 lblIPDLabPending.Text = Convert.ToString(PendingAmountIPDLab);
                 #endregion

                 


                 try
                 {
                     //flag = false;
                     objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                     objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                     objDOPatientOPD.PatientOPDId = Public_OPDID;
                     objDOPatientOPD.Flag = Flag_Filling_Grid;//assigned already in constructor
                     dtPatientIntro = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                     dataGridView1.DataSource = dtPatientIntro;
                     //for hiding PatientOPDId
                     dataGridView1.Columns["PatientOPDId"].Visible = false;
                     //for hiding PatientId
                     dataGridView1.Columns["PatientId"].Visible = false;
                     dataGridView1.Columns["consultantId"].Visible = false;
                     dataGridView1.Columns["ReferredId"].Visible = false;
                     dataGridView1.Columns["AddedOn"].Visible = false;
                     dtpFollowUpDate.Value = System.DateTime.Now;
                     OPDIDString = Convert.ToString(dtPatientIntro.Rows[0]["OPDSrNo"]);
                     ConsultantId = Convert.ToInt32(dtPatientIntro.Rows[0]["ConsultantId"]);

                  
                   

                 }
                 catch (Exception ex)
                 {
                     MessageBox.Show(ex.ToString());
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         //for perticular patient after adding lab test         
         public frmFillOPD(int OPDPId,decimal Lab_Charges)
         {
             try
             {
                 InitializeComponent();
                 DeclareAllobj();
                 FillCombo();
                 Public_OPDID = OPDPId;
                 lblLabCharges.Text = Lab_Charges.ToString();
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

         public void btnSave_Click(object sender, EventArgs e)
         { 
            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
            objDOOPDBillingInfo.OPDId = Convert.ToString(OPDPId);
            objDOOPDBillingInfo.Flag = 5;
           DataTable dtfind = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
           if (dtfind.Rows.Count > 0)
           {
               objDOOPDBillingInfo.OPDId = Convert.ToString(OPDPId);
               MessageBox.Show("This Patient Bill already Done ..!");
           }

           else
           {

               try
               {
                   frmAddedOn o = new frmAddedOn();
                   o.ShowDialog();//don't use o.show() here

                   if (o.Flag_Save == true)
                   {

                       if (FLAGForVierify == 1)
                       {


                           Total_OPD_Amount = Convert.ToDecimal(lblOPDCharges.Text) + Convert.ToDecimal(lblOPDProcedureCharges.Text) + Convert.ToDecimal(lblOPDMedicationCharges.Text) + Convert.ToDecimal(lblECGCharges.Text) + Convert.ToDecimal(lblXrayCharges.Text) + Convert.ToDecimal(lblSonographyCharges.Text) + Convert.ToDecimal(lblOPDWaxinationCharges.Text);

                           objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                           objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                           objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                           objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                           #region Flag_Filling_Grid == 7
                           if (Flag_Filling_Grid == 7)
                           {
                               //for PatientOPD
                               objDOPatientOPD.PatientOPDId = Public_OPDID;
                               objDOPatientOPD.Flag = 12;
                               DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

                               dt.Rows[0]["Summary"] = txtIllness.Text;
                               dt.Rows[0]["Treatement"] = txtTreatment.Text;
                               dt.Rows[0]["ChargesId"] = cmbCharges.SelectedValue;
                               dt.Rows[0]["ECG"] = ECG;
                               dt.Rows[0]["XRAY"] = XRAY;
                               dt.Rows[0]["Sonography"] = Sonography;

                               //for OPDSurgicalProcedureID
                               if (Convert.ToDecimal(lblOPDProcedureCharges.Text) > 0)
                                   dt.Rows[0]["OPDSurgicalProcedureID"] = 1;
                               else
                                   dt.Rows[0]["OPDSurgicalProcedureID"] = 0;

                               #region//For DGVTests "Do this in else part also"

                               #endregion
                               //checking whether it is first time saving or not
                               //this date is taken by default in main registration

                               //if (dt.Rows[0]["VisitDate"].ToString() == "01/01/2011 11:11:11 AM")
                               dt.Rows[0]["VisitDate"] = System.DateTime.Now;
                               dt.Rows[0]["FollowUpDate"] = dtpFollowUpDate.Value;
                               dt.Rows[0]["IsCheck"] = 1;
                               UpdateTable(dt);

                               #region //For OOPDBillingInfo
                               objDOOPDBillingInfo.OPDId = dt.Rows[0]["PatientOPDId"].ToString();
                               objDOOPDBillingInfo.Amount = Convert.ToDecimal(Total_OPD_Amount);
                               objDOOPDBillingInfo.Balance = Convert.ToDecimal(Total_OPD_Amount);
                               objDOOPDBillingInfo.ConcessionAmount = 0;//Convert.ToDecimal(dt.Rows[0][""]);
                               objDOOPDBillingInfo.ConcessionRemark = "";//dt.Rows[0][""].ToString();
                               objDOOPDBillingInfo.Status = "";// dt.Rows[0][""].ToString();
                               objDOOPDBillingInfo.Concession = 0;//Convert.ToInt32(dt.Rows[0][""]);
                               //objDOOPDBillingInfo.VisitingDate =Convert.ToDateTime (dt.Rows[0]["VisitDate"]);

                               int MaxCount = Convert.ToInt32(objDALOPDBillingInfo.GetMaxCount());
                               objDOOPDBillingInfo.ID = MaxCount;

                               objDOOPDBillingInfo.Flag = 1;
                               objDALOPDBillingInfo.Load(objDOOPDBillingInfo);
                               #endregion
                               flag_for_ShiftToIPD = 1;
                           }
                           #endregion
                           #region Flag_Filling_Grid == 22
                           else if (Flag_Filling_Grid == 22)//for update
                           {
                               //for PatientOPD
                               objDOPatientOPD.PatientOPDId = Public_OPDID;
                               objDOPatientOPD.Flag = 12;
                               DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

                               dt.Rows[0]["Summary"] = txtIllness.Text;
                               dt.Rows[0]["Treatement"] = txtTreatment.Text;
                               dt.Rows[0]["ChargesId"] = cmbCharges.SelectedValue;
                               dt.Rows[0]["ECG"] = ECG;
                               dt.Rows[0]["XRAY"] = XRAY;
                               dt.Rows[0]["Sonography"] = Sonography;
                               dt.Rows[0]["FollowUpDate"] = dtpFollowUpDate.Value;
                               //for OPDSurgicalProcedureID
                               if (Convert.ToDecimal(lblOPDProcedureCharges.Text) > 0)
                                   dt.Rows[0]["OPDSurgicalProcedureID"] = 1;
                               else
                                   dt.Rows[0]["OPDSurgicalProcedureID"] = 0;
                               #region//For DGVTests "Do this in else part also"
                               //for (int i = 0; i < DGVTests.Rows.Count; i++)
                               //{

                               //    if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
                               //    {
                               //        //lblOPDSurgicalProcedureCharges.Text = (Convert.ToDecimal(lblOPDSurgicalProcedureCharges.Text) + Convert.ToDecimal(DGVTests["Charges", i].Value)).ToString();
                               //        dt.Rows[0]["OPDSurgicalProcedureID"] = Convert.ToInt32(DGVTests["ID", i].Value);
                               //    }
                               //    //else
                               //    //    dt.Rows[0]["OPDSurgicalProcedureID"] = 0;

                               //}

                               #endregion
                               //dt.Rows[0]["OPDSurgicalProcedureID"] = cmbOPDSurgicalProcedure.SelectedValue;

                               //checking whether it is first time saving or not
                               //this date is taken by default in main registration
                               //if (dt.Rows[0]["VisitDate"].ToString() == "01/01/2011 11:11:11 AM")
                               dt.Rows[0]["VisitDate"] = System.DateTime.Now;

                               dt.Rows[0]["IsCheck"] = 2;
                               UpdateTable(dt);

                               //For OOPDBillingInfo
                               //find ID for updataion
                               objDOOPDBillingInfo.OPDId = Public_OPDID.ToString();
                               objDOOPDBillingInfo.Flag = 8;
                               DataTable dtOPDBillingInfo = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
                               int ID = Convert.ToInt32(dtOPDBillingInfo.Rows[0]["ID"]);

                               //now update it.
                               objDOOPDBillingInfo.ID = ID;
                               objDOOPDBillingInfo.OPDId = dt.Rows[0]["PatientOPDId"].ToString();
                               objDOOPDBillingInfo.Amount = Convert.ToDecimal(Total_OPD_Amount);
                               objDOOPDBillingInfo.Balance = Convert.ToDecimal(Total_OPD_Amount);
                               objDOOPDBillingInfo.ConcessionAmount = 0;//Convert.ToDecimal(dt.Rows[0][""]);
                               objDOOPDBillingInfo.ConcessionRemark = "";//dt.Rows[0][""].ToString();
                               objDOOPDBillingInfo.Status = "";// dt.Rows[0][""].ToString();
                               objDOOPDBillingInfo.Concession = 0;//Convert.ToInt32(dt.Rows[0][""]);
                               //objDOOPDBillingInfo.VisitingDate =Convert.ToDateTime (dt.Rows[0]["VisitDate"]);
                               objDOOPDBillingInfo.Flag = 2;
                               objDALOPDBillingInfo.Load(objDOOPDBillingInfo);
                           }
                           #endregion
                           // this.Close();
                           MessageBox.Show("Record Updated Successfully!!!");
                           btnVerify.Enabled = false;
                           btnSave.Enabled = false;


                           #region isnert into table SonographyDetails from drop down
                           if (cmbSonographyCenter.Text != "$---Select---$" && cmbSonographyType.Text != "$---Select---$")
                           {
                               objDOSonographyDetails = new DOSpecalistHospitalSystem.DOSonographyDetails();
                               objDALSonographyDetails = new DALSpecalistHospitalSystem.DALSonographyDetails();
                               objDOSonographyDetails.ID = objDALSonographyDetails.GetMaxCount();
                               objDOSonographyDetails.OPDID = Public_OPDID;
                               objDOSonographyDetails.SonographyTypeID = Convert.ToInt32(cmbSonographyType.SelectedValue);
                               objDOSonographyDetails.SonographyCenterID = Convert.ToInt32(cmbSonographyCenter.SelectedValue);
                               objDOSonographyDetails.SonographyDate = DateTime.Now;
                               objDOSonographyDetails.Remark = "";
                               objDOSonographyDetails.Flag = 1;
                               objDALSonographyDetails.Load(objDOSonographyDetails);
                           }
                           #endregion

                           #region insert/update into OPD_Medication table

                           //check old entry
                           objDOOPDBillingInfoDetail = new DOSpecalistHospitalSystem.DOOPDBillingInfoDetail();
                           objDALOPDBillingInfoDetail = new DALSpecalistHospitalSystem.DALOPDBillingInfoDetail();
                           objDOOPDBillingInfoDetail.OPDID = Public_OPDID;
                           objDOOPDBillingInfoDetail.Flag = 6;
                           DataTable dtCheckRecord = objDALOPDBillingInfoDetail.Load(objDOOPDBillingInfoDetail).Tables[0];

                           if (dtCheckRecord.Rows[0]["RN"].ToString() == "0")//insert
                           {

                           }
                           else// delete old 
                           {
                               objDOOPDBillingInfoDetail.OPDID = Public_OPDID;
                               objDOOPDBillingInfoDetail.Flag = 7;
                               objDALOPDBillingInfoDetail.Load(objDOOPDBillingInfoDetail);
                           }


                           //insert new
                           objDOOPDBillingInfoDetail.ID = Convert.ToInt32(objDALOPDBillingInfoDetail.GetMaxCount());
                           objDOOPDBillingInfoDetail.OPDID = Public_OPDID;
                           objDOOPDBillingInfoDetail.OPDConsultationCharges = Convert.ToDecimal(lblOPDCharges.Text);
                           objDOOPDBillingInfoDetail.OPDProcedureCharges = Convert.ToDecimal(lblOPDProcedureCharges.Text);
                           objDOOPDBillingInfoDetail.XRayCharges = Convert.ToDecimal(lblXrayCharges.Text);
                           objDOOPDBillingInfoDetail.ECGCharges = Convert.ToDecimal(lblECGCharges.Text);
                           objDOOPDBillingInfoDetail.SonographyCharges = Convert.ToDecimal(lblSonographyCharges.Text);
                           objDOOPDBillingInfoDetail.MedicationCharges = Convert.ToDecimal(lblOPDMedicationCharges.Text);
                           objDOOPDBillingInfoDetail.WaxinationCharges = Convert.ToDecimal(lblOPDWaxinationCharges.Text);
                           objDOOPDBillingInfoDetail.Flag = 1;
                           objDALOPDBillingInfoDetail.Load(objDOOPDBillingInfoDetail);


                           #endregion
                       }

                       else
                           MessageBox.Show("Click On Verify Button First.");

                   }
               }
               catch (Exception ex)
               {
                   MessageBox.Show(ex.ToString());
               }

               frmOPDDoctor frm1 = new frmOPDDoctor();
               // frm1.btnRefresh_Click_1(sender, e);
               frm1.frmOPD_Load(sender, e);


               // frm1.Load += new frmOPD(frmOPD_Load);


           }
         }
         public void BindData()
         {
             dtAll = new DataTable();
             dtAll.Columns.Add("PatientOPDId");
             dtAll.Columns.Add("VisitDate");

             objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
             objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
             objDOPatientOPD.PatientId = Public_PatientID;
             objDOPatientOPD.Flag = 41;

             DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
             if (dt.Rows.Count > 0)
             {
                 for (int i = 0; i < dt.Rows.Count; i++)
                 {
                     int PatientOPDId = int.Parse(dt.Rows[i][0].ToString());
                     objDOPatientOPD.PatientOPDId = PatientOPDId;
                     objDOPatientOPD.Flag = 42;
                     DataTable dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                     if (dt1.Rows.Count >= 1)
                     {
                         DataRow dtAllRow = dtAll.NewRow();
                         dtAllRow["PatientOPDId"] = dt.Rows[i][0].ToString();
                         dtAllRow["VisitDate"] = dt1.Rows[0]["VisitDate"];

                         dtAll.Rows.Add(dtAllRow);
                         dtAll.AcceptChanges();
                     }
                 }
             }
             dgvlastvisit.DataSource = dtAll;

             dgvlastvisit.Columns["PatientOPDId"].Visible = false;
             AddOpdCasepaperLink(dgvlastvisit);
             AddPrescriptionLink(dgvlastvisit);



         }
         private void btnImmunation_Click(object sender, EventArgs e)
         {

             pnlImmunisation.Visible = true;

         }

         private void frmFillOPD_Load(object sender, EventArgs e)
         {
             txtIllness.Focus();
             txtTreatment.Focus();
             pnlOPDPaper.Visible = false;
             pnlImmunisation.Visible = false;
             BindData();
             dgvlastvisit.Rows[0].DefaultCellStyle.BackColor = Color.RosyBrown;
             this.dgvlastvisit.Rows[0].DefaultCellStyle.Font = new Font("Calibri", 13, FontStyle.Bold);
            
         }
         public void AddOpdCasepaperLink(DataGridView dgv)
         {
             if (dgv.Rows.Count > 0)
             {
                 DataGridViewLinkColumn linkOPDCasePaper = new DataGridViewLinkColumn();
                 linkOPDCasePaper.UseColumnTextForLinkValue = true;
                 linkOPDCasePaper.HeaderText = "Case Paper";
                 linkOPDCasePaper.DataPropertyName = "Case Paper";
                 linkOPDCasePaper.ActiveLinkColor = Color.White;
                 linkOPDCasePaper.LinkBehavior = LinkBehavior.SystemDefault;
                 linkOPDCasePaper.LinkColor = Color.Blue;
                 linkOPDCasePaper.TrackVisitedState = true;
                 linkOPDCasePaper.VisitedLinkColor = Color.YellowGreen;
                 linkOPDCasePaper.Text = "OPDPaper";
                 dgvlastvisit.Columns.Add(linkOPDCasePaper);

             }
         }

         public void AddPrescriptionLink(DataGridView dgv)
         {
             if (dgv.Rows.Count > 0)
             {
                 DataGridViewLinkColumn linkPrescription = new DataGridViewLinkColumn();
                 linkPrescription.UseColumnTextForLinkValue = true;
                 linkPrescription.HeaderText = "Prescription";
                 linkPrescription.DataPropertyName = "Prescription";
                 linkPrescription.ActiveLinkColor = Color.White;
                 linkPrescription.LinkBehavior = LinkBehavior.SystemDefault;
                 linkPrescription.LinkColor = Color.Blue;
                 linkPrescription.TrackVisitedState = true;
                 linkPrescription.VisitedLinkColor = Color.YellowGreen;
                 linkPrescription.Text = "Prescription";
                 dgvlastvisit.Columns.Add(linkPrescription);

             }
         }
       
         public void Find_Total_Amount()
         {
             lblTotalCharges.Text = (Convert.ToDecimal(lblOPDCharges.Text) + 
                                     Convert.ToDecimal(lblOPDProcedureCharges.Text)+
                                     Convert.ToDecimal(lblOPDMedicationCharges.Text) + 
                                     Convert.ToDecimal(lblECGCharges.Text) + 
                                     Convert.ToDecimal(lblXrayCharges.Text) +
                                     Convert.ToDecimal(lblSonographyCharges.Text) +
                                     Convert.ToDecimal(lblLabCharges.Text) +
                                     Convert.ToDecimal(lblOPDWaxinationCharges.Text)
                                     ).ToString();     
         }
         private void cmbCharges_SelectedIndexChanged(object sender, EventArgs e)
         {
             try
             {
                 if (flag)
                 {
                     objDOMaster_Charges.ChargesId = Convert.ToInt32(cmbCharges.SelectedValue);
                     objDOMaster_Charges.Flag = 6;
                     DataTable dt = objDALMaster_Charges.Load(objDOMaster_Charges).Tables[0];
                     lblOPDCharges.Text = dt.Rows[0]["Amount"].ToString();
                     Find_Total_Amount();            
                 }
                 else
                 {
                     flag = true;
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

        
         private void chkboxXray_CheckedChanged(object sender, EventArgs e)
         {
             try
             {
                 if (chkboxXray.Checked)
                 {
                     XRAY = 1;
                     objDOMaster_Charges.ChargesName = "X-Ray";
                     objDOMaster_Charges.Flag = 7;
                     DataTable dtXRAY = objDALMaster_Charges.Load(objDOMaster_Charges).Tables[0];
                     decimal XRAY_Charges = numericUpDown_XRAY.Value * Convert.ToDecimal(dtXRAY.Rows[0]["Amount"]);
                     lblXrayCharges.Text = XRAY_Charges.ToString();
                 }
                 else
                 {
                     XRAY = 0;
                     lblXrayCharges.Text = "0";
                 }
                 Find_Total_Amount();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void lblLab_Click(object sender, EventArgs e)
         {

         }

         private void btnLabTest_Click(object sender, EventArgs e)
         {
             try
             {
                 frmLabTest o = new frmLabTest(Public_OPDID, Flag_Filling_Grid);
                 o.ShowDialog();
                
               //  Lab_Amount = o.Lab_Amount;
                 lblLabCharges.Text = Lab_Amount.ToString();
                 Find_Total_Amount();
                 //this.Close();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void chkboxECG_CheckedChanged(object sender, EventArgs e)
         {
             try
             {
                 objDOMaster_Charges = new DOSpecalistHospitalSystem.DOMaster_Charges();
                 objDALMaster_Charges = new DALSpecalistHospitalSystem.DALMaster_Charges();

                 if (chkboxECG.Checked)
                 {
                     ECG = 1;
                     objDOMaster_Charges.ChargesName = "ECG";
                     objDOMaster_Charges.Flag = 7;
                     DataTable dtECG = objDALMaster_Charges.Load(objDOMaster_Charges).Tables[0];
                     decimal ECG_Charges=numericUpDown_ECG.Value * Convert.ToDecimal(dtECG.Rows[0]["Amount"]);
                     lblECGCharges.Text = ECG_Charges.ToString();
                 }
                 else
                 {
                     ECG = 0;
                     lblECGCharges.Text = "0";
                 }
                 Find_Total_Amount();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void btnShiftToIPD_Click(object sender, EventArgs e)
         {
             try
             {
                 if (flag_for_ShiftToIPD == 1)//checking save button clicked or not
                 {
                     ////int cmbAdmissionIndex = 0;

                     ////frmIPDRegistration o = new frmIPDRegistration(Public_PatientID, cmbAdmissionIndex,System.DateTime.Now);
                     ////o.Show();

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
                         string msg = "Record Added Successfully to IPD...";

                         //this is done in IPDRegistration
                         //// For IPDBillingInfo table
                         //objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                         //objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                         //objDOIPDBillingInfo.ID = Convert.ToInt32(objDALIPDBillingInfo.GetMaxCount());
                         //objDOIPDBillingInfo.PatientIPDID = PatientIPDId_Public;
                         //objDOIPDBillingInfo.RoomCharges = 0;
                         //objDOIPDBillingInfo.LabTestCharges = 0;
                         //objDOIPDBillingInfo.HospProceduresAndVisitsCharges = 0;
                         //objDOIPDBillingInfo.SurgicalProceduresCharges = 0;
                         //objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = 0;
                         //objDOIPDBillingInfo.DrugsAndDisposablesCharges = 0;

                         //objDOIPDBillingInfo.Flag = 1;
                         //objDALIPDBillingInfo.Load(objDOIPDBillingInfo);

                         //
                         objDOPatientIPD.PatientId = Public_PatientID;
                         objDOPatientIPD.AdmissionDate = System.DateTime.Now;
                         objDOPatientIPD.DischargeDate = System.DateTime.Now;
                         objDOPatientIPD.RelativeFName = "";
                         objDOPatientIPD.RelativeMName = "";
                         objDOPatientIPD.RelativeLName = "";
                         objDOPatientIPD.RelativeTeleNo = "";
                         objDOPatientIPD.Relation = "";
                         objDOPatientIPD.FollowUpDate = DateTime.Now;
                         //testing
                         //objDOPatientIPD.AdmissionType = 1;//this is for "For OPD"
                         objDOPatientIPD.AdmissionType = 1;
                         objDOPatientIPD.RoomSegmentID = 0;
                         objDOPatientIPD.BedNo = 0;
                         objDOPatientIPD.ConsultantID = 0;
                        
                         objDALPatientIPD.Load(objDOPatientIPD);
                         MessageBox.Show(msg);
                         this.Close();
                     #endregion

                     #region update remark as "Patient Shifted To IPD" in For OPD Summary Report
                         //objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                         //objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                         //objDOPatientOPD.PatientId = Public_PatientID;
                         //objDOPatientOPD.Flag=;
                     #endregion
                 }
                 else
                     MessageBox.Show("Save OPD Information First.");
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }

         }

     

         private void btnVerify_Click(object sender, EventArgs e)
         {
             FLAGForVierify = 1;
             lblOPDProcedureCharges.Text = "0.00";//it is important           
             lblOPDMedicationCharges.Text = "0.00";//it is important
             lblOPDWaxinationCharges.Text = "0.00";//it is important
             #region old
             //for (int i = 0; i < DGVTests.Rows.Count; i++)
             //{

             //    if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
             //    {
             //        lblOPDProcedureCharges.Text = (Convert.ToDecimal(lblOPDProcedureCharges.Text) + Convert.ToDecimal(DGVTests["Charges", i].Value)).ToString();
             //    }
             //}
             #endregion

             for (int i = 0; i < DGVOPDProc.Rows.Count; i++)
             {

                 if (Convert.ToBoolean(DGVOPDProc["OPDProcAssign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
                 {
                     lblOPDProcedureCharges.Text = (Convert.ToDecimal(lblOPDProcedureCharges.Text) + Convert.ToDecimal(DGVOPDProc["OPDProcCharges", i].Value)).ToString();
                 }
             }

             for (int i = 0; i < DGVOPDMedication.Rows.Count; i++)
             {

                 if (Convert.ToBoolean(DGVOPDMedication["OPDMedAssign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
                 {
                     lblOPDMedicationCharges.Text = (Convert.ToDecimal(lblOPDMedicationCharges.Text) + Convert.ToDecimal(DGVOPDMedication["OPDMedCharges", i].Value)).ToString();
                 }
             }
             for (int i = 0; i < DGVWAX.Rows.Count;i++ )
             {
                 if (Convert.ToBoolean(DGVWAX["AsgnOPDWaxination", i].EditedFormattedValue))
                 {
                     lblOPDWaxinationCharges.Text = (Convert.ToDecimal(lblOPDWaxinationCharges.Text) + Convert.ToDecimal(DGVWAX["OPDWaxinationCharges", i].Value)).ToString();
                 }
             }

                 Find_Total_Amount();

         }

         private void numericUpDown_ECG_ValueChanged(object sender, EventArgs e)
         {
             chkboxECG_CheckedChanged(sender, e);
         }

         private void numericUpDown_XRAY_ValueChanged(object sender, EventArgs e)
         {
             chkboxXray_CheckedChanged(sender, e);
         }

         private void btnAssignDrugs_Click(object sender, EventArgs e)
         {
             //try
             //{
             //    frmAssignOPDDrugs o = new frmAssignOPDDrugs(dtPatientIntro);
             //    o.Show();
             //}
             //catch (Exception ex)
             //{
             //     MessageBox.Show(ex.ToString());
             //}
         }

         private void btnANC_Click(object sender, EventArgs e)
         {
             try
             {
                 frmANCList o = new frmANCList(dtPatientIntro);
                 o.Show();
             }
             catch (Exception ex)
             {
                  MessageBox.Show(ex.ToString());
             }
         }

         private void btnSickCertificate_Click(object sender, EventArgs e)
         {
             try
             {
                 //2 for Login to server                 
                 Reports.rptSickCertificate cryRptNew = new Reports.rptSickCertificate();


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

                 cryRptNew.SetParameterValue("PatientID", Public_PatientID);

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

         private void btnPhysicalFitness_Click(object sender, EventArgs e)
         {
             try
             {
                 //2 for Login to server                 
                 Reports.rptPhysicalFitness cryRptNew = new Reports.rptPhysicalFitness();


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

                 cryRptNew.SetParameterValue("PatientID", Public_PatientID);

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

         private void btnFitnessCertificate_Click(object sender, EventArgs e)
         {
             try
             {
                 //2 for Login to server                 
                 Reports.rptFitnessCertificate cryRptNew = new Reports.rptFitnessCertificate();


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

                 cryRptNew.SetParameterValue("PatientID", Public_PatientID);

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

         private void btnAddSonography_Click(object sender, EventArgs e)
         {
             frmFillSonography obj = new frmFillSonography(Public_OPDID);
             obj.Show();
         }

         private void chkBoxSonography_CheckedChanged(object sender, EventArgs e)
         {
             try
             {
                 if (chkBoxSonography.Checked )
                 {
                     Sonography = 1;
                     objDOMaster_Charges.ChargesName = "Sonography";
                     objDOMaster_Charges.Flag = 7;
                     DataTable dtSonography = objDALMaster_Charges.Load(objDOMaster_Charges).Tables[0];
                     decimal SonographyCharges = numericUpDown_Sonography.Value * Convert.ToDecimal(dtSonography.Rows[0]["Amount"]);
                     
                     lblSonographyCharges.Text = SonographyCharges.ToString();
                 }
                 else
                 {
                     Sonography = 0;
                     lblSonographyCharges.Text = "0";
                 }
                 Find_Total_Amount();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void numericUpDown_Sonography_ValueChanged(object sender, EventArgs e)
         {
             chkBoxSonography_CheckedChanged(sender, e);

         }

         private void btnPrintCertificate_Click(object sender, EventArgs e)
         {
             frmPrintCertificate o = new frmPrintCertificate(Public_PatientID,Public_OPDID);
             o.Show();
         }

         private void cmbFollowUpDate_SelectedIndexChanged(object sender, EventArgs e)
         {
             try
             {
                 string selection=cmbFollowUpDate.Text;
                 switch(selection)
                 {
                     case "Select":
                         dtpFollowUpDate.Value=DateTime.Now;
                     break;

                     case "After 5 days":
                         dtpFollowUpDate.Value = DateTime.Now.AddDays(5);
                     break;

                     case "After 10 days":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(10);
                     break;

                     case "After 1 week":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(7);
                     break;

                     case "After 15 days":
                     dtpFollowUpDate.Value = DateTime.Now.AddDays(15);
                     break;

                     case "After 1 month":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(30);
                     break;

                 }
                 
                
                
               
               
               
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void DGVTests_CellContentClick(object sender, DataGridViewCellEventArgs e)
         {

         }

         

         private void btnSaveOPDPaper_Click(object sender, EventArgs e)
         {
             objDOOPDPaper = new DOSpecalistHospitalSystem.DOOPDPaper();
             objDALOPDPaper = new DALSpecalistHospitalSystem.DALOPDPaper();
             string msg = "";
             objDOOPDPaper.OPDID = Public_OPDID;
             objDOOPDPaper.Flag = 6;
             DataTable dtOPDPaper = objDALOPDPaper.Load(objDOOPDPaper).Tables[0];
             if (dtOPDPaper.Rows.Count == 0)
             {
                 objDOOPDPaper.ID = Convert.ToInt32(objDALOPDPaper.GetMaxCount());
                 objDOOPDPaper.Flag = 1;
                 MessageBox.Show("Save OPD Paper Successfully...");
                 //msg = "Record Added Successfully...";
             }
             else
             {
                 objDOOPDPaper.ID = Convert.ToInt32(dtOPDPaper.Rows[0]["ID"]);
                 objDOOPDPaper.Flag = 2;
                 MessageBox.Show("OPD Paper Updated Succesfully..");
                 // msg = "Record Updated Succesfully..";
             }
             objDOOPDPaper.OPDID = Public_OPDID;
             objDOOPDPaper.Date = System.DateTime.Now;
             objDOOPDPaper.ChiefComplaient = txtIllness.Text;
             objDOOPDPaper.Treatment = txtTreatment.Text;

             objDALOPDPaper.Load(objDOOPDPaper);
         }

         private void dgvlastvisit_CellContentClick(object sender, DataGridViewCellEventArgs e)
         {

         }

         private void dgvlastvisit_CellClick(object sender, DataGridViewCellEventArgs e)
         {
             try
             {
                 int selectedrowIndex = dgvlastvisit.SelectedCells[0].RowIndex;
                 DataGridViewRow mselectedRow = dgvlastvisit.Rows[selectedrowIndex];
                 string id = (dgvlastvisit.CurrentRow.Cells[0].Value).ToString();
                 PaticularPatientOPDID = Convert.ToInt32(id);
                 string currentrow = dgvlastvisit.CurrentCell.Value.ToString();
                 //int PentiantOPDID = (int)(mselectedRow.Cells[0].Value);
                 string CasePaper = Convert.ToString(mselectedRow.Cells[2].Value);
                 string Prescription = Convert.ToString(mselectedRow.Cells[3].Value);
                 if (currentrow == "OPDPaper")
                 {
                     txtOldChiefComplaint.Clear();
                     txtOldTreatmentAdvice.Clear();
                     pnlOPDPaper.Visible = true;
                     objDOOPDPaper = new DOSpecalistHospitalSystem.DOOPDPaper();
                     objDALOPDPaper = new DALSpecalistHospitalSystem.DALOPDPaper();
                     objDOOPDPaper.OPDID = PaticularPatientOPDID;
                     objDOOPDPaper.Flag = 6;

                     DataTable dtCasePaper = objDALOPDPaper.Load(objDOOPDPaper).Tables[0];


                     if (dtCasePaper.Rows.Count > 0)
                     {
                         FLAG_For_Update = 1;

                         txtOldChiefComplaint.Text = Convert.ToString(dtCasePaper.Rows[0]["ChiefComplaient"]);
                         txtOldTreatmentAdvice.Text = Convert.ToString(dtCasePaper.Rows[0]["Treatment"]);

                     }
                     else
                     {
                         FLAG_For_Update = 0;
                     }


                 }

                 if (currentrow == "Prescription")
                 {
                     try
                     {
                         frmAssignOPDDrugs o = new frmAssignOPDDrugs(dtPatientIntro, PaticularPatientOPDID,PatientOpdBilling);
                        // frmPreOLDAssignOPDDrugs o = new frmPreOLDAssignOPDDrugs(dtPatientIntro, PaticularPatientOPDID);
                         o.Show();
                     }
                     catch (Exception ex)
                     {
                         MessageBox.Show(ex.ToString());
                     }

                 }
             }
             catch (Exception)
             {
             }
         }

         private void btnSaveOldOPDPaper_Click(object sender, EventArgs e)
         {
             objDOOPDPaper = new DOSpecalistHospitalSystem.DOOPDPaper();
             objDALOPDPaper = new DALSpecalistHospitalSystem.DALOPDPaper();
             string msg = "";
             objDOOPDPaper.OPDID = Public_OPDID;
             objDOOPDPaper.Flag = 6;
             DataTable dtOPDPaper = objDALOPDPaper.Load(objDOOPDPaper).Tables[0];
             if (dtOPDPaper.Rows.Count == 0)
             {
                 objDOOPDPaper.ID = Convert.ToInt32(objDALOPDPaper.GetMaxCount());
                 objDOOPDPaper.Flag = 1;
                 MessageBox.Show("Record Added Successfully...");
                 //msg = "Record Added Successfully...";
             }
             else
             {
                 objDOOPDPaper.ID = Convert.ToInt32(dtOPDPaper.Rows[0]["ID"]);
                 objDOOPDPaper.Flag = 2;
                 MessageBox.Show("Record Updated Succesfully..");
                 // msg = "Record Updated Succesfully..";
             }
             objDOOPDPaper.OPDID = Public_OPDID;
             objDOOPDPaper.Date = System.DateTime.Now;
             objDOOPDPaper.ChiefComplaient = txtOldChiefComplaint.Text;
             objDOOPDPaper.Treatment = txtOldTreatmentAdvice.Text;

             objDALOPDPaper.Load(objDOOPDPaper);
             txtIllness.Text = txtOldChiefComplaint.Text;
             txtTreatment.Text = txtOldTreatmentAdvice.Text;
            

         }

         private void btnDurgsExit_Click(object sender, EventArgs e)
         {
             pnlOPDPaper.Visible = false;
         }

         private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
         {
             txtOldChiefComplaint.Focus();
             txtOldTreatmentAdvice.Focus();
         }

         private void btnShiftToLab_Click(object sender, EventArgs e)
         {
             try
             {
                

                 #region//Check Insert or update condition

                 objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
                 objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
                 objDOPatientLab.PatientOPdID = Public_OPDID;
                 objDOPatientLab.Flag = 5;
                 DataTable dtPatientLab = objDALPatientLab.Load(objDOPatientLab).Tables[0];
                 if (dtPatientLab.Rows.Count == 0)
                 {
                     objDOPatientLab.PatientID = Public_PatientID;
                     objDOPatientLab.VisitDate = System.DateTime.Now;
                     objDOPatientLab.PatientOPDIdWithSr = OPDIDString;
                     objDOPatientLab.ConsultantID = ConsultantId;
                     objDOPatientLab.IsCheckLab = 0;
                     objDOPatientLab.Flag = 1;
                    
                     objDALPatientLab.Load(objDOPatientLab);
                     MessageBox.Show("Patient Added to Lab Successfully..");
                 }
                 else
                 {
                     //MessageBox.Show("This patient is already present in Lab List");
                     objDOPatientLab.PatientID = Convert.ToInt32(dtPatientLab.Rows[0]["PatientID"]);
                     objDOPatientLab.VisitDate = Convert.ToDateTime(dtPatientLab.Rows[0]["VisitDate"]);
                     objDOPatientLab.PatientOPdID = Convert.ToInt32(dtPatientLab.Rows[0]["PatientOPdID"]);
                     objDOPatientLab.IsCheck = Convert.ToInt32(dtPatientLab.Rows[0]["IsCheck"]);
                     objDOPatientLab.PatientOPDIdWithSr = Convert.ToString(dtPatientLab.Rows[0]["PatientOPDIdWithSr"]);
                     objDOPatientLab.ConsultantID = Convert.ToInt32(dtPatientLab.Rows[0]["ConsultantID"]);
                     objDOPatientLab.IsCheckLab = 0;
                     objDOPatientLab.Flag = 2;
                     objDALPatientLab.Load(objDOPatientLab);
                     MessageBox.Show("Record Updated Successfully..");
                 }
                
                 #endregion


                 
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }


             btnShiftToLab.Enabled = false;
            


         }

         private void btnPediatrician_Click(object sender, EventArgs e)
         {
             try
             {
                 frmImmunization_ScheduleOPD o = new frmImmunization_ScheduleOPD(dtPatientIntro);
                 o.Show();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void btnExitPnl_Click(object sender, EventArgs e)
         {
             pnlImmunisation.Visible = false;
         }

         private void btnGynecologist_Click(object sender, EventArgs e)
         {
             try
             {
                 frmImmunisationGyn o = new frmImmunisationGyn(dtPatientIntro);
                 
                 o.Show();
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }

         }

         

       
      
    }
}

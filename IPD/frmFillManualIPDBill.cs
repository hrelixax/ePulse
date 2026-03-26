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
    public partial class frmFillManualIPDBill : Form
    {

        #region declaration of all objects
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

        DOSpecalistHospitalSystem.DOPatientIPD_Discharge objDOPatientIPD_Discharge;
        DALSpecalistHospitalSystem.DALPatientIPD_Discharge objDALPatientIPD_Discharge;

        DOSpecalistHospitalSystem.DOIPDLabBillingInfo objDOIPDLabBillingInfo;
        DALSpecalistHospitalSystem.DALIPDLabBillingInfo objDALIPDLabBillingInfo;

        DOSpecalistHospitalSystem.DOMaster_Bed objDOMaster_Bed;
        DALSpecalistHospitalSystem.DALMaster_Bed objDALMaster_Bed;

        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage objDOMaster_Administration_Charges_Percentage;
        DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage objDALMaster_Administration_Charges_Percentage;

        DOSpecalistHospitalSystem.DOAdmission_Type objDOAdmission_Type;
        DALSpecalistHospitalSystem.DALAdmission_Type objDALAdmission_Type;

        DOSpecalistHospitalSystem.DOPendingIPDAmount objDOPendingIPDAmount;
        DALSpecalistHospitalSystem.DALPendingIPDAmount objDALPendingIPDAmount;


        DOSpecalistHospitalSystem.DOIPDLabInstallment objDOIPDLabInstallment;
        DALSpecalistHospitalSystem.DALIPDLabInstallment objDALIPDLabInstallment;

        #endregion

        #region declaration of variables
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
        public int DischargeFlag = 0;
        private int receipt_no_IPDInstallment;
        private int flag_print_advance_receipt = 0;
        public DateTime DischargeDate_From_Design;
        public int cnt_For_RoomCharges;
        public decimal PRE_cnt_For_ProfessionalCharges;
        public decimal cnt_For_ProfessionalCharges;
        public decimal Emergency_Charges;
        public decimal Total_Charges_For_Administation_Charges;
        public decimal Room_Discount;
        public decimal Professional_Discount;
        public int Authority_ID;
        public DateTime Admission_Date;
        public int flag_print_final_bill=0;
        public decimal Percentage = 0;
        private decimal totalamt = 0;
        private decimal paidamt = 0;
        private decimal Basic_DrugsAndDisposablesCharges = 0;
        private decimal AdministrationCharges_Manual;

        private bool Suppress_IPD_Receipt=false; 
        #endregion

        public void For_DischargeDate(DateTime D_Date)
        {

                
                cnt_For_RoomCharges = 0;
                PRE_cnt_For_ProfessionalCharges = 0;
                cnt_For_ProfessionalCharges = 0;

                AdministrationCharges = 0;
                RegistrationCharges = 0;
                RoomCharges = 0;

                ProfessionalCharges = 0;
                LabTestCharges = 0;
                HospProceduresAndVisitsCharges = 0;
                SurgicalProceduresCharges = 0;
                ECGAndRadiologyTestsCharges = 0;
                DrugsAndDisposablesCharges = 0;
                Total_Amount = 0;
                Total_Paid_Amount = 0;
                //Emergency_Charges = 0;
                //Room_Discount = 0;
                //Professional_Discount = 0;

                #region fill AdmissionType
                objDOAdmission_Type = new DOSpecalistHospitalSystem.DOAdmission_Type();
                objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                
                objDOAdmission_Type.Flag = 4;
                DataTable Admission_Type = objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];
                cmbAdmissionType.DataSource = Admission_Type;
                cmbAdmissionType.DisplayMember = "Name";
                cmbAdmissionType.ValueMember = "ID";
                

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 4;
                DataTable dtAdmissionType = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                cmbAdmissionType.SelectedValue = Convert.ToInt32(dtAdmissionType.Rows[0]["AdmissionType"]);
                #endregion

                #region//find Percentage
                objDOAdmission_Type.ID = Convert.ToInt32(cmbAdmissionType.SelectedValue);
                objDOAdmission_Type.Flag = 5;
                DataTable dtPercentage= objDALAdmission_Type.Load(objDOAdmission_Type).Tables[0];

                Percentage = Convert.ToDecimal(dtPercentage.Rows[0]["Percentage"]);
                
                #endregion

                #region fill authority
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();
                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant.Flag = 4;
                DataTable dt2 = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                cmbAuthority.DataSource = dt2;
                cmbAuthority.DisplayMember = "Name";
                cmbAuthority.ValueMember = "ConsultantID";
                decimal d = Convert.ToDecimal(cmbAdmissionType.Tag);
                //-------------------------
                #endregion

                


                #region adding SELECT

                DataRow drr;
                drr = dt2.NewRow();
                drr["ConsultantID"] = "0";
                drr["Name"] = "Select";
                dt2.Rows.Add(drr);
                dt2.DefaultView.Sort = "ConsultantID asc";

                cmbAuthority.DataSource = dt2;
                cmbAuthority.DisplayMember = "Name";
                cmbAuthority.ValueMember = "ConsultantID";
                //end of adding SELECT
                #endregion

                objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                objDOProfessionalCharges = new DOSpecalistHospitalSystem.DOProfessionalCharges();
                objDALProfessionalCharges = new DALSpecalistHospitalSystem.DALProfessionalCharges();



                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 8;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                Admission_Date= Convert.ToDateTime(dt.Rows[0]["AdmissionDate"]);
                #region//less than condition
                if (Admission_Date <= D_Date)
                {
                #region getting OLD Amount
                //objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                //objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                //objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                //objDOIPDBillingInfo.Flag = 6;
                //DataTable dtIPDBillingInfo = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];
                //if (dtIPDBillingInfo.Rows.Count > 0)
                //{
                //    //RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);
                //    LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]);
                //    HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]);
                //    SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]);
                //    ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]);
                //    DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]);
                //}
                #endregion
                  
                #region //NEW code: getting old amount
                objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
                objDOPatientIPDTests_Procedures.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPDTests_Procedures.Date = D_Date;
                objDOPatientIPDTests_Procedures.Flag = 6;
                DataTable dtPatientIPDTests_Procedures = objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures).Tables[0];

                for (int i = 0; i < 4; i++)
                {
                    if (dtPatientIPDTests_Procedures.Rows[i]["Amount"].Equals(DBNull.Value))
                        dtPatientIPDTests_Procedures.Rows[i]["Amount"] = 0;
                }
                HospProceduresAndVisitsCharges = Convert.ToDecimal(dtPatientIPDTests_Procedures.Rows[0]["Amount"]);
                SurgicalProceduresCharges = Convert.ToDecimal(dtPatientIPDTests_Procedures.Rows[1]["Amount"]);
                ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtPatientIPDTests_Procedures.Rows[2]["Amount"]);
                DrugsAndDisposablesCharges = Convert.ToDecimal(dtPatientIPDTests_Procedures.Rows[3]["Amount"]);


                #endregion

                #region add basic DrugsAndDisposablesCharges ...

                //objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                //objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                //objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                //objDOPatientIPD.Flag = 4;
                //DataTable dtPatienrIPD_For_FromTo_Dates = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                //objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                //objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                //objDOIPDPatient_RoomSegment.FromDate = Convert.ToDateTime(dtPatienrIPD_For_FromTo_Dates.Rows[0]["AdmissionDate"]);
                //objDOIPDPatient_RoomSegment.ToDate = D_Date;
                //objDOIPDPatient_RoomSegment.Flag = 8;
                //DataTable DT = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                //int Total_HRS = Convert.ToInt32(DT.Rows[0]["TOTALHOURS"]);

                ////new
                //objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                //objDALAdmission_Type = new DALSpecalistHospitalSystem.DALAdmission_Type();
                //objDOIPDPatient_RoomSegment.ID = Total_HRS;//Here ID used as Total_HRS
                //objDOIPDPatient_RoomSegment.Flag = 12;
                //DataTable dtbasic = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                //decimal drgdipCharges = Convert.ToDecimal(System.Configuration.ConfigurationSettings.AppSettings["DrugsDisposableChargesPerDay"].ToString());
                //Basic_DrugsAndDisposablesCharges = Convert.ToDecimal((Convert.ToDecimal(dtbasic.Rows[0]["div"].ToString()) + Convert.ToDecimal(dtbasic.Rows[0]["cnt"].ToString())) * drgdipCharges);

                //DrugsAndDisposablesCharges = DrugsAndDisposablesCharges + Basic_DrugsAndDisposablesCharges;
                #endregion add basic DrugsAndDisposablesCharges end

                #region update DischargeDate in PatientIPD...
                //this is for finding total hrs in Drugs&Disposable...

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 4;
                DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
              
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);
                objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatientIPD.Rows[0]["AdmissionDate"]);
                objDOPatientIPD.DischargeDate = D_Date;//update this value only
                objDOPatientIPD.RelativeFName = dtPatientIPD.Rows[0]["RelativeFName"].ToString();
                objDOPatientIPD.RelativeMName = dtPatientIPD.Rows[0]["RelativeMName"].ToString();
                objDOPatientIPD.RelativeLName = dtPatientIPD.Rows[0]["RelativeLName"].ToString();
                objDOPatientIPD.RelativeTeleNo = dtPatientIPD.Rows[0]["RelativeTeleNo"].ToString();
                objDOPatientIPD.Relation = dtPatientIPD.Rows[0]["Relation"].ToString();
                objDOPatientIPD.AdmissionType = Convert.ToInt32(dtPatientIPD.Rows[0]["AdmissionType"]);
                objDOPatientIPD.RoomSegmentID = Convert.ToInt32(dtPatientIPD.Rows[0]["RoomSegmentID"]);
                objDOPatientIPD.BedNo = Convert.ToInt32(dtPatientIPD.Rows[0]["BedNo"]);
                objDOPatientIPD.ConsultantID = Convert.ToInt32(dtPatientIPD.Rows[0]["ConsultantID"]);
                objDOPatientIPD.IsCheck = Convert.ToInt32(dtPatientIPD.Rows[0]["IsCheck"]);
                objDOPatientIPD.FollowUpDate = Convert.ToDateTime(dtPatientIPD.Rows[0]["FollowUpDate"]);
                objDOPatientIPD.PatientIPDIDWithSr = Convert.ToString(dtPatientIPD.Rows[0]["PatientIPDIDWithSr"]);
                objDOPatientIPD.Mediclaim = Convert.ToString(dtPatientIPD.Rows[0]["Mediclaim"]);
                objDOPatientIPD.Flag = 2;
                objDALPatientIPD.Load(objDOPatientIPD);
                #endregion update DischargeDate in PatientIPD end


                ////////if patient is in IPD i.e. no discharge

                objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                objDOIPDPatient_RoomSegment.IPDId = Public_PatientIPDPId.ToString();
                objDOIPDPatient_RoomSegment.Flag = 6;
                DataTable dtIPDPatient_WardType = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                if (dtIPDPatient_WardType.Rows.Count > 0)
                {
                    DateTime startdate;
                    DateTime enddate;
                    decimal ChargesPer12Hour;
                    int Total_Hours;

                    //for professional charges
                    int Count_AM = 0;
                    int Count_PM = 0;


                #region finding room charges
                    //FOR FINDING ROOM CHARGES
                    for (int i = 0; i < dtIPDPatient_WardType.Rows.Count; i++)
                    {
                        //finding startdate
                        startdate = Convert.ToDateTime(dtIPDPatient_WardType.Rows[i]["FromDate"]);

                        #region //finding enddate
                        if (i == dtIPDPatient_WardType.Rows.Count - 1)//FOR LAST NUMBER BECAUSE DATE IS NOT UPDATED UNTIL DISCHARGE OR BED TRANSFER
                        {
                            //this is new 
                            //calculated at last which is given to dtpDischargeDate
                            enddate = D_Date;
                            DischargeDate_From_Design = enddate;

                        }
                        else //take todate from IPDPatientWardType [ i.e.transfer reason ]
                            enddate = Convert.ToDateTime(dtIPDPatient_WardType.Rows[i]["ToDate"]);

                        //-------------------
                        #endregion
                        #region//FINDING TOTAL HOURS IN SQLSERVER
                        objDOIPDPatient_RoomSegment.FromDate = startdate;
                        objDOIPDPatient_RoomSegment.ToDate = enddate;
                        objDOIPDPatient_RoomSegment.Flag = 8;
                        DataTable DTTotalHRs = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                        Total_Hours = Convert.ToInt32(DTTotalHRs.Rows[0]["TOTALHOURS"]);
                      
                        #endregion
                      

                        //find RoomSegmentId from IPDPatient_WardType Table.
                        int RoomSegmentId = Convert.ToInt32(dtIPDPatient_WardType.Rows[i]["RoomSegmentId"]);

                        //find its name from RoomSegment Table
                        objDORoomSegment.ID = RoomSegmentId;
                        objDORoomSegment.Flag = 5;
                        DataTable dtRoomSegment = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                        string RoomSegmentName = dtRoomSegment.Rows[0]["Name"].ToString();

                        //DIVIDED BY 12 (IN TABLE CHARGES APPLIED PER 12 HRS)
                        ChargesPer12Hour = Convert.ToDecimal(dtIPDPatient_WardType.Rows[i]["AppliedRoomCharges"]);

                        decimal total_A = (Total_Hours / 12) * ChargesPer12Hour;
                        decimal total_B = 0;
                        decimal R = Total_Hours % 12;
                        if (R != 0)
                            total_B = ChargesPer12Hour;
                        else
                            total_B = 0;

                        //assign here
                        RoomCharges = RoomCharges + total_A+total_B;
                        RoomCharges=Convert.ToInt32(RoomCharges);
                        //assign CNT
                        cnt_For_RoomCharges = cnt_For_RoomCharges + Total_Hours;
                    }
                    
                }
                else
                    Total_Amount = 0;
                    #endregion


                #region find paid amount wrt patientipdid
                objDOIPDInstallment = new DOSpecalistHospitalSystem.DOIPDInstallment();
                objDALIPDInstallment = new DALSpecalistHospitalSystem.DALIPDInstallment();
                objDOIPDInstallment.PatientIPDID = Public_PatientIPDPId;
                objDOIPDInstallment.Flag = 6;
                DataTable dtIPDInstallment = objDALIPDInstallment.Load(objDOIPDInstallment).Tables[0];
                
                if (dtIPDInstallment.Rows[0]["Paid"].ToString() == "")
                    Total_Paid_Amount = 0;
                else
                    Total_Paid_Amount = Convert.ToDecimal(dtIPDInstallment.Rows[0]["Paid"]);
                #endregion

                //string s= dtIPDInstallment.Rows[0]["Paid"].ToString();

                //find administration charges ==21% of total of all(reg,room,prof,hosp,radiology)with Surgical

                //RegistrationCharges = 250;
                RegistrationCharges = Convert.ToDecimal(ConfigurationSettings.AppSettings["RegistrationCharges"]);

                #region//New Professional Charges:-delete all coding before this line related ProfessionalCharges
                //First Update IPDPatient_RoomSegment
                Update_IPDPatient_RoomSegment();


                //Now Find Proffessional Charges
                objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();

                objDOIPDPatient_RoomSegment.IPDId = Public_PatientIPDPId.ToString();
                    //objDOIPDPatient_RoomSegment.FromDate=
                objDOIPDPatient_RoomSegment.Flag = 10;
                DataTable dtProfessionalChargesNew = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                ProfessionalCharges = Convert.ToDecimal(dtProfessionalChargesNew.Rows[0]["ProfessionalCharges"].ToString());
                ProfessionalCharges = Convert.ToInt32(ProfessionalCharges);
                #endregion
                cnt_For_ProfessionalCharges = Convert.ToDecimal(dtProfessionalChargesNew.Rows[0]["QTY"]);



                #region//assign Room_Discount to global variable

                objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                objDOIPDBillingInfo.Flag = 6;
                DataTable dtRoomDiscount = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];
                Room_Discount = Convert.ToDecimal(dtRoomDiscount.Rows[0]["RoomDiscount"]);
                txtDiscountRoomCharges.Text = Room_Discount.ToString("0.00");
                Authority_ID = Convert.ToInt32(dtRoomDiscount.Rows[0]["AuthorityID"]);
                cmbAuthority.SelectedValue = Authority_ID;
                #endregion

                #region find DiscountProfessionalCharges using Percentage
                txtDiscountProfessionalCharges.Text = ((ProfessionalCharges + RoomCharges) * Percentage / 100).ToString("0.00");
                Professional_Discount = Convert.ToDecimal(txtDiscountProfessionalCharges.Text);
                #endregion

                #region//finding Emergency_Charges,RoomDiscount,ProfessionalDiscount,AuthorityID from IPDBillingInfo
                objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                objDOIPDBillingInfo.Flag = 6;
                DataTable dtEmergency_Charges = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];
                Emergency_Charges = Convert.ToDecimal(dtEmergency_Charges.Rows[0]["Emergency_Charges"]);
                //Room_Discount = Convert.ToDecimal(dtEmergency_Charges.Rows[0]["RoomDiscount"]);
                //Professional_Discount = Convert.ToDecimal(dtEmergency_Charges.Rows[0]["ProfessionalDiscount"]);
                //cmbAuthority.SelectedValue = Convert.ToInt32(dtEmergency_Charges.Rows[0]["AuthorityID"]);
                #endregion

                #region for AdministrationCharges
                ////find total % from master by addition of all percentage
                //Total_Charges_For_Administation_Charges = RegistrationCharges + RoomCharges + ProfessionalCharges + HospProceduresAndVisitsCharges +
                //                         SurgicalProceduresCharges + Emergency_Charges + ECGAndRadiologyTestsCharges;
                ////-Room_Discount-Professional_Discount;//this is new line commented @Bhatinda

                //objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
                //objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();
                //objDOMaster_Administration_Charges_Percentage.Flag = 7;

                //DataTable dtAdministration_Charges_Percentage = objDALMaster_Administration_Charges_Percentage.Load(objDOMaster_Administration_Charges_Percentage).Tables[0];
                //decimal Total_Percentage = Convert.ToDecimal(dtAdministration_Charges_Percentage.Rows[0]["Total_Percentage"]);
              
                //AdministrationCharges = (Total_Charges_For_Administation_Charges) * Total_Percentage / 100;

                #endregion

                #region assign values to all left side textboxes

                txtRegistrationCharges.Text = RegistrationCharges.ToString("0.00");
                txtRoomCharges.Text = RoomCharges.ToString("0.00");
                txtProfessionalCharges.Text = ProfessionalCharges.ToString("0.00");
                txtHospitalProceduresCharges.Text = HospProceduresAndVisitsCharges.ToString("0.00");
                txtSurgicalProceduresCharge.Text = SurgicalProceduresCharges.ToString("0.00");
                txtRadiologyCharges.Text = ECGAndRadiologyTestsCharges.ToString("0.00");
                txtAdministrationCharges.Text = AdministrationCharges.ToString("0.00");
                txtDrugsAndDisposablesCharges.Text = DrugsAndDisposablesCharges.ToString("0.00");
                txtEmergency_Charges.Text = Emergency_Charges.ToString("0.00");
                txtDiscountRoomCharges.Text = Room_Discount.ToString("0.00");

                //For Manual Values
                txtRegistrationChargesManual.Text = RegistrationCharges.ToString("0.00");
                txtRoomChargesManual.Text = RoomCharges.ToString("0.00");
                txtProfessionalChargesManual.Text = ProfessionalCharges.ToString("0.00");
                txtHospitalProceduresChargesManual.Text = HospProceduresAndVisitsCharges.ToString("0.00");
                txtSurgicalProceduresChargeManual.Text = SurgicalProceduresCharges.ToString("0.00");
                txtRadiologyChargesManual.Text = ECGAndRadiologyTestsCharges.ToString("0.00");
                txtAdministrationChargesManual.Text = AdministrationCharges.ToString("0.00");
                txtDrugsAndDisposablesChargesManual.Text = DrugsAndDisposablesCharges.ToString("0.00");
                txtEmergency_Charges_Manual.Text = Emergency_Charges.ToString("0.00");
                //txtDiscountRoomCharges.Text = Room_Discount.ToString("0.00");
              
                //txtDiscountProfessionalCharges.Text = Professional_Discount.ToString("0.00");//it is calculated above
                cmbAuthority.SelectedValue = Authority_ID;
                #endregion

                //Total_Amount
                Total_Amount = RegistrationCharges + RoomCharges + ProfessionalCharges + HospProceduresAndVisitsCharges +
                               SurgicalProceduresCharges + Emergency_Charges +
                               ECGAndRadiologyTestsCharges + AdministrationCharges + DrugsAndDisposablesCharges;
                               //-Convert.ToDecimal(txtDiscountRoomCharges.Text) - Convert.ToDecimal(txtDiscountProfessionalCharges.Text);

                
                   
                #region assign values to all right side textboxes
                txtTotalAmount.Text = Total_Amount.ToString("0.00");

                txtPaidAmount.Text = Total_Paid_Amount.ToString("0.00");
                txtPaidAmountManual.Text = Total_Paid_Amount.ToString("0.00");

                txtTotalDiscountAmount.Text = (Convert.ToDecimal(txtDiscountRoomCharges.Text) + Convert.ToDecimal(txtDiscountProfessionalCharges.Text)).ToString();
                txtTotalDiscountAmountManual.Text = (Convert.ToDecimal(txtDiscountRoomCharges.Text) + Convert.ToDecimal(txtDiscountProfessionalCharges.Text)).ToString();

                txtBalanceAmount.Text = (Total_Amount - Total_Paid_Amount-Convert.ToDecimal(txtTotalDiscountAmount.Text)).ToString("0.00");
                
                #endregion

                //update IPDBillingInfo with all charges.
                updateIPDBillingInfo();


                #region this is enable-disable final & discharge buttons code
                //----------------------
                if (txtBalanceAmount.Text == "0.00" && txtLabBalanceAmount.Text == "0.00")
                {
                    btnPrintFinalBill.Enabled = true;
                }
                else
                {
                    btnPrintFinalBill.Enabled = false;
                }
                //----------------------
                #endregion
            }
            else
                MessageBox.Show("Select date greater than Admission Date!!!");
                #endregion
                
                fun_lab_calculation();
                txtLabTotalAmount.Text = totalamt.ToString("0.00");
                txtLabPaidAmount.Text = paidamt.ToString("0.00");
                txtLabBalanceAmount.Text = (totalamt - paidamt).ToString("0.00");

              
        }
        private void CalculateManualBill()
        {
            try
            {
                decimal Total_Charges_For_Administation_Charges_Manual = Convert.ToDecimal(txtRegistrationChargesManual.Text) +
                                            Convert.ToDecimal(txtRoomChargesManual.Text) +
                                            Convert.ToDecimal(txtProfessionalChargesManual.Text) +
                                            Convert.ToDecimal(txtHospitalProceduresChargesManual.Text) +
                                            Convert.ToDecimal(txtSurgicalProceduresChargeManual.Text) +
                                            Convert.ToDecimal(txtRadiologyChargesManual.Text) +
                                             Convert.ToDecimal(txtEmergency_Charges_Manual.Text);
                objDOMaster_Administration_Charges_Percentage = new DOSpecalistHospitalSystem.DOMaster_Administration_Charges_Percentage();
                objDALMaster_Administration_Charges_Percentage = new DALSpecalistHospitalSystem.DALMaster_Administration_Charges_Percentage();
                objDOMaster_Administration_Charges_Percentage.Flag = 7;

                //DataTable dtAdministration_Charges_Percentage = objDALMaster_Administration_Charges_Percentage.Load(objDOMaster_Administration_Charges_Percentage).Tables[0];
                //decimal Total_Percentage_Manual = Convert.ToDecimal(dtAdministration_Charges_Percentage.Rows[0]["Total_Percentage"]);
              
                //AdministrationCharges_Manual = (Total_Charges_For_Administation_Charges_Manual) * Total_Percentage_Manual / 100;
                txtAdministrationChargesManual.Text = AdministrationCharges_Manual.ToString("0.00");

                txtTotalAmountManual.Text =(Convert.ToDecimal(txtRegistrationChargesManual.Text)+
                                            Convert.ToDecimal(txtRoomChargesManual.Text)+
                                            Convert.ToDecimal(txtProfessionalChargesManual.Text)+
                                            Convert.ToDecimal(txtHospitalProceduresChargesManual.Text)+
                                            Convert.ToDecimal(txtSurgicalProceduresChargeManual.Text)+
                                            Convert.ToDecimal(txtRadiologyChargesManual.Text)+
                                            Convert.ToDecimal(txtAdministrationChargesManual.Text)+
                                            Convert.ToDecimal(txtDrugsAndDisposablesChargesManual.Text)+
                                            Convert.ToDecimal(txtEmergency_Charges_Manual.Text)).ToString("0.00") ;

                txtTotalAmountManual.Text = Convert.ToDecimal(txtTotalAmountManual.Text).ToString("0.00");
                txtTotalDiscountAmountManual.Text=txtTotalDiscountAmount.Text;
                txtBalanceAmountManual.Text = (Convert.ToDecimal(txtTotalAmountManual.Text) - Convert.ToDecimal(txtPaidAmount.Text) - Convert.ToDecimal(txtTotalDiscountAmount.Text)).ToString("0.00");
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }
        private void updateIPDBillingInfo()
        {
            #region update IPDBillingInfo with all charges.

            //1.find ID
            objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
            objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
            objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
            objDOIPDBillingInfo.Flag = 6;
            DataTable dtFiinal = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

            //2.assign new values here
            objDOIPDBillingInfo.ID = Convert.ToInt32(dtFiinal.Rows[0]["ID"]);
            objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
            objDOIPDBillingInfo.RegistrationCharges = RegistrationCharges;
            objDOIPDBillingInfo.RoomCharges = RoomCharges;
            objDOIPDBillingInfo.ProfessionalCharges = ProfessionalCharges;
            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = HospProceduresAndVisitsCharges;
            objDOIPDBillingInfo.SurgicalProceduresCharges = SurgicalProceduresCharges;
            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = ECGAndRadiologyTestsCharges;
            objDOIPDBillingInfo.AdministrationCharges = AdministrationCharges;
            objDOIPDBillingInfo.DrugsAndDisposablesCharges = DrugsAndDisposablesCharges;
            #region //After Creating New Lab Installment Table

            //objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
            //objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();
            //objDOIPDLabBillingInfo.PatientIPDID = Public_PatientIPDPId;
            //objDOIPDLabBillingInfo.Flag = 16;
            //DataTable dt = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];

            ////decimal totalamt =0;
            //if (dt.Rows.Count > 0)
            //    objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dt.Rows[0]["TotalAmount"].ToString());
            //else
            //    totalamt = 0;         
            
            #endregion
            objDOIPDBillingInfo.Emergency_Charges = Emergency_Charges;
            objDOIPDBillingInfo.RoomDiscount = Room_Discount;
            objDOIPDBillingInfo.ProfessionalDiscount = Professional_Discount;
            objDOIPDBillingInfo.AuthorityID = Authority_ID;
          

            objDOIPDBillingInfo.Flag = 2;
            objDALIPDBillingInfo.Load(objDOIPDBillingInfo);

            #endregion
            
        }

        public frmFillManualIPDBill(int PatientIPDID)
        {
            try
            {
                InitializeComponent();

               
                //dtpDischargeDate.Value = System.DateTime.Now;
                dtpIPDAdvance.Value = System.DateTime.Now;
                dtpLabAdvance.Value = System.DateTime.Now;

                Public_PatientIPDPId = PatientIPDID;
                For_DischargeDate(System.DateTime.Now);

                //Calculate Manual Bill
                CalculateManualBill();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public frmFillManualIPDBill(int PatientIPDID, DateTime Input_Date)//for Daily Admission Report
        {
            try
            {
                InitializeComponent();

                //dtpDischargeDate.Value = System.DateTime.Now;
                dtpIPDAdvance.Value = System.DateTime.Now;
                dtpLabAdvance.Value = System.DateTime.Now;

                Public_PatientIPDPId = PatientIPDID;
                For_DischargeDate(Input_Date);

                //Calculate Manual Bill
                CalculateManualBill();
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
                objDOIPDInstallment = new DOSpecalistHospitalSystem.DOIPDInstallment();
                objDALIPDInstallment = new DALSpecalistHospitalSystem.DALIPDInstallment();
                objDOIPDInstallment.ID = Convert.ToInt32(objDALIPDInstallment.GetMaxCount());
                objDOIPDInstallment.PatientIPDID = Public_PatientIPDPId;
                objDOIPDInstallment.Amount = Convert.ToDecimal(txtTotalAmount.Text);
                objDOIPDInstallment.Paid = Convert.ToDecimal(txtNewAdvanceAmount.Text);
                objDOIPDInstallment.Flag = 1;
                objDALIPDInstallment.Load(objDOIPDInstallment);
                MessageBox.Show("Record Added Successfully.");
                frmFillIPDBilling o = new frmFillIPDBilling(Public_PatientIPDPId);
                txtPaidAmount.Text = o.Total_Paid_Amount.ToString();
                txtBalanceAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtPaidAmount.Text)).ToString();
                dtpDischargeDate.Value = System.DateTime.Now;
                objDOIPDInstallment.Date = dtpIPDAdvance.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtDiscountRoomCharges_Enter(object sender, EventArgs e)
        {
            txtDiscountRoomCharges.Clear();
        }

      

        private void txtDiscountRoomCharges_Leave(object sender, EventArgs e)
        {
            //this is done in save roomdiscount save button

            //if (txtDiscountRoomCharges.Text == "")
            //    txtDiscountRoomCharges.Text = "0.00";
            //else
            //{
            //    txtTotalAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtDiscountRoomCharges.Text)).ToString();
            //    txtBalanceAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Total_Paid_Amount).ToString("0.00");
            //}
        }

       

        private void btnPrintAdvanceReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                if (flag_print_advance_receipt == 1)
                {

                    flag_print_advance_receipt = 0;
                    //write code for printing receipt...

                    //2 for Login to server
                    IPD.IPDReports.rptIPDAdvancePaymentReceipt cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDAdvancePaymentReceipt();
                    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                    Tables CrTables;

                    ////crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                    ////crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                    ////crConnectionInfo.UserID = "SSH1";
                    ////crConnectionInfo.Password = "SSH1";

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

                    #region this is done in save button code
                    ////assign condition and parameter values to report
                    //objDOIPDInstallment = new DOSpecalistHospitalSystem.DOIPDInstallment();
                    //objDALIPDInstallment = new DALSpecalistHospitalSystem.DALIPDInstallment();

                    ////here receipt no. is same as PK of IPDInstallment table
                    //int receipt_no_IPDInstallment= Convert.ToInt32(objDALIPDInstallment.GetMaxCount());

                    ////write code for adding advance in IPDInstallment table
                    //objDOIPDInstallment.ID = receipt_no_IPDInstallment;
                    //objDOIPDInstallment.PatientIPDID = Public_PatientIPDPId;
                    //objDOIPDInstallment.Amount = Convert.ToDecimal(txtTotalAmount.Text);
                    //objDOIPDInstallment.Paid = Convert.ToDecimal(txtNewAdvanceAmount.Text);
                    //objDOIPDInstallment.Date = dtpSelectDate.Value;
                    //objDOIPDInstallment.Flag = 1;
                    //objDALIPDInstallment.Load(objDOIPDInstallment);

                    //MessageBox.Show("Record Added Successfully.");
                    #endregion

                    
                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtNewAdvanceAmount.Text));
                    DigitToFigure ob = new DigitToFigure(Convert.ToInt32( Math.Abs(n_InNumber)));
                    string N_InWord = ob.ToString();
                    cryRpt.SetParameterValue("AmountInWord", N_InWord);

                    //cryRpt.RecordSelectionFormula = "{PatientIPDTests_Procedures.ID}>=" + LastNumber;
                    cryRpt.SetParameterValue("ReceiptNo", receipt_no_IPDInstallment);
                    cryRpt.SetParameterValue("Total_Amount", n_InNumber.ToString());
                    cryRpt.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
                    cryRpt.SetParameterValue("Date", dtpIPDAdvance.Value);

                    cryRpt.SetParameterValue("AmountInWord", N_InWord);
                    cryRpt.SetParameterValue("Payment_Mode",cmbIPDModeOfPayment.Text);

                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);

                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;//PatientID
                    objDOPatientIntro.Flag = 12;
                    DataTable dtPatientName = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    cryRpt.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());

                    cryRpt.SetParameterValue("Title", cmbTitleAdvancePayment.Text);
                    
                    //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    frmrptOPDPaper obj = new frmrptOPDPaper();
                    obj.crystalReportViewer1.ReportSource = cryRpt;
                    obj.Refresh();
                    obj.Show();

                    //this.Close();

                    ////showing same form again with new values
                    //frmFillIPDBilling o = new frmFillIPDBilling(Public_PatientIPDPId);
                    //txtPaidAmount.Text = o.Total_Paid_Amount.ToString();
                    //txtBalanceAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtPaidAmount.Text)).ToString();
                }
                else
                    MessageBox.Show("Click On Save Button First.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }



        private void txtTotalAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtBalanceAmount.Text = (Total_Amount - Total_Paid_Amount).ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

 

        private void txtNewAdvanceAmount_Leave(object sender, EventArgs e)
        {
            if (txtNewAdvanceAmount.Text == "")
                txtNewAdvanceAmount.Text = "0.00";
        }

        private void txtNewAdvanceAmount_Enter(object sender, EventArgs e)
        {
            txtNewAdvanceAmount.Text = "";
        }


        private void cmbAuthority_SelectedIndexChanged(object sender, EventArgs e)
        {
            //at start it is 0
            if (cmbAuthority.SelectedIndex == 0)
            {
                txtDiscountRoomCharges.Text = "0.00";
                txtDiscountRoomCharges.Enabled = false;
                
                //txtDiscountProfessionalCharges.Enabled = false;
            }
            else
            {
                txtDiscountRoomCharges.Enabled = true;
                //txtDiscountProfessionalCharges.Enabled = true;
            }
        }



        private void btnSaveAdvance_Click(object sender, EventArgs e)
        {
            try
            {
                //if (Convert.ToDecimal(txtNewAdvanceAmount.Text) <= Convert.ToDecimal(txtBalanceAmount.Text))
                //{
                    //assign condition and parameter values to report
                    objDOIPDInstallment = new DOSpecalistHospitalSystem.DOIPDInstallment();
                    objDALIPDInstallment = new DALSpecalistHospitalSystem.DALIPDInstallment();

                    //here receipt no. is same as PK of IPDInstallment table
                    receipt_no_IPDInstallment = Convert.ToInt32(objDALIPDInstallment.GetMaxCount());

                    //write code for adding advance in IPDInstallment table
                    objDOIPDInstallment.ID = receipt_no_IPDInstallment;
                    objDOIPDInstallment.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDInstallment.Amount = Convert.ToDecimal(txtTotalAmount.Text);
                    decimal a = Convert.ToDecimal(txtNewAdvanceAmount.Text);
                    objDOIPDInstallment.Paid = Convert.ToDecimal(txtNewAdvanceAmount.Text);
                    objDOIPDInstallment.Date = dtpIPDAdvance.Value;
                    objDOIPDInstallment.PaymentMode = cmbIPDModeOfPayment.Text;
                    objDOIPDInstallment.Remark = txtIPDRemark.Text;
                    objDOIPDInstallment.ReceivedBy = Properties.Settings.Default.LoginEmpID;
                    objDOIPDInstallment.Flag = 1;
                    objDALIPDInstallment.Load(objDOIPDInstallment);

                    MessageBox.Show("Record Added Successfully.");
                    flag_print_advance_receipt = 1;

                    //these 3 lines for refreshing page...not working properly [CHECK]
                    btnPrintAdvanceReceipt_Click(sender, e);
                    
                    //this.Close();

                    //assign discounts & authorityID
                    Room_Discount = Convert.ToDecimal(txtDiscountRoomCharges.Text);
                    Professional_Discount = Convert.ToDecimal(txtDiscountProfessionalCharges.Text);
                    Authority_ID = Convert.ToInt32(cmbAuthority.SelectedValue);
                    //For_DischargeDate(dtpDischargeDate.Value);


                    //For Manual Bill

                    txtPaidAmountManual.Text = (Convert.ToDecimal(txtPaidAmountManual.Text) + Convert.ToDecimal(txtNewAdvanceAmount.Text)).ToString("0.00");
                    txtPaidAmount.Text = txtPaidAmountManual.Text;

                    txtBalanceAmountManual.Text = (Convert.ToDecimal(txtBalanceAmountManual.Text) - Convert.ToDecimal(txtNewAdvanceAmount.Text)).ToString("0.00");
                    txtBalanceAmount.Text = txtBalanceAmountManual.Text;

                    if (txtBalanceAmountManual.Text == "0.00")
                        btnPrintFinalBill.Enabled = true;

                    txtNewAdvanceAmount.Text = "0.00";
                    //CalculateManualBill();
                //}
                //else
                //    MessageBox.Show("Enter Amount less than Balance Amount!!!");

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.Close();
            //showing same form again with new values
            frmFillIPDBilling o = new frmFillIPDBilling(Public_PatientIPDPId);
            txtPaidAmount.Text = o.Total_Paid_Amount.ToString();
            txtBalanceAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtPaidAmount.Text)).ToString();
        }

        private void btnPrintProvisionalBill_Click(object sender, EventArgs e)
        {
            try
            {

                //For_DischargeDate(dtpDischargeDate.Value);


                #region//this is for finding total number of days for the calculation in report


                //    //part1: check whether it is present in discharge table
                //    objDOPatientIPD_Discharge=new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                //    objDALPatientIPD_Discharge=new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
                //    objDOPatientIPD_Discharge.IPDID=Public_PatientIPDPId;
                //    objDOPatientIPD_Discharge.Flag=5;
                //    DataTable dtDischargeDate_From_Design=objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];

                //    //part2: if present then take discharge date from patientIPD
                //    if (dtDischargeDate_From_Design.Rows.Count==1)
                //    {
                //        objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                //        objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                //        objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                //        objDOPatientIPD.Flag = 4;
                //        DataTable dtPatientInfo = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                //        DischargeDate_From_Design = Convert.ToDateTime(dtPatientInfo.Rows[0]["DischargeDate"]);

                //    }

                //    else
                //        //part3: else take date from design[ which is above provisional bill ]
                //        DischargeDate_From_Design = dtpDischargeDate.Value;

                #endregion

                #region//less than condition
                if (Admission_Date <= dtpDischargeDate.Value)
                {

                    #region update IPDBillingInfo with all charges.
                    //objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                    //objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                    //objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                    //objDOIPDBillingInfo.Flag = 6;
                    //DataTable dtFiinal = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];
                    ////assign new values here
                    //objDOIPDBillingInfo.ID = Convert.ToInt32(dtFiinal.Rows[0]["ID"]);
                    //objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                    //objDOIPDBillingInfo.RegistrationCharges = RegistrationCharges;
                    //objDOIPDBillingInfo.RoomCharges = RoomCharges;
                    //objDOIPDBillingInfo.ProfessionalCharges = ProfessionalCharges;
                    //objDOIPDBillingInfo.HospProceduresAndVisitsCharges = HospProceduresAndVisitsCharges;
                    //objDOIPDBillingInfo.SurgicalProceduresCharges = SurgicalProceduresCharges;
                    //objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = ECGAndRadiologyTestsCharges;
                    //objDOIPDBillingInfo.AdministrationCharges = AdministrationCharges;
                    //objDOIPDBillingInfo.DrugsAndDisposablesCharges = DrugsAndDisposablesCharges;
                    //objDOIPDBillingInfo.LabTestCharges = LabTestCharges;
                    //objDOIPDBillingInfo.RoomDiscount = Convert.ToDecimal(dtFiinal.Rows[0]["RoomDiscount"]) + Convert.ToDecimal(txtDiscountRoomCharges.Text);
                    ////objDOIPDBillingInfo.ProfessionalDiscount = Convert.ToDecimal(dtFiinal.Rows[0]["ProfessionalDiscount"]) + Convert.ToDecimal(txtDiscountProfessionalCharges.Text);
                    //objDOIPDBillingInfo.ProfessionalDiscount = Convert.ToDecimal(txtDiscountProfessionalCharges.Text);
                    //objDOIPDBillingInfo.AuthorityID = Convert.ToInt32(cmbAuthority.SelectedValue);
                    //objDOIPDBillingInfo.Emergency_Charges = Emergency_Charges;
                    //objDOIPDBillingInfo.Flag = 2;
                    //objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
                    #endregion


                    #region code for printing receipt...

                    //2 for Login to server
                    IPD.IPDReports.rptProvisionalBill_Manual cryRptProv = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill_Manual();
                    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                    Tables CrTablesProv;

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

                    CrTablesProv = cryRptProv.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesProv)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }

                    //report condition & parameters

                    //cryRpt.RecordSelectionFormula = "{PatientIPD.PatientIPDID}=" + Public_PatientIPDPId;
                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtTotalAmountManual.Text));
                                    //Convert.ToInt32(Convert.ToDecimal(txtTotalAmount.Text).ToString("0.00"));

                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptProv.SetParameterValue("AmountInWord", N_InWord);

                    //DiscountProfessionalCharges should be added after discussion
                    //this is only in Provisional Bill not in Final Bill
                    cryRptProv.SetParameterValue("Total_Amount", Convert.ToDecimal(txtTotalAmountManual.Text) + Convert.ToDecimal(txtDiscountProfessionalCharges.Text));

                    cryRptProv.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
                    //cryRpt.SetParameterValue("Discharge_Date_From_Design", DischargeDate_From_Design);
                    cryRptProv.SetParameterValue("Discharge_Date_From_Design", DischargeDate_From_Design);
                    cryRptProv.SetParameterValue("cnt_For_RoomCharges", cnt_For_RoomCharges);
                    cryRptProv.SetParameterValue("cnt_For_ProfessionalCharges", cnt_For_ProfessionalCharges);
                    cryRptProv.SetParameterValue("Received_Advance_Total", txtPaidAmount.Text);

                    //cryRptProv.SetParameterValue("Total_Charges_For_Administation_Charges", Total_Charges_For_Administation_Charges);
                    cryRptProv.SetParameterValue("Total_Charges_For_Administation_Charges", AdministrationCharges_Manual);

                    
                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);

                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;//PatientID
                    objDOPatientIntro.Flag = 12;
                    DataTable dtPatientName = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    cryRptProv.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                    cryRptProv.SetParameterValue("Basic_DrugsAndDisposablesCharges", Basic_DrugsAndDisposablesCharges);
                    cryRptProv.SetParameterValue("DrugsDisposableChargesPerDay",Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["DrugsDisposableChargesPerDay"]));


                    #region pass new parameters
                    cryRptProv.SetParameterValue("HospDrug_Charges",Convert.ToDecimal(txtDrugsAndDisposablesChargesManual.Text));
                    cryRptProv.SetParameterValue("Emergency_Charges", Convert.ToDecimal(txtEmergency_Charges_Manual.Text));
                    cryRptProv.SetParameterValue("Reg_Charges", Convert.ToDecimal(txtRegistrationChargesManual.Text));
                    cryRptProv.SetParameterValue("Room_Charges", Convert.ToDecimal(txtRoomChargesManual.Text));

                    cryRptProv.SetParameterValue("Prof_Charges", Convert.ToDecimal(txtProfessionalChargesManual.Text));
                    cryRptProv.SetParameterValue("HospProc_Charges", Convert.ToDecimal(txtHospitalProceduresChargesManual.Text));
                    cryRptProv.SetParameterValue("Surg_Charges", Convert.ToDecimal(txtSurgicalProceduresChargeManual.Text));
                    cryRptProv.SetParameterValue("Diag_Charges", Convert.ToDecimal(txtRadiologyChargesManual.Text));
                    #endregion


                    //cryRpt.RecordSelectionFormula = "PatientIPD.PatientIPDID="+Public_PatientIPDPId;
                    IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    obj.crystalReportViewer1.ReportSource = cryRptProv;
                    obj.Refresh();
                    obj.Show();

                    //Printing directly.
                    //cryRpt.PrintToPrinter(1, false, 1, 2);
                    #endregion
                }
                else
                    MessageBox.Show("Select date greater than Admission Date!!!");
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefreshForProvisionalBill_Click(object sender, EventArgs e)
        {
            For_DischargeDate(dtpDischargeDate.Value);
        }

      
        private void btnPrintFinalLabDetails_Click(object sender, EventArgs e)
        {
            try
            {
                 //print if test found wrt IPDID
                objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
                objDOPatientIPDTests_Procedures.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPDTests_Procedures.MasterHead = 1;//for lab tests only
                objDOPatientIPDTests_Procedures.Flag=13;
                if (objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures).Tables[0].Rows.Count > 0)
                {
                    #region code for printing receipt...

                    //2 for Login to server
                    IPD.IPDReports.rptFinalIPDLabDetails cryRptLabDetails = new IPD.IPDReports.rptFinalIPDLabDetails();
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

                    CrTables = cryRptLabDetails.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }


                    //report condition & parameters

                    #region//find Total Amount for lab test
                    //For IPDLabBillingInfo Table
                    objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                    objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                    objDOIPDLabBillingInfo.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDLabBillingInfo.Date = dtpDischargeDate.Value; ;
                    objDOIPDLabBillingInfo.Flag = 8;
                    DataTable dtLABAMOUNT = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                    decimal ccnt = 0;
                    if (dtLABAMOUNT.Rows[0]["Amount"].ToString() == "" || dtLABAMOUNT.Rows[0]["Amount"] == null || dtLABAMOUNT.Rows[0]["Amount"] == DBNull.Value)
                    //if (dtLABAMOUNT.Rows.Count != 0)
                    {
                        ccnt = 0;
                        //cryRpt.SetParameterValue("Total_Amount", dtLABAMOUNT.Rows[0]["Amount"].ToString());
                    }
                    else
                    {
                        ccnt = Convert.ToDecimal(dtLABAMOUNT.Rows[0]["Amount"]);
                        //cryRpt.SetParameterValue("Total_Amount", "0");
                    }
                    cryRptLabDetails.SetParameterValue("Total_Amount", ccnt);
                    #endregion
                    int n_InNumber = Convert.ToInt32(ccnt); //Convert.ToInt32(Convert.ToDecimal(dtLABAMOUNT.Rows[0]["Amount"].ToString()).ToString("0"));
                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptLabDetails.SetParameterValue("AmountInWord", N_InWord);


                    cryRptLabDetails.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
                    cryRptLabDetails.SetParameterValue("Date", dtpDischargeDate.Value);

                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);

                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;//PatientID
                    objDOPatientIntro.Flag = 12;
                    DataTable dtPatientName = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    cryRptLabDetails.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());

                    IPD.IPDReports.ReportViewerForm objAllLab = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    objAllLab.crystalReportViewer1.ReportSource = cryRptLabDetails;
                    objAllLab.Refresh();
                    objAllLab.Show();

                    //Printing directly.
                    //cryRpt.PrintToPrinter(1, false, 1, 2);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    
      

        private void txtBalanceAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtBalanceAmount.Text == "0.00" && txtLabBalanceAmount.Text == "0.00")
            {
                btnPrintFinalBill.Enabled = true;
            }
            else
            {
                btnPrintFinalBill.Enabled = false;
            }
        }

        private void btnSaveRoomDiscount_Click(object sender, EventArgs e)
        {
            //////txtDiscountRoomCharges_Leave(sender, e);
            ////if (txtDiscountRoomCharges.Text == "")
            ////    txtDiscountRoomCharges.Text = "0.00";
            ////else
            ////{
            ////    txtTotalAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtDiscountRoomCharges.Text)).ToString();
            ////    txtBalanceAmount.Text = (Convert.ToDecimal(txtTotalAmount.Text) - Total_Paid_Amount).ToString("0.00");
            ////}
            
            Room_Discount = Convert.ToDecimal(txtDiscountRoomCharges.Text);

            //this is old if line
            //if((Room_Discount <= (RoomCharges+ProfessionalCharges)) && (Total_Amount >= (Convert.ToDecimal(txtPaidAmount.Text) + Convert.ToDecimal(txtDiscountRoomCharges.Text) + Convert.ToDecimal(txtDiscountProfessionalCharges.Text))))
            
            //this is new if line
            if (Room_Discount <= (RoomCharges + ProfessionalCharges + RegistrationCharges + HospProceduresAndVisitsCharges + SurgicalProceduresCharges + DrugsAndDisposablesCharges))
            {
                Authority_ID = Convert.ToInt32(cmbAuthority.SelectedValue);
                updateIPDBillingInfo();

                //this is old line
                //btnRefreshForProvisionalBill_Click(sender, e);

                //this is new line
                txtTotalDiscountAmount.Text=Room_Discount.ToString("0.00");
                txtTotalDiscountAmountManual.Text = Room_Discount.ToString("0.00");
                txtBalanceAmount.Text=(Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtPaidAmount.Text) - Convert.ToDecimal(txtTotalDiscountAmount.Text)).ToString("0.00");
                CalculateManualBill();
            }
            else 
            {
                MessageBox.Show("Enter Less Amount.");
                txtDiscountRoomCharges.Focus();
            }
        }
        public  void Update_IPDPatient_RoomSegment()
        {

            objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
            objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
            objDOIPDPatient_RoomSegment.IPDId = Public_PatientIPDPId.ToString();
            objDOIPDPatient_RoomSegment.Flag = 9;
            DataTable dtIPDPatient_WardType = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];

            objDOIPDPatient_RoomSegment.ID = Convert.ToInt32(dtIPDPatient_WardType.Rows[0]["ID"]);
            objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(dtIPDPatient_WardType.Rows[0]["RoomSegmentId"]);
            objDOIPDPatient_RoomSegment.RoomNo = Convert.ToInt32(dtIPDPatient_WardType.Rows[0]["RoomNo"]);
            objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(dtIPDPatient_WardType.Rows[0]["BedNo"]);
            objDOIPDPatient_RoomSegment.IPDId = Convert.ToString(dtIPDPatient_WardType.Rows[0]["IPDId"]);
            objDOIPDPatient_RoomSegment.FromDate = Convert.ToDateTime(dtIPDPatient_WardType.Rows[0]["FromDate"]);
            objDOIPDPatient_RoomSegment.ToDate = dtpDischargeDate.Value;//only this field should be update
            objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToInt32(dtIPDPatient_WardType.Rows[0]["AppliedRoomCharges"]);
            objDOIPDPatient_RoomSegment.Flag = 2;
            objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment);
        }
        private void btnPrintFinalBill_Click(object sender, EventArgs e)
        {
            try
            {       


                //if recept no is not found then show message that "Create Discharge Summary"
                #region For Receipt_No
                objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
                objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
                objDOPatientIPD_Discharge.Flag = 5;
                DataTable dtrecptNo = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];
                if (dtrecptNo.Rows.Count > 0)
                {
                    #region UPdate PatientIPD discharge date
                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD111 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                    objDOPatientIPD.PatientId = Convert.ToInt32(dtPatientIPD111.Rows[0]["PatientId"]);
                    objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatientIPD111.Rows[0]["AdmissionDate"]);
                    objDOPatientIPD.DischargeDate = dtpDischargeDate.Value;//----------------------------------------//only this field is updated
                    objDOPatientIPD.RelativeFName = dtPatientIPD111.Rows[0]["RelativeFName"].ToString();
                    objDOPatientIPD.RelativeMName = dtPatientIPD111.Rows[0]["RelativeMName"].ToString();
                    objDOPatientIPD.RelativeLName = dtPatientIPD111.Rows[0]["RelativeLName"].ToString();
                    objDOPatientIPD.RelativeTeleNo = dtPatientIPD111.Rows[0]["RelativeTeleNo"].ToString();
                    objDOPatientIPD.Relation = dtPatientIPD111.Rows[0]["Relation"].ToString();
                    objDOPatientIPD.AdmissionType = Convert.ToInt32(dtPatientIPD111.Rows[0]["AdmissionType"]);
                    objDOPatientIPD.RoomSegmentID = Convert.ToInt32(dtPatientIPD111.Rows[0]["RoomSegmentID"]);
                    objDOPatientIPD.BedNo = Convert.ToInt32(dtPatientIPD111.Rows[0]["BedNo"]);
                    objDOPatientIPD.ConsultantID = Convert.ToInt32(dtPatientIPD111.Rows[0]["ConsultantID"]);
                    objDOPatientIPD.IsCheck = 0;
                    objDOPatientIPD.FollowUpDate = Convert.ToDateTime(dtPatientIPD111.Rows[0]["FollowUpDate"]);
                    objDOPatientIPD.PatientIPDIDWithSr = Convert.ToString(dtPatientIPD111.Rows[0]["PatientIPDIDWithSr"]);
                    objDOPatientIPD.Flag = 2;
                    objDALPatientIPD.Load(objDOPatientIPD);
                    #endregion
                    #region create IPDDischarge PDF

                    frmFillIPDDischarge o = new frmFillIPDDischarge(Public_PatientIPDPId);

                    o.btnPrintDischargeSummary_Click(sender, e);
                    #endregion
                    btnPrintFinalLabDetails_Click(sender, e);
                    #region//update Table IPDPatient_RoomSegment related discharge date:-
                    Update_IPDPatient_RoomSegment();

                    #endregion


                    //reloading all values... & make flag_print_final_bill is "1"
                    flag_print_final_bill = 1;

                    //For_DischargeDate(dtpDischargeDate.Value);
                    
                    
                    #region code for printing receipt...
                    //2 for Login to server
                    IPD.IPDReports.rptManualBill cryRptFinal = new SpecalistHospitalSystem.IPD.IPDReports.rptManualBill();
                    TableLogOnInfos crtableLogoninfosFinal = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfoFinal = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfoFinal = new ConnectionInfo();
                    Tables CrTablesFinal;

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
                    crConnectionInfoFinal.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                    crConnectionInfoFinal.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                    crConnectionInfoFinal.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                    crConnectionInfoFinal.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();
                    //crConnectionInfoFinal.Password = "111";
                    CrTablesFinal = cryRptFinal.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesFinal)
                    {
                        crtableLogoninfoFinal = CrTable.LogOnInfo;
                        crtableLogoninfoFinal.ConnectionInfo = crConnectionInfoFinal;
                        CrTable.ApplyLogOnInfo(crtableLogoninfoFinal);
                    }
                    cryRptFinal.SetParameterValue("Receipt_No", Convert.ToInt32(dtrecptNo.Rows[0]["ID"]));
                    cryRptFinal.SetParameterValue("Suppress_IPD_Receipt", Suppress_IPD_Receipt);
                    cryRptFinal.SetParameterValue("Basic_DrugsAndDisposablesCharges", Basic_DrugsAndDisposablesCharges);
                    cryRptFinal.SetParameterValue("DrugsDisposableChargesPerDay", Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["DrugsDisposableChargesPerDay"]));
                    #endregion

                    #region update IPDBillingInfo with all charges.
                    objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                    objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                    objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDBillingInfo.Flag = 6;
                    DataTable dtFiinal = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

                    //assign new values here
                    objDOIPDBillingInfo.ID = Convert.ToInt32(dtFiinal.Rows[0]["ID"]);
                    objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDBillingInfo.RegistrationCharges = Convert.ToDecimal(txtRegistrationChargesManual.Text);//RegistrationCharges;
                    objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(txtRoomChargesManual.Text);//RoomCharges;
                    objDOIPDBillingInfo.ProfessionalCharges = Convert.ToDecimal(txtProfessionalChargesManual.Text);//ProfessionalCharges;
                    objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(txtHospitalProceduresChargesManual.Text);//HospProceduresAndVisitsCharges;
                    objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(txtSurgicalProceduresChargeManual.Text);//SurgicalProceduresCharges;
                    objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(txtRadiologyChargesManual.Text);//ECGAndRadiologyTestsCharges;
                    objDOIPDBillingInfo.AdministrationCharges = Convert.ToDecimal(txtAdministrationChargesManual.Text);//AdministrationCharges;
                    objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(txtDrugsAndDisposablesChargesManual.Text);//DrugsAndDisposablesCharges;

                    objDOIPDBillingInfo.LabTestCharges = LabTestCharges;
                    objDOIPDBillingInfo.RoomDiscount = Convert.ToDecimal(txtDiscountRoomCharges.Text);
                    objDOIPDBillingInfo.ProfessionalDiscount = Convert.ToDecimal(txtDiscountProfessionalCharges.Text);
                    objDOIPDBillingInfo.AuthorityID = Convert.ToInt32(cmbAuthority.SelectedValue);
                    objDOIPDBillingInfo.Emergency_Charges = Emergency_Charges;
                    objDOIPDBillingInfo.Flag = 2;
                    objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
                    //-----------------
                    #endregion

                    #region //report condition & parameters

                    
                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtTotalAmountManual.Text));
                    //int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtTotalAmount.Text));


                        //Convert.ToInt32(Convert.ToDecimal(txtTotalAmount.Text).ToString("0.00"));
                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptFinal.SetParameterValue("AmountInWord", N_InWord);

                    //For IPD Receipt...
                    int n_InNumber1 = Convert.ToInt32(Convert.ToDecimal(txtTotalAmountManual.Text)-Convert.ToDecimal(txtTotalDiscountAmount.Text));
                    //int n_InNumber1 = Convert.ToInt32(Convert.ToDecimal(txtTotalAmount.Text)-Convert.ToDecimal(txtTotalDiscountAmount.Text));


                    DigitToFigure ob1 = new DigitToFigure(n_InNumber1);
                    string N_InWord1 = ob1.ToString();
                    cryRptFinal.SetParameterValue("AmountInWordForIPDReceipt", N_InWord1);                                        
                    cryRptFinal.SetParameterValue("AmountForIPDReceipt", n_InNumber1);

                    cryRptFinal.SetParameterValue("Total_Amount", txtTotalAmountManual.Text);
                    //cryRptFinal.SetParameterValue("Total_Amount", txtTotalAmount.Text);


                    cryRptFinal.SetParameterValue("PatientIPDID", Public_PatientIPDPId);
                    cryRptFinal.SetParameterValue("cnt_For_RoomCharges", cnt_For_RoomCharges);
                    cryRptFinal.SetParameterValue("cnt_For_ProfessionalCharges", cnt_For_ProfessionalCharges);

                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPDForPatientID = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    //DataTable dtPatientIPD1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    int PatientId = Convert.ToInt32(dtPatientIPDForPatientID.Rows[0]["PatientId"]);

                    objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                    objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                    objDOPatientIntro.PatientId = PatientId;//PatientID
                    objDOPatientIntro.Flag = 12;
                    DataTable dtPatientName = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                    cryRptFinal.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                    cryRptFinal.SetParameterValue("Discharge_Date_From_Design", DischargeDate_From_Design);

                    //cryRptFinal.SetParameterValue("Total_Charges_For_Administation_Charges", Total_Charges_For_Administation_Charges);
                    cryRptFinal.SetParameterValue("Total_Charges_For_Administation_Charges",  Convert.ToDecimal(txtAdministrationChargesManual.Text));

                    #region Pending IPD Amount...
                        //cryRptFinal.SetParameterValue("PendingIPDAmount", Convert.ToDecimal(txtBalanceAmount.Text));   
                        cryRptFinal.SetParameterValue("PendingIPDAmount", Convert.ToDecimal(txtBalanceAmountManual.Text));                         
                    #endregion Pending IPD Amount
                    

                    #region selecting top payment mode
                    objDOIPDInstallment = new DOSpecalistHospitalSystem.DOIPDInstallment();
                    objDALIPDInstallment = new DALSpecalistHospitalSystem.DALIPDInstallment();
                    objDOIPDInstallment.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDInstallment.Flag = 7;
                    DataTable dtpayment_mode = objDALIPDInstallment.Load(objDOIPDInstallment).Tables[0];
                    if (dtpayment_mode.Rows.Count > 0)
                        cryRptFinal.SetParameterValue("Payment_Mode", dtpayment_mode.Rows[0]["PaymentMode"].ToString());
                    else
                    {
                        //design...
                        cryRptFinal.SetParameterValue("Payment_Mode", "Cash");
                    }
                    #endregion

                    IPD.IPDReports.ReportViewerForm objFinal = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    objFinal.crystalReportViewer1.ReportSource = cryRptFinal;
                    objFinal.Refresh();
                    objFinal.Show();
                    #region export
                    #region old
                    //if (!System.IO.Directory.Exists("D:\\SSH_OLD_BILLS"))
                    //{
                    //    System.IO.Directory.CreateDirectory("D:\\SSH_OLD_BILLS");
                    //}
                    //if (!System.IO.Directory.Exists("D:\\SSH_OLD_BILLS\\OLD_IPD_BILLS"))
                    //{
                    //    System.IO.Directory.CreateDirectory("D:\\SSH_OLD_BILLS\\OLD_IPD_BILLS");
                    //}
                    //string path = "D:\\SSH_OLD_BILLS\\OLD_IPD_BILLS\\SSH_" + Public_PatientIPDPId + ".pdf";
                    #endregion

                    #region new
                    //if (!System.IO.Directory.Exists(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS"))
                    //{
                    //    System.IO.Directory.CreateDirectory(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS");
                    //}
                    //if (!System.IO.Directory.Exists(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_IPD_BILLS"))
                    //{
                    //    System.IO.Directory.CreateDirectory(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_IPD_BILLS");
                    //}
                    //string path = @"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_IPD_BILLS\SSH_" + Public_PatientIPDPId + ".pdf";
                    #endregion

                    #region new before installation
                    //string path = @"" + Properties.Settings.Default.OldBillsPath;//COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                    string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();
                    
                        if (!System.IO.Directory.Exists(@path))
                        {
                            //step 1 : create on D
                            //step 2 : share it

                            System.IO.Directory.CreateDirectory(@path);
                        }
                   

                    if (!System.IO.Directory.Exists(@path+@"\OLD_IPD_BILLS"))
                    {
                        System.IO.Directory.CreateDirectory( @path + @"\OLD_IPD_BILLS");
                    }
                    string filepath = path + @"\OLD_IPD_BILLS\SSH_" + Public_PatientIPDPId + ".pdf";
                    #endregion
                    if (System.IO.File.Exists(filepath))
                    {
                        System.IO.File.Delete(filepath);
                    }
                    //System.IO.File.Create(path);
                    cryRptFinal.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                    
                    #endregion
                    #endregion                

                    #region write code for removing patient from IPD list...
                    //i.e. update PatientIPD IsCheck field [make it as "True" or "1"]

                    objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                    objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                    objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatientIPD1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                    objDOPatientIPD.PatientId = Convert.ToInt32(dtPatientIPD1.Rows[0]["PatientId"]);
                    objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatientIPD1.Rows[0]["AdmissionDate"]);
                    objDOPatientIPD.DischargeDate = Convert.ToDateTime(dtPatientIPD1.Rows[0]["DischargeDate"]);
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
                    objDOPatientIPD.IsCheck = 1;
                    objDOPatientIPD.Flag = 2;
                    objDALPatientIPD.Load(objDOPatientIPD);
                    #endregion

                   
                    #region make bed as available
                    objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                    objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                    objDOMaster_Bed.BedNo = Convert.ToInt32(dt.Rows[0]["BedNo"]);
                    objDOMaster_Bed.Flag = 9;
                    DataTable dtmasterbed = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];

                    //update here  
                    //here "for loop" is because of same bed is used as multiple ward 
                    for (int item = 0; item < dtmasterbed.Rows.Count; item++)
                    {
                        objDOMaster_Bed.ID = Convert.ToInt32(dtmasterbed.Rows[item]["ID"]);
                        objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dtmasterbed.Rows[item]["RoomSegmentID"]);
                        objDOMaster_Bed.BedNo = Convert.ToInt32(dtmasterbed.Rows[item]["BedNo"]);
                        objDOMaster_Bed.IsVacant = 0;
                        objDOMaster_Bed.Flag = 2;
                        objDALMaster_Bed.Load(objDOMaster_Bed);
                    }
                    #endregion

                 
                    this.Close();
                }
                else
                    MessageBox.Show("Create Discharge Summary First.");
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
     
        private void btnPendingIPDAmount_Click(object sender, EventArgs e)
        {


            objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
            objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
            objDOPendingIPDAmount.Flag = 6;
            objDOPendingIPDAmount.IPDID = Public_PatientIPDPId;
            DataTable dtPending = objDALPendingIPDAmount.Load(objDOPendingIPDAmount).Tables[0];

            Suppress_IPD_Receipt = true;
            frmFillIPDDischarge o = new frmFillIPDDischarge(Public_PatientIPDPId);
            o.Show();

            objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
            objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
            objDOPendingIPDAmount.ID = objDALPendingIPDAmount.GetMaxCount();
            objDOPendingIPDAmount.IPDID = Public_PatientIPDPId;
            objDOPendingIPDAmount.Date = dtpIPDAdvace.Value;
            objDOPendingIPDAmount.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text);
            objDOPendingIPDAmount.BalanceAmount = Convert.ToDecimal(txtBalanceAmount.Text);
            txtBalanceAmount.Text = "0.00";
            fun_lab_calculation();
            objDOPendingIPDAmount.LabTotalAmount = totalamt;
            objDOPendingIPDAmount.LabBalanceAmount = totalamt - paidamt;
            objDOPendingIPDAmount.ReceivedBy = Properties.Settings.Default.LoginEmpID;
            txtLabBalanceAmount.Text = "0.00";


            if (txtBalanceAmount.Text == "0.00" && txtLabBalanceAmount.Text == "0.00")
            {
                btnPrintFinalBill.Enabled = true;
            }
            if (dtPending.Rows.Count == 0)
            {
                objDOPendingIPDAmount.Flag = 1;
                objDALPendingIPDAmount.Load(objDOPendingIPDAmount);

                MessageBox.Show("Pending IPD Amount Saved !!!");
            }
            else
            {
                objDOPendingIPDAmount.Flag = 2;
                objDALPendingIPDAmount.Load(objDOPendingIPDAmount);
                MessageBox.Show("Pending IPD Amount Updated !!!");
            }































            //try
            //{
            //    Suppress_IPD_Receipt = true;
            //    frmFillIPDDischarge o = new frmFillIPDDischarge(Public_PatientIPDPId);
            //    o.Show();

            //    objDOPendingIPDAmount = new DOSpecalistHospitalSystem.DOPendingIPDAmount();
            //    objDALPendingIPDAmount = new DALSpecalistHospitalSystem.DALPendingIPDAmount();
            //    objDOPendingIPDAmount.ID=objDALPendingIPDAmount.GetMaxCount();
            //    objDOPendingIPDAmount.IPDID = Public_PatientIPDPId;
            //    objDOPendingIPDAmount.Date = dtpIPDAdvance.Value;
            //    objDOPendingIPDAmount.TotalAmount=Convert.ToDecimal(txtTotalAmount.Text);
            //    objDOPendingIPDAmount.BalanceAmount = Convert.ToDecimal(txtBalanceAmount.Text);
            //    txtBalanceAmount.Text = "0.00";
            //    fun_lab_calculation();
            //    objDOPendingIPDAmount.LabTotalAmount = totalamt;
            //    objDOPendingIPDAmount.LabBalanceAmount = totalamt - paidamt;
            //    objDOPendingIPDAmount.Flag = 1;
            //    objDALPendingIPDAmount.Load(objDOPendingIPDAmount);
            //    txtLabBalanceAmount.Text = "0.00";
            //    MessageBox.Show("Pending IPD Amount Saved!!!");

            //    if (txtBalanceAmount.Text == "0.00" && txtLabBalanceAmount.Text == "0.00")
            //    {
            //        btnPrintFinalBill.Enabled = true;
            //    }
               
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        private void fun_lab_calculation()
        {
            try
            {
                 #region for lab part
                #region Total Lab AMT
             

                objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();                
                objDOPatientIPDTests_Procedures.PatientIPDID = Public_PatientIPDPId;                           
                objDOPatientIPDTests_Procedures.Flag = 9;
                DataTable dtTotalLabAMT= objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures).Tables[0];
                if (dtTotalLabAMT.Rows[0]["TotalAmount"].ToString() =="")
                     totalamt = 0;                  
                else
                    totalamt = Convert.ToDecimal(dtTotalLabAMT.Rows[0]["TotalAmount"].ToString());
                #endregion

                objDOIPDLabInstallment = new DOSpecalistHospitalSystem.DOIPDLabInstallment();
                objDALIPDLabInstallment = new DALSpecalistHospitalSystem.DALIPDLabInstallment();
                objDOIPDLabInstallment.PatientIPDID = Public_PatientIPDPId;
                objDOIPDLabInstallment.Flag=7;
                DataTable dtIPDLabPaid = objDALIPDLabInstallment.Load(objDOIPDLabInstallment).Tables[0];
                if (dtIPDLabPaid.Rows.Count > 0)
                    paidamt = Convert.ToDecimal(dtIPDLabPaid.Rows[0]["TotalPaidAmount"]);
                else
                    paidamt = 0;

              
                #endregion
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpDischargeDate_ValueChanged(object sender, EventArgs e)
        {
            For_DischargeDate(dtpDischargeDate.Value);
            
            
            //Calculate Manual Bill
            CalculateManualBill();
        }

        private void btnSaveLabAdvance_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLabModeOfPayment.Text != "")
                {
                    #region //insert IPDLabInstallment
                        objDOIPDLabInstallment = new DOSpecalistHospitalSystem.DOIPDLabInstallment();
                        objDALIPDLabInstallment = new DALSpecalistHospitalSystem.DALIPDLabInstallment();
                        int RctNo = Convert.ToInt32(objDALIPDLabInstallment.GetMaxCount());
                        objDOIPDLabInstallment.ID = RctNo;
                        objDOIPDLabInstallment.PatientIPDID = Public_PatientIPDPId;
                        objDOIPDLabInstallment.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text);
                        objDOIPDLabInstallment.PaidAmount = Convert.ToDecimal(txtLabAdvanceAmount.Text);
                        objDOIPDLabInstallment.Date = dtpLabAdvance.Value;
                        objDOIPDLabInstallment.PaymentMode = cmbLabModeOfPayment.Text;
                        objDOIPDLabInstallment.Remark = txtLabRemark.Text;
                        objDOIPDLabInstallment.ReceivedBy = Properties.Settings.Default.LoginEmpID;
                        objDOIPDLabInstallment.Flag = 1;
                        objDALIPDLabInstallment.Load(objDOIPDLabInstallment);
                    #endregion

                    #region//update textboxes
                    objDOIPDLabInstallment = new DOSpecalistHospitalSystem.DOIPDLabInstallment();
                    objDALIPDLabInstallment = new DALSpecalistHospitalSystem.DALIPDLabInstallment();
                    objDOIPDLabInstallment.PatientIPDID = Public_PatientIPDPId;
                    objDOIPDLabInstallment.Flag = 7;
                    DataTable dtIPDLabPaid = objDALIPDLabInstallment.Load(objDOIPDLabInstallment).Tables[0];
                    if (dtIPDLabPaid.Rows.Count > 0)
                        paidamt = Convert.ToDecimal(dtIPDLabPaid.Rows[0]["TotalPaidAmount"]);
                    else
                        paidamt = 0;
                    txtLabPaidAmount.Text = paidamt.ToString();
                    txtLabBalanceAmount.Text = Convert.ToString(totalamt - paidamt);
                    #endregion

                    #region //write code for printing receipt...

                    //2 for Login to server
                    IPD.IPDReports.rptIPDLabPaymentReceipt cryRptLabAdvance = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDLabPaymentReceipt();
                    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                    Tables CrTablesLabAdvance;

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

                    CrTablesLabAdvance = cryRptLabAdvance.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesLabAdvance)
                    {
                        crtableLogoninfo = CrTable.LogOnInfo;
                        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                    }

                    cryRptLabAdvance.SetParameterValue("ReceiptNo", RctNo);                 
                    cryRptLabAdvance.SetParameterValue("PatientIPDID", Public_PatientIPDPId);

                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtLabAdvanceAmount.Text));
                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptLabAdvance.SetParameterValue("AmountInWord", N_InWord);
                    cryRptLabAdvance.SetParameterValue("Amount_Received", n_InNumber);
                    cryRptLabAdvance.SetParameterValue("Total_Amount", txtLabTotalAmount.Text);
                    cryRptLabAdvance.SetParameterValue("Total_Paid", txtLabPaidAmount.Text);
                    cryRptLabAdvance.SetParameterValue("PatientName", dataGridView1.CurrentRow.Cells["PatientName"].Value.ToString());
                    cryRptLabAdvance.SetParameterValue("PaymentType",cmbLabModeOfPayment.Text);
                    cryRptLabAdvance.SetParameterValue("Date", dtpLabAdvance.Value);
                    IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                    obj.crystalReportViewer1.ReportSource = cryRptLabAdvance;
                    obj.Refresh();
                    obj.Show();

                    #endregion
                

                    txtLabAdvanceAmount.Text="0.00";
                    cmbLabModeOfPayment.Text = "";
                    txtLabRemark.Text="0.00";
                }
                else
                {
                    MessageBox.Show("Select Payment Mode.");
                    cmbLabModeOfPayment.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtLabBalanceAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtBalanceAmount.Text == "0.00" && txtLabBalanceAmount.Text == "0.00")
            {
                btnPrintFinalBill.Enabled = true;
            }
        }

     
        private void txtEmergency_Charges_Manual_Leave(object sender, EventArgs e)
        {
            if (txtEmergency_Charges_Manual.Text == "")
                txtEmergency_Charges_Manual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtRegistrationChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtRegistrationChargesManual.Text == "")
                txtRegistrationChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtRoomChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtRoomChargesManual.Text == "")
                txtRoomChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtProfessionalChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtProfessionalChargesManual.Text == "")
                txtProfessionalChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtHospitalProceduresChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtHospitalProceduresChargesManual.Text == "")
                txtHospitalProceduresChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtSurgicalProceduresChargeManual_Leave(object sender, EventArgs e)
        {
            if (txtSurgicalProceduresChargeManual.Text == "")
                txtSurgicalProceduresChargeManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtRadiologyChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtRadiologyChargesManual.Text == "")
                txtRadiologyChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtAdministrationChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtAdministrationChargesManual.Text == "")
                txtAdministrationChargesManual.Text = "0.00";

            CalculateManualBill();
        }

        private void txtDrugsAndDisposablesChargesManual_Leave(object sender, EventArgs e)
        {
            if (txtDrugsAndDisposablesChargesManual.Text == "")
                txtDrugsAndDisposablesChargesManual.Text = "0.00";
            CalculateManualBill();
        }

        private void frmFillManualIPDBill_Load(object sender, EventArgs e)
        {
            cmbIPDModeOfPayment.SelectedIndex = 0;
            cmbTitleAdvancePayment.SelectedIndex = 0;
           
        }

        private void btnRoadBalacnceZero_Click(object sender, EventArgs e)
        {
            if (txtBalanceAmountManual.Text == "0.00")
                btnPrintFinalBill.Enabled = true;
        }
    }

    
}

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
    public partial class frmUpdateAllTests : Form
    {
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        
        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOMaster_IPD_Tests_Procedures objDOMaster_IPD_Tests_Procedures;
        DALSpecalistHospitalSystem.DALMaster_IPD_Tests_Procedures objDALMaster_IPD_Tests_Procedures;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOIPDLabBillingInfo objDOIPDLabBillingInfo;
        DALSpecalistHospitalSystem.DALIPDLabBillingInfo objDALIPDLabBillingInfo;

        DOSpecalistHospitalSystem.DOPatient_Surgical_Details objDOPatient_Surgical_Details;
        DALSpecalistHospitalSystem.DALPatient_Surgical_Details objDALPatient_Surgical_Details;

        DOSpecalistHospitalSystem.DOIPD_VisitingConsultant objDOIPD_VisitingConsultant;
        DALSpecalistHospitalSystem.DALIPD_VisitingConsultant objDALIPD_VisitingConsultant;


        public int IPDPId_Public;
        public decimal Final_Amount;
        public bool Isloaded;

        public frmUpdateAllTests(int IPDID)
        {
            try
            {
                InitializeComponent();

                IPDPId_Public = IPDID;
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = IPDPId_Public;
                objDOPatientIPD.Flag = 8;
                DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;

                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;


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
    
        private void cmbTypeOfTest_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Isloaded)
            {
              

            }

        }

        private void frmUpdateAllTests_Load(object sender, EventArgs e)
        {
           
            objDOMaster_IPD_Tests_Procedures = new DOSpecalistHospitalSystem.DOMaster_IPD_Tests_Procedures();
            objDALMaster_IPD_Tests_Procedures = new DALSpecalistHospitalSystem.DALMaster_IPD_Tests_Procedures();
            objDOMaster_IPD_Tests_Procedures.Flag = 5;

            DataTable dtTestDetails = objDALMaster_IPD_Tests_Procedures.Load(objDOMaster_IPD_Tests_Procedures).Tables[0];

            dtTestDetails.Rows[4]["Name"] = "HospitalDrugs";
            cmbTypeOfTest.DataSource = dtTestDetails;
            cmbTypeOfTest.DisplayMember = "Name";
            cmbTypeOfTest.ValueMember = "ID";
            

            DataRow drr;
            drr = dtTestDetails.NewRow();
            drr["ID"] = "0";
            drr["Name"] = "$---All---$";
            dtTestDetails.Rows.Add(drr);
            dtTestDetails.DefaultView.Sort = "Name asc";



            Isloaded = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dgvTestDetails.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(dgvTestDetails["IsCheck", i].Value) == false)
                    {
                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(dgvTestDetails["ID", i].Value);
                        objDOPatientIPDTests_Procedures.Flag = 3;
                        objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);

                        if (Convert.ToInt32(cmbTypeOfTest.SelectedValue) == 3)//for Surgical
                        {
                            objDOPatient_Surgical_Details = new DOSpecalistHospitalSystem.DOPatient_Surgical_Details();
                            objDALPatient_Surgical_Details = new DALSpecalistHospitalSystem.DALPatient_Surgical_Details();

                            objDOPatient_Surgical_Details.IPDID = IPDPId_Public;
                            objDOPatient_Surgical_Details.TestProcID = Convert.ToInt32(dgvTestDetails["ID", i].Value);
                            objDOPatient_Surgical_Details.Flag=6;
                            objDALPatient_Surgical_Details.Load(objDOPatient_Surgical_Details);

                            
                        }
                        if (Convert.ToInt32(cmbTypeOfTest.SelectedValue) == 2)//for Visiting Consultant
                        {
                            objDOIPD_VisitingConsultant = new DOSpecalistHospitalSystem.DOIPD_VisitingConsultant();
                            objDALIPD_VisitingConsultant = new DALSpecalistHospitalSystem.DALIPD_VisitingConsultant();
                            objDOIPD_VisitingConsultant.PatientIPDTests_ProceduresID = Convert.ToInt32(dgvTestDetails["ID", i].Value);
                            //objDOIPD_VisitingConsultant.IPDId = IPDPId_Public;
                            objDOIPD_VisitingConsultant.Flag = 6;
                            objDALIPD_VisitingConsultant.Load(objDOIPD_VisitingConsultant);
                        }
                    }
                    else
                    {
                        Final_Amount = Final_Amount + Convert.ToDecimal(dgvTestDetails["Charges", i].Value) + Convert.ToDecimal(dgvTestDetails["OtherCharges", i].Value);
                    }
                }

                   #region For IPDLabBillingInfo Table 
                //reduce uncheck lab test amount from lab total
                if (Convert.ToInt32(cmbTypeOfTest.SelectedValue) == 1)//for lab test
                {
                    for (int i = 0; i < dgvTestDetails.Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(dgvTestDetails["IsCheck", i].Value) == false)
                        {
                            //Find old record to update total
                            objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                            objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                            objDOIPDLabBillingInfo.PatientIPDID = IPDPId_Public;
                            objDOIPDLabBillingInfo.ID = Convert.ToInt32(dgvTestDetails["Receipt_Number", i].Value);
                            objDOIPDLabBillingInfo.Flag = 20;
                            DataTable dt_Old_Total = objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];

                            //now reduce amount
                            objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                            objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                            objDOIPDLabBillingInfo.ID = Convert.ToInt32(dt_Old_Total.Rows[0]["ID"]);
                            objDOIPDLabBillingInfo.PatientIPDID = Convert.ToInt32(dt_Old_Total.Rows[0]["PatientIPDID"]);
                            objDOIPDLabBillingInfo.Amount = Convert.ToDecimal(dt_Old_Total.Rows[0]["Amount"]) - Convert.ToDecimal(dgvTestDetails["Charges", i].Value);
                            objDOIPDLabBillingInfo.Date = Convert.ToDateTime(dt_Old_Total.Rows[0]["Date"]);
                            objDOIPDLabBillingInfo.Receipt_Status = Convert.ToString(dt_Old_Total.Rows[0]["Receipt_Status"]);
                            objDOIPDLabBillingInfo.Remark2 = Convert.ToString(dt_Old_Total.Rows[0]["Remark2"]);
                            objDOIPDLabBillingInfo.PaymentMode = Convert.ToString(dt_Old_Total.Rows[0]["PaymentMode"]);
                            objDOIPDLabBillingInfo.Flag = 2;
                            objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo);
                        }
                    }
                }
            #endregion

                   #region For IPDBillingInfo table
                    //find old record
                    objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                    objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                    objDOIPDBillingInfo.PatientIPDID = IPDPId_Public;
                    objDOIPDBillingInfo.Flag = 6;
                    DataTable dtIPDBillingInfo = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];


                    objDOIPDBillingInfo.ID = Convert.ToInt32(dtIPDBillingInfo.Rows[0]["ID"]);
                    objDOIPDBillingInfo.PatientIPDID = IPDPId_Public;
              
                    switch(cmbTypeOfTest.SelectedText)
                    {
                        case "LabTest":
                            objDOIPDBillingInfo.LabTestCharges =  Final_Amount;

                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]);
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) ;
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]);
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]);
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]);
                        break;
                    
                        case"HospProceduresAndVisits":
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Final_Amount;

                            objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]);
                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);                        
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) ;
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]);
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]);
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]);
                        break;
                    
                        case"SurgicalProcedures":
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Final_Amount;

                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);
                            objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]);
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]);                        
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]);
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]);
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]);
                        break;
                    
                        case"ECGAndRadiologyTests":
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Final_Amount;

                            objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]);
                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]);
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) ;                        
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]);
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]);
                        break;

                        case "HospitalDrugs":
                            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Final_Amount;

                            objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]);
                            objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]);
                            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]);
                            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) ;
                            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]);                        
                            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]);
                            break;
                    }
               
                    objDOIPDBillingInfo.Flag = 2;
                    objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
                #endregion

                MessageBox.Show("Record Updated Successfully...");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbCriteria_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Isloaded)
                {
                    //Between Date                Test Category

                    if (cmbCriteria.Text == "Between Date")
                    {
                         lblFrom.Visible = true;
                        lblTo.Visible = true;
                        dtpFromDate.Visible = true;
                        dtpToDate.Visible = true;

                        lblTypeOfTest.Visible = false;
                        cmbTypeOfTest.Visible=false;

                    }
                    else
                    {
                        lblFrom.Visible = false;
                        lblTo.Visible = false;
                        dtpFromDate.Visible = false;
                        dtpToDate.Visible = false;

                        lblTypeOfTest.Visible = true;
                        cmbTypeOfTest.Visible = true;
                    }
                }
                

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
                DataTable dtTestDetails;
               
                if (cmbCriteria.Text == "Between Date")
                {
                   
                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPId_Public;
                        //objDOPatientIPDTests_Procedures.MasterHead = Convert.ToInt32(cmbTypeOfTest.SelectedValue);
                        objDOPatientIPDTests_Procedures.Date = dtpFromDate.Value;
                        objDOPatientIPDTests_Procedures.Remark = dtpToDate.Value.ToString();
                        objDOPatientIPDTests_Procedures.Flag = 15;
                    
                }
                else
                {
                    if (cmbTypeOfTest.Text == "$---All---$")
                    {
                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPId_Public;
                        objDOPatientIPDTests_Procedures.Flag = 14;
                    }
                    else
                    {
                        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                        objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPId_Public;
                        objDOPatientIPDTests_Procedures.MasterHead = Convert.ToInt32(cmbTypeOfTest.SelectedValue);

                        switch (Convert.ToInt32(cmbTypeOfTest.SelectedValue))
                        {
                            case 1: objDOPatientIPDTests_Procedures.Flag = 8;//for lab test
                                break;
                            case 2: objDOPatientIPDTests_Procedures.Flag = 10;
                                break;
                            case 3: objDOPatientIPDTests_Procedures.Flag = 11;
                                break;
                            case 4: objDOPatientIPDTests_Procedures.Flag = 12;
                                break;
                            case 5: objDOPatientIPDTests_Procedures.Flag = 13;
                                break;
                        }
                    }
                }

                    dtTestDetails = objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures).Tables[0];
                    if (dtTestDetails.Rows.Count > 0)
                    {
                        dgvTestDetails.DataSource = dtTestDetails;
                        dgvTestDetails.Columns["MasterHead"].Visible = false;
                        dgvTestDetails.Columns["ID"].Visible = false;
                        //dgvTestDetails.Columns["Charges"].Visible = false;
                        dgvTestDetails.Columns["OtherCharges"].Visible = false;

                        if (Convert.ToInt32(cmbTypeOfTest.SelectedValue) == 1 || cmbTypeOfTest.Text == "$---All---$")//for lab test
                        {
                            dgvTestDetails.Columns["Receipt_Number"].Visible = false;
                        }

                        for (int i = 0; i < dgvTestDetails.Rows.Count; i++)
                        {
                            dgvTestDetails["IsCheck", i].Value = true;
                        }

                        dgvTestDetails.Columns["IsCheck"].ReadOnly = false;
                        dgvTestDetails.Columns["Date"].ReadOnly = true;
                        dgvTestDetails.Columns["Test/ProcedureName"].ReadOnly = true;
                        dgvTestDetails.Columns["Charges"].ReadOnly = false;
                        dgvTestDetails.Columns["OtherCharges"].ReadOnly = false;
                    }
                    else
                        dgvTestDetails.DataSource = null;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
   
    }
}

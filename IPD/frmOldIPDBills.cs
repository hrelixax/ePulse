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
    public partial class frmOldIPDBills : Form
    {

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DOPatientIPD_Discharge objDOPatientIPD_Discharge;
        DALSpecalistHospitalSystem.DALPatientIPD_Discharge objDALPatientIPD_Discharge;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment objDOIPDPatient_RoomSegment;
        DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment objDALIPDPatient_RoomSegment;

        DOSpecalistHospitalSystem.DOProfessionalCharges objDOProfessionalCharges;
        DALSpecalistHospitalSystem.DALProfessionalCharges objDALProfessionalCharges;

        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;


        public int cnt_For_RoomCharges;
        public decimal PRE_cnt_For_ProfessionalCharges;
        public decimal cnt_For_ProfessionalCharges;
        public decimal RoomCharges;
        public decimal Total_Amount;
        public decimal ProfessionalCharges;
        public int selectedby;

        public frmOldIPDBills()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = null;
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
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();


                //objDOPatientIPD.RelativeFName = txtName.Text; //Name
                //objDOPatientIPD.AdmissionDate=dtpFromDate.Value;//fromdate
                //objDOPatientIPD.DischargeDate=dtpToDate.Value;//todate
                //objDOPatientIPD.Flag=12;
                
                //DataTable dt=objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                //dt.DefaultView.Sort = "AdmissionDate desc";
                //dataGridView1.DataSource=dt;



                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    //string From_Date = dtpFromDate.Value.ToString();
                    //string To_Date = dtpToDate.Value.ToString();

                    switch (selectedby)
                    {
                        case 0: objDOPatientIPD.Flag = 23; break;
                        case 1: objDOPatientIPD.Flag = 24; break;
                        case 2: objDOPatientIPD.Flag = 25; break;
                    }

                    //if (selectedby == 0)//By Patient Name With Dates
                    //{
                     

                    //    objDOPatientIPD.Flag = 17;
                    //}
                    //else if (selectedby == 1)//By Consultant Name With Dates
                    //{
                       
                    //    objDOPatientIPD.Flag = 30;
                    //}
                    //else if (selectedby == 2)//By Ref Doc Name With Dates
                    //{
                       
                    //    objDOPatientIPD.Flag = 32;
                    //}


                    objDOPatientIPD.RelativeFName = txtName.Text; //Name
                    objDOPatientIPD.AdmissionDate = dtpFromDate.Value;//fromdate
                    objDOPatientIPD.DischargeDate = dtpToDate.Value;//todate

                    DataTable dt1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    if (dt1.Rows.Count != 0)
                    {
                        dataGridView1.DataSource = dt1;
                       
                        dataGridView1.Columns["PatientID"].Visible = false;
                    
                        dataGridView1.Columns["PatientIPDID"].Visible = false;
                        //dataGridView1.Columns["AddedOn"].Visible = false;
                        //dt1.DefaultView.Sort = "VisitDate DESC";
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


            #region OLD CODE BEFORE PDF
            /*
            #region code for printing receipt...
            
            //2 for Login to server
                        IPD.IPDReports.FINAL_BILL cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.FINAL_BILL();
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
                        #region//for Receipt_No
                            objDOPatientIPD_Discharge = new DOSpecalistHospitalSystem.DOPatientIPD_Discharge();
                            objDALPatientIPD_Discharge = new DALSpecalistHospitalSystem.DALPatientIPD_Discharge();
                            int Public_PatientIPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
                            objDOPatientIPD_Discharge.IPDID = Public_PatientIPDPId;
                            objDOPatientIPD_Discharge.Flag = 5;
                            DataTable dtrecptNo = objDALPatientIPD_Discharge.Load(objDOPatientIPD_Discharge).Tables[0];

                            cryRpt.SetParameterValue("Receipt_No", Convert.ToInt32(dtrecptNo.Rows[0]["ID"]));
                        #endregion
                  #endregion
                        //report condition & parameters

                            //FIND TotalAmount
                            objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                            objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                            objDOIPDBillingInfo.PatientIPDID = Public_PatientIPDPId;
                            objDOIPDBillingInfo.Flag = 7;
                            DataTable dtPatientIPD = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];
                            decimal TotalAmount = Convert.ToDecimal(dtPatientIPD.Rows[0]["TotalAmount"]);

                            int n_InNumber = Convert.ToInt32(TotalAmount.ToString("0"));
                            DigitToFigure ob = new DigitToFigure(n_InNumber);
                            string N_InWord = ob.ToString();
                            cryRpt.SetParameterValue("AmountInWord", N_InWord);

                            cryRpt.SetParameterValue("Total_Amount", TotalAmount.ToString());
                            cryRpt.SetParameterValue("PatientIPDID", Public_PatientIPDPId);

                            //FIND CNT MAIN
                            //----------------------------------
                objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                objDOIPDPatient_RoomSegment.IPDId = Public_PatientIPDPId.ToString();
                objDOIPDPatient_RoomSegment.Flag = 6;
                DataTable dtIPDPatient_WardType = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                if (dtIPDPatient_WardType.Rows.Count > 0)
                {
                    DateTime startdate;
                    DateTime enddate;
                    decimal ChargesPerHour;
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
                        ////if (i == dtIPDPatient_WardType.Rows.Count - 1)//FOR LAST NUMBER BECAUSE DATE IS NOT UPDATED UNTIL DISCHARGE OR BED TRANSFER
                        ////{
                        ////    //this is new 
                        ////    //calculated at last which is given to dtpDischargeDate
                        ////    enddate = D_Date;
                          
                        ////}
                        ////else //take todate from IPDPatientWardType [ i.e.transfer reason ]
                        
                        //only this line is enough
                        enddate = Convert.ToDateTime(dtIPDPatient_WardType.Rows[i]["ToDate"]);

                        //-------------------
                        #endregion
                        #region//FINDING TOTAL HOURS IN SQLSERVER
                        objDOIPDPatient_RoomSegment.FromDate = startdate;
                        objDOIPDPatient_RoomSegment.ToDate = enddate;
                        objDOIPDPatient_RoomSegment.Flag = 8;
                        DataTable DT = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];
                        Total_Hours = Convert.ToInt32(DT.Rows[0]["TOTALHOURS"]);
                        //-------------------
                        //for professional charges                    

                        int numbebr_start_date = Convert.ToInt32(startdate.ToString("dd"));
                        int number_end_date = Convert.ToInt32(enddate.ToString("dd"));

                        string start_AMPM = startdate.ToString("tt");
                        string end_AMPM = enddate.ToString("tt");

                        int Total_Number_Of_Days = 0;

                        Total_Number_Of_Days = Convert.ToInt32((enddate - startdate).TotalDays);

                        //this is for one day only
                        if (Total_Number_Of_Days == 0)
                        {
                            if (start_AMPM == "AM" && end_AMPM == "AM")
                            {
                                Count_AM++;
                            }
                            else if (start_AMPM == "AM" && end_AMPM == "PM")
                            {
                                Count_AM++;
                                Count_PM++;
                            }
                            else //i.e.  if(start_AMPM=="PM")
                                Count_PM++;
                        }
                        else    //for more than 1 days
                        {
                            //first day
                            if (start_AMPM == "AM")
                            {
                                Count_AM++;
                                Count_PM++;
                            }
                            else
                            {
                                Count_PM++;
                            }

                            //between days
                            for (int count = 1; count < Total_Number_Of_Days; count++)
                            {
                                Count_AM++;
                                Count_PM++;
                            }

                            //last day
                            if (end_AMPM == "AM")
                            {
                                Count_AM++;
                            }
                            else
                            {
                                Count_AM++;
                                Count_PM++;
                            }
                        }
                        #endregion
                        //CNT
                        PRE_cnt_For_ProfessionalCharges = PRE_cnt_For_ProfessionalCharges + Count_AM + Count_PM;


                        //find professional charges for this perticular bed in these days

                        //find RoomSegmentId from IPDPatient_WardType Table.
                        int RoomSegmentId = Convert.ToInt32(dtIPDPatient_WardType.Rows[i]["RoomSegmentId"]);

                        //find its name from RoomSegment Table
                        objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                        objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                        objDORoomSegment.ID = RoomSegmentId;
                        objDORoomSegment.Flag = 5;
                        DataTable dtRoomSegment = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                        string RoomSegmentName = dtRoomSegment.Rows[0]["Name"].ToString();


                        #region//update toDate here as D_Date in the last record of IPDID


                        #endregion

                        #region Find Professional Charges
                        //find its charges from ProfessionalCharges Table
                        objDOProfessionalCharges = new DOSpecalistHospitalSystem.DOProfessionalCharges();
                        objDALProfessionalCharges = new DALSpecalistHospitalSystem.DALProfessionalCharges();
                        objDOProfessionalCharges.RoomSegmentType = RoomSegmentName;
                        objDOProfessionalCharges.Flag = 7;
                        DataTable dtProfessionalCharges = objDALProfessionalCharges.Load(objDOProfessionalCharges).Tables[0];

                        //now find ConsultationBy
                        decimal AM_Charges = 0;
                        decimal PM_Charges = 0;
                        for (int j = 0; j < dtProfessionalCharges.Rows.Count; j++)//i.e. twice
                        {
                            AM_Charges = AM_Charges + (Count_AM * Convert.ToDecimal(dtProfessionalCharges.Rows[j]["Charges"])) / 2;
                            PM_Charges = PM_Charges + (Count_PM * Convert.ToDecimal(dtProfessionalCharges.Rows[j]["Charges"])) / 2;
                        }
                        ProfessionalCharges = ProfessionalCharges + AM_Charges + PM_Charges;

                        //clear both counts
                        Count_AM = 0;
                        Count_PM = 0;
                        #endregion
                        //old}                       


                        ////-------------------
                        ChargesPerHour = Convert.ToDecimal(dtIPDPatient_WardType.Rows[i]["AppliedRoomCharges"]) / 24;
                        //a = a + (Total_Hours * ChargesPerHour);
                        RoomCharges = RoomCharges + (Total_Hours * ChargesPerHour);

                        //CNT
                        cnt_For_RoomCharges = cnt_For_RoomCharges + Total_Hours;
                    }
                    cnt_For_ProfessionalCharges = PRE_cnt_For_ProfessionalCharges / 2;
                }
                else
                    Total_Amount = 0;
                    #endregion


             
                            //----------------------------------
                            //END FIND CNT

                            cryRpt.SetParameterValue("cnt_For_RoomCharges", cnt_For_RoomCharges);
                            cryRpt.SetParameterValue("cnt_For_ProfessionalCharges", cnt_For_ProfessionalCharges);

                            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                            objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                            objDOPatientIPD.Flag = 4;
                            DataTable dtPatientIPD1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                            int PatientId = Convert.ToInt32(dtPatientIPD1.Rows[0]["PatientId"]);

                            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                            objDOPatientIntro.PatientId = PatientId;//PatientID
                            objDOPatientIntro.Flag = 12;
                            DataTable dtPatientName = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
                            cryRpt.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                            cryRpt.SetParameterValue("Discharge_Date_From_Design", dtPatientIPD1.Rows[0]["DischargeDate"]);

                            //FIND Total_Charges_For_Administation_Charges
                            decimal Total_Charges_For_Administation_Charges = Convert.ToDecimal(dtPatientIPD.Rows[0]["Total_Charges_For_Administation_Charges"]);
                            cryRpt.SetParameterValue("Total_Charges_For_Administation_Charges", Total_Charges_For_Administation_Charges);


                            IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                            obj.crystalReportViewer1.ReportSource = cryRpt;
                            obj.Refresh();
                            obj.Show();
             */
            #endregion

            #region NEW CODE FOR PDF
            ////frmViewPDF o = new frmViewPDF("D:\\SSH_OLD_BILLS\\OLD_IPD_BILLS\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
            //frmViewPDF o = new frmViewPDF(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_IPD_BILLS\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
            //o.Show();
            ////axAcroPDF1.src = "D:\\OLD_IPD_BILLS\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value+ ".pdf";
            //////axAcroPDF1.

            ////axAcroPDF1.Dock = DockStyle.Fill;
            ////pnlMiddle.SendToBack();
            ////axAcroPDF1.Show();
            #endregion
            #region NEW CODE FOR PDF new before installation
            //frmViewPDF o = new frmViewPDF("D:\\SSH_OLD_BILLS\\OLD_IPD_BILLS\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
            //frmViewPDF o = new frmViewPDF(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_IPD_BILLS\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");

            //string path = @"" + Properties.Settings.Default.OldBillsPath;//COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
            string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

            frmViewPDF o = new frmViewPDF(@path+@"\OLD_IPD_BILLS\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
            o.Show();
            //axAcroPDF1.src = "D:\\OLD_IPD_BILLS\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value+ ".pdf";
            ////axAcroPDF1.

            //axAcroPDF1.Dock = DockStyle.Fill;
            //pnlMiddle.SendToBack();
            //axAcroPDF1.Show();
            #endregion
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

       
       

     
    
    }
}

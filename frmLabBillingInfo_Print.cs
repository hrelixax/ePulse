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
    public partial class frmLabBillingInfo_Print : Form
    {

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
        DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;

        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        DOSpecalistHospitalSystem.DOAuthority objDOAuthority;
        DALSpecalistHospitalSystem.DALAuthority objDALAuthority;

        DOSpecalistHospitalSystem.DOOPDLabInstallment objDOOPDLabInstallment;
        DALSpecalistHospitalSystem.DALOPDLabInstallment objDALOPDLabInstallment;

        //for LABreceiptno.
        DOSpecalistHospitalSystem.DOLABReceipt objDOLABReceipt;
        DALSpecalistHospitalSystem.DALLABReceipt objDALLABReceipt;

        public int PatientId_Public;
        public int Public_OPDId;
        public string PatientName;
        public DataTable dt1;
        public int EmpID;
        public int AuthorityID;
        public decimal OPDAmount_Public;
        public decimal OPDBalance_Public;
        public decimal LABAmount_Public;
        public decimal LABBalance_Public;
        public DateTime datestart;
        public int FLAG_Installment = 0;

        private void UpdateLAB(DataTable dtLAB)
        {
            objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
            objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
            objDOLabBillingInfo.ID = Convert.ToInt32(dtLAB.Rows[0]["ID"]);
            objDOLabBillingInfo.PatientId = Convert.ToInt32(dtLAB.Rows[0]["PatientId"]);
            objDOLabBillingInfo.OPDID = Convert.ToInt32(dtLAB.Rows[0]["OPDID"]);
            objDOLabBillingInfo.Amount = Convert.ToDecimal(dtLAB.Rows[0]["Amount"]);
            objDOLabBillingInfo.Balance = Convert.ToDecimal(dtLAB.Rows[0]["Balance"]);
            objDOLabBillingInfo.ConcessionAmount = Convert.ToDecimal(dtLAB.Rows[0]["ConcessionAmount"]);
            objDOLabBillingInfo.ConcessionRemark = dtLAB.Rows[0]["ConcessionRemark"].ToString();
            objDOLabBillingInfo.Status = dtLAB.Rows[0]["Status"].ToString();
            objDOLabBillingInfo.Concession = Convert.ToInt32(dtLAB.Rows[0]["Concession"]);
            objDOLabBillingInfo.VisitingDate = Convert.ToDateTime(dtLAB.Rows[0]["VisitingDate"]);
            objDOLabBillingInfo.Flag = 2;
            objDALLabBillingInfo.Load(objDOLabBillingInfo);
            LABAmount_Public = Convert.ToDecimal(dtLAB.Rows[0]["Amount"]);
            LABBalance_Public = Convert.ToDecimal(dtLAB.Rows[0]["Balance"]);

            if (FLAG_Installment == 0)
            {
                //for table OPDLabInstallment
                objDOOPDLabInstallment = new DOSpecalistHospitalSystem.DOOPDLabInstallment();
                objDALOPDLabInstallment = new DALSpecalistHospitalSystem.DALOPDLabInstallment();
                objDOOPDLabInstallment.ID = Convert.ToInt32(objDALOPDLabInstallment.GetMaxCount());
                objDOOPDLabInstallment.PatientId = PatientId_Public;
                objDOOPDLabInstallment.OPDPaid = Convert.ToDecimal(txtOPDPaid.Text);
                objDOOPDLabInstallment.LabPaid = Convert.ToDecimal(txtLabPaid.Text);
                objDOOPDLabInstallment.Date = dtpDate.Value;//System.DateTime.Now;
                objDOOPDLabInstallment.Flag = 1;
                objDALOPDLabInstallment.Load(objDOOPDLabInstallment);
                FLAG_Installment = 1;
            }
        }

        public frmLabBillingInfo_Print(int PatientOPDID, int Patient_Id)
        {
            InitializeComponent();

            objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
            objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();

            Public_OPDId = PatientOPDID;
            PatientId_Public = Patient_Id;
            //Authority Combobox
            objDOAuthority = new DOSpecalistHospitalSystem.DOAuthority();
            objDALAuthority = new DALSpecalistHospitalSystem.DALAuthority();


            //fill combo Authority

            objDOAuthority.Flag = 8;
            DataTable dtAuthority1 = objDALAuthority.Load(objDOAuthority).Tables[0];
            //-------------------------
            DataRow drr;
            drr = dtAuthority1.NewRow();
            drr["EmpID"] = "0";
            drr["EmpName"] = "$---Select---$";
            dtAuthority1.Rows.Add(drr);
            dtAuthority1.DefaultView.Sort = "EmpName asc";
            //-------------------------
            cmbAuthority.DataSource = dtAuthority1;
            cmbAuthority.ValueMember = "EmpID";
            cmbAuthority.DisplayMember = "EmpName";



            objDOLabBillingInfo.OPDID = PatientOPDID;
            objDOLabBillingInfo.Flag = 14;
            DataTable dt = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];
            dataGridView1.DataSource = dt;

            
            

           

            PatientName = dataGridView1["PatientName", 0].Value.ToString();
            txtLabTotalAmount.Text = dt.Rows[0]["LabAmount"].ToString();
            txtLabBalance.Text = dt.Rows[0]["LabBalance"].ToString();
        }


        

        private void frmLabBillingInfo_Print_Load(object sender, EventArgs e)
        {
            cmbPaymentMode.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            

            try
            {
                bool flag_OPD = false;
                bool flag_LAB = false;
                int authorityID;
                int authorityFlag = 0;
                OPDAmount_Public = 0;


                objDOOPDLabInstallment = new DOSpecalistHospitalSystem.DOOPDLabInstallment();
                objDALOPDLabInstallment = new DALSpecalistHospitalSystem.DALOPDLabInstallment();
                ////save code

                frmAddedOn objAddedOn = new frmAddedOn();
                objAddedOn.ShowDialog();//don't use o.show() here
                if (objAddedOn.Flag_Save == true)
                {
                    dtpDate.Value = Convert.ToDateTime(objAddedOn.dtAddedOn);
                    //---------------------------------------------------------------------------
                    if (txtLabPaid.Text != "0")//||txtOPDBalance.Text != "0")
                    {
                        txtLabBalance.BackColor = Color.LightCoral;
                        
                        decimal FinalLabBalance = (Convert.ToDecimal(txtLabBalance.Text) - Convert.ToDecimal(txtLabPaid.Text));
                        // txtOPDBalance.Text = FinalOPDBalance;
                        if (FinalLabBalance >= 0)
                        {

                            if (txtLabPaid.Text == "0")
                            {
                                //means patient don't want to pay OPDBill
                            }
                            else if (FinalLabBalance > 0 && cmbAuthority.Text == "$---Select---$")
                                MessageBox.Show("Select One Of The Authority Name.");
                            else if (cmbPaymentMode.Text != "")
                            {
                                authorityFlag = 1;//add to authority table
                                txtLabBalance.Text = FinalLabBalance.ToString();
                                //for OPDBillingInfo
                                //finding primary key of table OPDBillingInfo

                                ////this is new  @Bh
                                //objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                                //objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
                                objDOLabBillingInfo.OPDID = Public_OPDId;
                                objDOLabBillingInfo.Flag=13;

                                DataTable dt = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];
                                int ID = Convert.ToInt32(dt.Rows[0]["ID"]);

                                ////this is new  @Bh
                                //objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                                //objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                                objDOLabBillingInfo.ID = ID;
                                objDOLabBillingInfo.Flag = 16;
                                DataTable dt1 = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];

                                dt1.Rows[0]["Amount"] = Convert.ToDecimal(txtLabTotalAmount.Text);
                                dt1.Rows[0]["Balance"] = Convert.ToDecimal(txtLabBalance.Text);
                                UpdateLAB(dt1);
                                LABAmount_Public = Convert.ToDecimal(txtLabTotalAmount.Text);
                                LABBalance_Public = Convert.ToDecimal(txtLabBalance.Text);
                                //MessageBox.Show("Take a print [ OPD ]...");

                                #region//new code
                                btnPrintLabBill_Click(sender, e);
                               // btnPrintOPDBill_Click(sender, e);
                                #endregion

                            }
                            else
                                MessageBox.Show("Select Payment Mode...");
                        }

                        else if (txtOPDBalance.Text != "0")
                        {
                            MessageBox.Show("Enter Amount Less Than OR Equal To Balance Amount !!!");
                        }
                    }
                    if (authorityFlag == 1)
                    {
                        //KV
                        EmpID = Convert.ToInt32(cmbAuthority.SelectedValue);
                        objDOAuthority.EmpID = EmpID;
                        objDOAuthority.PatientID = PatientId_Public;
                        objDOAuthority.Flag = 10;
                        DataTable dtpresent = objDALAuthority.Load(objDOAuthority).Tables[0];
                        int privateflag;
                        int check;
                        check = Convert.ToInt32(dtpresent.Rows[0][0]);
                        if (check == 1)
                        {


                            privateflag = 2;//for update
                            objDOAuthority.EmpID = EmpID;
                            objDOAuthority.PatientID = PatientId_Public;

                            objDOAuthority.Flag = 11;
                            DataTable dtpresent2 = objDALAuthority.Load(objDOAuthority).Tables[0];
                            authorityID = Convert.ToInt32(dtpresent2.Rows[0]["ID"]);
                            datestart = Convert.ToDateTime(dtpresent2.Rows[0]["DateStart"]);
                        }
                        else
                        {
                            privateflag = 1;//for insert new
                            int MaxCount = Convert.ToInt32(objDALAuthority.GetMaxCount());
                            authorityID = MaxCount;
                            datestart = System.DateTime.Now;
                        }
                        //-----
                        EmpID = Convert.ToInt32(cmbAuthority.SelectedValue);
                        objDOAuthority.ID = authorityID;//PK
                        objDOAuthority.EmpID = EmpID;
                        objDOAuthority.PatientID = PatientId_Public;
                        objDOAuthority.OPDAmount = OPDBalance_Public;
                        objDOAuthority.LABAmount = LABBalance_Public;
                        objDOAuthority.DateStart = datestart;
                        objDOAuthority.DateEnd = System.DateTime.Now;
                        objDOAuthority.Flag = privateflag;
                        objDALAuthority.Load(objDOAuthority);
                        //ENDKV
                        //---------------------------------------------------------------------------
                    }
                    if (txtOPDBalance.Text == "0" || txtOPDBalance.Text == "")
                        txtOPDBalance.BackColor = Color.White;


                    btnPrintLabBill.Enabled = true;
                    btnPrintOPDBill.Enabled = true;


                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
        }

        private void btnPrintLabBill_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbPaymentMode.SelectedIndex != -1)
                {


                    //for LABreceiptno.
                    objDOLABReceipt = new DOSpecalistHospitalSystem.DOLABReceipt();
                    objDALLABReceipt = new DALSpecalistHospitalSystem.DALLABReceipt();

                    int MaxCount = Convert.ToInt32(objDALLABReceipt.GetMaxCount());
                    objDOLABReceipt.ID = MaxCount;

                    objDOLABReceipt.PatientID = PatientId_Public;
                    objDOLABReceipt.Date = dtpDate.Value;//System.DateTime.Now;
                    objDOLABReceipt.Amount = Convert.ToDecimal(txtLabPaid.Text);
                    objDOLABReceipt.PaymentMode = cmbPaymentMode.Text;
                    objDOLABReceipt.Remark = txtRemark.Text;
                    objDOLABReceipt.ReceivedBy = Properties.Settings.Default.LoginEmpID;
                    objDOLABReceipt.Flag = 1;
                    objDALLABReceipt.Load(objDOLABReceipt);

                    Reports.rptLabPaymentReceiptOPDAndPatient cryRptNew = new SpecalistHospitalSystem.Reports.rptLabPaymentReceiptOPDAndPatient();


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
                    //-----------------



                    cryRptNew.SetParameterValue("PatientOPDId", Public_OPDId);
                    cryRptNew.SetParameterValue("ReceiptNo", MaxCount);
                    cryRptNew.SetParameterValue("PatientId", PatientId_Public);
                    cryRptNew.SetParameterValue("PatientName", PatientName);

                    //
                    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtLabPaid.Text).ToString("0"));
                    DigitToFigure ob = new DigitToFigure(n_InNumber);
                    string N_InWord = ob.ToString();
                    cryRptNew.SetParameterValue("AmountInWord", N_InWord);

                    //cryRpt.SetParameterValue("Total_Amount", n_InNumber.ToString());
                    //

                    cryRptNew.SetParameterValue("Total_Amount", txtLabTotalAmount.Text);
                    cryRptNew.SetParameterValue("Balance_Amount", txtLabBalance.Text);
                    cryRptNew.SetParameterValue("AmountInFigure", txtLabPaid.Text);
                    cryRptNew.SetParameterValue("Payment_Mode", cmbPaymentMode.Text);
                    cryRptNew.SetParameterValue("Date", dtpDate.Value);
                    frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
                    obj.crystalReportViewer1.ReportSource = cryRptNew;
                    obj.Refresh();
                    obj.Show();

                }
                else
                    MessageBox.Show("Select Payment Mode...");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnLAbbilling_Click(object sender, EventArgs e)
        {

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
    }
}

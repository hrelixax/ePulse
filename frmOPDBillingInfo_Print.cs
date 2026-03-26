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
    public partial class frmOPDBillingInfo_Print : Form
    {
        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        DOSpecalistHospitalSystem.DOAuthority objDOAuthority;
        DALSpecalistHospitalSystem.DALAuthority objDALAuthority;

        DOSpecalistHospitalSystem.DOOPDLabInstallment objDOOPDLabInstallment;
        DALSpecalistHospitalSystem.DALOPDLabInstallment objDALOPDLabInstallment;

        //for OPDreceiptno.
        DOSpecalistHospitalSystem.DOOPDReceipt objDOOPDReceipt;
        DALSpecalistHospitalSystem.DALOPDReceipt objDALOPDReceipt;
        
        //for LABreceiptno.
        DOSpecalistHospitalSystem.DOLABReceipt objDOLABReceipt;
        DALSpecalistHospitalSystem.DALLABReceipt objDALLABReceipt;


        DOSpecalistHospitalSystem.DOAssign_OPD_Drugs objDOAssign_OPD_Drugs;
        DALSpecalistHospitalSystem.DALAssign_OPD_Drugs objDALAssign_OPD_Drugs;


        public int PatientOPD_Id_Public;
        public int PatientId_Public;
        public string PatientName;
        public DataTable dt1;
        public int EmpID;
        public int AuthorityID;
        public decimal OPDAmount_Public;
        public decimal OPDBalance_Public;
        public decimal LABAmount_Public;
        public decimal LABBalance_Public;
        public DateTime datestart;
        public int FLAG_Installment=0;
        public DataTable dt;
        public string PatientOpdBilling="OPDBilling";
        //public int SelectAuthority;
    
        public void UpdatePatientOPDBillingInfo(DataTable dtd)
        {
            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
            
            objDOOPDBillingInfo.ID = Convert.ToInt32(dtd.Rows[0]["ID"]);
            objDOOPDBillingInfo.Amount =Convert.ToDecimal( dtd.Rows[0]["Amount"]);
            objDOOPDBillingInfo.Balance =Convert.ToDecimal( dtd.Rows[0]["Balance"]);
            objDOOPDBillingInfo.ConcessionAmount =Convert.ToDecimal( dtd.Rows[0]["ConcessionAmount"]);
            objDOOPDBillingInfo.ConcessionRemark = dtd.Rows[0]["ConcessionRemark"].ToString();
            objDOOPDBillingInfo.Concession =Convert.ToInt32( dtd.Rows[0]["Concession"]);
            objDOOPDBillingInfo.VisitingDate =Convert.ToDateTime( dtd.Rows[0]["VisitingDate"]);
            objDOOPDBillingInfo.Flag = 2;
            objDALOPDBillingInfo.Load(objDOOPDBillingInfo);
            if(FLAG_Installment==0)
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
        
     

        //default
        public frmOPDBillingInfo_Print()
        {
            InitializeComponent();
       
        }

        //for getting PatientOPD_Id
        public frmOPDBillingInfo_Print(int PatientOPDId,int Patient_Id)
        {
            InitializeComponent();

            //it is used in save button code
            PatientOPD_Id_Public = PatientOPDId;
            PatientId_Public = Patient_Id;


            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

            objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
            objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();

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

            //End Authority Combobox
            objDOPatientOPD.PatientOPDId = PatientOPD_Id_Public;
           

            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            
            //--------------- filling dgv   
            objDOOPDBillingInfo.OPDId = PatientOPD_Id_Public.ToString();
            objDOOPDBillingInfo.Flag = 9;
            dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
            dataGridView1.DataSource = dt;
            //for hiding PatientOPDId
            dataGridView1.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            dataGridView1.Columns["PatientId"].Visible = false;

            PatientName = dataGridView1["PatientName", 0].Value.ToString();

            txtOPDTotalAmount.Text = dt.Rows[0]["OPDAmount"].ToString();
            txtOPDBalance.Text = dt.Rows[0]["OPDBalance"].ToString();
            //txtLabTotalAmount.Text = dt.Rows[0]["LabAmount"].ToString();
            //txtLabBalance.Text = dt.Rows[0]["LabBalance"].ToString();

            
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

        private void frmOPDBillingInfo_Load(object sender, EventArgs e)
        {
            cmbPaymentMode.SelectedIndex = 0;
            try
            {
                

                ConnectionInfo crConnectionInfo = new ConnectionInfo();

                
                crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();
                   
            
                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                
                if (txtOPDBalance.Text != "")
                {
                    txtOPDBalance.BackColor = Color.LightCoral;
                }
                if (txtLabBalance.Text != "")
                {
                    txtLabBalance.BackColor = Color.LightCoral;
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
                bool flag_OPD = false;
                bool flag_LAB = false;
                int authorityID;
                int authorityFlag=0;
                OPDAmount_Public = 0;
                

                objDOOPDLabInstallment = new DOSpecalistHospitalSystem.DOOPDLabInstallment();
                objDALOPDLabInstallment = new DALSpecalistHospitalSystem.DALOPDLabInstallment();
                ////save code

                  frmAddedOn objAddedOn=new frmAddedOn();
                      objAddedOn.ShowDialog();//don't use o.show() here
                      if (objAddedOn.Flag_Save == true)
                      {
                          dtpDate.Value = Convert.ToDateTime(objAddedOn.dtAddedOn);
                          //---------------------------------------------------------------------------
                          if (txtOPDPaid.Text != "0")//||txtOPDBalance.Text != "0")
                          {
                              txtOPDBalance.BackColor = Color.LightCoral;
                              decimal FinalOPDBalance = (Convert.ToDecimal(txtOPDBalance.Text) - Convert.ToDecimal(txtOPDPaid.Text));
                              // txtOPDBalance.Text = FinalOPDBalance;
                              if (FinalOPDBalance >= 0)
                              {

                                  if (txtOPDPaid.Text == "0")
                                  {
                                      //means patient don't want to pay OPDBill
                                  }
                                  else if (FinalOPDBalance > 0 && cmbAuthority.Text == "$---Select---$")
                                      MessageBox.Show("Select One Of The Authority Name.");
                                  else if (cmbPaymentMode.Text != "")
                                  {
                                      authorityFlag = 1;//add to authority table
                                      txtOPDBalance.Text = FinalOPDBalance.ToString();
                                      //for OPDBillingInfo
                                      //finding primary key of table OPDBillingInfo

                                      ////this is new  @Bh
                                      //objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                                      //objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                                      objDOOPDBillingInfo.OPDId = PatientOPD_Id_Public.ToString();
                                      objDOOPDBillingInfo.Flag = 8;
                                      DataTable dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
                                      int ID = Convert.ToInt32(dt.Rows[0]["ID"]);

                                      ////this is new  @Bh
                                      //objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                                      //objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                                      objDOOPDBillingInfo.ID = ID;
                                      objDOOPDBillingInfo.Flag = 11;
                                      DataTable dt1 = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];

                                      dt1.Rows[0]["Amount"] = Convert.ToDecimal(txtOPDTotalAmount.Text);
                                      dt1.Rows[0]["Balance"] = Convert.ToDecimal(txtOPDBalance.Text);
                                      UpdatePatientOPDBillingInfo(dt1);
                                      OPDAmount_Public = Convert.ToDecimal(txtOPDTotalAmount.Text);
                                      OPDBalance_Public = Convert.ToDecimal(txtOPDBalance.Text);
                                      //MessageBox.Show("Take a print [ OPD ]...");

                                      #region//new code
                                      btnPrintOPDBill_Click(sender, e);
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


                          if (txtOPDBalance.Text == "0" || txtOPDBalance.Text == "0.00" || txtOPDBalance.Text == "")
                          {
                              //dtPrescription
                              objDOAssign_OPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_OPD_Drugs();
                              objDALAssign_OPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_OPD_Drugs();
                              objDOAssign_OPD_Drugs.OPDID = PatientOPD_Id_Public;
                              objDOAssign_OPD_Drugs.Flag = 6;
                              DataTable dtPrescription = objDALAssign_OPD_Drugs.Load(objDOAssign_OPD_Drugs).Tables[0];
                              if (dtPrescription.Rows.Count > 0)
                              {
                                  btnPrintPrescription.Enabled = true;
                              }


                              //this.Close();
                          }
                      }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnPrintOPDBill_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPaymentMode.SelectedIndex != -1)
                {
                    
                         

                         //for opdreceiptno.
                         objDOOPDReceipt = new DOSpecalistHospitalSystem.DOOPDReceipt();
                         objDALOPDReceipt = new DALSpecalistHospitalSystem.DALOPDReceipt();

                         int MaxCount = Convert.ToInt32(objDALOPDReceipt.GetMaxCount());
                         objDOOPDReceipt.ID = MaxCount;


                         objDOOPDReceipt.PatientID = PatientId_Public;
                         objDOOPDReceipt.Date = dtpDate.Value;//System.DateTime.Now;
                         objDOOPDReceipt.Amount = Convert.ToDecimal(txtOPDPaid.Text);
                         objDOOPDReceipt.PaymentMode = cmbPaymentMode.Text;
                         objDOOPDReceipt.Remark = txtRemark.Text;
                         objDOOPDReceipt.ReceivedBy = Properties.Settings.Default.LoginEmpID; 
                         objDOOPDReceipt.Flag = 1;
                         objDALOPDReceipt.Load(objDOOPDReceipt);


                         objDOPatientOPD.PatientOPDId = PatientOPD_Id_Public;
                         objDOPatientOPD.Flag = 12;//old 9
                         DataTable DT = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                         dataGridView1.DataSource = DT;
                         //objDOPatientIntro
                         frmrptOPDPaymentReceipt o = new frmrptOPDPaymentReceipt();


                         Reports.rptOPDPaymentReceipt_WithTable cro = new SpecalistHospitalSystem.Reports.rptOPDPaymentReceipt_WithTable();

                         //-----------------
                         //update...
                         //2 for Login to server
                        


                         TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                         TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                         ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                         Tables CrTablesNew;

                         
                         crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                         crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                         crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                         crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                         CrTablesNew = cro.Database.Tables;
                         foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                         {
                             crtableLogoninfoNew = CrTable.LogOnInfo;
                             crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                             CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                         }
                         //-----------------
                         cro.SetParameterValue("ReceiptNo", MaxCount);
                         cro.SetParameterValue("PatientName", PatientName);
                         string purpose = "OPD";
                         cro.SetParameterValue("PatientID", PatientId_Public);
                         if (Convert.ToInt32(DT.Rows[0]["ECG"]) == 1)
                         {
                             purpose = purpose + " + ECG";
                         }
                         if (Convert.ToInt32(DT.Rows[0]["XRAY"]) == 1)
                         {
                             purpose = purpose + " + XRAY";
                         }
                         if (Convert.ToInt32(DT.Rows[0]["Sonography"]) == 1)
                         {
                             purpose = purpose + " + Sonography";
                         }
                         if (Convert.ToInt32(DT.Rows[0]["OPDSurgicalProcedureID"]) != 0)
                         {
                             purpose = purpose + " + OPDSurgicalProcedure";
                         }
                         cro.SetParameterValue("Purpose", purpose);
                         //
                         int n_InNumber = Convert.ToInt32(Convert.ToDecimal(txtOPDPaid.Text).ToString("0"));
                         DigitToFigure ob = new DigitToFigure(n_InNumber);
                         string N_InWord = ob.ToString();
                         cro.SetParameterValue("AmountInWord", N_InWord);

                         //cryRpt.SetParameterValue("Total_Amount", n_InNumber.ToString());
                         //

                         cro.SetParameterValue("AmountInFigure", n_InNumber.ToString());
                         cro.SetParameterValue("Total_Amount", txtOPDTotalAmount.Text);
                         cro.SetParameterValue("Balance_Amount", txtOPDBalance.Text);
                         cro.SetParameterValue("Payment_Mode", cmbPaymentMode.Text);
                         cro.SetParameterValue("Date", dtpDate.Value);

                         cro.SetParameterValue("OPDID", PatientOPD_Id_Public);
                    
                         frmrptOPDPaymentReceipt obj = new frmrptOPDPaymentReceipt();
                         obj.crystalReportViewer1.ReportSource = cro;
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
      
        private void btnPrintLabBill_Click(object sender, EventArgs e)
        {
            
        }

        private void cmbAuthority_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnPrintPrescription_Click(object sender, EventArgs e)
        {

            frmAssignOPDDrugs o = new frmAssignOPDDrugs(dt,PatientOPD_Id_Public,PatientOpdBilling );
            
            o.Show();
        }
   
     
    }
}

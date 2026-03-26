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
    public partial class frmReferralPaymentModule : Form
    {     
        public bool Public_Update=false;
        public bool Is_Load = false;
        public int Public_TransactionID;
        private DataTable dtPublic;
        

        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();
        DALSpecalistHospitalSystem.Validation objValidation;


        DOSpecalistHospitalSystem.DOReferralPaymentModule objDOReferralPaymentModule;
        DALSpecalistHospitalSystem.DALReferralPaymentModule objDALReferralPaymentModule;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOReferralPaymentModuleDetail objDOReferralPaymentModuleDetail;
        DALSpecalistHospitalSystem.DALReferralPaymentModuleDetail objDALReferralPaymentModuleDetail;
       
        public frmReferralPaymentModule()
        {
            try
            {
                InitializeComponent();
                DeclareAllObj();
                
                //assign structure for dtPublic
                objDOReferralPaymentModuleDetail.ID = 0;
                objDOReferralPaymentModuleDetail.Flag = 5;
                dtPublic = objDALReferralPaymentModuleDetail.Load(objDOReferralPaymentModuleDetail).Tables[0];
             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }    
        }
        public void DeclareAllObj()
        {
            try
            {
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();

                objDOReferralPaymentModule = new DOSpecalistHospitalSystem.DOReferralPaymentModule();
                objDALReferralPaymentModule = new DALSpecalistHospitalSystem.DALReferralPaymentModule();

                objDOReferralPaymentModuleDetail = new DOSpecalistHospitalSystem.DOReferralPaymentModuleDetail();
                objDALReferralPaymentModuleDetail = new DALSpecalistHospitalSystem.DALReferralPaymentModuleDetail();

                FillCombo();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public void FillCombo()
        {

            try
            {

                objDOMaster_ReferredDoc.Flag = 8;
                DataTable dt2 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                //-------------------------
                //adding SELF

                //DataRow drr1;
                //drr1 = dt2.NewRow();
                //drr1["RefDocId"] = "0";
                //drr1["Name"] = "Self";
                //dt2.Rows.Add(drr1);
                dt2.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbRefferedBy.DataSource = dt2;
                cmbRefferedBy.DisplayMember = "Name";
                cmbRefferedBy.ValueMember = "RefDocId";
                //                cmbRefferedBy.Text = "Self";


                //set first name
                cmbPaymentMode.SelectedIndex = 0;
                cmbTypeOfFee.SelectedIndex = 0;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        public frmReferralPaymentModule(int ID)
        {
            try
            {
                InitializeComponent();

                //Public_Update = true;
                //DeclareAllObj();
                //objDOReferralPaymentModule.ID = ID;
                //objDOReferralPaymentModule.Flag =4;
                //DataTable dt= objDALLicenceSchedule.Load(objDOReferralPaymentModule).Tables[0];
                
                //FillData(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void FillData(DataTable dt)
        {
            //txtName.Text=dt.Rows[0]["Name"].ToString();
            //txtOfficeOfIssuingAuthority.Text = dt.Rows[0]["OfficeOfIssuingAuthority"].ToString();
            //txtIssuingOfficePost.Text = dt.Rows[0]["IssuingOfficePost"].ToString();
            //txtIssuingOfficeAddress.Text = dt.Rows[0]["IssuingOfficeAddress"].ToString();
            //txtCity.Text = dt.Rows[0]["City"].ToString();
            //txtAmountPaidTillDate.Text = dt.Rows[0]["State"].ToString();
            //txtTeleNo1.Text = dt.Rows[0]["TeleNo1"].ToString();
            //txtTeleNo2.Text = dt.Rows[0]["TeleNo2"].ToString();
            //txtEmail.Text = dt.Rows[0]["Email"].ToString();
            //dtpFromDate.Value = Convert.ToDateTime(dt.Rows[0]["LicenceIssueDate"].ToString());
            //dtpToDate.Value = Convert.ToDateTime(dt.Rows[0]["LicenceValidDate"].ToString());
            //dtpRenewalDate.Value = Convert.ToDateTime(dt.Rows[0]["RenewalDate"].ToString());
            //txtRemark.Text = dt.Rows[0]["Remarks"].ToString();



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
                    //objDOReferralPaymentModule.Name = txtSearch.Text;
                    //objDOReferralPaymentModule.Flag = 6;

                    //DataTable dt = objDALLicenceSchedule.Load(objDOReferralPaymentModule).Tables[0];
                    //if (dt.Rows.Count != 0)
                    //{
                    //    frmReferralPaymentModuleList o = new frmReferralPaymentModuleList(dt);
                    //    o.Show();
                    //    this.Close();
                    //}
                    //else
                    //    MessageBox.Show("Record Is Not Present!!!");
              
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
                         #region //for messagebox text [ i.e. "must" ]
                         string must = "";
                         if (txtAmountPaidTillDate.Text == "")
                         {
                             must = "AmountPaidTillDate";
                             txtAmountPaidTillDate.BackColor = Color.Salmon;
                         }
                         else
                             txtAmountPaidTillDate.BackColor = Color.White;                       

                         if (txtTDSDeductedTillDate.Text == "")
                         {
                             must += " TDSDeductedTillDate";
                             txtTDSDeductedTillDate.BackColor = Color.Salmon;
                         }
                         else
                             txtTDSDeductedTillDate.BackColor = Color.White;

                         if (txtFName.Text == "")
                         {
                             must += " FirstName";
                             txtFName.BackColor = Color.Salmon;
                         }
                         else
                             txtFName.BackColor = Color.White;

                         if (txtMName.Text == "")
                         {
                             must += " MiddleName";
                             txtMName.BackColor = Color.Salmon;
                         }
                         else
                             txtMName.BackColor = Color.White;

                         if (txtLName.Text == "")
                         {
                             must += " LastName";
                             txtLName.BackColor = Color.Salmon;
                         }
                         else
                             txtLName.BackColor = Color.White;


                         if (txtTotalAmount.Text == "")
                         {
                             must += " TotalAmount";
                             txtTotalAmount.BackColor = Color.Salmon;
                         }
                         else
                             txtTotalAmount.BackColor = Color.White;
                         
                       
                         if (txtAmountDue.Text == "")
                         {
                             must += " AmountDue";
                             txtAmountDue.BackColor = Color.Salmon;
                         }
                         else
                             txtAmountDue.BackColor = Color.White;

                         if (txtTDSAmount.Text == "")
                         {
                             must += " TDSAmount";
                             txtTDSAmount.BackColor = Color.Salmon;
                         }
                         else
                             txtTDSAmount.BackColor = Color.White;

                         if (txtTDSApplicable.Text == "")
                         {
                             must += " TDSApplicable";
                             txtTDSApplicable.BackColor = Color.Salmon;
                         }
                         else
                             txtTDSApplicable.BackColor = Color.White;

                         if (txtAmountToBePaid.Text == "")
                         {
                             must += " AmountPaid";
                             txtAmountToBePaid.BackColor = Color.Salmon;
                         }
                         else
                             txtAmountToBePaid.BackColor = Color.White;

                         //if (txtChequeNo.Text == "")
                         //{
                         //    must += " ChequeNo.";
                         //    txtChequeNo.BackColor = Color.Salmon;
                         //}
                         //else
                         //    txtChequeNo.BackColor = Color.White;

                       
                     

                         #endregion
                         if (must == "")
                         {

                             string msg = "Record Added Successfully...";

                             objDOReferralPaymentModule.RefDocID = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                             objDOReferralPaymentModule.FromDate = dtpFromDate.Value;
                             objDOReferralPaymentModule.ToDate= dtpToDate.Value;
                             objDOReferralPaymentModule.AmountPaidTillDate = Convert.ToDecimal(txtAmountPaidTillDate.Text);
                             objDOReferralPaymentModule.TDSDeductedTillDate = Convert.ToDecimal(txtTDSDeductedTillDate.Text);
                             objDOReferralPaymentModule.TypeOfFee = cmbTypeOfFee.Text;
                             objDOReferralPaymentModule.PatientFName = txtFName.Text;
                             objDOReferralPaymentModule.PatientMName = txtMName.Text;                             
                             objDOReferralPaymentModule.PatientLName = txtLName.Text;
                             objDOReferralPaymentModule.VisitDate = dtpVisitDate.Value;

                             objDOReferralPaymentModule.AmountDue = Convert.ToDecimal(txtAmountDue.Text);
                             objDOReferralPaymentModule.TotalAmount = Convert.ToDecimal(txtTotalAmount.Text);
                             objDOReferralPaymentModule.TDSApplicable =txtTDSApplicable.Text;
                             objDOReferralPaymentModule.TDSAmount = Convert.ToDecimal(txtTDSAmount.Text);
                             objDOReferralPaymentModule.AmountToBePaid = Convert.ToDecimal(txtAmountToBePaid.Text);
                             objDOReferralPaymentModule.PaymentMode = cmbPaymentMode.Text;
                             objDOReferralPaymentModule.ChequeNo = txtChequeNo.Text;
                             objDOReferralPaymentModule.ChequeDate =Convert.ToDateTime( dtpChequeDate.Text);
                             objDOReferralPaymentModule.Remark = "";

                             if (Public_Update)
                             {
                                 msg = "Record Updated Successfully...";                                 
                                 objDOReferralPaymentModule.Flag = 2;//for update                  
                             }
                             else
                             {
                                 Public_TransactionID = Convert.ToInt32(objDALReferralPaymentModule.GetMaxCount());
                                 objDOReferralPaymentModule.TransactionID = Public_TransactionID;                                 
                                 objDOReferralPaymentModule.Flag = 1;//for insert
                             }
                          
                             //Load
                             objDALReferralPaymentModule.Load(objDOReferralPaymentModule);
                             #region insert data into ReferralPaymentModuleDetail
                             for (int i = 0; i < dataGridView1.Rows.Count; i++)
                             {
                                 objDOReferralPaymentModuleDetail.ID = objDALReferralPaymentModuleDetail.GetMaxCount();
                                 objDOReferralPaymentModuleDetail.TransactionID = Public_TransactionID;
                                 objDOReferralPaymentModuleDetail.PatientFName = dataGridView1["PatientFName", i].Value.ToString();
                                 objDOReferralPaymentModuleDetail.PatientMName = dataGridView1["PatientMName", i].Value.ToString();
                                 objDOReferralPaymentModuleDetail.PatientLName = dataGridView1["PatientLName", i].Value.ToString();
                                 objDOReferralPaymentModuleDetail.AmountDue = Convert.ToDecimal( dataGridView1["AmountDue", i].Value);
                                 objDOReferralPaymentModuleDetail.VisitDate = Convert.ToDateTime(dataGridView1["VisitDate", i].Value);
                                 objDOReferralPaymentModuleDetail.Remark = dataGridView1["Remark", i].Value.ToString();
                                 objDOReferralPaymentModuleDetail.Flag = 1;
                                 objDALReferralPaymentModuleDetail.Load(objDOReferralPaymentModuleDetail);
                             }
                             #endregion
                             btnSave.Enabled = false;
                             MessageBox.Show(msg);
                             btnPrint_Click(sender, e);
                             //this.Close();
                         }
                         else
                             MessageBox.Show("Please fill the remaining values :- " + must);
                     
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }          
     

        private void frmLicenceSchedule_Load(object sender, EventArgs e)
        {
            Is_Load=true;
            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now;
            dtpVisitDate.Value = DateTime.Now;
            dtpChequeDate.Value = DateTime.Now;
            dtpCalculateAmountAfterDate.Value = DateTime.Now;
        }
     
    

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            try
            {
                Public_Update = false;

                txtAmountPaidTillDate.Text = "0";
                txtTDSDeductedTillDate.Text = "0";
                txtFName.Text = "";
                txtMName.Text = "";
                txtLName.Text = "";
                txtTotalAmount.Text = "0";
                txtAmountDue.Text = "0";
                txtTDSAmount.Text = "0";
                txtTDSApplicable.Text = "No";
                txtAmountToBePaid.Text = "0";
                txtChequeNo.Text = "";
                txtRemark.Text = "";
                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;
                dtpVisitDate.Value = DateTime.Now;
                dtpChequeDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbRefferedBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (Is_Load)
                {
                    objDOMaster_ReferredDoc.RefDocId=Convert.ToInt32(cmbRefferedBy.SelectedValue);
                    objDOMaster_ReferredDoc.Flag=5;
                    DataTable dt = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                    txtPAN.Text = Convert.ToString(dt.Rows[0]["PAN"]);
                }
                else
                { 
                    //
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dtpCalculateAmountAfterDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Is_Load)
                {
                    objDOReferralPaymentModule.RefDocID = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                    objDOReferralPaymentModule.ChequeDate = dtpCalculateAmountAfterDate.Value;
                    objDOReferralPaymentModule.Flag = 6;
                    DataTable dt = objDALReferralPaymentModule.Load(objDOReferralPaymentModule).Tables[0];

                    txtAmountPaidTillDate.Text = Convert.ToString(dt.Rows[0]["AmountPaidTillDate"]);
                    txtTDSDeductedTillDate.Text = Convert.ToString(dt.Rows[0]["TDSDeductedTillDate"]);

                    CalculateTotalAmount();
                }
                else
                {
                    //
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtAmountDue_Leave(object sender, EventArgs e)
        {
            try
            {
                CalculateTotalAmount();
                CalculateAmountPaid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void CalculateTotalAmount()
        {
            txtTotalAmount.Text = Convert.ToString(Convert.ToDecimal(txtAmountPaidTillDate.Text)+Convert.ToDecimal(txtAmountDue.Text));
        }

        private void CalculateAmountPaid()
        {
            txtAmountToBePaid.Text = Convert.ToString(Convert.ToDecimal(txtAmountDue.Text) - Convert.ToDecimal(txtTDSAmount.Text));
        }

        private void txtTDSAmount_Leave(object sender, EventArgs e)
        {
            try
            {
                CalculateAmountPaid();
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
                if (Convert.ToDecimal(txtTotalAmount.Text) > 30000)
                    txtTDSApplicable.Text = "Yes";
                else
                    txtTDSApplicable.Text = "No";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtAmountPaidTillDate_Leave(object sender, EventArgs e)
        {
            try
            {
                //CalculateTotalAmount();
                //CalculateAmountPaid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtAmountPaidTillDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateTotalAmount();
                //CalculateAmountPaid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {

                    frmrptIPDSummary o = new frmrptIPDSummary();

                    //-----------------
                    //2 for Login to server
                    Reports.Master_Reports.rptReferralPaymentModuleDetail cryRpt = new Reports.Master_Reports.rptReferralPaymentModuleDetail();
                    //Reports.rptLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.Reports.rptLabPaymentReceipt();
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
                    //-----------------

                    //cryRpt.SetDataSource(dt1);
                    cryRpt.SetParameterValue("@ID", 0);
                    cryRpt.SetParameterValue("@TransactionID", Public_TransactionID);
                    cryRpt.SetParameterValue("@PatientFName", "");
                    cryRpt.SetParameterValue("@PatientMName", "");
                    cryRpt.SetParameterValue("@PatientLName", "");
                    cryRpt.SetParameterValue("@AmountDue", 0);
                    cryRpt.SetParameterValue("@VisitDate", DateTime.Now);
                    cryRpt.SetParameterValue("@Remark", "");
                    cryRpt.SetParameterValue("@Flag", 6);

                    cryRpt.SetParameterValue("AmountToBePaid", txtAmountToBePaid.Text);
                    
                    o.crystalReportViewer1.ReportSource = cryRpt;
                    o.Show();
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

        private void dtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                        DataRow dr = dtPublic.NewRow();
                        dr["PatientFName"] = txtFName.Text;
                        dr["PatientMName"] = txtMName.Text;
                        dr["PatientLName"] = txtLName.Text;
                        dr["VisitDate"] = dtpVisitDate.Value.ToString("dd/MM/yyyy");
                        dr["AmountDue"] = txtAmountDueSub.Text;
                        dr["Remark"] = txtRemark.Text;
                        dtPublic.Rows.Add(dr);
                        dataGridView1.DataSource = dtPublic;
                        dataGridView1.Columns["ID"].Visible = false;
                        dataGridView1.Columns["TransactionID"].Visible = false;

                        Fun_CalcTotalAmountDue();
                    
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Fun_CalcTotalAmountDue();
        }

        private void Fun_CalcTotalAmountDue()
        {
            try
            {
                decimal TotalAmountDue=0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    TotalAmountDue=TotalAmountDue+Convert.ToDecimal(dataGridView1["AmountDue", i].Value);                    
                }
                txtAmountDue.Text = TotalAmountDue.ToString("0.00");
            }
            catch (Exception ex)
            {
                  MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintDetail_Click(object sender, EventArgs e)
        {
            
        }

        private void txtAmountDue_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateTotalAmount();
                CalculateAmountPaid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

     
     
    }
}

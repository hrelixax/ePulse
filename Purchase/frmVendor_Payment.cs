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
    
    public partial class frmVendor_Payment : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DODemand_Item_Details objDODemand_Item_Details;
        DALSpecalistHospitalSystem.DALDemand_Item_Details objDALDemand_Item_Details;

        DOSpecalistHospitalSystem.DOProcurement objDOProcurement;
        DALSpecalistHospitalSystem.DALProcurement objDALProcurement;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOVendor_Payment objDOVendor_Payment;
        DALSpecalistHospitalSystem.DALVendor_Payment objDALVendor_Payment;

        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

        public int single;
        public int selectedby;
              
        public int Public_OrderNo;
        private int IsLoaded;
        private decimal Public_Tax;

        public frmVendor_Payment()
        {            
                InitializeComponent();
                                                      
        }

        public frmVendor_Payment(int OrderNo)
        {
            try
            {
                InitializeComponent();
                Public_OrderNo = OrderNo;
                dtpPaymentDate.Value = DateTime.Now;   
                txtOrderNo.Text = Public_OrderNo.ToString();
                

                #region for Combo...
                #region Fill Company...
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                objDOMaster_Demand.OrderNo = Public_OrderNo;
                objDOMaster_Demand.Flag = 5;
                DataTable dt = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                int VendorID = Convert.ToInt32(dt.Rows[0]["VendorID"]);

                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                objDOMaster_Vendor.ID = VendorID;
                objDOMaster_Vendor.Flag = 4;
                DataTable dtVendor = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                if (dtVendor.Rows.Count > 0)
                {
                    dtVendor.DefaultView.Sort = "Company/Firm_Name asc";
                    cmbCompany.DataSource = dtVendor;
                    cmbCompany.DisplayMember = "Company/Firm_Name";
                    cmbCompany.ValueMember = "ID";
                }
                #endregion
                #region fill type of services wrt VendorID...
                objDOType_Of_Services_For_Vendor = new DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor();
                objDALType_Of_Services_For_Vendor = new DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor();
                objDOType_Of_Services_For_Vendor.Flag = 4;
                DataTable dtServices = objDALType_Of_Services_For_Vendor.Load(objDOType_Of_Services_For_Vendor).Tables[0];

                ItemType.DataSource = dtServices;
                ItemType.DisplayMember = "Name";
                ItemType.ValueMember = "ID";

                #endregion
                #endregion
              
                #region fill DGV wrt OrderNo...

                //for tax field from Master Demand...
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                objDOMaster_Demand.OrderNo = Public_OrderNo;
                objDOMaster_Demand.Flag =5;
                DataTable dtTax = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                Public_Tax = Convert.ToDecimal(dtTax.Rows[0]["TaxesExtra"]);

               

                    objDODemand_Item_Details = new DOSpecalistHospitalSystem.DODemand_Item_Details();
                    objDALDemand_Item_Details = new DALSpecalistHospitalSystem.DALDemand_Item_Details();
                    objDODemand_Item_Details.OrderNo = Public_OrderNo;
                    objDODemand_Item_Details.Flag = 7;
                    DataTable dtForDGV = objDALDemand_Item_Details.Load(objDODemand_Item_Details).Tables[0];
                    //DGVItems.DataSource = null;
                    DGVItems.Rows.Add(dtForDGV.Rows.Count);


                    for (int i = 0; i < DGVItems.Rows.Count - 1; i++)
                    {
                        DGVItems["ItemType", i].Value = Convert.ToInt32(dtForDGV.Rows[i]["ItemType"]);
                        DGVItems["ItemName", i].Value = dtForDGV.Rows[i]["ItemName"].ToString();
                        DGVItems["ItemDetails", i].Value = dtForDGV.Rows[i]["ItemDetails"].ToString();
                        DGVItems["Quantity", i].Value = dtForDGV.Rows[i]["Quantity"].ToString();
                        DGVItems["Rate", i].Value = dtForDGV.Rows[i]["Rate"].ToString();
                        DGVItems["Tax", i].Value = dtForDGV.Rows[i]["Tax"].ToString(); 

                        //calculate cost...
                        decimal Total_Cost_Without_Tax = Convert.ToInt32(dtForDGV.Rows[i]["Quantity"]) * Convert.ToDecimal(dtForDGV.Rows[i]["Rate"]);
                        decimal Tax_Amount = Convert.ToDecimal((Total_Cost_Without_Tax * Convert.ToDecimal(dtForDGV.Rows[i]["Tax"]) / 100).ToString("0.00"));
                        DGVItems["Cost", i].Value = Total_Cost_Without_Tax + Tax_Amount;

                        //decimal cost = (Convert.ToDecimal(dtForDGV.Rows[i]["Quantity"]) * Convert.ToDecimal(dtForDGV.Rows[i]["Rate"]) * Public_Tax / 100);
                        //DGVItems["Cost", i].Value = cost;

                        DGVItems["Remarks", i].Value = dtForDGV.Rows[i]["Remarks"].ToString();
                    }
                    FunCalculateTotalCost();

                #endregion

                    #region Fill Company and DeliveryDate...
                    objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                    objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                    objDOMaster_Demand.OrderNo = Public_OrderNo;
                    objDOMaster_Demand.Flag = 5;
                    DataTable dtVendorDelvDate = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                    cmbCompany.SelectedValue = Convert.ToInt32(dtVendorDelvDate.Rows[0]["VendorID"]);

                    //for CreditPeriod and ChequeAddressee...
                    objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                    objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                    objDOMaster_Vendor.ID = Convert.ToInt32(dtVendorDelvDate.Rows[0]["VendorID"]);
                    objDOMaster_Vendor.Flag=4;
                    DataTable dtCreditPeriod = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                    txtCreditPeriod.Text = dtCreditPeriod.Rows[0]["CreditPeriod"].ToString();
                    txtChequeAddressee.Text = dtCreditPeriod.Rows[0]["ChequeAddressee"].ToString();
                    //for Bill No.
                    objDOProcurement = new DOSpecalistHospitalSystem.DOProcurement();
                    objDALProcurement = new DALSpecalistHospitalSystem.DALProcurement();
                    objDOProcurement.OrderNo = Public_OrderNo;
                    objDOProcurement.Flag = 7;
                    DataTable dtBillNo = objDALProcurement.Load(objDOProcurement).Tables[0];
                    txtBillInvoiceNo.Text = dtBillNo.Rows[0]["Bill_InvoiceNo"].ToString();

                    //DeliveryDate
                    dtpDeliveryDate.Value = Convert.ToDateTime(dtBillNo.Rows[0]["DeliveryDate"]);
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
       
      
        private void btnExit_Click(object sender, EventArgs e)
        {

            frmVendor_Payment_List o = new frmVendor_Payment_List();
            this.Close();        
            o.Show();
                    
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string msg;

                TimeSpan ts=dtpPaymentDate.Value-dtpDeliveryDate.Value;
                if (ts.Days <= Convert.ToInt32(txtCreditPeriod.Text))
                {
                    msg = "Check Credit Period Criteria.";
                    MessageBox.Show(msg);
                }
                else
                {
                    #region Message
                    string must = "";



                    if (txtPaymentRemark.Text == "")
                    {
                        must += "Payment Remark";
                        txtPaymentRemark.BackColor = Color.Salmon;
                    }
                    else
                        txtPaymentRemark.BackColor = Color.White;
                    if (txtAdjustmentsRemarks.Text == "")
                    {
                        must += "Remarks";
                        txtAdjustmentsRemarks.BackColor = Color.Salmon;
                    }
                    else
                        txtAdjustmentsRemarks.BackColor = Color.White;

                    #endregion Message



                    if (must == "")
                    {
                         frmAddedOn o = new frmAddedOn();
                        o.ShowDialog();//don't use o.show() here
                        dtpPaymentDate.Value = o.dtAddedOn;
                        if (o.Flag_Save == true)
                        {
                                
                            #region Update Master_Demand table...
                            //This is not required...

                            //objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                            //objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                            //objDOMaster_Demand.OrderNo = Public_OrderNo;
                            //objDOMaster_Demand.Flag = 5;
                            //DataTable dtMaster_Demand = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];

                            //objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                            //objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                            //objDOMaster_Demand.OrderNo = Public_OrderNo;
                            //objDOMaster_Demand.VendorID = Convert.ToInt32(cmbVendor.SelectedValue);
                            //objDOMaster_Demand.TotalCost = Convert.ToDecimal(lblTotalCost.Text);
                            //objDOMaster_Demand.BillToAddress = dtMaster_Demand.Rows[0]["BillToAddress"].ToString();
                            //objDOMaster_Demand.ShipToAddress = dtMaster_Demand.Rows[0]["ShipToAddress"].ToString();
                            //objDOMaster_Demand.TaxesExtra = Convert.ToDecimal(dtMaster_Demand.Rows[0]["TaxesExtra"]);
                            //objDOMaster_Demand.OctroiExtra = dtMaster_Demand.Rows[0]["OctroiExtra"].ToString();
                            //objDOMaster_Demand.PaymentTerms = dtMaster_Demand.Rows[0]["PaymentTerms"].ToString();
                            //objDOMaster_Demand.DeliverySchedule = dtMaster_Demand.Rows[0]["DeliverySchedule"].ToString();
                            //objDOMaster_Demand.WarrantyTerms = dtMaster_Demand.Rows[0]["WarrantyTerms"].ToString();
                            //objDOMaster_Demand.OrderDate = Convert.ToDateTime(dtMaster_Demand.Rows[0]["OrderDate"]);
                            //objDOMaster_Demand.Status = "Approved";

                            //objDOMaster_Demand.Flag = 2;//update
                            //msg = "Record Updated Successfully...";
                            //objDALMaster_Demand.Load(objDOMaster_Demand);
                            #endregion

                            #region for Demand_Item_Details...

                            #region delete all wrt OrderNo from Demand_Item_Details
                            objDODemand_Item_Details = new DOSpecalistHospitalSystem.DODemand_Item_Details();
                            objDALDemand_Item_Details = new DALSpecalistHospitalSystem.DALDemand_Item_Details();
                            objDODemand_Item_Details.OrderNo = Public_OrderNo;
                            objDODemand_Item_Details.Flag = 6;
                            objDALDemand_Item_Details.Load(objDODemand_Item_Details);
                            #endregion
                            #region insert new values in Demand_Item_Details
                            objDODemand_Item_Details = new DOSpecalistHospitalSystem.DODemand_Item_Details();
                            objDALDemand_Item_Details = new DALSpecalistHospitalSystem.DALDemand_Item_Details();
                            for (int i = 0; i < DGVItems.Rows.Count - 1; i++)
                            {
                                objDODemand_Item_Details.ID = Convert.ToInt32(objDALDemand_Item_Details.GetMaxCount());
                                objDODemand_Item_Details.OrderNo = Public_OrderNo;
                                objDODemand_Item_Details.ItemType = Convert.ToInt32(DGVItems["ItemType", i].Value);
                                objDODemand_Item_Details.ItemName = DGVItems["ItemName", i].Value.ToString();
                                objDODemand_Item_Details.ItemDetails = DGVItems["ItemDetails", i].Value.ToString();
                                objDODemand_Item_Details.Quantity = Convert.ToInt32(DGVItems["Quantity", i].Value);
                                objDODemand_Item_Details.Rate = Convert.ToDecimal(DGVItems["Rate", i].Value);
                                objDODemand_Item_Details.Tax = Public_Tax;//Convert.ToDecimal(DGVItems["Tax", i].Value);
                                objDODemand_Item_Details.Cost = Convert.ToDecimal(DGVItems["Cost", i].Value);
                                objDODemand_Item_Details.Remarks = Convert.ToString(DGVItems["Remarks", i].Value);

                                objDODemand_Item_Details.Flag = 1;
                                objDALDemand_Item_Details.Load(objDODemand_Item_Details);
                            }
                            #endregion
                            #endregion

                            #region Insert into Vendor Payment

                            objDOVendor_Payment = new DOSpecalistHospitalSystem.DOVendor_Payment();
                            objDALVendor_Payment = new DALSpecalistHospitalSystem.DALVendor_Payment();
                            objDOVendor_Payment.ID = objDALVendor_Payment.GetMaxCount();
                            objDOVendor_Payment.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                            objDOVendor_Payment.OrderNo = txtOrderNo.Text;
                            objDOVendor_Payment.Bill_InvoiceNo = txtBillInvoiceNo.Text;
                            objDOVendor_Payment.AmountAdj = Convert.ToDecimal(txtAmountAdjustments.Text);
                            objDOVendor_Payment.AmountAdjRemark = txtAdjustmentsRemarks.Text;
                            objDOVendor_Payment.PaidAmount = Convert.ToDecimal(txtPaidAmount.Text);
                            objDOVendor_Payment.PaymentMode = cmbPaymentMode.Text;
                            objDOVendor_Payment.PaymentRemark = txtPaymentRemark.Text;
                            objDOVendor_Payment.PaymentDate = dtpPaymentDate.Value;

                            objDOVendor_Payment.Flag = 1;
                            objDALVendor_Payment.Load(objDOVendor_Payment);
                            msg = "Record Inserted Successfully...";
                            #endregion

                            MessageBox.Show(msg);

                            ClearAll();
                            frmVendor_Payment_List objVendor_Payment_List = new frmVendor_Payment_List();
                            this.Close();
                            objVendor_Payment_List.Show();
                        }
                    }
                    else
                        MessageBox.Show("Please fill the remaining values :- " + must);

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtOrderNo.Clear();
            txtBillInvoiceNo.Clear();           
        }
        private void frmMaster_Demand_Load(object sender, EventArgs e)
        {
            IsLoaded = 1;
        }

        private void btnTotalCost_Click(object sender, EventArgs e)
        {
            FunCalculateTotalCost();
        }

        private void FunCalculateTotalCost()
        {
            try
            {
                decimal total_cost = 0;
                for (int i = 0; i < DGVItems.Rows.Count; i++)
                {
                    // DGVItems["Cost", DGVItems.CurrentRow.Index].Value = ((Convert.ToInt32(DGVItems["Quantity", DGVItems.CurrentRow.Index].Value) * Convert.ToDecimal(DGVItems["Rate", DGVItems.CurrentRow.Index].Value)) + Convert.ToDecimal(DGVItems["Tax", DGVItems.CurrentRow.Index].Value)).ToString("0.00");
                    total_cost = total_cost + Convert.ToDecimal(DGVItems["Cost", i].Value);
                }
                lblTotalCost.Text = total_cost.ToString("0.00");
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      

        private void DGVItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            decimal Total_Cost_Without_Tax = Convert.ToInt32(DGVItems["Quantity", DGVItems.CurrentRow.Index].Value) * Convert.ToDecimal(DGVItems["Rate", DGVItems.CurrentRow.Index].Value);
            decimal Tax_Amount = Convert.ToDecimal((Total_Cost_Without_Tax * Convert.ToInt32(DGVItems["Tax", DGVItems.CurrentRow.Index].Value) / 100).ToString("0.00"));
            DGVItems["Cost", DGVItems.CurrentRow.Index].Value = Total_Cost_Without_Tax + Tax_Amount;
            FunCalculateTotalCost();
        }

       

        private void txtAmountAdjustments_Leave(object sender, EventArgs e)
        {
            if (txtAmountAdjustments.Text == "")
            {
                txtAmountAdjustments.Text = "0.00";
            }
            txtPaidAmount.Text = (Convert.ToDecimal(lblTotalCost.Text) - Convert.ToDecimal(txtAmountAdjustments.Text)).ToString("0.00");
        }

        private void DGVItems_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //if(IsLoaded==1)
            //    DGVItems.CurrentRow.Cells["Tax"].Value = Public_Tax;
        }
    }
}

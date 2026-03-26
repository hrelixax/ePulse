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
    
    public partial class frmProcurement : Form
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

        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

        DOSpecalistHospitalSystem.DOIssue_Item_Master objDOIssue_Item_Master;
        DALSpecalistHospitalSystem.DALIssue_Item_Master objDALIssue_Item_Master;


        public int single;
        public int selectedby;
              
        public int Public_OrderNo;
        private int IsLoaded;
        private decimal Public_Tax;

        public frmProcurement()
        {            
                InitializeComponent();
                dtpDeliveryDate.Value = System.DateTime.Now;                                        
        }

        public frmProcurement(int OrderNo)
        {
            try
            {
                InitializeComponent();
                Public_OrderNo = OrderNo;
                Public_Tax = 0;
                txtOrderNo.Text = Public_OrderNo.ToString();
                dtpDeliveryDate.Value = System.DateTime.Now;

                #region for Combos...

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

                #region fill ReceivedBy...
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee.Flag = 10;
                DataTable dtReceivedBy = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                cmbReceivedBy.DataSource = dtReceivedBy;
                cmbReceivedBy.DisplayMember = "Name";
                cmbReceivedBy.ValueMember = "EmpId";
                //dtReceivedBy.DefaultView.Sort="Name";
                #endregion

                #endregion
              
                #region fill DGV wrt OrderNo...

                //for tax field from Master Demand...
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                objDOMaster_Demand.OrderNo = Public_OrderNo;
                objDOMaster_Demand.Flag = 5;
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
                        decimal Tax_Amount = Convert.ToDecimal((Total_Cost_Without_Tax * Convert.ToInt32(dtForDGV.Rows[i]["Tax"]) / 100).ToString("0.00"));
                        DGVItems["Cost",i].Value = Total_Cost_Without_Tax + Tax_Amount;

                        //decimal cost = (Convert.ToDecimal(dtForDGV.Rows[i]["Quantity"]) * Convert.ToDecimal(dtForDGV.Rows[i]["Rate"]) * Public_Tax / 100);
                        //DGVItems["Cost", i].Value = cost;                   

                        DGVItems["Remarks", i].Value = dtForDGV.Rows[i]["Remarks"].ToString();
                    }
                    FunCalculateTotalCost();

                #endregion

              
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                    #region Message
                    string must = "";



                    if (txtBillInvoiceNo.Text == "")
                    {
                        must += "Bill Invoice No.";
                        txtBillInvoiceNo.BackColor = Color.Salmon;
                    }
                    else
                        txtBillInvoiceNo.BackColor = Color.White;

                    #endregion Message

                    #region check Bill No. is already present or not...
                    objDOProcurement = new DOSpecalistHospitalSystem.DOProcurement();
                    objDALProcurement = new DALSpecalistHospitalSystem.DALProcurement();

                    objDOProcurement.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                    objDOProcurement.Bill_InvoiceNo = txtBillInvoiceNo.Text;
                    objDOProcurement.Flag = 10;
                    DataTable dtBillNo = objDALProcurement.Load(objDOProcurement).Tables[0];
                    if (dtBillNo.Rows.Count == 0)
                    {
                        if (must == "")
                        {
                            frmAddedOn o = new frmAddedOn();
                            o.ShowDialog();//don't use o.show() here

                            if (o.Flag_Save == true)
                            {
                                dtpDeliveryDate.Value = o.dtAddedOn;
                            string msg;

                            #region Update Master_Demand table...

                            objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                            objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                            objDOMaster_Demand.OrderNo = Public_OrderNo;
                            objDOMaster_Demand.Flag = 5;
                            DataTable dtMaster_Demand = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];

                            objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                            objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                            objDOMaster_Demand.OrderNo = Public_OrderNo;
                            objDOMaster_Demand.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                            objDOMaster_Demand.TotalCost = Convert.ToDecimal(lblTotalCost.Text);
                            objDOMaster_Demand.BillToAddress = dtMaster_Demand.Rows[0]["BillToAddress"].ToString();
                            objDOMaster_Demand.ShipToAddress = dtMaster_Demand.Rows[0]["ShipToAddress"].ToString();
                            objDOMaster_Demand.TaxesExtra = Convert.ToDecimal(dtMaster_Demand.Rows[0]["TaxesExtra"]);
                            objDOMaster_Demand.OctroiExtra = dtMaster_Demand.Rows[0]["OctroiExtra"].ToString();
                            objDOMaster_Demand.PaymentTerms = dtMaster_Demand.Rows[0]["PaymentTerms"].ToString();
                            objDOMaster_Demand.DeliverySchedule = dtMaster_Demand.Rows[0]["DeliverySchedule"].ToString();
                            objDOMaster_Demand.WarrantyTerms = dtMaster_Demand.Rows[0]["WarrantyTerms"].ToString();
                            objDOMaster_Demand.OrderDate = Convert.ToDateTime(dtMaster_Demand.Rows[0]["OrderDate"]);
                            objDOMaster_Demand.Status = "Approved";

                            objDOMaster_Demand.Flag = 2;//update
                            msg = "Record Updated Successfully...";
                            objDALMaster_Demand.Load(objDOMaster_Demand);
                            #endregion

                            #region for Demand_Item_Details...

                            #region delete all from Demand_Item_Details wrt OrderNo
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
                                objDODemand_Item_Details.Tax = Convert.ToDecimal( DGVItems["Tax", i].Value);
                                objDODemand_Item_Details.Cost = Convert.ToDecimal(DGVItems["Cost", i].Value);
                                objDODemand_Item_Details.Remarks = Convert.ToString(DGVItems["Remarks", i].Value);

                                objDODemand_Item_Details.Flag = 1;
                                objDALDemand_Item_Details.Load(objDODemand_Item_Details);
                            }
                            #endregion
                            #endregion

                            #region Insert into Procurement
                            objDOProcurement = new DOSpecalistHospitalSystem.DOProcurement();
                            objDALProcurement = new DALSpecalistHospitalSystem.DALProcurement();
                            objDOProcurement.ID = objDALProcurement.GetMaxCount();
                            objDOProcurement.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                            objDOProcurement.OrderNo = Convert.ToInt32(txtOrderNo.Text);
                            objDOProcurement.Bill_InvoiceNo = txtBillInvoiceNo.Text;
                            objDOProcurement.ReceivedBy = Convert.ToInt32(cmbReceivedBy.SelectedValue);
                            objDOProcurement.DeliveryDate = dtpDeliveryDate.Value;
                            objDOProcurement.Flag = 1;
                            objDALProcurement.Load(objDOProcurement);
                            #endregion


                            #region Not Needed [Insert/Update Issue_Item_Master Table..]
                            //for (int i = 0; i < DGVItems.Rows.Count-1; i++)
                            //{
                            //    #region Check whether it present or not...
                            //    objDOIssue_Item_Master = new DOSpecalistHospitalSystem.DOIssue_Item_Master();
                            //    objDALIssue_Item_Master = new DALSpecalistHospitalSystem.DALIssue_Item_Master();
                            //    objDOIssue_Item_Master.ItemName = DGVItems["ItemType", i].Value.ToString();//here ItemName is used as ItemType
                            //    objDOIssue_Item_Master.ItemDetails = DGVItems["ItemName", i].Value.ToString();//here ItemDetails is used as ItemName
                            //    objDOIssue_Item_Master.Flag=6;
                            //    DataTable dtIssue_Item_Master = objDALIssue_Item_Master.Load(objDOIssue_Item_Master).Tables[0];
                            //    #endregion

                            //    objDOIssue_Item_Master = new DOSpecalistHospitalSystem.DOIssue_Item_Master();
                            //    objDALIssue_Item_Master = new DALSpecalistHospitalSystem.DALIssue_Item_Master();

                            //    if (dtIssue_Item_Master.Rows.Count == 0)
                            //    {
                            //        //insert
                            //        objDOIssue_Item_Master.ID = objDALIssue_Item_Master.GetMaxCount();
                            //        objDOIssue_Item_Master.Flag = 1;   

                            //        //find ID of Type_Of_Services_For_Vendor
                            //        objDOType_Of_Services_For_Vendor=new DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor();
                            //        objDALType_Of_Services_For_Vendor=new DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor();
                            //        objDOType_Of_Services_For_Vendor.Name=DGVItems["ItemType", i].Value.ToString();
                            //        objDOType_Of_Services_For_Vendor.Flag=6;                                
                            //        DataTable dtType_Of_Services_For_Vendor=objDALType_Of_Services_For_Vendor.Load(objDOType_Of_Services_For_Vendor).Tables[0];                               

                            //        objDOIssue_Item_Master.ItemType=Convert.ToInt32(dtType_Of_Services_For_Vendor.Rows[0]["ID"]);
                            //        objDOIssue_Item_Master.ItemName = DGVItems["ItemName", i].Value.ToString();
                            //        objDOIssue_Item_Master.ItemDetails = DGVItems["ItemDetails", i].Value.ToString();
                            //        objDOIssue_Item_Master.TotalQtyPurchased=Convert.ToInt32(DGVItems["Quantity", i].Value);
                            //        objDOIssue_Item_Master.TotalQtyIssued = 0;
                            //        objDALIssue_Item_Master.Load(objDOIssue_Item_Master);
                            //    }
                            //    else
                            //    { 
                            //        //update
                            //        objDOIssue_Item_Master.ID = Convert.ToInt32(dtIssue_Item_Master.Rows[0]["ID"]);
                            //        objDOIssue_Item_Master.Flag = 2;

                            //        objDOIssue_Item_Master.ItemType = Convert.ToInt32(dtIssue_Item_Master.Rows[0]["ItemType"]);
                            //        objDOIssue_Item_Master.ItemName = dtIssue_Item_Master.Rows[0]["ItemName"].ToString();
                            //        objDOIssue_Item_Master.ItemDetails = dtIssue_Item_Master.Rows[0]["ItemDetails"].ToString();
                            //        objDOIssue_Item_Master.TotalQtyPurchased=Convert.ToInt32(dtIssue_Item_Master.Rows[0]["TotalQtyPurchased"])+Convert.ToInt32(DGVItems["Quantity", i].Value);
                            //        objDOIssue_Item_Master.TotalQtyIssued = Convert.ToInt32(dtIssue_Item_Master.Rows[0]["TotalQtyIssued"]);
                            //        objDALIssue_Item_Master.Load(objDOIssue_Item_Master);
                            //    }

                            //}
                            #endregion
                            MessageBox.Show(msg);

                            ClearAll();
                            this.Close();
                            }
                        }
                        else
                            MessageBox.Show("Please fill the remaining values :- " + must);
                    }
                    else
                    {
                        MessageBox.Show("Bill No. Already Present...");
                        txtBillInvoiceNo.Focus();
                    }
                    #endregion
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtOrderNo.Clear();
            txtBillInvoiceNo.Clear();
           
            dtpDeliveryDate.Value = DateTime.Now;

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
            decimal current_cell_rate = Convert.ToDecimal(DGVItems.CurrentRow.Cells["Rate"].Value);
            decimal current_cell_qty = Convert.ToDecimal(DGVItems.CurrentRow.Cells["Quantity"].Value);
            decimal current_cell_tax = Convert.ToDecimal(DGVItems.CurrentRow.Cells["Tax"].Value);

            decimal Total_Cost_Without_Tax = current_cell_rate * current_cell_qty;
            decimal Tax_Amount = Convert.ToDecimal((Total_Cost_Without_Tax * current_cell_tax / 100).ToString("0.00"));
            DGVItems["Cost", DGVItems.CurrentRow.Index].Value = Total_Cost_Without_Tax + Tax_Amount;
            FunCalculateTotalCost();

            
            //decimal Total_Cost_Without_Tax= Convert.ToInt32(DGVItems["Quantity", DGVItems.CurrentRow.Index].Value) * Convert.ToDecimal(DGVItems["Rate", DGVItems.CurrentRow.Index].Value);
            //decimal Tax_Amount = Convert.ToDecimal((Total_Cost_Without_Tax * Public_Tax / 100).ToString("0.00"));
            //DGVItems["Cost", DGVItems.CurrentRow.Index].Value = Total_Cost_Without_Tax+Tax_Amount;
            //FunCalculateTotalCost();
        }

        private void DGVItems_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if(IsLoaded==1)
                DGVItems.CurrentRow.Cells["Tax"].Value = Public_Tax;
        }

      
    }
}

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
    
    public partial class frmMaster_Demand : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;


        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DODemand_Item_Details objDODemand_Item_Details;
        DALSpecalistHospitalSystem.DALDemand_Item_Details objDALDemand_Item_Details;

        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

        public int single;
        public int selectedby;
        public bool Public_Update;        
        public int Public_OrderNo;
        private int IsLoaded;
        

        public frmMaster_Demand()
        {            
                InitializeComponent();
                dtpOrderDate.Value = System.DateTime.Now;                                        
        }

        public frmMaster_Demand(int OrderNo, bool Update, string Status)
        {
            try
            {
                InitializeComponent();
                Public_OrderNo = OrderNo;
                txtOrderNo.Text = Public_OrderNo.ToString();
                Public_Update = Update;
                if (Status != null)
                {
                    if (Status == "Approved")
                    {
                        btnSave.Enabled = false;

                        cmbCompanyName.Enabled = false;
                        DGVItems.Enabled = false;
                        txtBillToAddress.Enabled = false;
                        txtShipToAddress.Enabled = false;
                        txtTaxesExtra.Enabled = false;
                        cmbOctroiExtra.Enabled = false;
                        txtPaymentTerms.Enabled = false;
                        txtWarrantyTerms.Enabled = false;
                        txtDeliverySchedule.Enabled = false;
                        dtpOrderDate.Enabled = false;
                    }
                }
                #region fILL Combo

               

                //Company...
                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                objDOMaster_Vendor.Flag = 5;
                DataTable dtCompanyName = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                if (dtCompanyName.Rows.Count > 0)
                {
                    dtCompanyName.DefaultView.Sort = "Company/Firm_Name asc";
                    cmbCompanyName.DataSource = dtCompanyName;
                    cmbCompanyName.DisplayMember = "Company/Firm_Name";
                    cmbCompanyName.ValueMember = "ID";
                    
                }
                //cmbCompanyName.SelectedIndex = 1;


                //assign value
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                objDOMaster_Demand.OrderNo = Public_OrderNo;
                objDOMaster_Demand.Flag = 5;
                DataTable dtDemand = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                if(dtDemand.Rows.Count>0)
                    cmbCompanyName.SelectedValue = Convert.ToInt32(dtDemand.Rows[0]["VendorID"]);
                #endregion
             
                dtpOrderDate.Value = System.DateTime.Now;

                #region fill type of services...
                objDOType_Of_Services_For_Vendor =new DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor();
                objDALType_Of_Services_For_Vendor=new DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor();
                objDOType_Of_Services_For_Vendor.Flag=4;
                DataTable dtServices = objDALType_Of_Services_For_Vendor.Load(objDOType_Of_Services_For_Vendor).Tables[0];

                ItemType.DataSource = dtServices;
                ItemType.DisplayMember = "Name";
                ItemType.ValueMember = "ID";

                #endregion


                if (Public_Update)
                {
                    cmbCompanyName.Enabled = false;
                  
                    #region fill DGV wrt OrderNo
                    objDODemand_Item_Details = new DOSpecalistHospitalSystem.DODemand_Item_Details();
                    objDALDemand_Item_Details = new DALSpecalistHospitalSystem.DALDemand_Item_Details();
                    objDODemand_Item_Details.OrderNo = Public_OrderNo;
                    objDODemand_Item_Details.Flag = 7;
                    DataTable dtForDGV= objDALDemand_Item_Details.Load(objDODemand_Item_Details).Tables[0];
                  
                    DGVItems.Rows.Add( dtForDGV.Rows.Count);
                    

                    for (int i = 0; i < DGVItems.Rows.Count-1; i++)
                    {
                        DGVItems["ItemType", i].Value = Convert.ToInt32(dtForDGV.Rows[i]["ItemType"]);
                        DGVItems["ItemName", i].Value = dtForDGV.Rows[i]["ItemName"].ToString();
                        DGVItems["ItemDetails", i].Value = dtForDGV.Rows[i]["ItemDetails"].ToString();
                        DGVItems["Quantity", i].Value = dtForDGV.Rows[i]["Quantity"].ToString();
                        DGVItems["Rate", i].Value = dtForDGV.Rows[i]["Rate"].ToString();
                        DGVItems["Cost", i].Value = dtForDGV.Rows[i]["Cost"].ToString();
                        DGVItems["Remarks", i].Value = dtForDGV.Rows[i]["Remarks"].ToString();                  
                    }
                    FunCalculateTotalCost();
                    
                    #endregion

                    objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                    objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                    objDOMaster_Demand.OrderNo = Public_OrderNo;

                    objDOMaster_Demand.Flag = 5;
                    DataTable dt = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                        objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                        cmbCompanyName.SelectedValue=Convert.ToInt32(dt.Rows[0]["VendorID"]);
                        FillValueCmbVendor();

                        cmbOctroiExtra.Text=dt.Rows[0]["OctroiExtra"].ToString();
                        txtBillToAddress.Text = dt.Rows[0]["BillToAddress"].ToString();
                        txtShipToAddress.Text = dt.Rows[0]["ShipToAddress"].ToString();
                        txtTaxesExtra.Text = dt.Rows[0]["TaxesExtra"].ToString();
                        txtPaymentTerms.Text = dt.Rows[0]["PaymentTerms"].ToString();
                        txtDeliverySchedule.Text = dt.Rows[0]["DeliverySchedule"].ToString();
                        txtWarrantyTerms.Text = dt.Rows[0]["WarrantyTerms"].ToString();
                        dtpOrderDate.Value = Convert.ToDateTime(dt.Rows[0]["OrderDate"]);            

                    }

                }
                else
                {
                   
                }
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
                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here

                if (o.Flag_Save == true)
                {
                    dtpOrderDate.Value = o.dtAddedOn;
                    #region Message
                    string must = "";

                    if (txtBillToAddress.Text == "")
                    {
                        must = "Bill To Address";
                        txtBillToAddress.BackColor = Color.Salmon;
                    }
                    else
                        txtBillToAddress.BackColor = Color.White;



                    if (txtShipToAddress.Text == "")
                    {
                        must += " Ship To Address";
                        txtShipToAddress.BackColor = Color.Salmon;
                    }
                    else
                        txtShipToAddress.BackColor = Color.White;

                    if (txtTaxesExtra.Text == "")
                    {
                        must += " Taxes Extra";
                        txtTaxesExtra.BackColor = Color.Salmon;
                    }
                    else
                        txtTaxesExtra.BackColor = Color.White;

                    if (txtPaymentTerms.Text == "")
                    {
                        must += " Payment Terms";
                        txtPaymentTerms.BackColor = Color.Salmon;
                    }
                    else
                        txtPaymentTerms.BackColor = Color.White;

                    if (txtDeliverySchedule.Text == "")
                    {
                        must += " Delivery Schedule";
                        txtDeliverySchedule.BackColor = Color.Salmon;
                    }
                    else
                        txtDeliverySchedule.BackColor = Color.White;

                    if (txtWarrantyTerms.Text == "")
                    {
                        must += " Warranty Terms";
                        txtWarrantyTerms.BackColor = Color.Salmon;
                    }
                    else
                        txtWarrantyTerms.BackColor = Color.White;

                    #endregion Message
                    if (must == "")
                    {

                        objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                        objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();


                        string msg;
                        if (Public_Update == true)
                        {


                            objDOMaster_Demand.OrderNo = Public_OrderNo;
                            objDOMaster_Demand.Flag = 2;//update
                            msg = "Record Updated Successfully...";
                        }
                        else
                        {
                            objDOMaster_Demand.OrderNo = Public_OrderNo;
                            objDOMaster_Demand.Flag = 1;//insert
                            msg = "Record Added Successfully...";
                        }



                        #region Insert/Update table Master_Demand...


                        objDOMaster_Demand.VendorID = Convert.ToInt32(cmbCompanyName.SelectedValue);
                        objDOMaster_Demand.TotalCost = Convert.ToDecimal(lblTotalCost.Text);
                        objDOMaster_Demand.BillToAddress = txtBillToAddress.Text;
                        objDOMaster_Demand.ShipToAddress = txtShipToAddress.Text;
                        objDOMaster_Demand.TaxesExtra = Convert.ToDecimal(txtTaxesExtra.Text);
                        objDOMaster_Demand.OctroiExtra = cmbOctroiExtra.Text;
                        objDOMaster_Demand.PaymentTerms = txtPaymentTerms.Text;
                        objDOMaster_Demand.DeliverySchedule = txtDeliverySchedule.Text;
                        objDOMaster_Demand.WarrantyTerms = txtWarrantyTerms.Text;
                        objDOMaster_Demand.OrderDate = dtpOrderDate.Value;
                        objDOMaster_Demand.Status = "Pending";//Approved
                        objDALMaster_Demand.Load(objDOMaster_Demand);
                        #endregion

                        #region for Demand_Item_Details...

                        #region delete all wrt OrderNo
                        objDODemand_Item_Details = new DOSpecalistHospitalSystem.DODemand_Item_Details();
                        objDALDemand_Item_Details = new DALSpecalistHospitalSystem.DALDemand_Item_Details();
                        objDODemand_Item_Details.OrderNo = Public_OrderNo;
                        objDODemand_Item_Details.Flag = 6;
                        objDALDemand_Item_Details.Load(objDODemand_Item_Details);
                        #endregion
                        #region insert new values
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
                            objDODemand_Item_Details.Tax = Convert.ToDecimal(txtTaxesExtra.Text);
                            objDODemand_Item_Details.Cost = Convert.ToDecimal(DGVItems["Cost", i].Value);
                            objDODemand_Item_Details.Remarks = Convert.ToString(DGVItems["Remarks", i].Value);

                            objDODemand_Item_Details.Flag = 1;
                            objDALDemand_Item_Details.Load(objDODemand_Item_Details);
                        }
                        #endregion

                        #endregion
                        MessageBox.Show(msg);

                        btnPrintPO.Enabled = true;
                        //ClearAll();
                        //frmMaster_Demand o = new frmMaster_Demand();
                        //this.Close();
                        //o.Show();
                    }
                    else
                        MessageBox.Show("Please fill the remaining values :- " + must);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtOrderNo.Clear();
            txtCompanyOfcNo.Clear();
            txtCompanyAddress.Clear();
 	        txtBillToAddress.Clear();
            txtShipToAddress.Clear();            
            txtTaxesExtra.Clear();
            txtPaymentTerms.Clear();
            txtDeliverySchedule.Clear();
            txtWarrantyTerms.Clear();
            dtpOrderDate.Value = DateTime.Now;

        }
      


        private void FillValueCmbVendor()
        {
            try
            {
                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                objDOMaster_Vendor.ID = Convert.ToInt32(cmbCompanyName.SelectedValue);
                objDOMaster_Vendor.Flag = 4;
                DataTable dtVendor = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                if (dtVendor.Rows.Count > 0)
                {
                    txtCompanyAddress.Text = dtVendor.Rows[0]["OfficeAddress"].ToString();
                    txtCompanyMobileNo.Text = dtVendor.Rows[0]["MobileNo"].ToString();
                    txtCompanyOfcNo.Text = dtVendor.Rows[0]["OfficeTeleNo"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
           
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
                    //DGVItems["Cost", i].Value = (Convert.ToInt32(DGVItems["Quantity", i].Value) * Convert.ToDecimal(DGVItems["Rate", i].Value)).ToString("0.00");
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
            
            
            DGVItems["Cost", DGVItems.CurrentRow.Index].Value = (Convert.ToInt32(DGVItems["Quantity", DGVItems.CurrentRow.Index].Value) * Convert.ToDecimal(DGVItems["Rate", DGVItems.CurrentRow.Index].Value)).ToString("0.00");
                FunCalculateTotalCost();
            
        }

        private void btnPrintPO_Click(object sender, EventArgs e)
        {
            //print Report...
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                Purchase.rptMaster_Demand cryRpt = new Purchase.rptMaster_Demand();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;
                ////MY-PC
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

                cryRpt.SetParameterValue("OrderNo", Public_OrderNo);
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbCompanyName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {          
                if (IsLoaded == 1)
                {
                    FillValueCmbVendor();

                    #region fill type of services wrt VendorID...
                        objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                        objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                        objDOMaster_Vendor.ID = Convert.ToInt32(cmbCompanyName.SelectedValue);
                        objDOMaster_Vendor.Flag = 8;
                        DataTable dtServices = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];

                        ItemType.DataSource = dtServices;
                        ItemType.DisplayMember = "Name";
                        ItemType.ValueMember = "ID";
                    #endregion
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

     

    }
}

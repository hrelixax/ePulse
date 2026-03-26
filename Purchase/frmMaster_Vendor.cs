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
    
    public partial class frmMaster_Vendor : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

       

        public int single;
        public int selectedby;
        public bool Public_Update;        
        public int Public_ID;
        private int IsLoaded;
       

        public frmMaster_Vendor()
        {            
                InitializeComponent();
                dtpInServiceDate.Value = System.DateTime.Now;                                        
        }

        public frmMaster_Vendor(int ID,bool Update)
        {
            try
            {
                InitializeComponent();
               
                dtpInServiceDate.Value = System.DateTime.Now;
                Public_Update = Update;
                Public_ID = ID;
                #region fill type of services wrt VendorID...
                objDOType_Of_Services_For_Vendor = new DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor();
                objDALType_Of_Services_For_Vendor = new DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor();
                objDOType_Of_Services_For_Vendor.Flag = 4;
                DataTable dtServices = objDALType_Of_Services_For_Vendor.Load(objDOType_Of_Services_For_Vendor).Tables[0];

                
                object[] Array1=new object[dtServices.Rows.Count];
                for (int i = 0; i < dtServices.Rows.Count;i++ )
                    Array1[i] = dtServices.Rows[i]["Name"].ToString();
                chkTypeOfService.Items.AddRange(Array1);
                //chkTypeOfService..DataSource = dtServices;
                //ItemType.DisplayMember = "Name";
                //ItemType.ValueMember = "ID";

                #endregion
                #region  fill old values...
                if (Update)
                {
                    objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                    objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                    objDOMaster_Vendor.ID = Public_ID;
                    objDOMaster_Vendor.Flag = 4;
                    DataTable dt = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        txtID.Text = dt.Rows[0]["ID"].ToString();
                        txtCompanyFirmName.Text = dt.Rows[0]["Company/Firm_Name"].ToString();
                        txtProprietorName.Text = dt.Rows[0]["ProprietorName"].ToString();
                        txtOfficeAddress.Text = dt.Rows[0]["OfficeAddress"].ToString();
                        txtOfficeTeleNo.Text = dt.Rows[0]["OfficeTeleNo"].ToString();
                        txtOfficeFaxNo.Text = dt.Rows[0]["OfficeFaxNo"].ToString();
                        txtMobileNo.Text = dt.Rows[0]["MobileNo"].ToString();
                        txtWebsite.Text = dt.Rows[0]["Website"].ToString();
                        txtEmailID.Text = dt.Rows[0]["EmailID"].ToString();
                        txtChequeAddressee.Text = dt.Rows[0]["ChequeAddressee"].ToString();
                        dtpInServiceDate.Value = Convert.ToDateTime(dt.Rows[0]["InServiceDate"]);
                        cmbCreditPeriod.Text = dt.Rows[0]["CreditPeriod"].ToString();
                        cmbPaymentMode.Text = dt.Rows[0]["PaymentMode"].ToString();
                        chkTypeOfService.Text = dt.Rows[0]["TypeOfService"].ToString();

                        string s = dt.Rows[0]["TypeOfService"].ToString();

                        //string[] Arr = new string[20];
                        string[] Arr = s.Split(',');
                        //int i=0;
                        //foreach (char ch in s)
                        //{
                        //    if (ch == ',')
                        //        i++;
                        //    else
                        //        Arr[i] = Arr[i] + ch;
                        //}


                        //For cmbPaymentMode
                        foreach (string item in Arr)
                        {
                            if (item != null)
                                chkTypeOfService.SetItemChecked(chkTypeOfService.Items.IndexOf(item), true);
                            else
                                break;

                        }
                    }
                }
                #endregion
                else
                {                    
                    objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                    txtID.Text= objDALMaster_Vendor.GetMaxCount().ToString();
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
                #region Message
                string must = "";

                if (txtCompanyFirmName.Text == "")
                {
                    must = "Company/Firm Name";
                    txtCompanyFirmName.BackColor = Color.Salmon;
                }
                else
                    txtCompanyFirmName.BackColor = Color.White;

                if (txtProprietorName.Text == "")
                {
                    must += " Proprietor Name";
                    txtProprietorName.BackColor = Color.Salmon;
                }
                else
                    txtProprietorName.BackColor = Color.White;

                if (txtOfficeAddress.Text == "")
                {
                    must += " Office Address";
                    txtOfficeAddress.BackColor = Color.Salmon;
                }
                else
                    txtOfficeAddress.BackColor = Color.White;

                if (txtOfficeTeleNo.Text == "")
                {
                    must += " Office Tele No.";
                    txtOfficeTeleNo.BackColor = Color.Salmon;
                }
                else
                    txtOfficeTeleNo.BackColor = Color.White;

                if (txtOfficeFaxNo.Text == "")
                {
                    must += " Office Fax No.";
                    txtOfficeFaxNo.BackColor = Color.Salmon;
                }
                else
                    txtOfficeFaxNo.BackColor = Color.White;

                if (txtMobileNo.Text == "")
                {
                    must += " Mobile No.";
                    txtMobileNo.BackColor = Color.Salmon;
                }
                else
                    txtMobileNo.BackColor = Color.White;

                if (txtWebsite.Text == "")
                {
                    must += " Website";
                    txtWebsite.BackColor = Color.Salmon;
                }
                else
                    txtWebsite.BackColor = Color.White;

                if (txtEmailID.Text == "")
                {
                    must += " Email ID";
                    txtEmailID.BackColor = Color.Salmon;
                }
                else
                    txtEmailID.BackColor = Color.White;

                if (txtChequeAddressee.Text == "")
                {
                    must += " Cheque Addressee";
                    txtChequeAddressee.BackColor = Color.Salmon;
                }
                else
                    txtChequeAddressee.BackColor = Color.White;

                #endregion Message
                if (must == "")
                {
                    objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                    objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                    
                    string msg ;
                    if (Public_Update == true)
                    {
                        objDOMaster_Vendor.ID = Public_ID;
                        objDOMaster_Vendor.Flag = 2;//update
                        msg = "Record Updated Successfully...";
                    }
                    else
                    {
                        objDOMaster_Vendor.ID = objDALMaster_Vendor.GetMaxCount();
                        objDOMaster_Vendor.Flag = 1;//insert
                        msg = "Record Added Successfully...";
                    }

                    //remaing values...
                    objDOMaster_Vendor.Company_Firm_Name = txtCompanyFirmName.Text;
                    objDOMaster_Vendor.ProprietorName = txtProprietorName.Text;
                    objDOMaster_Vendor.OfficeAddress = txtOfficeAddress.Text;
                    objDOMaster_Vendor.OfficeTeleNo =txtOfficeTeleNo.Text;
                    objDOMaster_Vendor.OfficeFaxNo = txtOfficeFaxNo.Text;

                    string str="";
                    foreach (string s in chkTypeOfService.CheckedItems)
	                {
		                str=str+s+",";
	                }
                    str=str.Remove(str.Length - 1, 1);

                    objDOMaster_Vendor.TypeOfService = str;
                    objDOMaster_Vendor.MobileNo =txtMobileNo.Text;
                    objDOMaster_Vendor.Website= txtWebsite.Text;
                    objDOMaster_Vendor.EmailID = txtEmailID.Text;
                    objDOMaster_Vendor.CreditPeriod = cmbCreditPeriod.Text;
                    objDOMaster_Vendor.PaymentMode = cmbPaymentMode.Text;
                    objDOMaster_Vendor.ChequeAddressee = txtChequeAddressee.Text;
                    objDOMaster_Vendor.InServiceDate = dtpInServiceDate.Value;                    
                    objDALMaster_Vendor.Load(objDOMaster_Vendor);
                    MessageBox.Show(msg);
                                     
                    ClearAll();
                    //frmMaster_Vendor o = new frmMaster_Vendor(objDALMaster_Vendor.GetMaxCount(), false);
                    this.Close();
                    //o.Show();
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtCompanyFirmName.Clear();
            txtProprietorName.Clear();
            txtOfficeAddress.Clear();
 	        txtOfficeTeleNo.Clear();
            txtOfficeFaxNo.Clear();            
            txtMobileNo.Clear();
            txtWebsite.Clear();
            txtEmailID.Clear();
            txtChequeAddressee.Clear();
            dtpInServiceDate.Value = DateTime.Now;

            //cmbCreditPeriod.Text="";
            //cmbPaymentMode.Text="";
            for (int i = 0; i < chkTypeOfService.Items.Count;i++ )
            {
                chkTypeOfService.SetItemChecked(i, false);
            }
            
        }
      


      

        private void frmMaster_Employee_Load(object sender, EventArgs e)
        {         

            IsLoaded = 1;

            
        }

      
    }
}

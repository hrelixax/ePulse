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
    
    public partial class frmMaster_Collect_Items_From_Stations : Form
    {

       
        //----
        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

        DOSpecalistHospitalSystem.DODemand_Item_Details objDODemand_Item_Details;
        DALSpecalistHospitalSystem.DALDemand_Item_Details objDALDemand_Item_Details;

        DOSpecalistHospitalSystem.DOIssue_Item_Details objDOIssue_Item_Details;
        DALSpecalistHospitalSystem.DALIssue_Item_Details objDALIssue_Item_Details;

        DOSpecalistHospitalSystem.DOIssue_Stations_For_Purchase_Module objDOIssue_Stations_For_Purchase_Module;
        DALSpecalistHospitalSystem.DALIssue_Stations_For_Purchase_Module objDALIssue_Stations_For_Purchase_Module;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        public int single;
        public int selectedby;
        public bool Public_Update;        
        public int Public_OrderNo;
        private int IsLoaded;
        private int IsStationLoaded;
                    

        public frmMaster_Collect_Items_From_Stations()
        {            
                InitializeComponent();
                dtpCollectionDate.Value = System.DateTime.Now;

                #region fill ID
                    objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                    objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();
                    txtID.Text = objDALIssue_Item_Details.GetMaxCount().ToString() ;
                #endregion

                #region fill Stations

                    objDOIssue_Stations_For_Purchase_Module = new DOSpecalistHospitalSystem.DOIssue_Stations_For_Purchase_Module();
                    objDALIssue_Stations_For_Purchase_Module = new DALSpecalistHospitalSystem.DALIssue_Stations_For_Purchase_Module();
                    objDOIssue_Stations_For_Purchase_Module.Flag = 4;
                    DataTable dtIssueStations = objDALIssue_Stations_For_Purchase_Module.Load(objDOIssue_Stations_For_Purchase_Module).Tables[0];
                    dtIssueStations.DefaultView.Sort = "Name asc";
                    cmbFromStation.DataSource = dtIssueStations;
                    cmbFromStation.DisplayMember = "Name";
                    cmbFromStation.ValueMember = "ID";

                    #endregion

                                  

                #region fill ReceivedBy...
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee.Flag = 10;
                DataTable dtReceivedBy = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                dtReceivedBy.DefaultView.Sort = "Name asc";
                cmbHandedOverBy.DataSource = dtReceivedBy;
                cmbHandedOverBy.DisplayMember = "Name";
                cmbHandedOverBy.ValueMember = "EmpId";
            //dtReceivedBy.DefaultView.Sort="Name";
                #endregion

                #region fill Issuing Authority
              
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                
                objDOMaster_Employee.EmpId= Convert.ToInt32(Properties.Settings.Default.LoginEmpID);
                objDOMaster_Employee.Flag = 6;
                
                DataTable dtIssuingAuthority = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                dtIssuingAuthority.DefaultView.Sort = "Name asc";
                cmbCollectingAuthority.DataSource = dtIssuingAuthority;
                cmbCollectingAuthority.DisplayMember = "Name";
                cmbCollectingAuthority.ValueMember = "EmpId";
            //dtReceivedBy.DefaultView.Sort="Name";
              
            #endregion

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
                    #region Message
                    string must = "";

                    if (txtQtyIssued.Text == "")
                    {
                        must = "Qty To Be Collected";
                        txtQtyIssued.BackColor = Color.Salmon;
                    }
                    else
                        txtQtyIssued.BackColor = Color.White;

                    #endregion Message
                    if (must == "")
                    {

                        objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                        objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();

                        objDOIssue_Item_Details.ID = Convert.ToInt32(txtID.Text);
                        objDOIssue_Item_Details.IssueStationID = Convert.ToInt32(cmbFromStation.SelectedValue);
                        objDOIssue_Item_Details.ItemType = Convert.ToInt32(cmbItemType.SelectedValue);
                        objDOIssue_Item_Details.ItemName = cmbItemName.Text;
                        objDOIssue_Item_Details.Quantity = -Convert.ToInt32(txtQtyToBeCollected.Text);
                        objDOIssue_Item_Details.IssuedBy = Convert.ToInt32(cmbCollectingAuthority.SelectedValue);
                        objDOIssue_Item_Details.ReceivedBy = Convert.ToInt32(cmbHandedOverBy.SelectedValue);
                        objDOIssue_Item_Details.Remark = txtRemark.Text;
                        objDOIssue_Item_Details.IssueDate = o._dtAddedOn;//dtpCollectionDate.Value;
                        objDOIssue_Item_Details.Flag = 1;
                        objDALIssue_Item_Details.Load(objDOIssue_Item_Details);
                        MessageBox.Show("Record Inserted Successfully.");
                        this.Close();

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
            txtID.Clear();
           
            
            dtpCollectionDate.Value = DateTime.Now;

        }
      
        private void frmMaster_Demand_Load(object sender, EventArgs e)
        {
            IsLoaded = 1;
        }

        private void cmbItemType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsLoaded==1 && IsStationLoaded == 1)
            {
                #region fill Names of Item...
                objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();

                objDOIssue_Item_Details.ItemType = Convert.ToInt32(cmbItemType.SelectedValue);
                objDOIssue_Item_Details.Flag = 11;
                DataTable dtItemName = objDALIssue_Item_Details.Load(objDOIssue_Item_Details).Tables[0];

                cmbItemName.DataSource = dtItemName;
                cmbItemName.DisplayMember = "Name";
                cmbItemName.ValueMember = "Name";
                #endregion

                #region fill panel data
                Fun_Fill_Panel_Data();
                #endregion
            }
        }

        private void cmbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsLoaded == 1)
            {
                #region fill panel data
                Fun_Fill_Panel_Data();
                #endregion
            }
        }

        private void Fun_Fill_Panel_Data()
        {
            try
            {
                objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();

                objDOIssue_Item_Details.ItemType = Convert.ToInt32(cmbItemType.SelectedValue);
                objDOIssue_Item_Details.ItemName = Convert.ToString(cmbItemName.SelectedValue);
                objDOIssue_Item_Details.IssueStationID = Convert.ToInt32(cmbFromStation.SelectedValue);
                objDOIssue_Item_Details.Flag = 12;
                DataTable dtItemDetails = objDALIssue_Item_Details.Load(objDOIssue_Item_Details).Tables[0];
               
                txtQtyIssued.Text = dtItemDetails.Rows[0]["TotalQtyIssued"].ToString();
                if (txtQtyIssued.Text == "0")
                    txtQtyIssued.BackColor = Color.Salmon;
                else
                    txtQtyIssued.BackColor = Color.White;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtQtyToBeIssue_Leave(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(txtQtyToBeCollected.Text) > Convert.ToInt32(txtQtyIssued.Text)||Convert.ToInt32(txtQtyIssued.Text)==0)
                {
                    MessageBox.Show("Enter Quantity Less Than Or Equal To Issued Quantity...");
                    btnSave.Enabled = false;
                }
                else
                    btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbFromStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsLoaded == 1)
                {
                   
                    #region fill Types of Item...
                    objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                    objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();

                    objDOIssue_Item_Details.IssueStationID = Convert.ToInt32(cmbFromStation.SelectedValue);
                    objDOIssue_Item_Details.Flag = 10;
                    DataTable dtItemTypes = objDALIssue_Item_Details.Load(objDOIssue_Item_Details).Tables[0];
                    if (dtItemTypes.Rows.Count > 0)
                    {
                        cmbItemType.DataSource = dtItemTypes;
                        cmbItemType.DisplayMember = "Name";
                        cmbItemType.ValueMember = "ID";

                        IsStationLoaded = 1;
                    }
                    else
                    {
                        MessageBox.Show("Records Not Present...");
                        cmbItemType.DataSource = null;
                        cmbItemName.DataSource = null;
                        txtQtyIssued.Clear();
                        //cmbItemType.Enabled = false;
                        //cmbItemName.Enabled = false;
                    }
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

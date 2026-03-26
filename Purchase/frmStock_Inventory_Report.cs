using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Configuration;
namespace SpecalistHospitalSystem
{
    public partial class frmStock_Inventory_Report : Form
    {

        DOSpecalistHospitalSystem.DODemand_Item_Details objDODemand_Item_Details;
        DALSpecalistHospitalSystem.DALDemand_Item_Details objDALDemand_Item_Details;

        DOSpecalistHospitalSystem.DOIssue_Stations_For_Purchase_Module objDOIssue_Stations_For_Purchase_Module;
        DALSpecalistHospitalSystem.DALIssue_Stations_For_Purchase_Module objDALIssue_Stations_For_Purchase_Module;

        DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor objDOType_Of_Services_For_Vendor;
        DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor objDALType_Of_Services_For_Vendor;

        DOSpecalistHospitalSystem.DOIssue_Item_Details objDOIssue_Item_Details;
        DALSpecalistHospitalSystem.DALIssue_Item_Details objDALIssue_Item_Details;

        private int Public_Flag_For_Report;

        public frmStock_Inventory_Report()
        {
            try
            {
                InitializeComponent();

                Fun_Refresh();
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

      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                #region fro DGV
                objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();

                objDOIssue_Item_Details.ItemType=Convert.ToInt32( cmbItemType.SelectedValue);
                objDOIssue_Item_Details.IssueStationID = Convert.ToInt32(cmbStation.SelectedValue);

                #region set criteria...
                if (cmbStation.Text == "$$-----All-----$$" && cmbItemType.Text == "$$-----All-----$$")
                {
                    objDOIssue_Item_Details.Flag = 6;
                    Public_Flag_For_Report = 6;
                }
                else if (cmbStation.Text != "$$-----All-----$$" && cmbItemType.Text != "$$-----All-----$$")
                {
                    objDOIssue_Item_Details.Flag = 7;
                    Public_Flag_For_Report = 7;
                }
                else if (cmbStation.Text != "$$-----All-----$$")
                {
                    objDOIssue_Item_Details.Flag = 8;
                    Public_Flag_For_Report = 8;
                }
                else if (cmbItemType.Text != "$$-----All-----$$")
                {
                    objDOIssue_Item_Details.Flag = 9;
                    Public_Flag_For_Report = 9;
                }
                #endregion

                DataTable dtList = objDALIssue_Item_Details.Load(objDOIssue_Item_Details).Tables[0];

                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    dataGridView1.Columns["IssueStationID"].Visible = false;
                    dataGridView1.Columns["ItemType"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                    dataGridView1.DataSource = null;
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Fun_Refresh();
        }

        private void Fun_Refresh()
        {
            try
            {
                
                #region fill Types of Item...
                objDOType_Of_Services_For_Vendor = new DOSpecalistHospitalSystem.DOType_Of_Services_For_Vendor();
                objDALType_Of_Services_For_Vendor = new DALSpecalistHospitalSystem.DALType_Of_Services_For_Vendor();


                objDOType_Of_Services_For_Vendor.Flag = 4;
                DataTable dtServices = objDALType_Of_Services_For_Vendor.Load(objDOType_Of_Services_For_Vendor).Tables[0];

                if (dtServices.Rows.Count > 0)
                {
                    DataRow drr;
                    drr = dtServices.NewRow();
                    drr["ID"] = "0";
                    drr["Name"] = "$$-----All-----$$";
                    dtServices.Rows.Add(drr);

                    dtServices.DefaultView.Sort = "Name asc";

                    cmbItemType.DataSource = dtServices;
                    cmbItemType.DisplayMember = "Name";
                    cmbItemType.ValueMember = "ID";
                }

              
                #endregion

                #region fill Issue Stations

                objDOIssue_Stations_For_Purchase_Module = new DOSpecalistHospitalSystem.DOIssue_Stations_For_Purchase_Module();
                objDALIssue_Stations_For_Purchase_Module = new DALSpecalistHospitalSystem.DALIssue_Stations_For_Purchase_Module();
                objDOIssue_Stations_For_Purchase_Module.Flag = 4;
                DataTable dtIssueStations = objDALIssue_Stations_For_Purchase_Module.Load(objDOIssue_Stations_For_Purchase_Module).Tables[0];

                if (dtIssueStations.Rows.Count > 0)
                {
                    DataRow drr;
                    drr = dtIssueStations.NewRow();
                    drr["ID"] = "0";
                    drr["Name"] = "$$-----All-----$$";
                    dtIssueStations.Rows.Add(drr);

                    dtIssueStations.DefaultView.Sort = "Name asc";
                    
                    cmbStation.DataSource = dtIssueStations;
                    cmbStation.DisplayMember = "Name";
                    cmbStation.ValueMember = "ID";

                  
                }

                #endregion            

                #region fro DGV
                objDOIssue_Item_Details = new DOSpecalistHospitalSystem.DOIssue_Item_Details();
                objDALIssue_Item_Details = new DALSpecalistHospitalSystem.DALIssue_Item_Details();
                objDOIssue_Item_Details.Flag = 6;
                DataTable dtList = objDALIssue_Item_Details.Load(objDOIssue_Item_Details).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    dataGridView1.Columns["IssueStationID"].Visible = false;
                    dataGridView1.Columns["ItemType"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                    dataGridView1.DataSource = null;
                }
                #endregion

                Public_Flag_For_Report = 6;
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
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                Purchase.rptSrock_Inventory_Stock cryRpt = new Purchase.rptSrock_Inventory_Stock();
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

                cryRpt.SetParameterValue("@ID",0);
                #region set criteria...

                cryRpt.SetParameterValue("@IssueStationID", Convert.ToInt32(cmbStation.SelectedValue));
                    cryRpt.SetParameterValue("@ItemType", Convert.ToInt32(cmbItemType.SelectedValue));

                #endregion
                cryRpt.SetParameterValue("@ItemName",0);
                cryRpt.SetParameterValue("@Quantity",0);
                cryRpt.SetParameterValue("@IssuedBy",0);
                cryRpt.SetParameterValue("@ReceivedBy",0);
                cryRpt.SetParameterValue("@IssueDate",DateTime.Now);
                cryRpt.SetParameterValue("@Remark","");
                cryRpt.SetParameterValue("@Flag",Public_Flag_For_Report);
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
     
    }
}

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
    public partial class frmMaster_Demand_List : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        private string Public_Status;
      
        public frmMaster_Demand_List()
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
 
      
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int OrderNo = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OrderNo"].Value);
                frmMaster_Demand o = new frmMaster_Demand(OrderNo, true,Public_Status);
                //this.Close();
                o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            
        }

     
        private void btnCreateNew_Click(object sender, EventArgs e)
        {            
            objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
            frmMaster_Demand o = new frmMaster_Demand(objDALMaster_Demand.GetMaxCount(), false,Public_Status);
            this.Close();
            o.Show();
        }

        private void btnPrintALL_Click(object sender, EventArgs e)
        {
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
                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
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
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                if (cmbCompany.SelectedIndex == 0)
                {
                    objDOMaster_Demand.Status = cmbStatus.Text;
                    objDOMaster_Demand.Flag = 8;
                }
                else
                {
                    objDOMaster_Demand.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                    objDOMaster_Demand.Status = cmbStatus.Text;  
                    objDOMaster_Demand.Flag = 6;
                }

                DataTable dtList = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;                   
                    //dataGridView1.Columns["OrderNo"].Visible = false;
                    //dataGridView1.Columns["VendorID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                    dataGridView1.DataSource = null;
                }
                Public_Status = cmbStatus.Text;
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
                #region for combo
                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();

                objDOMaster_Vendor.Flag = 5;
                DataTable dt = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    DataRow drr;
                    drr = dt.NewRow();
                    drr["ID"] = "0";
                    drr["Company/Firm_Name"] = "$$-----All-----$$";
                    dt.Rows.Add(drr);

                    dt.DefaultView.Sort = "Company/Firm_Name asc";
                    cmbCompany.DataSource = dt;
                    cmbCompany.DisplayMember = "Company/Firm_Name";
                    cmbCompany.ValueMember = "ID";
                   

                }
                //cmbVendor.Text = "All";
                //-------------------------
                //adding SELF
                //dt.DefaultView.Sort = "ProprietorName asc";
                //DataRow drr;
                //drr = dt.NewRow();
                //drr["ID"] = "0";
                //drr["ProprietorName"] = "All";
                //dt.Rows.Add(drr);
                
                //-------------------------
                #endregion

                #region fro DGV
                objDOMaster_Demand = new DOSpecalistHospitalSystem.DOMaster_Demand();
                objDALMaster_Demand = new DALSpecalistHospitalSystem.DALMaster_Demand();
                objDOMaster_Demand.Flag = 7;//selecting all having status =pending
                DataTable dtList = objDALMaster_Demand.Load(objDOMaster_Demand).Tables[0];
                    if (dtList.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtList;
                        //dataGridView1.Columns["ID"].Visible = false;
                        //dataGridView1.Columns["VendorID"].Visible = false;
                    }
                    else
                    {
                        //MessageBox.Show("Record Not Present...");
                        dataGridView1.DataSource = null;
                    }
                #endregion

                cmbStatus.Text = "Pending";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
     
    }
}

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
    public partial class frmVendor_Payment_List : Form
    {

        DOSpecalistHospitalSystem.DOProcurement objDOProcurement;
        DALSpecalistHospitalSystem.DALProcurement objDALProcurement;

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;

        public frmVendor_Payment_List()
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
            int OrderNo = Convert.ToInt32(dataGridView1.CurrentRow.Cells["OrderNo"].Value);
            frmVendor_Payment o = new frmVendor_Payment(OrderNo);
            this.Close();
            o.Show();
           
            
        }

     
    

        private void btnPrintALL_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                //2 for Login to server
                Purchase.rptMaster_Vendor cryRpt = new Purchase.rptMaster_Vendor();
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
                objDOProcurement = new DOSpecalistHospitalSystem.DOProcurement();
                objDALProcurement = new DALSpecalistHospitalSystem.DALProcurement();

                if (Convert.ToInt32(cmbCompany.SelectedValue) == 0)
                    objDOProcurement.Flag = 8;
                else
                {
                    objDOProcurement.VendorID = Convert.ToInt32(cmbCompany.SelectedValue);
                    objDOProcurement.Flag = 9;
                }
                DataTable dtList = objDALProcurement.Load(objDOProcurement).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    //dataGridView1.Columns["ID"].Visible = false;
                    //dataGridView1.Columns["ReceivedBy"].Visible = false;
                    //dataGridView1.Columns["VendorID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                    dataGridView1.DataSource = null;
                }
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

                objDOMaster_Vendor.Flag =5;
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
                #endregion

                #region fro DGV
                objDOProcurement = new DOSpecalistHospitalSystem.DOProcurement();
                objDALProcurement = new DALSpecalistHospitalSystem.DALProcurement();
                objDOProcurement.Flag =8;//selecting all
                DataTable dtList = objDALProcurement.Load(objDOProcurement).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    //dataGridView1.Columns["ID"].Visible = false;
                    //dataGridView1.Columns["ReceivedBy"].Visible = false;
                    //dataGridView1.Columns["VendorID"].Visible = false;
                }
                else
                {
                    //MessageBox.Show("Record Not Present...");
                    dataGridView1.DataSource = null;
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
     
    }
}

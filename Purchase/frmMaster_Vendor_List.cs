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
    public partial class frmMaster_Vendor_List : Form
    {

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;


        private int Public_EmpID;
        public frmMaster_Vendor_List()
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
            int ID=Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            frmMaster_Vendor o = new frmMaster_Vendor(ID,true);
            this.Close();
            o.Show();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();

            frmMaster_Vendor o = new frmMaster_Vendor(objDALMaster_Vendor.GetMaxCount(), false);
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
                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                objDOMaster_Vendor.ProprietorName = txtSearch.Text;
                objDOMaster_Vendor.Flag = 6;
                DataTable dtList = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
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
                    objDOMaster_Vendor = new DOSpecalistHospitalSystem.DOMaster_Vendor();
                    objDALMaster_Vendor = new DALSpecalistHospitalSystem.DALMaster_Vendor();
                    objDOMaster_Vendor.Flag = 5;
                    DataTable dtList = objDALMaster_Vendor.Load(objDOMaster_Vendor).Tables[0];
                    if (dtList.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtList;
                    }
                    else
                    {
                        //MessageBox.Show("Record Not Present...");
                        dataGridView1.DataSource = null;
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        
     
    }
}

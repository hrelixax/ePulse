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
    public partial class frmMaster_Emergency_Charges : Form
    {
        DOSpecalistHospitalSystem.DOMaster_Emergency_Charges objDOMaster_Emergency_Charges;
        DALSpecalistHospitalSystem.DALMaster_Emergency_Charges objDALMaster_Emergency_Charges;

        public int selectedby;
        public int FLAG=0;
        public int ID_Public;

        public frmMaster_Emergency_Charges()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public frmMaster_Emergency_Charges(int ID, int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;
                FLAG = flag;//this is for updation in SAVE button

                objDOMaster_Emergency_Charges = new DOSpecalistHospitalSystem.DOMaster_Emergency_Charges();
                objDALMaster_Emergency_Charges = new DALSpecalistHospitalSystem.DALMaster_Emergency_Charges();

                objDOMaster_Emergency_Charges.ID = ID_Public;
                objDOMaster_Emergency_Charges.Flag = 4;
                DataTable dt = objDALMaster_Emergency_Charges.Load(objDOMaster_Emergency_Charges).Tables[0];
                
                txtID.Text = dt.Rows[0]["ID"].ToString();
                txtName.Text =dt.Rows[0]["Name"].ToString();
                txtCharges.Text = dt.Rows[0]["Charges"].ToString();

                int hh1=Convert.ToInt32(dt.Rows[0]["From_Time"]);
                int hh2 = Convert.ToInt32(dt.Rows[0]["To_Time"]);



                dtpFrom_Time.Value = Convert.ToDateTime("11/11/2011," + hh1 + ":00:00");
                dtpTo_Time.Value = Convert.ToDateTime("11/11/2011," + hh2 + ":00:00");                                                
            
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

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            string msg;
            objDOMaster_Emergency_Charges = new DOSpecalistHospitalSystem.DOMaster_Emergency_Charges();
            objDALMaster_Emergency_Charges = new DALSpecalistHospitalSystem.DALMaster_Emergency_Charges();
            if (FLAG == 0)//add new 
            {
                objDOMaster_Emergency_Charges.ID = Convert.ToInt32(objDALMaster_Emergency_Charges.GetMaxCount());
                objDOMaster_Emergency_Charges.Flag = 1;
                msg = "Record Added Successfully.";
            }
            else //update
            {
                objDOMaster_Emergency_Charges.ID = ID_Public;
                objDOMaster_Emergency_Charges.Flag = 2;
                msg = "Record Updated Successfully.";
            }

            objDOMaster_Emergency_Charges.Name = txtName.Text;
            objDOMaster_Emergency_Charges.Charges = Convert.ToDecimal(txtCharges.Text);
            objDOMaster_Emergency_Charges.From_Time = dtpFrom_Time.Value.Hour;
            objDOMaster_Emergency_Charges.To_Time = dtpTo_Time.Value.Hour;


            objDALMaster_Emergency_Charges.Load(objDOMaster_Emergency_Charges);
            MessageBox.Show(msg);
            ClearAll();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOMaster_Emergency_Charges = new DOSpecalistHospitalSystem.DOMaster_Emergency_Charges();
                objDALMaster_Emergency_Charges = new DALSpecalistHospitalSystem.DALMaster_Emergency_Charges();
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Name
                    {
                        objDOMaster_Emergency_Charges.Name = txtSearch.Text;
                        objDOMaster_Emergency_Charges.Flag = 6;
                    }
                    else//By PatientId
                    {
                        objDOMaster_Emergency_Charges.ID = Convert.ToInt32(txtSearch.Text);
                        objDOMaster_Emergency_Charges.Flag = 4;
                    }

                    DataTable dt = objDALMaster_Emergency_Charges.Load(objDOMaster_Emergency_Charges).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchEmergency_Charges o = new frmSearchEmergency_Charges(dt);
                        o.Show();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Emergency_Charges cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Emergency_Charges();
            TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
            TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
            ConnectionInfo crConnectionInfo = new ConnectionInfo();
            Tables CrTables;

            //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
            //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //crConnectionInfo.UserID = "SSH1";
            //crConnectionInfo.Password = "SSH1";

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
            //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
            Reports.Master_Reports.frm_Report_Viewer_For_All_Masters obj = new SpecalistHospitalSystem.Reports.Master_Reports.frm_Report_Viewer_For_All_Masters();

            obj.crystalReportViewer1.ReportSource = cryRpt;
            obj.Refresh();
            obj.Show();
            //Printing directly.
            //cryRpt.PrintToPrinter(1, false, 1, 2);
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            objDOMaster_Emergency_Charges = new DOSpecalistHospitalSystem.DOMaster_Emergency_Charges();
            objDALMaster_Emergency_Charges = new DALSpecalistHospitalSystem.DALMaster_Emergency_Charges();
            txtID.Text = objDALMaster_Emergency_Charges.GetMaxCount().ToString();
            FLAG = 0;
        }
        private void ClearAll()
        {
            txtID.Clear();
            txtName.Clear();
            txtCharges.Clear();
            txtSearch.Clear();
        }
    }
}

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
    public partial class frmMaster_RoomSegment : Form
    {
        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;
       

        public int selectedby;
        public int update = 0;
        public int ID_Public;

        public frmMaster_RoomSegment()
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
        public frmMaster_RoomSegment(int ID, int flag)//for update
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;

                objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                

                
                update = flag;
                objDORoomSegment.ID = ID;
                objDORoomSegment.Flag = 5;
                DataTable dtRoomSegment = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                
                
                txtID.Text = dtRoomSegment.Rows[0]["ID"].ToString();
                txtName.Text = dtRoomSegment.Rows[0]["Name"].ToString();
                txtCharge.Text = dtRoomSegment.Rows[0]["Charge"].ToString();
                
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

        private void frmMaster_RoomSegment_Load(object sender, EventArgs e)
        {
            try
            {
               
       
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string must = "";
       
                if (txtID.Text == "")
                {
                    must += " ID";
                    txtID.BackColor = Color.Salmon;
                }
                else
                    txtID.BackColor = Color.White;
                if (txtName.Text == "")
                {
                    must += " Name";
                    txtName.BackColor = Color.Salmon;
                }
                else
                    txtName.BackColor = Color.White;
                
                
                if (txtCharge.Text == "")
                {
                    must += " Charge";
                    txtCharge.BackColor = Color.Salmon;
                }
                else
                    txtCharge.BackColor = Color.White;

                if (must == "")
                {                    
                    
                    objDORoomSegment.Name = txtName.Text;                    
                    objDORoomSegment.Charge = Convert.ToDecimal(txtCharge.Text);                    

                    if (update == 1)
                    {
                        objDORoomSegment.ID = ID_Public;
                        objDORoomSegment.Flag = 2;
                        MessageBox.Show("Record Updated Successfully...");
                    }
                    else
                    {
                        int MaxCount = Convert.ToInt32(objDALRoomSegment.GetMaxCount());
                        objDORoomSegment.ID = MaxCount;
                        objDORoomSegment.Flag = 1;
                        MessageBox.Show("Record Added Successfully...");
                    }


                    objDALRoomSegment.Load(objDORoomSegment);
                    ClearAll();
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void ClearAll()
        {
            txtID.Clear();
            txtName.Clear();
            txtCharge.Clear();
            //clear all fields
        }
        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                    objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                    if (selectedby == 0)
                    {
                        objDORoomSegment.Name = txtSearch.Text;
                        objDORoomSegment.Flag = 6;
                    }
                    else
                    {
                        objDORoomSegment.ID = Convert.ToInt32(txtSearch.Text);
                        objDORoomSegment.Flag = 5;
                    }
                    DataTable dt = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmSearchRoomSegment o = new frmSearchRoomSegment(dt);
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

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrintAll_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //IPD.IPDReports.rptProvisionalBill cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptProvisionalBill();
            Reports.Master_Reports.rptMaster_Room_Segment cryRpt = new SpecalistHospitalSystem.Reports.Master_Reports.rptMaster_Room_Segment();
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
    }
}

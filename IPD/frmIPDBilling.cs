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
    public partial class frmIPDBilling : Form
    {
        public int selectedby;
        public int flag_update_checked;
        public int flag_SP;
        public string RelativeFName;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        public DataTable dt;
        
        public int IPDPId;

        public frmIPDBilling()
        {
            try
            {
                InitializeComponent();
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.Flag = 5;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dt.DefaultView.Sort = "AdmissionDate desc";
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView1.Columns["IsCheck"].Visible = false;                
                dataGridView1.Columns["ConsultantName"].Visible = false;
                flag_SP = 5;
                RelativeFName = "";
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

  

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if (selectedby == 0)
                txtSearch.Visible = true;
            else if (selectedby == 1)
                txtSearch.Visible = false;           
        }

      

        private void frmIPDBilling_Load(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            
            dt.DefaultView.Sort="AdmissionDate desc";
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;

            flag_SP = 5;
            RelativeFName = "";
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {           
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//By Name
                {
                    objDOPatientIPD.RelativeFName = txtSearch.Text;
                    objDOPatientIPD.Flag = 6;
                    flag_update_checked = 0;
                    flag_SP = 6;
                    RelativeFName = txtSearch.Text;
                }
                else if (selectedby == 1)//By Checked Only
                {
                    //objDOPatientIPD.Flag = 7;
                    //flag_update_checked = 1;
                    //flag_SP = 7;
                    //RelativeFName = "";
                }
                DataTable dt1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                if (dt1.Rows.Count != 0)
                {
                    
                    dt1.DefaultView.Sort = "AdmissionDate desc";
                    dataGridView1.DataSource = dt1;
                    //disable columns
                    dataGridView1.Columns["PatientIPDID"].Visible = false;
                    dataGridView1.Columns["PatientId"].Visible = false;
                    dataGridView1.Columns["IsCheck"].Visible = false;

                }
                else
                {
                    MessageBox.Show("Record Is Not Present!!!");
                    dataGridView1.DataSource = null;
                }
            }
        }

       

      


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmIPDBilling_Load(sender ,e);
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                

                   frmrptIPDSummary o = new frmrptIPDSummary();

                    //-----------------
                    //2 for Login to server
                    IPD.IPDReports.rptIPDBilling cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDBilling();
                    //Reports.rptLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.Reports.rptLabPaymentReceipt();
                    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                    Tables CrTables;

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
                    //-----------------
                    // assign DS to Report
                   
                    
                    #region
                    //pass default values [only flag is IMP]
                        cryRpt.SetParameterValue("@Flag", flag_SP);
                        cryRpt.SetParameterValue("@PatientIPDID", "");    
                        cryRpt.SetParameterValue("@PatientId", 0);
                        cryRpt.SetParameterValue("@AdmissionDate", DateTime.Now);
                        cryRpt.SetParameterValue("@DischargeDate", DateTime.Now);
                        cryRpt.SetParameterValue("@RelativeFName", txtSearch.Text);
                        cryRpt.SetParameterValue("@RelativeMName", "");
                        cryRpt.SetParameterValue("@RelativeLName", "");
                        cryRpt.SetParameterValue("@Relation", "");
                        cryRpt.SetParameterValue("@RelativeTeleNo", 0);
                        cryRpt.SetParameterValue("@AdmissionType", 0);
                        cryRpt.SetParameterValue("@RoomSegmentID", 0);
                        cryRpt.SetParameterValue("@BedNo", 0);
                        cryRpt.SetParameterValue("@ConsultantID", 0);
                        cryRpt.SetParameterValue("@IsCheck", 0);
                        cryRpt.SetParameterValue("@FollowUpDate", DateTime.Now);
                

                //end default
                    #endregion
                //view here
                    //cryRpt.RecordSelectionFormula = "";
                    o.crystalReportViewer1.ReportSource = cryRpt;
                    
                    o.Show();
              
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            IPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
            frmFillIPDBilling o = new frmFillIPDBilling(IPDPId);
            o.Show();
        }

      
    }
}

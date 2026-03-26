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
using System.Collections;
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmUpdatePatientStatus : Form
    {
        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        

   

        public frmUpdatePatientStatus()
        {
            try
            {
                InitializeComponent();
                Load_All();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        public void Load_All()
        {

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 16;

            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dt.Rows.Count > 0)
            {
                dgvPatientStatus.DataSource = dt;

                ////for hiding 
                dgvPatientStatus.Columns["PatientIPDID"].Visible = false;
                //dataGridView1.Columns["PatientId"].Visible = false;
                //dataGridView1.Columns["AdmissionDate"].Visible = false;
                //dataGridView1.Columns["RoomSegment"].Visible = false;
                //dataGridView1.Columns["BedNo"].Visible = false;
                //dataGridView1.Columns["ConsultantName"].Visible = false; 
                //dataGridView1.Columns["RefDocName"].Visible = false;
                //dataGridView1.Columns["TotalAmount"].Visible = false;
                //dataGridView1.Columns["Paid"].Visible = false;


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

       


        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.RelativeFName = txtSearch.Text;//here relativeFName is used as PatientName 
            objDOPatientIPD.Flag = 17;
            DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dtnew.Rows.Count != 0)
            {
                dgvPatientStatus.DataSource = dtnew;

                //dataGridView1.Columns["PatientIPDID"].Visible = false;
                //dataGridView1.Columns["PatientId"].Visible = false;
                //dataGridView1.Columns["AdmissionDate"].Visible = false;
                //dataGridView1.Columns["RoomSegment"].Visible = false;
                //dataGridView1.Columns["BedNo"].Visible = false;
                //dataGridView1.Columns["ConsultantName"].Visible = false; 
                //dataGridView1.Columns["ReferredBy"].Visible = false;
                //dataGridView1.Columns["TotalAmount"].Visible = false;
                //dataGridView1.Columns["Paid"].Visible = false;

              
            }
            else
            {
                dgvPatientStatus.DataSource = null;
                txtSearch.Clear();
                MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            Load_All();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //2 for Login to server
            //Reports.rptIPDPatientInfoList cryRpt = new Reports.rptIPDPatientInfoList();
            IPD.IPDReports.rptIPDPatientInfoList1 cryRpt = new IPD.IPDReports.rptIPDPatientInfoList1();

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



            frmrptLabPaymentReceipt obj = new frmrptLabPaymentReceipt();
            
            obj.crystalReportViewer1.ReportSource = cryRpt;
            obj.Refresh();
            obj.Show();
        }

       

        private void frmSearchPatient_Load(object sender, EventArgs e)
        {
            #region Auto Complete Property
            //ArrayList ListArray = new ArrayList();
            //objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            //objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            //objDOPatientIPD.Flag = 5;
            //DataTable dtL = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            //for (int i = 0; i < dtL.Rows.Count; i++)
            //    namesCollection.Add(dtL.Rows[i]["PatientName"].ToString());

            //txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            //txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            //txtSearch.AutoCompleteCustomSource = namesCollection;
            #endregion
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Status;

                objDOPatientIPD= new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                for (int i = 0; i < dgvPatientStatus.Rows.Count; i++)
                {
                    if (Convert.ToBoolean(dgvPatientStatus["IsCheck", i].Value) == false)
                        Status = 0;
                    else
                        Status = 1;

                    objDOPatientIPD.PatientIPDID = Convert.ToInt32(dgvPatientStatus["PatientIPDID", i].Value);
                    objDOPatientIPD.Flag = 4;
                    DataTable dtPatietn_Status=objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    Update_Status(dtPatietn_Status, Convert.ToInt32(dgvPatientStatus["PatientIPDID", i].Value),Status);
                    
                }
                MessageBox.Show("Record Updated Successfully...");
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void Update_Status(DataTable dtPatietn_Status, int PatientIPDID,int Status)
        {
            try
            {
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                
                
                objDOPatientIPD.PatientId=Convert.ToInt32(dtPatietn_Status.Rows[0]["PatientId"]);
                objDOPatientIPD.PatientIPDID = PatientIPDID;

                objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatietn_Status.Rows[0]["AdmissionDate"]);
                objDOPatientIPD.DischargeDate = Convert.ToDateTime(dtPatietn_Status.Rows[0]["DischargeDate"]);

                objDOPatientIPD.RelativeFName =dtPatietn_Status.Rows[0]["RelativeFName"].ToString();
                objDOPatientIPD.RelativeMName = dtPatietn_Status.Rows[0]["RelativeMName"].ToString();
                objDOPatientIPD.RelativeLName = dtPatietn_Status.Rows[0]["RelativeLName"].ToString();
                
                objDOPatientIPD.RelativeTeleNo = dtPatietn_Status.Rows[0]["RelativeTeleNo"].ToString();                
                objDOPatientIPD.Relation = dtPatietn_Status.Rows[0]["Relation"].ToString();

                objDOPatientIPD.AdmissionType = Convert.ToInt32(dtPatietn_Status.Rows[0]["AdmissionType"]);
                objDOPatientIPD.RoomSegmentID = Convert.ToInt32(dtPatietn_Status.Rows[0]["RoomSegmentID"]);
                
                objDOPatientIPD.BedNo = Convert.ToInt32(dtPatietn_Status.Rows[0]["BedNo"]);
                objDOPatientIPD.ConsultantID = Convert.ToInt32(dtPatietn_Status.Rows[0]["ConsultantID"]);
                objDOPatientIPD.Mediclaim = Convert.ToString(dtPatietn_Status.Rows[0]["Mediclaim"]);

                objDOPatientIPD.IsCheck = Status;
                objDOPatientIPD.FollowUpDate = Convert.ToDateTime(dtPatietn_Status.Rows[0]["FollowUpDate"]);
                objDOPatientIPD.PatientIPDIDWithSr = Convert.ToString(dtPatietn_Status.Rows[0]["PatientIPDIDWithSr"]);

                objDOPatientIPD.Flag =2;
                objDALPatientIPD.Load(objDOPatientIPD);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvPatientStatus_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
     
    }
}

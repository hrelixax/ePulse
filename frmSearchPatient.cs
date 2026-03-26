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
    public partial class frmSearchPatient : Form
    {
        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        

        public int Patient_Id;
        public int FLAG = 0;

        public frmSearchPatient(DataTable dt,string strHeading)
        {
            try
            {
                InitializeComponent();

                this.Text = strHeading;
                lblSubHead.Text = "Search Patient";

                dataGridView1.DataSource = dt;

                
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                ////for hiding DischargeDate
                //dataGridView1.Columns["DischargeDate"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public frmSearchPatient(DataTable dt, int flag, string strHeading, string strSubHeading)//flag==1 for , from IPD registration
        {                                              //flag=11 for , IPD registration Only
            try
            {
                InitializeComponent();
                this.Text = strHeading;
                lblSubHead.Text = strSubHeading;

                dataGridView1.DataSource = dt;

                FLAG = flag;
                //for hiding PatientIPDID
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;


                //----------------------
                if (FLAG == 11)
                {
                    btnPrint.Visible = false;
                    lblSearch.Visible = false;
                    txtSearch.Visible = false;
                    btnSearch.Visible = false;
                    btnRefresh.Visible = false;
                    label2.Visible = false;
                }
                if (FLAG == 1)
                {
                    dataGridView1.Columns["IsCheck"].Visible = false;                    
                }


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

       


        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.RelativeFName = txtSearch.Text;//here relativeFName is used as PatientName 
            objDOPatientIPD.Flag = 6;
            DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dtnew.Rows.Count != 0)
                dataGridView1.DataSource = dtnew;
            else
            {
                dataGridView1.DataSource = null;
                txtSearch.Clear();
                MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

            objDOPatientIPD.Flag = 5;
            DataTable dtnew = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            if (dtnew.Rows.Count != 0)
            {
                dataGridView1.DataSource = dtnew;

                //for hiding PatientIPDID
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                ////for hiding DischargeDate
                //dataGridView1.Columns["DischargeDate"].Visible = false;
            }
            else
            {
                dataGridView1.DataSource = null;
                txtSearch.Clear();
                MessageBox.Show("Record Is Not Present!!!");
            }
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //for IPD
                // Patient_Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);



                if (FLAG == 0)//for PatientOPD registration
                {
                    //for OPD
                    Patient_Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);

                    frmRegistration o = new frmRegistration(Patient_Id, true);//here '1' is for update patient inrto
                    o.Show();
                    this.Close();
                }
                else if (FLAG == 1)//for PatientIPD registration
                {
                    int Patient_IPDID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);

                    frmIPDRegistration obj = new frmIPDRegistration(Patient_IPDID, 1);//here '1' is for update patient inrto
                    obj.ShowDialog();
                }
                else if (FLAG == 11)//for IPD registration only
                {
                    int Patient_IPDID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);

                    frmIPDRegistration o = new frmIPDRegistration(Patient_IPDID, 11);//
                    o.Show();
                }

                //this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmSearchPatient_Load(object sender, EventArgs e)
        {
            #region Auto Complete Property
            ArrayList ListArray = new ArrayList();
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;
            DataTable dtL = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            for (int i = 0; i < dtL.Rows.Count; i++)
                namesCollection.Add(dtL.Rows[i]["PatientName"].ToString());

            txtSearch.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtSearch.AutoCompleteCustomSource = namesCollection;
            #endregion
        }
         
      

        
     
    }
}

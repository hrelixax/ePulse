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
    public partial class frmOPDSummary : Form
    {
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        
        DOSpecalistHospitalSystem.DOMaster_Consultant objDOMaster_Consultant;
        DALSpecalistHospitalSystem.DALMaster_Consultant objDALMaster_Consultant;
              
        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;
      

        public int selectedby;
        public DataTable dt1;
        public int Public_Flag_For_Rpt;

        public frmOPDSummary()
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

      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();

                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();

                string From_Date = dtpFromDate.Value.ToString();
                string To_Date = dtpToDate.Value.ToString();

                if (cmbSearchBy.Text == "Select Here")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Between Dates
                    {
                        From_Date = dtpFromDate.Value.ToString();
                        To_Date = dtpToDate.Value.ToString();
                        objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                        objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date
                        objDOPatientOPD.Flag = 18;
                        Public_Flag_For_Rpt = 18;

                        dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                        if (dt1.Rows.Count != 0)
                        {
                            dataGridView1.DataSource = dt1;
                            //for hiding PatientId
                            dataGridView1.Columns["PatientId"].Visible = false;
                            dataGridView1.Columns["PatientOPDId"].Visible = false;
                            dataGridView1.Columns["AddedOn"].Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("Record Is Not Present!!!");
                            dataGridView1.DataSource = null;
                        }
                    }

                    else if (selectedby == 1)//By Consultant Name
                    {
                        objDOPatientOPD.Summary = cmbSelectName.Text;//here @Summary is used as ConsultantName	
                        objDOPatientOPD.Flag = 20;
                        Public_Flag_For_Rpt = 20;

                        objDOPatientOPD.Summary = cmbSelectName.Text + "," + From_Date;//here summary is used as From_Date
                        objDOPatientOPD.Treatement= To_Date;//here treatement is used as To_Date

                        if (Convert.ToInt32(cmbSelectName.SelectedValue) == 0)
                        {
                            MessageBox.Show("Please Select Name.");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                            if (dt1.Rows.Count != 0)
                            {
                                dataGridView1.DataSource = dt1;
                                //for hiding PatientOPDId
                                dataGridView1.Columns["PatientOPDId"].Visible = false;
                                //for hiding PatientId
                                dataGridView1.Columns["PatientId"].Visible = false;
                                dataGridView1.Columns["AddedOn"].Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");
                                dataGridView1.DataSource = null;
                            }
                        }
                    }
                    else if (selectedby == 2)//By Referred Doctor Name
                    {
                        if (Convert.ToInt32(cmbSelectName.SelectedValue) == 0)
                        {
                            MessageBox.Show("Please Select Name.");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            objDOPatientOPD.Summary = cmbSelectName.Text;//here @Summary is used as RefDocName
                            objDOPatientOPD.Flag = 21;
                            Public_Flag_For_Rpt = 21;

                            objDOPatientOPD.Summary = cmbSelectName.Text+","+ From_Date;//here summary is used as From_Date
                            objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date

                            dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                            if (dt1.Rows.Count != 0)
                            {
                                dataGridView1.DataSource = dt1;
                                //for hiding PatientId
                                dataGridView1.Columns["PatientId"].Visible = false;
                                dataGridView1.Columns["AddedOn"].Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("Record Is Not Present!!!");
                                dataGridView1.DataSource = null;
                            }
                        }
                    }
                  
                }        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
                frmrptIPDSummary o = new frmrptIPDSummary();
                Reports.rptOPDSummary cro = new SpecalistHospitalSystem.Reports.rptOPDSummary();
                //-----------------
                //2 for Login to server
                Reports.rptOPDSummary cryRpt = new SpecalistHospitalSystem.Reports.rptOPDSummary();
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

                //cryRpt.SetDataSource(dt1);
                cryRpt.SetParameterValue("FromDate", dtpFromDate.Value.ToString());
                cryRpt.SetParameterValue("ToDate", dtpToDate.Value.ToString());
                cryRpt.SetParameterValue("Name", cmbSelectName.Text);
                cryRpt.SetParameterValue("Flag", Public_Flag_For_Rpt);

                o.crystalReportViewer1.ReportSource = cryRpt;
                o.Show();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            cmbSearchBy.Text = "Select Criteria Here";
            cmbSelectName.Text = "";
            lblTo.Visible = false;
            dtpFromDate.Visible = false;
            dtpToDate.Visible = false;
            cmbSelectName.Visible = true;

        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objDALMaster_Consultant = new DALSpecalistHospitalSystem.DALMaster_Consultant();
                objDOMaster_Consultant = new DOSpecalistHospitalSystem.DOMaster_Consultant();

                objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
                objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();

                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                if (selectedby == 0)//By Between Dates
                {
                    lblSelectName.Visible = false;
                    cmbSelectName.Visible = false;

                }
                else if (selectedby == 1)//By Consultant Name
                {
                    lblSelectName.Visible = true;
                    cmbSelectName.Visible = true;

                    //lblTo.Visible = false;
                    //dtpFromDate.Visible = false;
                    //dtpToDate.Visible = false;
                    //cmbCriteria.Visible = true;
                    //filling combo
                    objDOMaster_Consultant.Flag = 4;
                    DataTable dt = objDALMaster_Consultant.Load(objDOMaster_Consultant).Tables[0];
                    //-------------------------
                    //adding SELECT

                    DataRow drr;
                    drr = dt.NewRow();
                    drr["ConsultantID"] = "0";
                    drr["Name"] = "Select Name";
                    dt.Rows.Add(drr);
                    dt.DefaultView.Sort = "ConsultantID asc";

                    //-------------------------
                    cmbSelectName.DataSource = dt;
                    cmbSelectName.DisplayMember = "Name";
                    cmbSelectName.ValueMember = "ConsultantID";
                }
                else if (selectedby == 2)//By Referred Doctor Name
                {
                    lblSelectName.Visible = true;
                    cmbSelectName.Visible = true;

                    //lblTo.Visible = false;
                    //dtpFromDate.Visible = false;
                    //dtpToDate.Visible = false;
                    //cmbCriteria.Visible = true;
                    //filling combo
                    objDOMaster_ReferredDoc.Flag = 4;
                    DataTable dt2 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];
                    //-------------------------
                    //adding SELECT

                    DataRow drr;
                    drr = dt2.NewRow();
                    //drr["RefDocId"] = "0";
                    //drr["Name"] = "Select Name";
                    //dt2.Rows.Add(drr);
                    //dt2.DefaultView.Sort = "RefDocId asc";
                    dt2.DefaultView.Sort = "Name asc";
                    //-------------------------
                    cmbSelectName.DataSource = dt2;
                    cmbSelectName.DisplayMember = "Name";
                    cmbSelectName.ValueMember = "RefDocId";
                }
               
                
                   
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

   

        private void frmOPDSummary_Load(object sender, EventArgs e)
        {
            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

     

     

         
    
    }
}

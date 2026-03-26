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
    public partial class frmOPDDoctor : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;
        public int OPDPId;
        public int Patient_ID_Public;
      
        public frmOPDDoctor()
        {
            try
            {
                InitializeComponent();
                //Timer timer = new Timer();
                //timer.Interval = (10 * 1000); // 10 secs
                //timer.Tick += new EventHandler(timer1_Tick);
                //timer.Start();

                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;

                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                
                objDOPatientOPD.Flag = 37;
                DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                dt.DefaultView.Sort = "PatientOPDId desc";
                dataGridView1.DataSource = dt;

                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();


               
                
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;

                dataGridView1.Columns["consultantId"].Visible = false;
                dataGridView1.Columns["ReferredId"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;
                dataGridView1.Columns["PId"].Visible = false;
                dataGridView1.Columns["City"].Visible = false;
                dataGridView1.Columns["State"].Visible = false;
                dataGridView1.Columns["Purpose"].Visible = false;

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

     

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0)
            {
                Reports.OPDPaperWaiting cryRptNew = new Reports.OPDPaperWaiting();


                TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                Tables CrTablesNew;
                crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                CrTablesNew = cryRptNew.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                {
                    crtableLogoninfoNew = CrTable.LogOnInfo;
                    crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                    CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                }

                cryRptNew.SetParameterValue("PatientID", OPDPId);
               // cryRptNew.SetParameterValue("ConsultantID",ConsultantID);

                frmrptOPDPaper obj = new frmrptOPDPaper();

                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();

                this.Close();

                
            }
        }

  

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
           
        }

      

        public void frmOPD_Load(object sender, EventArgs e)
        {

            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now;
           

            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            objDOPatientOPD.Flag = 37;
            DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

            dt.DefaultView.Sort = "PatientOPDId desc";
            dataGridView1.DataSource = dt;
            //for hiding PatientOPDId
            dataGridView1.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            dataGridView1.Columns["PatientId"].Visible = false;
            dataGridView1.Columns["consultantId"].Visible = false;
            dataGridView1.Columns["ReferredId"].Visible = false;
            //dataGridView1.Columns["AddedOn"].Visible = false;
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            if (selectedby == 0)//By Name With Date
            {
               // objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn=dtpFromDate.Value;
                objDOPatientIntro.EmailID=Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 15;
                flag_update_checked = 0;
            }
            else if (selectedby == 1)//By Consultant Name With Date
            {
               // objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 16;
                flag_update_checked = 0;
            }
            else if (selectedby == 2)//By PatientId With Date
            {
                //objDOPatientIntro.PatientId =Convert.ToInt32( txtSearch.Text);
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 17;
                flag_update_checked = 0;
            }
            else if (selectedby == 3)//By Referral Doctor With Date
            {
             //   objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 18;
                flag_update_checked = 0;
            }


           
            DataTable dt1 = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
            Patient_ID_Public = objDOPatientIntro.PatientId;
            if (dt1.Rows.Count != 0)
            {
                dataGridView1.DataSource = dt1;
                //dt1.DefaultView.Sort = "VisitDate desc";
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView1.Columns["consultantId"].Visible = false;
                dataGridView1.Columns["ReferredId"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;
            }
            else
            {
                MessageBox.Show("Record Is Not Present!!!");
                dataGridView1.DataSource = null;
            }
        }

       public void btnRefresh_Click_1(object sender, EventArgs e)
        {
            //MessageBox.Show("Button First 1.");
            frmOPD_Load(sender, e);
            //frmFillOPD frm2 = new frmFillOPD();
            //frm2.btnSave_Click(sender, e);
            
            //txtSearch.Clear();
            //txtSearch.Visible = true;
        }

        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                string columnName = this.dataGridView1.Columns[e.ColumnIndex].Name;
                if (columnName.Equals("btnOpdpaper") == true)
                {
                    var senderGrid = (DataGridView)sender;

                    if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                    {
                        Reports.rptOPDPaper cryRptNew = new Reports.rptOPDPaper();


                        TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                        TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                        ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                        Tables CrTablesNew;
                        crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                        crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                        crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                        crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                        CrTablesNew = cryRptNew.Database.Tables;
                        foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                        {
                            crtableLogoninfoNew = CrTable.LogOnInfo;
                            crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                            CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                        }
                        Patient_ID_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);
                        cryRptNew.SetParameterValue("PatientID", Patient_ID_Public);

                        frmrptOPDPaper obj = new frmrptOPDPaper();

                        obj.crystalReportViewer1.ReportSource = cryRptNew;
                        obj.Refresh();
                        obj.Show();



                    }
                }

                if (columnName.Equals("btnDelete") == true)
                {
                    var senderGrid = (DataGridView)sender;

                    if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                    {

                        //Patient_ID_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);
                        //objDOPatientIntro.PatientId = Patient_ID_Public;
                        //objDOPatientIntro.Flag = 3;
                        //objDALPatientIntro.Load(objDOPatientIntro);

                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        objDOPatientOPD.PatientOPDId = OPDPId;
                        objDOPatientOPD.Flag = 3;
                        objDALPatientOPD.Load(objDOPatientOPD);
                        btnRefresh_Click_1(new object(), new EventArgs());
                        MessageBox.Show("Record Deleted Successfully..");

                    }
                    //this.Load(object sender, EventArgs e);
                }
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                string columnEdit = this.dataGridView1.Columns[e.ColumnIndex].Name;
                if (columnEdit.Equals("btnEdit") == true)
                {
                    var senderGrid = (DataGridView)sender;

                    if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                    {

                        //if (FLAG == 0)//for PatientOPD registration
                        //{
                        //for OPD
                        Patient_ID_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);

                        frmRegistrationUpdate o = new frmRegistrationUpdate(Patient_ID_Public, true);//here '1' is for update patient inrto
                        o.Show();

                        // this.Close();
                        //}




                    }

                }

                if (columnName.Equals("PatientName") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("VisitDate") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("ConsultantName") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("RefDocName") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("RefDocName") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("OPDSrNo") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("PID") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("Address") == true)
                {
                    try
                    {
                        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                        o.Show();
                        //                this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                ////var senderGridless = (DataGridView)sender;
                //try
                //{
                //    //if (senderGridless.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex <= 0)
                //    //{
                //        OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                //        frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                //        o.Show();
                //        //
                //        this.Close();
                //    //}
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show(ex.ToString());
                //}
                //var senderGrid = (DataGridView)sender;

                //if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                //    e.RowIndex >= 0)
                // {
                //     Reports.rptOPDPaper cryRptNew = new Reports.rptOPDPaper();


                //     TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                //     TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                //     ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                //     Tables CrTablesNew;
                //     crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //     crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //     crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //     crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //     CrTablesNew = cryRptNew.Database.Tables;
                //     foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                //     {
                //         crtableLogoninfoNew = CrTable.LogOnInfo;
                //         crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                //         CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                //     }

                //     cryRptNew.SetParameterValue("PatientID", OPDPId);

                //     frmrptOPDPaper obj = new frmrptOPDPaper();

                //     obj.crystalReportViewer1.ReportSource = cryRptNew;
                //     obj.Refresh();
                //     obj.Show();

                //     this.Close();

                //     MessageBox.Show("Event is fire"); 
                // }
                //try
                //{
                //    OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                //    frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                //    o.Show();
                //    //                this.Close();
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show(ex.ToString());
                //}
            
        }
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dataGridView1.Rows[e.RowIndex].Cells[0].Value = "OPDPaper";
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //var senderGrid = (DataGridView)sender;

            //if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
            //    e.RowIndex >= 0)
            //{
            //    Reports.rptOPDPaper cryRptNew = new Reports.rptOPDPaper();


            //    TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
            //    TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
            //    ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
            //    Tables CrTablesNew;
            //    crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
            //    crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
            //    crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
            //    crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

            //    CrTablesNew = cryRptNew.Database.Tables;
            //    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
            //    {
            //        crtableLogoninfoNew = CrTable.LogOnInfo;
            //        crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
            //        CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
            //    }

            //    cryRptNew.SetParameterValue("PatientID", OPDPId);

            //    frmrptOPDPaper obj = new frmrptOPDPaper();

            //    obj.crystalReportViewer1.ReportSource = cryRptNew;
            //    obj.Refresh();
            //    obj.Show();


                
            //}
        }

         
       

      
    }
}

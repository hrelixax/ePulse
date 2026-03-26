using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using System.Runtime.InteropServices;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;


namespace SpecalistHospitalSystem
{
    public partial class frmAssignOPDDrugs : Form
    {
        AutoCompleteStringCollection drugNamesCollection = new AutoCompleteStringCollection();
        DOSpecalistHospitalSystem.DOAssign_OPD_Drugs objDOAssign_OPD_Drugs;
        DALSpecalistHospitalSystem.DALAssign_OPD_Drugs objDALAssign_OPD_Drugs;

        DOSpecalistHospitalSystem.DOOPDDrugList objDOOPDDrugList;
        DALSpecalistHospitalSystem.DALOPDDrugList objDALOPDDrugList;
        DOSpecalistHospitalSystem.DODurgsInstruction objDODurgsInstruction;
        DALSpecalistHospitalSystem.DALDurgsInstruction objDALDurgsInstruction;

        DOSpecalistHospitalSystem.DODrugsType objDODrugsType;
        DALSpecalistHospitalSystem.DALDrugsType objDALDrugsType;

        DOSpecalistHospitalSystem.DOAddOPDDrugs objDOAddOPDDrugs;
        DALSpecalistHospitalSystem.DALAddOPDDrugs objDALAddOPDDrugs;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
     

        private int Public_OPDID;
        private DataTable dtPublic;
        private string Public_PatientName;
        public string selection;
        public string DrugsName;
        public int durgsId;
        public DataTable dt;
        public int FLAG = 0;
        public DataTable dt1;
        public  string msg;
        public int Public_PatientId;
        public int CurrentOPDId;
        public string OPDBilling;
        
        public frmAssignOPDDrugs()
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



        public frmAssignOPDDrugs(DataTable dtDGV, int PatientOPdId, string PatientOpdBilling)
        {
            try
            {
                InitializeComponent();
                DGVPatientIntro.DataSource = dtDGV;
                Public_OPDID = PatientOPdId;
                OPDBilling = PatientOpdBilling;
                //CurrentOPDId = Convert.ToInt32(dtDGV.Rows[0]["PatientOPDId"]);
                //for hiding PatientOPDId
                DGVPatientIntro.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                DGVPatientIntro.Columns["PatientId"].Visible = false;
                CurrentOPDId = Convert.ToInt32(dtDGV.Rows[0]["PatientOPDId"]);
                Public_PatientName = dtDGV.Rows[0]["PatientName"].ToString();
                Public_PatientId=Convert.ToInt32(dtDGV.Rows[0]["PatientId"]);
                objDOAssign_OPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_OPD_Drugs();
                objDALAssign_OPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_OPD_Drugs();
                objDOAssign_OPD_Drugs.OPDID = Public_OPDID;
                objDOAssign_OPD_Drugs.Flag = 6;
                dtPublic = objDALAssign_OPD_Drugs.Load(objDOAssign_OPD_Drugs).Tables[0];
                DGVAssignDrugsDetails.DataSource = dtPublic;
                DGVAssignDrugsDetails.Columns["ID"].Visible = false;
                DGVAssignDrugsDetails.Columns["Date"].Visible = false;
                DGVAssignDrugsDetails.Columns["OPDID"].Visible = false;
                //DGVAssignDrugsDetails.Columns["DrugsType"].Visible = false;
              
                //DGVAssignDrugsDetails.Columns["Quantity"].Visible = false;

                DGVAssignDrugsDetails.Columns["NightDose"].Visible = false;
                objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
                objDOOPDDrugList.Flag = 5;
                DataTable dtDrugList = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];
                cmbDrugList.DataSource = dtDrugList;
                cmbDrugList.DisplayMember = "DrugName";
                cmbDrugList.ValueMember = "ID";

                objDODurgsInstruction = new DOSpecalistHospitalSystem.DODurgsInstruction();
                objDALDurgsInstruction = new DALSpecalistHospitalSystem.DALDurgsInstruction();
                objDODurgsInstruction.Flag = 4;
                DataTable dtDurgsInstruction = objDALDurgsInstruction.Load(objDODurgsInstruction).Tables[0];
                cmbDurgsInstruction.DataSource = dtDurgsInstruction;
                cmbDurgsInstruction.DisplayMember = "DurgsInstruction";
                cmbDurgsInstruction.ValueMember = "ID";
                #region Auto Complete Property
                ArrayList ListArray = new ArrayList();
                objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
                objDOOPDDrugList.Flag = 6;
                DataTable dtL = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];
                for (int i = 0; i < dtL.Rows.Count; i++)
                {
                    drugNamesCollection.Add(dtL.Rows[i]["DrugName"].ToString());
                }

                txtDrugNames.AutoCompleteMode = AutoCompleteMode.Suggest;
                txtDrugNames.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtDrugNames.AutoCompleteCustomSource = drugNamesCollection;
                #endregion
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

        private void DGVPatientIntro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            objDOAddOPDDrugs = new DOSpecalistHospitalSystem.DOAddOPDDrugs();
            objDALAddOPDDrugs = new DALSpecalistHospitalSystem.DALAddOPDDrugs();
            objDOAddOPDDrugs.ID = objDALAddOPDDrugs.GetMaxCount();
            objDOAddOPDDrugs.OPDID = Public_OPDID;
            objDOAddOPDDrugs.DrugsType = txtDrugTypeName.Text;
            objDOAddOPDDrugs.DrugName = txtDrugNames.Text;
            objDOAddOPDDrugs.Date = System.DateTime.Now;
            objDOAddOPDDrugs.ForDays = cmbDays.Text;
            objDOAddOPDDrugs.Quantity = cmbQuantity.Text;
            objDOAddOPDDrugs.Instruction = cmbDurgsInstruction.Text;
            objDOAddOPDDrugs.Flag = 1;
            objDALAddOPDDrugs.Load(objDOAddOPDDrugs);


             objDOAddOPDDrugs = new DOSpecalistHospitalSystem.DOAddOPDDrugs();
             objDALAddOPDDrugs = new DALSpecalistHospitalSystem.DALAddOPDDrugs();
             objDOAddOPDDrugs.OPDID = Public_OPDID;
             objDOAddOPDDrugs.Flag = 6;
             DataTable dtAdd=objDALAddOPDDrugs.Load(objDOAddOPDDrugs).Tables[0];
             DGVAssignDrugsDetails.DataSource = dtAdd;
             DGVAssignDrugsDetails.Columns["ID"].Visible = false;
             DGVAssignDrugsDetails.Columns["Date"].Visible = false;
             DGVAssignDrugsDetails.Columns["OPDID"].Visible = false;
             DGVAssignDrugsDetails.Columns["MorningDose"].Visible = false;
             DGVAssignDrugsDetails.Columns["AfterNoonDose"].Visible = false;
             DGVAssignDrugsDetails.Columns["NightDose"].Visible = false;
             txtDrugTypeName.Clear();
             txtDrugNames.Clear();
             frmAssignOPDDrugs_Load(sender, e);
            
        }

        private void txtDays_TextChanged(object sender, EventArgs e)
        {

            
        }
        
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here
                if (o.Flag_Save == true)
                {
                    //delete old data
                    objDOAssign_OPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_OPD_Drugs();
                    objDALAssign_OPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_OPD_Drugs();
                    objDOAssign_OPD_Drugs.ID = objDALAssign_OPD_Drugs.GetMaxCount();
                    objDOAssign_OPD_Drugs.OPDID = Public_OPDID; 
                    objDOAssign_OPD_Drugs.Flag = 7;
                    objDALAssign_OPD_Drugs.Load(objDOAssign_OPD_Drugs);

                    dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);
                    for (int i = 0; i < DGVAssignDrugsDetails.Rows.Count; i++)
                    {
                        objDOAssign_OPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_OPD_Drugs();
                        objDALAssign_OPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_OPD_Drugs();
                        objDOAssign_OPD_Drugs.ID = objDALAssign_OPD_Drugs.GetMaxCount();
                        objDOAssign_OPD_Drugs.OPDID = Public_OPDID;
                        objDOAssign_OPD_Drugs.Date = dtpAddedOn.Value;
                        string value;

                        if (OPDBilling == "")
                        {
                          if( dtpFollowUpDate.Value > DateTime.Now)
                          {
                              
                                  DateTime dt = dtpFollowUpDate.Value;
                                 // DateTime Dateonly = String.Format("{0:dd/MM/yyyy}", dt);
                                  objDOAssign_OPD_Drugs.FollowUpDate = String.Format("{0:dd/MM/yyyy}", dt);
                          
                             
                              
                          }
                          else
                          {
                              objDOAssign_OPD_Drugs.FollowUpDate = value = "";
                          }
                        }




                        if (DGVAssignDrugsDetails["DrugName", i].Value.ToString() != "" ) //DGVAssignDrugsDetails["Quantity", i].Value.ToString() != ""
                        {
                            
                            
                                
                                objDOAssign_OPD_Drugs.DrugName =  DGVAssignDrugsDetails["DrugsType", i].Value.ToString() + " " +  DGVAssignDrugsDetails["DrugName", i].Value.ToString();
                                objDOAssign_OPD_Drugs.Quantity = DGVAssignDrugsDetails["Quantity", i].Value.ToString();
                                objDOAssign_OPD_Drugs.ForDays = Convert.ToString(DGVAssignDrugsDetails["ForDays", i].Value);
                                objDOAssign_OPD_Drugs.Instruction = Convert.ToString(DGVAssignDrugsDetails["Instruction", i].Value);
                                
                                objDOAssign_OPD_Drugs.Flag = 1;
                                objDALAssign_OPD_Drugs.Load(objDOAssign_OPD_Drugs);

                                if (i == DGVAssignDrugsDetails.Rows.Count - 1)
                                    this.Close();
                            }
                       
                    }

                    DataTable dtFollowupdate;
                    objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                    objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                    objDOPatientOPD.PatientOPDId = Public_OPDID;
                    objDOPatientOPD.Flag = 46;
                    dtFollowupdate = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                    if (OPDBilling == "")
                        {
                          if (dtpFollowUpDate.Value > DateTime.Now)
                          {
                              DateTime dt = dtpFollowUpDate.Value;
                              //DateTime Dateonly = dt.Date;
                              objDOPatientOPD.FollowUpDate = String.Format("{0:dd/MM/yyyy}", dt);
                          }
                          else
                          {
                              objDOPatientOPD.FollowUpDate = "";
                          }
                        }
                    else
                    {
                        objDOPatientOPD.FollowUpDate = Convert.ToString(dtFollowupdate.Rows[0]["FollowUpDate"]); 
                    }
                   
                    objDOPatientOPD.Flag = 45;
                    objDALPatientOPD.Load(objDOPatientOPD);
                    
                }
                #region Print Here
                //try
                //{
                    

                //    Reports.rptPrescription cro = new Reports.rptPrescription();
                //    //Reports.CrystalReport1 cro = new Reports.CrystalReport1();

                //    TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                //    TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                //    ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                //    Tables CrTablesNew;
                //    crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //    crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //    crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //    CrTablesNew = cro.Database.Tables;
                //    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                //    {
                //        crtableLogoninfoNew = CrTable.LogOnInfo;
                //        crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                //        CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                //    }
                //    cro.SetParameterValue("PatientName", Public_PatientName);
                //    cro.SetParameterValue("OPDID", Public_OPDID);
                //  //  cro.SetParameterValue("selection", selection);
                //   // cro.SetParameterValue("EmolyeeName", objEmolyeeName);
                //    frmrptLABSummary obj = new frmrptLABSummary();

                //    obj.crystalReportViewer1.ReportSource = cro;

                //    obj.Show();

                //    #region Export to PDF in Computer Drive
                //    #region new installation

                //    //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                //    string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

                //    //MessageBox.Show(@"\\"+path);
                //    if (!System.IO.Directory.Exists(@path))
                //    {
                //        //step 1 : create on D
                //        //step 2 : share it
                //        System.IO.Directory.CreateDirectory(@path);
                //    }

                //    if (!System.IO.Directory.Exists(@path + @"\OPD_OLD_PRESCRIPTION"))
                //    {
                //        System.IO.Directory.CreateDirectory(@path + @"\OPD_OLD_PRESCRIPTION");
                //    }

                //    string filepath = @path + @"\OPD_OLD_PRESCRIPTION\Adhar_" + Public_OPDID + ".pdf";
                //    #endregion

                //    if (System.IO.File.Exists(filepath))
                //    {
                //        System.IO.File.Delete(filepath);
                //    }
                //    cro.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                //    #endregion
                //}
                //catch (Exception ex)
                //{
                //    MessageBox.Show(ex.ToString());
                //}


                Reports.rptOPDPaperPre cryRptNew = new Reports.rptOPDPaperPre();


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
                
                cryRptNew.SetParameterValue("PatientID",Public_PatientId );
                cryRptNew.SetParameterValue("OPDID", Public_OPDID);
                frmrptOPDPaper obj = new frmrptOPDPaper();

                obj.crystalReportViewer1.ReportSource = cryRptNew;
                obj.Refresh();
                obj.Show();
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbDrugList_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void frmAssignOPDDrugs_Load(object sender, EventArgs e) 
        {
            objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
            objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
            objDOOPDDrugList.Flag = 5;
            objDALOPDDrugList.Load(objDOOPDDrugList);
            dtpFollowUpDate.Value = DateTime.Now;
            pnlDrugMaster.Visible = false;
            txtDrugNames.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtDrugNames.AutoCompleteCustomSource = drugNamesCollection;
            objDOAddOPDDrugs = new DOSpecalistHospitalSystem.DOAddOPDDrugs();
            objDALAddOPDDrugs = new DALSpecalistHospitalSystem.DALAddOPDDrugs();
            objDOAddOPDDrugs.OPDID = Public_OPDID;
            objDOAddOPDDrugs.Flag = 6;
            DataTable dtDVG = objDALAddOPDDrugs.Load(objDOAddOPDDrugs).Tables[0];
            DGVAssignDrugsDetails.DataSource = dtDVG;
            DGVAssignDrugsDetails.Columns["ID"].Visible = false;
            DGVAssignDrugsDetails.Columns["Date"].Visible = false;
            DGVAssignDrugsDetails.Columns["OPDID"].Visible = false;
            DGVAssignDrugsDetails.Columns["MorningDose"].Visible = false;
            DGVAssignDrugsDetails.Columns["AfterNoonDose"].Visible = false;
            DGVAssignDrugsDetails.Columns["NightDose"].Visible = false;
         
        }

        

        private void cmbFollowUpDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string selection = cmbFollowUpDate.Text;
                switch (selection)
                {
                    

                    case "After 5 days":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(5);
                        break;

                    case "After 10 days":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(10);
                        break;

                    case "After 1 week":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(7);
                        break;

                    case "After 15 days":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(15);
                        break;

                    case "After 1 month":
                        dtpFollowUpDate.Value = DateTime.Now.AddDays(30);
                        break;

                }






            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void lbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtDrugTypeName.Clear();
                if (lbSearch.Text != "System.Data.DataRowView")
                {
                    objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                    objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
                    objDOOPDDrugList.DrugName = lbSearch.Text;

                    objDOOPDDrugList.Flag = 8;
                    // objDOMaster_LabTest.Flag = 9;
                    dt1 = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];
                    txtDrugTypeName.Text = dt1.Rows[0]["DrugsType"].ToString();
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            } 
        }

        private void DGVAssignDrugsDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string columnName = this.DGVAssignDrugsDetails.Columns[e.ColumnIndex].Name;
            
            if (columnName.Equals("btnDelete") == true)
            {
                var senderGrid = (DataGridView)sender;

                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                {


                    durgsId = Convert.ToInt32(DGVAssignDrugsDetails.CurrentRow.Cells["ID"].Value);
                    objDOAddOPDDrugs.ID = durgsId;
                    objDOAddOPDDrugs.Flag = 3;
                    objDALAddOPDDrugs.Load(objDOAddOPDDrugs);
                    MessageBox.Show("Record Deleted Successfully..");
                    frmAssignOPDDrugs_Load(sender, e);

                }

                //this.Load(object sender, EventArgs e);
            }
        }

        private void txtDrugTypeName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDrugNames_MouseLeave(object sender, EventArgs e)
        {

            



        }

        private void txtDrugNames_Leave(object sender, EventArgs e)
        {
            try
            {

                objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
                objDOOPDDrugList.DrugName = txtDrugNames.Text;
                objDOOPDDrugList.Flag = 7;

                dt = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];


                if (dt.Rows.Count != 0)
                {
                    lbSearch.DataSource = dt;
                    lbSearch.DisplayMember = dt.Columns["DrugName"].ToString();
                }
                else
                {
                    if(MessageBox.Show("Are you to sure add this durg in your durg list?","Confirm Of Drugs ",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                    {
                        pnlDrugMaster.Visible = true;
                        
       
                      objDODrugsType = new DOSpecalistHospitalSystem.DODrugsType();
                      objDALDrugsType = new DALSpecalistHospitalSystem.DALDrugsType();
                      objDODrugsType.Flag = 6;


                      DataTable dtMaster_DrugsType = objDALDrugsType.Load(objDODrugsType).Tables[0];
                     cmbTestType.DataSource = dtMaster_DrugsType;
                     cmbTestType.DisplayMember = "DrugsType";
                     cmbTestType.ValueMember = "DrugsTypeId";
        
                        txtName.Text = txtDrugNames.Text;
                        //MasterTables.frmMaster_OPDDrugs o = new MasterTables.frmMaster_OPDDrugs();
                        //o.Show();
                    }
                    

                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }  

        }

        private void btnSaveDrugs_Click(object sender, EventArgs e)
        {

            objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
            objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();

                objDOOPDDrugList.ID = Convert.ToInt32(objDALOPDDrugList.GetMaxCount());
                objDOOPDDrugList.DrugName = txtName.Text;
                objDOOPDDrugList.DrugsTypeId = Convert.ToInt32(cmbTestType.SelectedValue);
                objDOOPDDrugList.Flag = 1;
                objDALOPDDrugList.Load(objDOOPDDrugList);
                txtDrugTypeName.Text = cmbTestType.Text;
                 pnlDrugMaster.Visible = false; 
                 MessageBox.Show("Record Added Successfully ");
                 btnRefresh_Click(sender, e);
                 frmAssignOPDDrugs_Load(sender, e);
                 txtDrugNames_TabIndexChanged(sender, e);
            txtDrugNames_Click( sender,  e);
            txtDrugTypeName_Click( sender,  e);
                
           
        }

        private void btnDurgsExit_Click(object sender, EventArgs e)
        {
            pnlDrugMaster.Visible = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmAssignOPDDrugs_Load(sender, e);
        }

        private void txtDrugNames_TabIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDrugNames_Click(object sender, EventArgs e)
        {

        }

        private void txtDrugTypeName_Click(object sender, EventArgs e)
        {

        }

        private void txtDrugNames_TextChanged(object sender, EventArgs e)
        {

        }

    }
}


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
using System.Runtime.InteropServices;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using SpecalistHospitalSystem;

namespace SpecalistHospitalSystem.IPD
{
    public partial class frmAssignIPDDrugs : Form
    {
        AutoCompleteStringCollection drugNamesCollection = new AutoCompleteStringCollection();
        DOSpecalistHospitalSystem.DOAssign_IPD_Drugs objDOAssign_IPD_Drugs;
        DALSpecalistHospitalSystem.DALAssign_IPD_Drugs objDALAssign_IPD_Drugs;

        DOSpecalistHospitalSystem.DOIPDDrugList objDOIPDDrugList;
        DALSpecalistHospitalSystem.DALIPDDrugList objDALIPDDrugList;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DODrugsType objDODurgsType;
        DALSpecalistHospitalSystem.DALDrugsType objDALDrugsType;

        public int IPDPId_Public;
        public DataTable dt;
        public int PatientId_Public;
        public string Public_PatientName;
        private DataTable dtPublic;
        //       private int Public_PatientIPDPId;
        public frmAssignIPDDrugs(int Public_PatientIPDPId)
        {
            try
            {


                InitializeComponent();
                IPDPId_Public = Public_PatientIPDPId;
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                objDOPatientIPD.PatientIPDID = Public_PatientIPDPId;
                objDOPatientIPD.Flag = 8;
                dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                Public_PatientIPDPId = Convert.ToInt32(dt.Rows[0]["PatientId"]);
                Public_PatientName = Convert.ToString(dt.Rows[0]["PatientName"]);
                DGVPatientIntro.DataSource = dt;
                DGVPatientIntro.Columns["PatientIPDID"].Visible = false;
                DGVPatientIntro.Columns["PatientId"].Visible = false;

                objDOAssign_IPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_IPD_Drugs();
                objDALAssign_IPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_IPD_Drugs();
                objDOAssign_IPD_Drugs.IPDID = Public_PatientIPDPId;
                objDOAssign_IPD_Drugs.Flag = 6;
                dtPublic = objDALAssign_IPD_Drugs.Load(objDOAssign_IPD_Drugs).Tables[0];
                DGVAssignDrugsDetails.DataSource = dtPublic;
                DGVAssignDrugsDetails.Columns["ID"].Visible = false;
                DGVAssignDrugsDetails.Columns["Date"].Visible = false;
                DGVAssignDrugsDetails.Columns["IPDID"].Visible = false;

                objDOIPDDrugList = new DOSpecalistHospitalSystem.DOIPDDrugList();
                objDALIPDDrugList = new DALSpecalistHospitalSystem.DALIPDDrugList();
                objDOIPDDrugList.Flag = 5;
                DataTable dtDrugList = objDALIPDDrugList.Load(objDOIPDDrugList).Tables[0];
                cmbDrugList.DataSource = dtDrugList;
                cmbDrugList.DisplayMember = "DrugName";
                cmbDrugList.ValueMember = "ID";


                objDODurgsType = new DOSpecalistHospitalSystem.DODrugsType();
                objDALDrugsType = new DALSpecalistHospitalSystem.DALDrugsType();
                objDODurgsType.Flag = 4;
                DataTable dt1 = objDALDrugsType.Load(objDODurgsType).Tables[0];
                cmbDurgsType.DataSource = dt1;
                cmbDurgsType.DisplayMember = "DrugsType";
                cmbDurgsType.ValueMember = "DrugsTypeId";

                #region Auto Complete Property
                ArrayList ListArray = new ArrayList();
                objDOIPDDrugList = new DOSpecalistHospitalSystem.DOIPDDrugList();
                objDALIPDDrugList = new DALSpecalistHospitalSystem.DALIPDDrugList();
                objDOIPDDrugList.Flag = 6;
                DataTable dtL = objDALIPDDrugList.Load(objDOIPDDrugList).Tables[0];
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here
                if (o.Flag_Save == true)
                {
                    //delete old data
                    objDOAssign_IPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_IPD_Drugs();
                    objDALAssign_IPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_IPD_Drugs();
                    objDOAssign_IPD_Drugs.ID = objDALAssign_IPD_Drugs.GetMaxCount();
                    objDOAssign_IPD_Drugs.IPDID = IPDPId_Public;
                    objDOAssign_IPD_Drugs.Flag = 7;
                    objDALAssign_IPD_Drugs.Load(objDOAssign_IPD_Drugs);

                    dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);
                    for (int i = 0; i < DGVAssignDrugsDetails.Rows.Count; i++)
                    {
                        objDOAssign_IPD_Drugs = new DOSpecalistHospitalSystem.DOAssign_IPD_Drugs();
                        objDALAssign_IPD_Drugs = new DALSpecalistHospitalSystem.DALAssign_IPD_Drugs();
                        objDOAssign_IPD_Drugs.ID = objDALAssign_IPD_Drugs.GetMaxCount();
                        objDOAssign_IPD_Drugs.IPDID = IPDPId_Public;
                        objDOAssign_IPD_Drugs.Date = dtpAddedOn.Value;

                        if (DGVAssignDrugsDetails["DrugName", i].Value.ToString() != "" && Convert.ToString(DGVAssignDrugsDetails["ForDays", i].Value) != "" && DGVAssignDrugsDetails["Quantity", i].Value.ToString() != "")
                        {
                            if (Convert.ToInt32(DGVAssignDrugsDetails["BeforeBreakfast", i].Value) == 0 && Convert.ToInt32(DGVAssignDrugsDetails["BeforeLunch", i].Value) == 0 && Convert.ToInt32(DGVAssignDrugsDetails["BeforeDinner", i].Value) == 0 &&
                                Convert.ToInt32(DGVAssignDrugsDetails["MorningDose", i].Value) == 0 && Convert.ToInt32(DGVAssignDrugsDetails["EveningDose", i].Value) == 0 && Convert.ToInt32(DGVAssignDrugsDetails["NightDose", i].Value) == 0)
                            {
                                MessageBox.Show("Check All Fields.");
                            }
                            else
                            {
                                objDOAssign_IPD_Drugs.DrugType = DGVAssignDrugsDetails["DrugType", i].Value.ToString();
                                objDOAssign_IPD_Drugs.DrugName = DGVAssignDrugsDetails["DrugName", i].Value.ToString();
                                objDOAssign_IPD_Drugs.Quantity = DGVAssignDrugsDetails["Quantity", i].Value.ToString();
                                objDOAssign_IPD_Drugs.ForDays = Convert.ToInt32(DGVAssignDrugsDetails["ForDays", i].Value);
                                objDOAssign_IPD_Drugs.Packet = Convert.ToString(DGVAssignDrugsDetails["Packet", i].Value);

                                objDOAssign_IPD_Drugs.BeforeBreakfast = Convert.ToInt32(DGVAssignDrugsDetails["BeforeBreakfast", i].Value);
                                objDOAssign_IPD_Drugs.BeforeLunch = Convert.ToInt32(DGVAssignDrugsDetails["BeforeLunch", i].Value);
                                objDOAssign_IPD_Drugs.BeforeDinner = Convert.ToInt32(DGVAssignDrugsDetails["BeforeDinner", i].Value);

                                objDOAssign_IPD_Drugs.MorningDose = Convert.ToInt32(DGVAssignDrugsDetails["MorningDose", i].Value);
                                objDOAssign_IPD_Drugs.EveningDose = Convert.ToInt32(DGVAssignDrugsDetails["EveningDose", i].Value);
                                objDOAssign_IPD_Drugs.NightDose = Convert.ToInt32(DGVAssignDrugsDetails["NightDose", i].Value);

                                objDOAssign_IPD_Drugs.Flag = 1;
                                objDALAssign_IPD_Drugs.Load(objDOAssign_IPD_Drugs);

                                if (i == DGVAssignDrugsDetails.Rows.Count - 1)
                                    this.Close();
                            }
                        }
                        else
                            MessageBox.Show("Check All Fields.");
                    }

                }
                #region Print Here
                try
                {


                   IPD.IPDReports.rptPrescription1 cro = new SpecalistHospitalSystem.IPD.IPDReports.rptPrescription1();
                    //Reports.CrystalReport1 cro = new Reports.CrystalReport1();

                    TableLogOnInfos crtableLogoninfosNew = new TableLogOnInfos();
                    TableLogOnInfo crtableLogoninfoNew = new TableLogOnInfo();
                    ConnectionInfo crConnectionInfoNew = new ConnectionInfo();
                    Tables CrTablesNew;
                    crConnectionInfoNew.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                    crConnectionInfoNew.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                    crConnectionInfoNew.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                    crConnectionInfoNew.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                    CrTablesNew = cro.Database.Tables;
                    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTablesNew)
                    {
                        crtableLogoninfoNew = CrTable.LogOnInfo;
                        crtableLogoninfoNew.ConnectionInfo = crConnectionInfoNew;
                        CrTable.ApplyLogOnInfo(crtableLogoninfoNew);
                    }
                    cro.SetParameterValue("PatientName", Public_PatientName);
                    cro.SetParameterValue("IPDID", IPDPId_Public);
                    // cro.SetParameterValue("EmolyeeName", objEmolyeeName);
                    frmrptLABSummary obj = new frmrptLABSummary();

                    obj.crystalReportViewer1.ReportSource = cro;

                    obj.Show();

                    #region Export to PDF in Computer Drive
                    #region new installation

                    //string path = @"" + Properties.Settings.Default.OldBillsPath;//\\\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                    string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

                    //MessageBox.Show(@"\\"+path);
                    if (!System.IO.Directory.Exists(@path))
                    {
                        //step 1 : create on D
                        //step 2 : share it
                        System.IO.Directory.CreateDirectory(@path);
                    }

                    if (!System.IO.Directory.Exists(@path + @"\OPD_OLD_PRESCRIPTION"))
                    {
                        System.IO.Directory.CreateDirectory(@path + @"\OPD_OLD_PRESCRIPTION");
                    }

                    string filepath = @path + @"\OPD_OLD_PRESCRIPTION\Adhar_" + IPDPId_Public + ".pdf";
                    #endregion

                    if (System.IO.File.Exists(filepath))
                    {
                        System.IO.File.Delete(filepath);
                    }
                    cro.ExportToDisk(ExportFormatType.PortableDocFormat, filepath);
                    #endregion
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDrugName.Text != "" || txtDays.Text != "" || txtQuantity.Text != "")
                {
                    if (chkBeforeBreakfast.CheckState == CheckState.Unchecked && chkBeforeLunch.CheckState == CheckState.Unchecked && chkBeforeDinner.CheckState == CheckState.Unchecked
                     && chkboxMorningDose.CheckState == CheckState.Unchecked && chkboxAfternoonDose.CheckState == CheckState.Unchecked && chkboxNightDose.CheckState == CheckState.Unchecked)
                    {
                        MessageBox.Show("Check Dosage Fields.");
                    }
                    else
                    {

                        DataRow dr = dtPublic.NewRow();

                        string Selected = this.cmbDurgsType.GetItemText(this.cmbDurgsType.SelectedItem);
                        dr["DrugType"] = Selected;
                        dr["DrugName"] = txtDrugName.Text;
                        dr["Quantity"] = txtQuantity.Text;
                        dr["ForDays"] = txtDays.Text;
                        dr["Packet"] = txtPacket.Text;

                        if (chkBeforeBreakfast.CheckState == CheckState.Checked)
                            dr["BeforeBreakfast"] = 1;
                        else
                            dr["BeforeBreakfast"] = 0;

                        if (chkBeforeLunch.CheckState == CheckState.Checked)
                            dr["BeforeLunch"] = 1;
                        else
                            dr["BeforeLunch"] = 0;

                        if (chkBeforeDinner.CheckState == CheckState.Checked)
                            dr["BeforeDinner"] = 1;
                        else
                            dr["BeforeDinner"] = 0;

                        if (chkboxMorningDose.CheckState == CheckState.Checked)
                            dr["MorningDose"] = 1;
                        else
                            dr["MorningDose"] = 0;

                        if (chkboxAfternoonDose.CheckState == CheckState.Checked)
                            dr["EveningDose"] = 1;
                        else
                            dr["EveningDose"] = 0;

                        if (chkboxNightDose.CheckState == CheckState.Checked)
                            dr["NightDose"] = 1;
                        else
                            dr["NightDose"] = 0;

                        dtPublic.Rows.Add(dr);
                        DGVAssignDrugsDetails.DataSource = dtPublic;
                        DGVAssignDrugsDetails.Columns["ID"].Visible = false;
                        DGVAssignDrugsDetails.Columns["Date"].Visible = false;
                        DGVAssignDrugsDetails.Columns["IPDID"].Visible = false;

                        #region  Clear All
                        txtDrugName.Clear();

                        txtDays.Clear();

                        chkBeforeDinner.Checked = false;
                        chkboxMorningDose.Checked = false;
                        chkboxAfternoonDose.Checked = false;
                        chkboxNightDose.Checked = false;

                        #endregion
                    }
                }
                else
                    MessageBox.Show("Check All Fields.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

        }

        private void txtDrugNames_TextChanged(object sender, EventArgs e)
        {
            txtDrugName.Text = txtDrugNames.Text;
        }

        private void frmAssignIPDDrugs_Load(object sender, EventArgs e)
        {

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

        private void cmbDrugList_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDurgsType.SelectedItem = "1";
            try
            {
                txtDrugName.Text = cmbDrugList.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}

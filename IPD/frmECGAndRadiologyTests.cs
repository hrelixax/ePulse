using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SpecalistHospitalSystem
{
    public partial class FrmAddAdvice : Form
    {

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DORadiologyTests objDORadiologyTests;
        DALSpecalistHospitalSystem.DALRadiologyTests objDALRadiologyTests;

        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;
       
        public int IPDPatientId_Public;
        public int PatientId_Public;
        public int flag=0;
        public int FLAGForVierify =0;
        public int TestIdArr_Length;
        public decimal XRay_Charges;
        public decimal ECG_Charges;

        public FrmAddAdvice(DataTable DT)
        {
            try
            {
                InitializeComponent();
                dtpAddedOn.Value = System.DateTime.Now;

                dataGridView1.DataSource = DT;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                //dataGridView1.Columns["MasterID"].Visible = false;

                IPDPatientId_Public = Convert.ToInt32(DT.Rows[0]["PatientIPDID"]);
                PatientId_Public = Convert.ToInt32(DT.Rows[0]["PatientId"]);
                
                objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
                objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();
                objDORadiologyTests.Flag = 5;
                DataTable dt = objDALRadiologyTests.Load(objDORadiologyTests).Tables[0];
                     

                DGVTests.DataSource = dt;
                DGVTests.Columns["ID"].Visible = false;
                DGVTests.Columns["MasterID"].Visible = false;

                //for checkboxes
                //X-RAY
                chkBoxXRay.Text = dt.Rows[0]["Name"].ToString();
                chkBoxXRay.Tag = dt.Rows[0]["ID"].ToString();
                XRay_Charges = Convert.ToDecimal(dt.Rows[0]["Charges"]);

                //ECG
                chkboxECG.Text = dt.Rows[5]["Name"].ToString();
                chkboxECG.Tag = dt.Rows[5]["ID"].ToString();
                ECG_Charges = Convert.ToDecimal(dt.Rows[5]["Charges"]);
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

     


      

        private void frmECGAndRadiologyTests_Load(object sender, EventArgs e)
        {
            

               
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (FLAGForVierify == 1)
            {
                frmAddedOn o = new frmAddedOn();
                o.ShowDialog();//don't use o.show() here
                if (o.Flag_Save == true)
                {
                    dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

                    //PatientIPDTests_Procedures
                    objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                    objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();

                    int[] TestIdArr = new int[DGVTests.Rows.Count];
                    for (int i = 0; i < DGVTests.Rows.Count; i++)
                    {

                        if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))
                        {
                            int Test_ProceduresID = Convert.ToInt32(DGVTests["ID", i].Value);
                            decimal Charges = Convert.ToDecimal(DGVTests["Charges", i].Value);

                            objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                            objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                            objDOPatientIPDTests_Procedures.MasterHead = 4;//for radiology tests
                            objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                            objDOPatientIPDTests_Procedures.Test_ProceduresID = Test_ProceduresID;
                            objDOPatientIPDTests_Procedures.Charges = Charges;
                            objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                            objDOPatientIPDTests_Procedures.Flag = 1;
                            objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);

                        }
                    }
                    
                    int Cnt_XRay = Convert.ToInt32(txtXRay.Text);
                    while (Cnt_XRay > 0)
                    {
                        objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                        objDOPatientIPDTests_Procedures.MasterHead = 4;//for radiology tests
                        objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                        objDOPatientIPDTests_Procedures.Test_ProceduresID = Convert.ToInt32(chkBoxXRay.Tag);
                        objDOPatientIPDTests_Procedures.Charges = XRay_Charges;
                        objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                        objDOPatientIPDTests_Procedures.Flag = 1;
                        objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                        Cnt_XRay--;
                    }
                    int Cnt_ECG = Convert.ToInt32(txtECG.Text);
                    while (Cnt_ECG > 0)
                    {
                        objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                        objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                        objDOPatientIPDTests_Procedures.MasterHead = 4;//for radiology tests
                        objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                        objDOPatientIPDTests_Procedures.Test_ProceduresID = Convert.ToInt32(chkboxECG.Tag);
                        objDOPatientIPDTests_Procedures.Charges = ECG_Charges;
                        objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                        objDOPatientIPDTests_Procedures.Flag = 1;
                        objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                        Cnt_ECG--;
                    }
                    // For IPDBillingInfo table

                    objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                    objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();

                    //find old record
                    objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                    objDOIPDBillingInfo.Flag = 6;
                    DataTable dtIPDBillingInfo = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

                    objDOIPDBillingInfo.ID = Convert.ToInt32(dtIPDBillingInfo.Rows[0]["ID"]);
                    objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                    objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]) + 0;
                    objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]) + 0;
                    objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]) + 0;
                    objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) + 0;
                    objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]) + Convert.ToDecimal(lblTotalCharges.Text);
                    objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]) + 0;
                    objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]) + 0;
                    objDOIPDBillingInfo.Flag = 2;
                    objDALIPDBillingInfo.Load(objDOIPDBillingInfo);

                    MessageBox.Show("Record Added Successfully...");
                    this.Close();
                }
            }
            else
                MessageBox.Show("Click On Verify Button First.");
        }



        
       

        private void btnVerify_Click(object sender, EventArgs e)
        {
                FLAGForVierify = 1;
                lblTotalCharges.Text = "0.00";//it is important           

                for (int i = 0; i < DGVTests.Rows.Count; i++)
                {

                    if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
                    {
                        lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(DGVTests["Charges", i].Value)).ToString();             
                    }                    
                }

            //for checkbox
                
                    if (txtECG.Text == ""||txtXRay.Text=="")
                    {
                        MessageBox.Show("Please Enter Any Value...");
                        if (txtECG.Text == "")
                        {
                            txtECG.BackColor = Color.Red;
                            txtECG.Focus();
                        }
                        else
                        {
                            txtXRay.BackColor = Color.Red;
                            txtXRay.Focus();
                        }
                        return;//it is used for rechecking all (from treeview and combo)
                    }
                    else
                    {
                        int cnt;
                        int testIDFromCheckboxes;
                        DataTable dt;

                        #region assigning multiple test of ECG
                        cnt = Convert.ToInt32(txtECG.Text);
                        if (cnt > 0)
                        {
                            testIDFromCheckboxes = Convert.ToInt32(chkboxECG.Tag);
                            objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
                            objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();

                            objDORadiologyTests.ID = testIDFromCheckboxes;
                            objDORadiologyTests.Flag = 4;
                            dt = objDALRadiologyTests.Load(objDORadiologyTests).Tables[0];


                            

                            //this is for coding purpose
                            lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(cnt * Convert.ToDecimal(dt.Rows[0]["Charges"])));
                        }
                        #endregion
                        #region assigning multiple test of XRay
                        cnt = Convert.ToInt32(txtXRay.Text);
                        if (cnt > 0)
                        {
                            testIDFromCheckboxes = Convert.ToInt32(chkBoxXRay.Tag);
                            objDORadiologyTests = new DOSpecalistHospitalSystem.DORadiologyTests();
                            objDALRadiologyTests = new DALSpecalistHospitalSystem.DALRadiologyTests();

                            objDORadiologyTests.ID = testIDFromCheckboxes;
                            objDORadiologyTests.Flag = 4;
                            dt = objDALRadiologyTests.Load(objDORadiologyTests).Tables[0];



                            //this is for coding purpose
                            lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(cnt * Convert.ToDecimal(dt.Rows[0]["Charges"])));
                        }
                        #endregion

                    }
                
             
        }

        private void chkBoxXRay_CheckedChanged(object sender, EventArgs e)
        {
              if (chkBoxXRay.Checked)
                  txtXRay.Enabled = true;
              else
              {
                  txtXRay.Text = "0";
                  txtXRay.Enabled = false;
              }
        }

        private void chkboxECG_CheckedChanged(object sender, EventArgs e)
        {
            if (chkboxECG.Checked)
                txtECG.Enabled = true;
            else
            {
                txtECG.Text = "0";
                txtECG.Enabled = false;
            }
        }

        private void frmECGAndRadiologyTests_Load_1(object sender, EventArgs e)
        {

        }

     

      
     

     
    }
}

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
    public partial class frmDrugsAndDisposables : Form
    {

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DODrugsAndDisposables objDODrugsAndDisposables;
        DALSpecalistHospitalSystem.DALDrugsAndDisposables objDALDrugsAndDisposables;

        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        public int IPDPatientId_Public;
        public int PatientId_Public;
        public int flag=0;
        public int FLAGForVierify =0;
        public int TestIdArr_Length;
        public int quantity;

        public frmDrugsAndDisposables(DataTable DT)
        {
            try
            {
                InitializeComponent();
                dtpAddedOn.Value = System.DateTime.Now;
                
                dataGridView1.DataSource = DT;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;

                IPDPatientId_Public = Convert.ToInt32(DT.Rows[0]["PatientIPDID"]);
                PatientId_Public = Convert.ToInt32(DT.Rows[0]["PatientId"]);
                
                objDODrugsAndDisposables = new DOSpecalistHospitalSystem.DODrugsAndDisposables();
                objDALDrugsAndDisposables = new DALSpecalistHospitalSystem.DALDrugsAndDisposables();
                objDODrugsAndDisposables.Flag = 5;
                DataTable dt = objDALDrugsAndDisposables.Load(objDODrugsAndDisposables).Tables[0];
                        

                DGVTests.DataSource = dt;
                DGVTests.Columns["ID"].Visible = false;
                DGVTests.Columns["MasterID"].Visible = false;
               // DGVTests.Columns["Qty"].Visible = false;
                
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

     


      

        private void frmDrugsAndDisposables_Load(object sender, EventArgs e)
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

                    objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                    objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();

                    int[] TestIdArr = new int[DGVTests.Rows.Count];
                    for (int i = 0; i < DGVTests.Rows.Count; i++)
                    {
                        
                        if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))
                        {
                            int Test_ProceduresID = Convert.ToInt32(DGVTests["ID", i].Value);
                           decimal Charges = Convert.ToDecimal(DGVTests["Charges", i].Value) ;


                           int Cnt_Qty = Convert.ToInt32(DGVTests["ColQty",i].Value);
                            while (Cnt_Qty > 0)
                            {
                                objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                                objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                                objDOPatientIPDTests_Procedures.MasterHead = 5;//for radiology tests
                                objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                                objDOPatientIPDTests_Procedures.Test_ProceduresID = Test_ProceduresID;
                                objDOPatientIPDTests_Procedures.Charges = Convert.ToDecimal(Charges);
                                objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                                objDOPatientIPDTests_Procedures.Flag = 1;
                                objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                                Cnt_Qty--;
                                
                            }
                           
                          
                        }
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
                    objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]) + 0;
                    objDOIPDBillingInfo.DrugsAndDisposablesCharges =Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]) + Convert.ToDecimal(lblTotalCharges.Text);
                  
                    objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]) + 0;
                    objDOIPDBillingInfo.Flag = 2;
                    objDALIPDBillingInfo.Load(objDOIPDBillingInfo);


                    MessageBox.Show("Record Added Successfully...");
                    this.Close();
                 
                }
                else
                    MessageBox.Show("Click On Verify Button First.");
            }
        }


        
       

        private void btnVerify_Click(object sender, EventArgs e)
        {
           FLAGForVierify = 1;
            lblTotalCharges.Text = "0.00";
           decimal TotalAmount =0;
           for (int dr_cnt = 0; dr_cnt < DGVTests.Rows.Count - 1; dr_cnt++)
            {
                TotalAmount += Convert.ToDecimal(DGVTests["TotalAmount", dr_cnt].Value);

            }

           lblTotalCharges.Text =Convert.ToString(TotalAmount);

            //    FLAGForVierify = 1;
            //  //  lblQuantity.Text = "0.00";
            //    lblTotalCharges.Text = "0.00";//it is important           
                
            //    //for (int i = 0; i < DGVTests.Rows.Count; i++)
            //    //{

            //       int[] TestIdArr = new int[DGVTests.Rows.Count];
            //        for (int i = 0; i < DGVTests.Rows.Count; i++)
            //        {
            //            if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))
            //            {
            //                int Test_ProceduresID = Convert.ToInt32(DGVTests["ID", i].Value);
            //                decimal Charges = Convert.ToDecimal(DGVTests["Charges", i].Value);

            //                int Cnt_Qty = Convert.ToInt32(DGVTests.CurrentRow.Cells[0].Value);

            //                int cnt;
            //                int Count_Qty;
            //                int testIDFromCheckboxes;
            //                DataTable dt;


            //                cnt = Convert.ToInt32(DGVTests.CurrentRow.Cells[1].Value);
            //                Count_Qty = Convert.ToInt32(DGVTests.CurrentRow.Cells[5].Value);
            //                //cnt = Convert.ToInt32(txtECG.Text);
            //                if (cnt > 0)
            //                {
            //                    testIDFromCheckboxes = Test_ProceduresID;

            //                    objDODrugsAndDisposables = new DOSpecalistHospitalSystem.DODrugsAndDisposables();
            //                    objDALDrugsAndDisposables = new DALSpecalistHospitalSystem.DALDrugsAndDisposables();

            //                    objDODrugsAndDisposables.ID = Test_ProceduresID;
            //                    objDODrugsAndDisposables.Qty = Count_Qty;
            //                    objDODrugsAndDisposables.Flag = 4;
            //                    dt = objDALDrugsAndDisposables.Load(objDODrugsAndDisposables).Tables[0];




            //                    //this is for coding purpose
            //                    lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(Count_Qty * Convert.ToDecimal(dt.Rows[0]["Charges"])));
            //                }

            //                frmDrugsAndDisposables_Load_1(sender, e);
            //                //if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))//this is important point of DGV for LEARNING
            //                //{
            //                   // lblTotalCharges.Text = (Convert.ToDecimal(DGVTests["Charges", i].Value) * Convert.ToDecimal(DGVTests["ColQty", i].Value)).ToString();

            //                //}
                              
            //            }
            //        }

            ////new code
                   
             
        }

        private void frmDrugsAndDisposables_Load_1(object sender, EventArgs e)
        {

        }

        private void DGVTests_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            decimal Amount;
            int Qty;
            if (decimal.TryParse(DGVTests.Rows[e.RowIndex].Cells["Charges"].Value.ToString(), out Amount) && int.TryParse(DGVTests.Rows[e.RowIndex].Cells["ColQty"].Value.ToString(), out Qty))
            {
                decimal Total = Amount * Qty;
                DGVTests.Rows[e.RowIndex].Cells["TotalAmount"].Value = Total.ToString();
            }
        } 
    }
}

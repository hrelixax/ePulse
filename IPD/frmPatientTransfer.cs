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
    public partial class frmPatientTransfer : Form
    {
        public int PatientId_Public;
        public int selectedby;
        public int PatientIPDId_Public;
        private int IsLoaded ;
        

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        DOSpecalistHospitalSystem.DORoomSegment objDORoomSegment;
        DALSpecalistHospitalSystem.DALRoomSegment objDALRoomSegment;

        DOSpecalistHospitalSystem.DOMaster_Bed objDOMaster_Bed;
        DALSpecalistHospitalSystem.DALMaster_Bed objDALMaster_Bed;

        DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment objDOIPDPatient_RoomSegment;
        DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment objDALIPDPatient_RoomSegment;

          

         public frmPatientTransfer(DataTable dt)
         {
             try
             {
                 InitializeComponent();
                 dtpAddedOn.Value = System.DateTime.Now;
                 
                 dataGridView1.DataSource = dt;
                 PatientIPDId_Public = Convert.ToInt32(dt.Rows[0]["PatientIPDID"]);

                 objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                 objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                 objDORoomSegment.Flag = 4;
                 DataTable dt1 = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                 cmbNewRoomSegment.DataSource = dt1;
                 cmbNewRoomSegment.DisplayMember = "Name";
                 cmbNewRoomSegment.ValueMember = "ID";

                 
                 txtOldRoomSegment.Text = dt.Rows[0]["RoomSegment"].ToString();
                 txtOldBedNo.Text=dt.Rows[0]["BedNo"].ToString();

                 IsLoaded = 1;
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

         private void btnSave_Click(object sender, EventArgs e)
         {
             try
             {                 
                  
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void btnExit_Click_1(object sender, EventArgs e)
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

      


       

         private void btnSave_Click_1(object sender, EventArgs e)
         {
             try
             {
                 frmAddedOn o = new frmAddedOn();
                 o.ShowDialog();//don't use o.show() here
                 if (o.Flag_Save == true)
                 {
                     dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

                     int NewBedNo = Convert.ToInt32(cmbNewBedNo.Text);
                     int NewRoomSegmentID = Convert.ToInt32(cmbNewRoomSegment.SelectedValue);

                     #region//update PatientIPD table
                     objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                     objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                     objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                     objDOPatientIPD.Flag = 4;
                     DataTable dtPatientIPD = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                     objDOPatientIPD.PatientIPDID = PatientIPDId_Public;
                     objDOPatientIPD.PatientId = Convert.ToInt32(dtPatientIPD.Rows[0]["PatientId"]);
                     objDOPatientIPD.AdmissionDate = Convert.ToDateTime(dtPatientIPD.Rows[0]["AdmissionDate"]);
                     objDOPatientIPD.DischargeDate = Convert.ToDateTime(dtPatientIPD.Rows[0]["DischargeDate"]);
                     objDOPatientIPD.RelativeFName = dtPatientIPD.Rows[0]["RelativeFName"].ToString();
                     objDOPatientIPD.RelativeMName = dtPatientIPD.Rows[0]["RelativeMName"].ToString();
                     objDOPatientIPD.RelativeLName = dtPatientIPD.Rows[0]["RelativeLName"].ToString();
                     objDOPatientIPD.RelativeTeleNo = dtPatientIPD.Rows[0]["RelativeTeleNo"].ToString();
                     objDOPatientIPD.Relation = dtPatientIPD.Rows[0]["Relation"].ToString();
                     objDOPatientIPD.AdmissionType = Convert.ToInt32(dtPatientIPD.Rows[0]["AdmissionType"]);
                     objDOPatientIPD.RoomSegmentID = NewRoomSegmentID;
                     objDOPatientIPD.BedNo = NewBedNo;
                     objDOPatientIPD.ConsultantID = Convert.ToInt32(dtPatientIPD.Rows[0]["ConsultantID"]);
                     objDOPatientIPD.PatientIPDIDWithSr = Convert.ToString(dtPatientIPD.Rows[0]["PatientIPDIDWithSr"]);
                     objDOPatientIPD.Flag = 2;//update
                     objDALPatientIPD.Load(objDOPatientIPD);
                     #endregion

                     #region//for Vacant/nonVacant OLD
                     ////for Master Bed table to deallocation of old & allocation of new bedno.

                     ////first: deallocation
                     //int OldBedNo = Convert.ToInt32(txtOldBedNo.Text);
                     //objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                     //objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();

                     ////find RoomSegmentID using name
                     //objDORoomSegment.Name = txtOldRoomSegment.Text;
                     //objDORoomSegment.Flag = 7;
                     //DataTable dtRSeg= objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                     //int OldRoomSegmentID = Convert.ToInt32(dtRSeg.Rows[0]["ID"]);


                     //objDOMaster_Bed.RoomSegmentID = OldRoomSegmentID;
                     //objDOMaster_Bed.BedNo = OldBedNo;
                     //objDOMaster_Bed.Flag = 8;
                     //DataTable dt = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];
                     //objDOMaster_Bed.ID = Convert.ToInt32(dt.Rows[0]["ID"]);
                     //objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dt.Rows[0]["RoomSegmentID"]);
                     //objDOMaster_Bed.BedNo = Convert.ToInt32(dt.Rows[0]["BedNo"]);
                     //objDOMaster_Bed.IsVacant = 0;//assign here, that it is vacant
                     //objDOMaster_Bed.Flag = 2;//update
                     //objDALMaster_Bed.Load(objDOMaster_Bed);

                     ////second: allocate new bed no.

                     //objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                     //objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();

                     //objDOMaster_Bed.RoomSegmentID = NewRoomSegmentID;
                     //objDOMaster_Bed.BedNo = NewBedNo;
                     //objDOMaster_Bed.Flag = 8;
                     //DataTable dtForNewBedNo  = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];
                     //objDOMaster_Bed.ID = Convert.ToInt32(dtForNewBedNo.Rows[0]["ID"]);
                     //objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dtForNewBedNo.Rows[0]["RoomSegmentID"]);
                     //objDOMaster_Bed.BedNo = Convert.ToInt32(dtForNewBedNo.Rows[0]["BedNo"]);
                     //objDOMaster_Bed.IsVacant = 1;//assign here, that it is not vacant
                     //objDOMaster_Bed.Flag = 2;//update
                     //objDALMaster_Bed.Load(objDOMaster_Bed);
                     #endregion


                     #region////for Vacant/nonVacant NEW
                     //first: deallocation
                     int BedNo = Convert.ToInt32(txtOldBedNo.Text);
                     objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                     objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                     //int RoomSegment = Convert.ToInt32(cmbOldRoomSegment.Text);
                     objDOMaster_Bed.BedNo = BedNo;

                     objDOMaster_Bed.Flag = 9;
                     DataTable dt = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];

                     //here "for loop" is because of same bed is used as multiple ward
                     for (int item = 0; item < dt.Rows.Count; item++)
                     {
                         objDOMaster_Bed.ID = Convert.ToInt32(dt.Rows[item]["ID"]);
                         objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dt.Rows[item]["RoomSegmentID"]);
                         objDOMaster_Bed.BedNo = Convert.ToInt32(dt.Rows[item]["BedNo"]);
                         objDOMaster_Bed.IsVacant = 0;//assign here, that it is vacant
                         objDOMaster_Bed.Flag = 2;
                         objDALMaster_Bed.Load(objDOMaster_Bed);
                     }

                     ////second: allocate new bed no.

                     objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                     objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                     //int RoomSegment = NewRoomSegmentID;
                     objDOMaster_Bed.BedNo = NewBedNo;

                     objDOMaster_Bed.Flag = 9;
                     DataTable dt_for_new_table = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];

                     //here "for loop" is because of same bed is used as multiple ward
                     for (int item = 0; item < dt_for_new_table.Rows.Count; item++)
                     {
                         objDOMaster_Bed.ID = Convert.ToInt32(dt_for_new_table.Rows[item]["ID"]);
                         objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(dt_for_new_table.Rows[item]["RoomSegmentID"]);
                         objDOMaster_Bed.BedNo = Convert.ToInt32(dt_for_new_table.Rows[item]["BedNo"]);
                         objDOMaster_Bed.IsVacant = 1;//assign here, that it is not vacant
                         objDOMaster_Bed.Flag = 2;
                         objDALMaster_Bed.Load(objDOMaster_Bed);
                     }
                     #endregion


                     #region//updating data in table IPDPatient_WardType

                     objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                     objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();
                     objDOIPDPatient_RoomSegment.IPDId = PatientIPDId_Public.ToString();
                     objDOIPDPatient_RoomSegment.Flag = 7;//for last record wrt ipdid
                     DataTable dtPatient_WardType = objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment).Tables[0];

                     objDOIPDPatient_RoomSegment.ID = Convert.ToInt32(dtPatient_WardType.Rows[0]["ID"]);
                     objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(dtPatient_WardType.Rows[0]["RoomSegmentId"]);
                     objDOIPDPatient_RoomSegment.RoomNo = 0;
                     objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(dtPatient_WardType.Rows[0]["BedNo"]);
                     objDOIPDPatient_RoomSegment.IPDId = dtPatient_WardType.Rows[0]["IPDId"].ToString();
                     objDOIPDPatient_RoomSegment.FromDate = Convert.ToDateTime(dtPatient_WardType.Rows[0]["FromDate"]);
                     objDOIPDPatient_RoomSegment.ToDate = dtpAddedOn.Value;
                     objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToDecimal(dtPatient_WardType.Rows[0]["AppliedRoomCharges"]);
                     objDOIPDPatient_RoomSegment.Flag = 2;
                     objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment);
                     #endregion

                     //inserting data into table IPDPatient_WardType

                     //objDOIPDPatient_RoomSegment = new DOSpecalistHospitalSystem.DOIPDPatient_RoomSegment();
                     //objDALIPDPatient_RoomSegment = new DALSpecalistHospitalSystem.DALIPDPatient_RoomSegment();

                     int MaxCount = Convert.ToInt32(objDALIPDPatient_RoomSegment.GetMaxCount());
                     objDOIPDPatient_RoomSegment.ID = MaxCount;
                     objDOIPDPatient_RoomSegment.RoomSegmentId = Convert.ToInt32(cmbNewRoomSegment.SelectedValue);
                     objDOIPDPatient_RoomSegment.RoomNo = 0;
                     objDOIPDPatient_RoomSegment.BedNo = Convert.ToInt32(cmbNewBedNo.SelectedValue);
                     objDOIPDPatient_RoomSegment.IPDId = dtPatient_WardType.Rows[0]["IPDId"].ToString();
                     objDOIPDPatient_RoomSegment.FromDate = dtpAddedOn.Value;
                     objDOIPDPatient_RoomSegment.ToDate = dtpAddedOn.Value;

                     //finding current bed charges for perticular bed
                     objDORoomSegment = new DOSpecalistHospitalSystem.DORoomSegment();
                     objDALRoomSegment = new DALSpecalistHospitalSystem.DALRoomSegment();
                     objDORoomSegment.ID = Convert.ToInt32(cmbNewRoomSegment.SelectedValue);
                     objDORoomSegment.Flag = 5;
                     DataTable dtRoomSegment = objDALRoomSegment.Load(objDORoomSegment).Tables[0];
                     objDOIPDPatient_RoomSegment.AppliedRoomCharges = Convert.ToDecimal(dtRoomSegment.Rows[0]["Charge"]);

                     objDOIPDPatient_RoomSegment.Flag = 1;
                     objDALIPDPatient_RoomSegment.Load(objDOIPDPatient_RoomSegment);

                     MessageBox.Show("Record Added Successfully...");


                     //frmFillIPD o = new frmFillIPD(PatientIPDId_Public);
                     //o.Show();
                     this.Close();
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }
         }

         private void frmPatientTransfer_Load(object sender, EventArgs e)
         {
             dtpAddedOn.Value = System.DateTime.Now;
         }

         private void cmbNewRoomSegment_SelectedIndexChanged(object sender, EventArgs e)
         {
             if(IsLoaded == 1)
             {
                 objDOMaster_Bed = new DOSpecalistHospitalSystem.DOMaster_Bed();
                 objDALMaster_Bed = new DALSpecalistHospitalSystem.DALMaster_Bed();
                 objDOMaster_Bed.RoomSegmentID = Convert.ToInt32(cmbNewRoomSegment.SelectedValue);
                 objDOMaster_Bed.Flag = 6;
                 DataTable dt3 = objDALMaster_Bed.Load(objDOMaster_Bed).Tables[0];
                 cmbNewBedNo.DataSource = dt3;
                 cmbNewBedNo.DisplayMember = "BedNo";
                 cmbNewBedNo.ValueMember = "ID";
                 
             }
         }
      
    }
}

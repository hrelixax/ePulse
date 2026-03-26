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

namespace SpecalistHospitalSystem
{
    
    public partial class frmMaster_Call_Entry : Form
    {

        #region declare all obj
        DOSpecalistHospitalSystem.DOMaster_Call_Entry objDOMaster_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Call_Entry objDALMaster_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        DOSpecalistHospitalSystem.DOMaster_Type_Of_Call_For_Call_Entry objDOMaster_Type_Of_Call_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Type_Of_Call_For_Call_Entry objDALMaster_Type_Of_Call_For_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Purpose_Of_Call_For_Call_Entry objDOMaster_Purpose_Of_Call_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Purpose_Of_Call_For_Call_Entry objDALMaster_Purpose_Of_Call_For_Call_Entry;

        DOSpecalistHospitalSystem.DOMaster_Call_Status_For_Call_Entry objDOMaster_Call_Status_For_Call_Entry;
        DALSpecalistHospitalSystem.DALMaster_Call_Status_For_Call_Entry objDALMaster_Call_Status_For_Call_Entry;
        #endregion

        public int single;
        public int selectedby;
        public int update=0;
      

        public void FILL_ALL()
        {
            objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
            objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();

            #region Cmb_Search_Doctor
            objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
            objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
            objDOMaster_ReferredDoc.Flag = 4;
            DataTable dt = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];
            dt.DefaultView.Sort = "Name asc";
            cmbSearch_Doctor.DataSource = dt;
            cmbSearch_Doctor.DisplayMember = "Name";
            cmbSearch_Doctor.ValueMember = "RefDocId";

            

            
            #endregion

            #region Doctor
            objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
            objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
            objDOMaster_ReferredDoc.Flag = 4;
            DataTable dt1 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];
            dt1.DefaultView.Sort = "Name asc";
            cmbDoctor.DataSource = dt1;
            cmbDoctor.DisplayMember = "Name";
            cmbDoctor.ValueMember = "RefDocId";
           
            #endregion

            #region Type Of Call
            objDOMaster_Type_Of_Call_For_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Type_Of_Call_For_Call_Entry();
            objDALMaster_Type_Of_Call_For_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Type_Of_Call_For_Call_Entry();

            objDOMaster_Type_Of_Call_For_Call_Entry.Flag = 5;

            DataTable dttypeofcall = objDALMaster_Type_Of_Call_For_Call_Entry.Load(objDOMaster_Type_Of_Call_For_Call_Entry).Tables[0];
            cmbType_Of_Call.DataSource = dttypeofcall;
            cmbType_Of_Call.DisplayMember = "Name";
            cmbType_Of_Call.ValueMember = "ID";
            #endregion

            #region Purpose_Of_Call combo
            objDOMaster_Purpose_Of_Call_For_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Purpose_Of_Call_For_Call_Entry();
            objDALMaster_Purpose_Of_Call_For_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Purpose_Of_Call_For_Call_Entry();
            objDOMaster_Purpose_Of_Call_For_Call_Entry.Flag = 5;
            DataTable dtPurpose_Of_Call = objDALMaster_Purpose_Of_Call_For_Call_Entry.Load(objDOMaster_Purpose_Of_Call_For_Call_Entry).Tables[0];
            dtPurpose_Of_Call.DefaultView.Sort = "Name asc";
            cmbPurpose_Of_Call.DataSource = dtPurpose_Of_Call;
            cmbPurpose_Of_Call.DisplayMember = "Name";
            cmbPurpose_Of_Call.ValueMember = "ID";
            #endregion

            #region Call_Status combo
            objDOMaster_Call_Status_For_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Status_For_Call_Entry();
            objDALMaster_Call_Status_For_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Status_For_Call_Entry();
            objDOMaster_Call_Status_For_Call_Entry.Flag = 5;
            DataTable dtCall_Status = objDALMaster_Call_Status_For_Call_Entry.Load(objDOMaster_Call_Status_For_Call_Entry).Tables[0];
            dtCall_Status.DefaultView.Sort = "Name asc";

            cmbCall_Status.DataSource = dtCall_Status;
            cmbCall_Status.DisplayMember = "Name";
            cmbCall_Status.ValueMember = "ID";
            #endregion
        }

        public frmMaster_Call_Entry()
        {            
                InitializeComponent();
                dtpCallDate.Value = System.DateTime.Now;
                dtpFollow_Up_Date.Value = System.DateTime.Now;
                dtpSearch.Value = System.DateTime.Now;

                FILL_ALL();
               
        }
        public frmMaster_Call_Entry(int ID)
        {
            InitializeComponent();
            dtpCallDate.Value = System.DateTime.Now;
            dtpFollow_Up_Date.Value = System.DateTime.Now;
            dtpSearch.Value = System.DateTime.Now;

            FILL_ALL();
            update = 1;

            #region filling found data
            objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
            objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();
            objDOMaster_Call_Entry.ID = ID;
            objDOMaster_Call_Entry.Flag = 4;
            DataTable DTSearch = objDALMaster_Call_Entry.Load(objDOMaster_Call_Entry).Tables[0];

            txtID.Text = Convert.ToString(DTSearch.Rows[0]["ID"]);
            cmbType_Of_Call.SelectedValue = Convert.ToInt32(DTSearch.Rows[0]["Type_Of_Call"]);
            cmbDoctor.SelectedValue = Convert.ToInt32(DTSearch.Rows[0]["Doctor_ID"]);
            cmbPurpose_Of_Call.SelectedValue = Convert.ToInt32(DTSearch.Rows[0]["Purpose_Of_Call"]);
            txtDetailsOfCall.Text=DTSearch.Rows[0]["Purpose_Of_Call"].ToString();
            txtDetailsOfCall.Text = DTSearch.Rows[0]["Details_Of_Call"].ToString();
            dtpFollow_Up_Date.Value = Convert.ToDateTime(DTSearch.Rows[0]["Follow_Up_Date"]);
            cmbCall_Status.SelectedValue = Convert.ToInt32(DTSearch.Rows[0]["Call_Status"]);
            dtpCallDate.Value = Convert.ToDateTime(DTSearch.Rows[0]["Call_Date"]);
            txtRemarks.Text = Convert.ToString(DTSearch.Rows[0]["Remarks"]);
            #endregion
        }
       
        private void btnExit_Click(object sender, EventArgs e)
        {          
                this.Close();          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
                objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();

                objDOMaster_Call_Entry.ID = Convert.ToInt32(txtID.Text);
                objDOMaster_Call_Entry.Type_Of_Call = Convert.ToInt32(cmbType_Of_Call.SelectedValue);
                objDOMaster_Call_Entry.Doctor_ID = Convert.ToInt32(cmbDoctor.SelectedValue);
                objDOMaster_Call_Entry.Purpose_Of_Call = Convert.ToInt32(cmbPurpose_Of_Call.SelectedValue);
                objDOMaster_Call_Entry.Details_Of_Call = txtDetailsOfCall.Text;
                objDOMaster_Call_Entry.Follow_Up_Date = dtpFollow_Up_Date.Value;
                objDOMaster_Call_Entry.Call_Status = Convert.ToInt32(cmbCall_Status.SelectedValue);
                objDOMaster_Call_Entry.Remarks = txtRemarks.Text;
                objDOMaster_Call_Entry.Call_Date = dtpCallDate.Value;
                    if (update == 1)
                    {
                        #region update
                        //objDOMaster_Call_Entry.ID = Convert.ToInt32(txtID.Text);
                        //objDOMaster_Call_Entry.Type_Of_Call = Convert.ToInt32(cmbType_Of_Call.SelectedValue);
                        //objDOMaster_Call_Entry.Doctor_ID = Convert.ToInt32(cmbDoctor.SelectedValue);
                        //objDOMaster_Call_Entry.Purpose_Of_Call = Convert.ToInt32(cmbPurpose_Of_Call.SelectedValue);
                        //objDOMaster_Call_Entry.Details_Of_Call = txtDetailsOfCall.Text;
                        //objDOMaster_Call_Entry.Follow_Up_Date = dtpFollow_Up_Date.Value;
                        //objDOMaster_Call_Entry.Call_Status = Convert.ToInt32(cmbCall_Status.SelectedValue);
                        //objDOMaster_Call_Entry.Remarks = txtRemarks.Text;
                        objDOMaster_Call_Entry.Flag = 2;                      
                        MessageBox.Show("Record Updated Successfully!!!");
                        #endregion
                    }
                    else
                    {
                        #region insert new
                        //int MaxCount = Convert.ToInt32(objDALMaster_Call_Entry.GetMaxCount());
                        //objDOMaster_Call_Entry.ID = MaxCount;
                        //objDOMaster_Call_Entry.Type_Of_Call = Convert.ToInt32(cmbType_Of_Call.SelectedValue);
                        //objDOMaster_Call_Entry.Doctor_ID = Convert.ToInt32(cmbDoctor.SelectedValue);
                        //objDOMaster_Call_Entry.Purpose_Of_Call = Convert.ToInt32(cmbPurpose_Of_Call.SelectedValue);
                        //objDOMaster_Call_Entry.Details_Of_Call = txtDetailsOfCall.Text;
                        //objDOMaster_Call_Entry.Follow_Up_Date = dtpFollow_Up_Date.Value;
                        //objDOMaster_Call_Entry.Call_Status = Convert.ToInt32(cmbCall_Status.SelectedValue);
                        //objDOMaster_Call_Entry.Remarks = txtRemarks.Text;
                        //objDOMaster_Call_Entry.Call_Date = dtpCallDate.Value;
                        objDOMaster_Call_Entry.Flag = 1;                   
                        MessageBox.Show("Record Saved Successfully!!!");
                        #endregion
                    }
                    objDALMaster_Call_Entry.Load(objDOMaster_Call_Entry);
                    CLEAR_ALL();
                    FILL_ALL();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
           

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
                objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();

                    if (selectedby == 0)//by doctor
                    {
                        objDOMaster_Call_Entry.Doctor_ID = Convert.ToInt32(cmbSearch_Doctor.SelectedValue);
                        objDOMaster_Call_Entry.Flag = 6;
                    }
                    else if(selectedby==1)            //by date
                    {
                        objDOMaster_Call_Entry.Call_Date = dtpSearch.Value;
                        objDOMaster_Call_Entry.Flag = 7;
                    }
                    else            //by follow up date
                    {
                        objDOMaster_Call_Entry.Follow_Up_Date = dtpSearch.Value;
                        objDOMaster_Call_Entry.Flag = 8;
                    }
                    DataTable dt = objDALMaster_Call_Entry.Load(objDOMaster_Call_Entry).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        frmSearch o = new frmSearch(dt, "Search Master Call");
                        o.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Record Is Not Present!!!");
                        CLEAR_ALL();
                        FILL_ALL();
                    }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if (selectedby == 0)//by name
            {
                cmbSearch_Doctor.Visible = true;
                dtpSearch.Visible = false;
            }
            else
            {
                cmbSearch_Doctor.Visible = false;
                dtpSearch.Visible = true;
            }
            
        }

     
        public void CLEAR_ALL()
        {
            txtDetailsOfCall.Clear();
            txtID.Clear();
            txtRemarks.Clear();
            
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            CLEAR_ALL();
            FILL_ALL();
            objDOMaster_Call_Entry = new DOSpecalistHospitalSystem.DOMaster_Call_Entry();
            objDALMaster_Call_Entry = new DALSpecalistHospitalSystem.DALMaster_Call_Entry();
           
            txtID.Text = objDALMaster_Call_Entry.GetMaxCount().ToString();
            
            update = 0;
        }

        private void frmMaster_Call_Entry_Load(object sender, EventArgs e)
        {
            //FILL_ALL();
        }
      
    }
}

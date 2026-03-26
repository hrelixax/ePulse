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
    
    public partial class frmMaster_Medical_Camp : Form
    {
        DOSpecalistHospitalSystem.DOMaster_Medical_Camp objDOMaster_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Medical_Camp objDALMaster_Medical_Camp;

        DOSpecalistHospitalSystem.DOMaster_Type_Of_Camp_For_Medical_Camp objDOMaster_Type_Of_Camp_For_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Type_Of_Camp_For_Medical_Camp objDALMaster_Type_Of_Camp_For_Medical_Camp;

        DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp objDOMaster_Camp_Components_For_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp objDALMaster_Camp_Components_For_Medical_Camp;

        DOSpecalistHospitalSystem.DOMaster_Overall_Response_For_Medical_Camp objDOMaster_Overall_Response_For_Medical_Camp;
        DALSpecalistHospitalSystem.DALMaster_Overall_Response_For_Medical_Camp objDALMaster_Overall_Response_For_Medical_Camp;


        public int single;
        public int selectedby;
        public int update=0;
        public int RefDocId_Public;
        public string Public_Camp_Components = "";
        public void Fill_All()
        {
         
            #region Type Of Call
                objDOMaster_Type_Of_Camp_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Type_Of_Camp_For_Medical_Camp();
                objDALMaster_Type_Of_Camp_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Type_Of_Camp_For_Medical_Camp();
                objDOMaster_Type_Of_Camp_For_Medical_Camp.Flag = 5;
                DataTable dtType_Of_Camp_For_Medical_Camp = objDALMaster_Type_Of_Camp_For_Medical_Camp.Load(objDOMaster_Type_Of_Camp_For_Medical_Camp).Tables[0];
                dtType_Of_Camp_For_Medical_Camp.DefaultView.Sort = "Name asc";
                cmbType_Of_Call.DataSource = dtType_Of_Camp_For_Medical_Camp;
                cmbType_Of_Call.DisplayMember = "Name";
                cmbType_Of_Call.ValueMember = "ID";
            #endregion
            #region Camp Components
                //objDOMaster_Camp_Components_For_Medical_Camp=new DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp();
                //objDALMaster_Camp_Components_For_Medical_Camp=new DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp();
                //objDOMaster_Camp_Components_For_Medical_Camp.Flag=5;
                //DataTable dtMaster_Camp_Components_For_Medical_Camp=objDALMaster_Camp_Components_For_Medical_Camp.Load(objDOMaster_Camp_Components_For_Medical_Camp).Tables[0];
                //foreach (int i in dtMaster_Camp_Components_For_Medical_Camp)
                //{
                //         chkLBCampComponents.Items.Insert(i,d
                //}
                
            #endregion
            #region Overall Response
                objDOMaster_Overall_Response_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Overall_Response_For_Medical_Camp();
                objDALMaster_Overall_Response_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Overall_Response_For_Medical_Camp();
                objDOMaster_Overall_Response_For_Medical_Camp.Flag = 5;
                DataTable dtOverall_Response_For_Medical_Camp = objDALMaster_Overall_Response_For_Medical_Camp.Load(objDOMaster_Overall_Response_For_Medical_Camp).Tables[0];
                dtOverall_Response_For_Medical_Camp.DefaultView.Sort = "Name asc";
                cmbOverall_Response.DataSource = dtOverall_Response_For_Medical_Camp;
                cmbOverall_Response.DisplayMember = "Name";
                cmbOverall_Response.ValueMember = "ID";
            #endregion
            #region Camp Components
                objDOMaster_Camp_Components_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp();
                objDALMaster_Camp_Components_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp();
                objDOMaster_Camp_Components_For_Medical_Camp.Flag = 5;
                DataTable dtt = objDALMaster_Camp_Components_For_Medical_Camp.Load(objDOMaster_Camp_Components_For_Medical_Camp).Tables[0];
                dtt.DefaultView.Sort = "Name asc";

                for (int i = 0; i < dtt.Rows.Count;i++ )
                    chkLBCampComponents.Items.Add(dtt.Rows[i]["Name"]);

            #endregion
        }

        public frmMaster_Medical_Camp()
        {            
                InitializeComponent();
                dtpDate.Value = System.DateTime.Now;
                dtpSearch.Value = System.DateTime.Now;
                //FillAll();
        }
        public frmMaster_Medical_Camp(int ID)//for update
        {
            try
            {
                InitializeComponent();
                dtpDate.Value = System.DateTime.Now;
                dtpSearch.Value = System.DateTime.Now;

                Fill_All();
                update = 1;
                objDOMaster_Medical_Camp=new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
                objDALMaster_Medical_Camp=new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();
                objDOMaster_Medical_Camp.ID = ID;
                objDOMaster_Medical_Camp.Flag=4;
                DataTable dtt=objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                txtID.Text = Convert.ToString(dtt.Rows[0]["ID"]);
                cmbType_Of_Call.SelectedValue = Convert.ToInt32(dtt.Rows[0]["Type_Of_Call"]);              
                txtLocation_Of_Camp.Text = Convert.ToString(dtt.Rows[0]["Location_Of_Camp"]);

                #region Camp Components
                string[] arr;
                string ss;
                ss = Convert.ToString(dtt.Rows[0]["Camp_Components"]);
                arr= ss.Split(',');
                int c;
                foreach (string  i in arr)
	            {
                    c = Convert.ToInt32(i);
                    c--;
		            chkLBCampComponents.SetItemCheckState(c,CheckState.Checked);
	            }
                

                #endregion
                txtDetails_Of_Camp.Text = Convert.ToString(dtt.Rows[0]["Details_Of_Camp"]);
                txtAttendance.Text = Convert.ToString(dtt.Rows[0]["Attendance"]);
                cmbOverall_Response.SelectedValue = Convert.ToInt32(dtt.Rows[0]["Overall_Response"]);
                txtRemarks.Text = Convert.ToString(dtt.Rows[0]["Remarks"]);
                dtpDate.Value = Convert.ToDateTime(dtt.Rows[0]["Date"]);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkLBCampComponents.CheckedItems.Count > 0)
                {
                    objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
                    objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();

                    objDOMaster_Medical_Camp.ID = Convert.ToInt32(txtID.Text);
                    objDOMaster_Medical_Camp.Type_Of_Call = Convert.ToInt32(cmbType_Of_Call.SelectedValue);
                    objDOMaster_Medical_Camp.Location_Of_Camp = txtLocation_Of_Camp.Text;
                    //is remaining...
                    //objDOMaster_Medical_Camp.Camp_Components
                    string s = "";
                    for (int i = 0; i < chkLBCampComponents.Items.Count; i++)
                    {
                        if (chkLBCampComponents.GetItemCheckState(i) == CheckState.Checked)
                            s = s + (i + 1) + ',';
                    }
                    s = s.Remove(s.Length - 1);
                    objDOMaster_Medical_Camp.Camp_Components = s;
                    objDOMaster_Medical_Camp.Details_Of_Camp = txtDetails_Of_Camp.Text;
                    objDOMaster_Medical_Camp.Attendance = Convert.ToInt32(txtAttendance.Text);
                    objDOMaster_Medical_Camp.Overall_Response = Convert.ToInt32(cmbOverall_Response.SelectedValue);
                    objDOMaster_Medical_Camp.Remarks = txtRemarks.Text;
                    objDOMaster_Medical_Camp.Date = dtpDate.Value;
                    if (update == 0)
                    {
                        objDOMaster_Medical_Camp.Flag = 1;
                        MessageBox.Show("Record Saved Successfully!!!");
                    }
                    else
                    {
                        objDOMaster_Medical_Camp.Flag = 2;
                        MessageBox.Show("Record Updated Successfully!!!");
                    }
                    objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp);
                    CLEAR_ALL();
                }
                else 
                {
                    MessageBox.Show("Select Camp Components...");
                }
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
                objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
                objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();
                objDOMaster_Medical_Camp.Date = dtpSearch.Value;
                objDOMaster_Medical_Camp.Flag = 6;//old 6

                DataTable dt1=objDALMaster_Medical_Camp.Load(objDOMaster_Medical_Camp).Tables[0];
                
                

                if (dt1.Rows.Count > 0)
                {
                    //add publicCampComponents in dt1
                    #region Getting Camp Components Names
                    string Camp_Components;
                    Camp_Components = dt1.Rows[0]["Camp_Components"].ToString();
                    Public_Camp_Components = "";
                    foreach (string i in Camp_Components.Split(','))
                    {
                        objDOMaster_Camp_Components_For_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Camp_Components_For_Medical_Camp();
                        objDALMaster_Camp_Components_For_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Camp_Components_For_Medical_Camp();
                        objDOMaster_Camp_Components_For_Medical_Camp.ID = Convert.ToInt32(i);
                        objDOMaster_Camp_Components_For_Medical_Camp.Flag = 4;
                        DataTable dtFor_CC_Name = objDALMaster_Camp_Components_For_Medical_Camp.Load(objDOMaster_Camp_Components_For_Medical_Camp).Tables[0];
                        Public_Camp_Components = Public_Camp_Components + dtFor_CC_Name.Rows[0]["Name"].ToString() + ",";
                    }
                    #endregion
                    Public_Camp_Components = Public_Camp_Components.Substring(0, Public_Camp_Components.Length - 1);
                    //add Camp_cmponents Names here in dtForDGV
                    dt1.Columns.Add("Camp Components");
                    dt1.Rows[0]["Camp Components"] = Public_Camp_Components;

                    //arrange columns
                    dt1.Columns["Camp Components"].SetOrdinal(3);


                    frmSearch o = new frmSearch(dt1, "Search Medical Camp");
                    o.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Record Not Found...");
                    CLEAR_ALL();
                    Fill_All();
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void CLEAR_ALL()
        {
            txtID.Clear();
            txtAttendance.Clear();
            txtDetails_Of_Camp.Clear();
            txtLocation_Of_Camp.Clear();
            txtRemarks.Clear();

            //uncheck all items
            for (int i = 0; i < chkLBCampComponents.Items.Count; i++)
            {
                if (chkLBCampComponents.GetItemCheckState(i) == CheckState.Checked)
                    chkLBCampComponents.SetItemCheckState(i,CheckState.Unchecked);
            }
        }
   
        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            CLEAR_ALL();
            Fill_All();
            objDOMaster_Medical_Camp = new DOSpecalistHospitalSystem.DOMaster_Medical_Camp();
            objDALMaster_Medical_Camp = new DALSpecalistHospitalSystem.DALMaster_Medical_Camp();
            txtID.Text = Convert.ToString(objDALMaster_Medical_Camp.GetMaxCount());
            
        }
      
    }
}

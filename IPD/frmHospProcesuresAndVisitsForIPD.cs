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


namespace SpecalistHospitalSystem
{
    public partial class frmHospProcesuresAndVisitsForIPD : Form
    {
        public int ProcedureId;

        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;  
        
        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        DOSpecalistHospitalSystem.DOPatient_LabTest objDOPatient_LabTest;
        DALSpecalistHospitalSystem.DALPatient_LabTest objDALPatient_LabTest;

        DOSpecalistHospitalSystem.DOMaster_ProcedureType objDOMaster_ProcedureType;
        DALSpecalistHospitalSystem.DALMaster_ProcedureType objDALMaster_ProcedureType;

        DOSpecalistHospitalSystem.DOMaster_Procedures objDOMaster_Procedures;
        DALSpecalistHospitalSystem.DALMaster_Procedures objDALMaster_Procedures;

        DOSpecalistHospitalSystem.DOVisitingConsultant objDOVisitingConsultant;
        DALSpecalistHospitalSystem.DALVisitingConsultant objDALVisitingConsultant;

        DOSpecalistHospitalSystem.DOIPD_VisitingConsultant objDOIPD_VisitingConsultant;
        DALSpecalistHospitalSystem.DALIPD_VisitingConsultant objDALIPD_VisitingConsultant;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public int IPDPatientId_Public;
        public int PatientId_Public;
        bool check;
        int flag1 ;
        decimal fee = 0;
        public int i=0;
        public int Flag_IPDForm;
        DataTable dt_Public;
        private decimal Total_Charges_LeftSide;
        private decimal Total_Charges_RightSide;

        //This is for IPD
        public frmHospProcesuresAndVisitsForIPD(DataTable dt)
        {
            try
            {
                InitializeComponent();
                dtpAddedOn.Value = System.DateTime.Now;

                dt_Public = dt;
                //objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                //objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                //objDOPatientIPD.PatientIPDID = IPDID;
                //objDOPatientIPD.Flag = 8;
                //dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["PatientIPDID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                IPDPatientId_Public=Convert.ToInt32(dt.Rows[0]["PatientIPDID"]);
                PatientId_Public = Convert.ToInt32(dt.Rows[0]["PatientId"]);  

                //for combo
                objDOVisitingConsultant = new DOSpecalistHospitalSystem.DOVisitingConsultant();
                objDALVisitingConsultant = new DALSpecalistHospitalSystem.DALVisitingConsultant();
                objDOVisitingConsultant.Flag = 9;
                DataTable dtVisitingConsultant = objDALVisitingConsultant.Load(objDOVisitingConsultant).Tables[0];
                dtVisitingConsultant.DefaultView.Sort = "Name asc";
                cmbVisitingConsultant.DataSource = dtVisitingConsultant;
                cmbVisitingConsultant.DisplayMember = "Name";
                cmbVisitingConsultant.ValueMember = "VisitingConsultantId";
                ////cmbVisitingConsultant.Enabled = true;
                ////-------------------------
                ////adding SELF


                DataRow drr;
                drr = dtVisitingConsultant.NewRow();
                drr["VisitingConsultantId"] = "0";
                drr["Name"] = "Select";
                dtVisitingConsultant.Rows.Add(drr);
                dtVisitingConsultant.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbVisitingConsultant.DataSource = dtVisitingConsultant;
                cmbVisitingConsultant.DisplayMember = "Name";
                cmbVisitingConsultant.ValueMember = "VisitingConsultantId";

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

        private void frmHospProcesuresAndVisitsForIPD_Load(object sender, EventArgs e)
        {
            objDOMaster_ProcedureType = new DOSpecalistHospitalSystem.DOMaster_ProcedureType();
            objDALMaster_ProcedureType = new DALSpecalistHospitalSystem.DALMaster_ProcedureType();

            objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
            objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();           
            
            ////new
            objDOMaster_ProcedureType.Flag=4;//selecting all
            DataTable MasterTable =objDALMaster_ProcedureType.Load(objDOMaster_ProcedureType).Tables[0];
            int rn = MasterTable.Rows.Count;
            
            for (int i = 0; i < rn; i++)
            {
                TreeNode t;
                t = new TreeNode(MasterTable.Rows[i]["ProcedureTypeName"].ToString(), 0, 0);               
                populatetree(i+1, t);
                treeView1.Nodes.Add(t);
                TreeViewHelper.hideCheck(treeView1, t);
            }

            #region checkboxes
            //Filling AssignAll Combo

            objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
            objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();
            objDOMaster_Procedures.Flag = 8;
            DataTable dtAssignAll = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];

            //for checkboxes
            checkBox1.Text = dtAssignAll.Rows[0]["ProcedureName"].ToString();
            checkBox1.Tag = dtAssignAll.Rows[0]["ProcedureId"].ToString();
            
            checkBox2.Text = dtAssignAll.Rows[1]["ProcedureName"].ToString();
            checkBox2.Tag = dtAssignAll.Rows[1]["ProcedureId"].ToString();

            checkBox3.Text = dtAssignAll.Rows[2]["ProcedureName"].ToString();
            checkBox3.Tag = dtAssignAll.Rows[2]["ProcedureId"].ToString();
            #endregion

            dtpAddedOn.Value = System.DateTime.Now;
        }

        private void populatetree(int iLabtesttypeID,TreeNode t)
        {
            objDOMaster_Procedures.ProcedureTypeId = iLabtesttypeID;
            objDOMaster_Procedures.Flag = 7;//selecting wrt MasterType
            DataTable DT = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
            ////sort in ascending order
            //DT.DefaultView.Sort = "ProcedureName asc";
            
            TreeNode t1;
            int cnt = DT.Rows.Count;

            
            
            for (int j = 0; j < cnt;j++ )
            {
                t1 = new TreeNode(DT.Rows[j]["ProcedureName"].ToString(), 0, 0);
                t1.Tag = DT.Rows[j]["ProcedureId"].ToString();//it is assign for getting fee at the last
                //t1.Text = DT.Rows[j]["ProcedureName"].ToString();
                t.Nodes.Add(t1); 
            }

            ////dataGridView1.DataSource = DT;
        }     
      
        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {   
            //selecting or deselecting all subnodes  
            KVselectall(e.Node, e.Node.Checked);
         
            if (e.Node.Parent != null)//this condition is because of ...
            {
   
                //write code for getting id,fee of test
                //MessageBox.Show(e.Node.Tag.ToString());
                int ProcedureId =Convert.ToInt32 (e.Node.Tag);
                string ProcedureName = e.Node.Text;                


                //now find its fee/charges
                objDOMaster_Procedures.ProcedureId = ProcedureId;
                objDOMaster_Procedures.Flag = 5;
                DataTable  dt1= objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
                    
            
                //add new row
             
                fee = Convert.ToDecimal(dt1.Rows[i]["HospCharge"]);

                //getting parent node name
                string parent_node_name="";
               
                    parent_node_name = e.Node.Parent.Text;

                    //find if it is checked or not;           
                    if (e.Node.Checked)
                    {
                        check = true;
                        lbAllTestIds.Items.Add(e.Node.Tag);
                        dataGridView2.DataSource = dt1;
                    }
                    else
                    {
                        check = false;
                        lbAllTestIds.Items.Remove(e.Node.Tag);
                        dataGridView2.DataSource = null;
                    }
                    //finding listbox
                    switch (parent_node_name)
                    {
                        case "Hospital Procedures":
                            if (check)
                            {
                                lbHospitalProcedures.Items.Add(ProcedureName);
                            }
                            else
                            {
                                lbHospitalProcedures.Items.Remove(ProcedureName);
                            }
                            break;

                        case "ConsultantVisits":
                            if (check)
                            {
                                lbConsultantVisits.Items.Add(ProcedureName);
                            }
                            else
                            {
                                lbConsultantVisits.Items.Remove(ProcedureName);
                            }
                            break;

                        case "ICU Procedures":
                            if (check)
                            {
                                lbICUProcedures.Items.Add(ProcedureName);
                            }
                            else
                            {
                                lbICUProcedures.Items.Remove(ProcedureName);
                            }
                            break; 
                       
                    }                  

                    //final
                    if (check)//|| flag1==0 )
                    {
                        //adding charges to total  
                        //lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(fee)).ToString();
                        Total_Charges_LeftSide = Total_Charges_LeftSide + Convert.ToDecimal(fee);
                    }
                    else
                    {
                        //subtracting charges from total                                       
                        //lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) - Convert.ToDecimal(fee)).ToString();
                        Total_Charges_LeftSide = Total_Charges_LeftSide - Convert.ToDecimal(fee);
                    }
                }    


            //////////getting full path after select
            ////////ArrayList nodeList = new ArrayList();
            ////////TreeNode node = (TreeNode)((TreeView)sender).SelectedNode;
            ////////nodeList.Add(node.FullPath);
        }

        //it is used for selecting or deselecting all subnodes
        private void KVselectall(TreeNode node, bool isChecked)
        {
            foreach (TreeNode item in node.Nodes)
            {               
                item.Checked = isChecked;
                if (item.Nodes.Count > 0)
                {
                    this.KVselectall(item, isChecked);
                }
            }
        }

        
       
//Magic Code
static class TreeViewHelper

{

private const int TVIF_STATE = 0x8;

private const int TVIS_STATEIMAGEMASK = 0xF000;

private const int TV_FIRST = 0x1100;

private const int TVM_SETITEM = TV_FIRST + 63;



public static void hideCheck(TreeView treeView, TreeNode node)

{

TVITEM tvItem = new TVITEM();

tvItem.hItem = node.Handle;

tvItem.mask = TVIF_STATE;

tvItem.stateMask = TVIS_STATEIMAGEMASK;

tvItem.state = 0;

IntPtr lparam = Marshal.AllocHGlobal(Marshal.SizeOf(tvItem));

Marshal.StructureToPtr(tvItem, lparam, false);

SendMessage(treeView.Handle, TVM_SETITEM, IntPtr.Zero, lparam);

}



private struct TVITEM

{

public int mask;

public IntPtr hItem;

public int state;

public int stateMask;

[MarshalAs(UnmanagedType.LPTStr)]

public String lpszText;

public int cchTextMax;

public int iImage;

public int iSelectedImage;

public int cChildren;

public IntPtr lParam;

}

[DllImport("user32.dll")]

static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

}

//////////KV assign old tree
////////public void gettestnames()
////////{
////////    objDOPatient_LabTest = new DOSpecalistHospitalSystem.DOPatient_LabTest();
////////    objDALPatient_LabTest = new DALSpecalistHospitalSystem.DALPatient_LabTest();

////////    objDOPatient_LabTest.OPDID = OPDPatientId_Public;
////////    objDOPatient_LabTest.Flag=6;
////////    DataTable dtProcedureName=objDALPatient_LabTest.Load(objDOPatient_LabTest).Tables[0];
////////    int k;
////////    string[] arrProcedureName=new string[dtProcedureName.Rows.Count];
////////    for (k = 0; k < dtProcedureName.Rows.Count;k++ )
////////    {
        
////////        arrProcedureName[k] = dtProcedureName.Rows[k]["ProcedureName"].ToString();
     
////////        CalculateNodes(this.treeView1.Nodes, arrProcedureName[k]);
////////    }
////////}

private void CalculateNodes(TreeNodeCollection treeNodeCollection,string ProcedureNameForSearch)
{
    foreach (TreeNode node in treeNodeCollection)
    {        
           if (node.Nodes.Count > 0)
           {
               foreach (TreeNode t in node.Nodes )
               {
                   if (t.Text == ProcedureNameForSearch)
                   {
                       t.Checked=true;
                       break;
                   }   
               }
                
           }
    }
}

private void btnClearAllTests_Click(object sender, EventArgs e)
{
    foreach (TreeNode item in this.treeView1.Nodes)
    {
        if (item.Nodes.Count > 0)
        {
            foreach (TreeNode t in item.Nodes)
            {
                t.Checked = false;                
            }
        }
        lblTotalCharges.Text = "0";
    }
}

private void btnSave_Click(object sender, EventArgs e)
{
    frmAddedOn o = new frmAddedOn();
    o.ShowDialog();//don't use o.show() here
    if (o.Flag_Save == true)
    {
        dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

        objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
        objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();
        int flag_Save = 1;
        #region For AssignMultiple Checkboxes

        #region CheckBox1
        if (checkBox1.Checked)
        {
            if (txtCheckbox1.Text == "")
            {
                MessageBox.Show("Please Enter Any Value...");
                txtCheckbox1.BackColor = Color.Red;
                txtCheckbox1.Focus();
                return;//it is used for rechecking all (from treeview and combo)
            }
            else
            {
                int cnt = Convert.ToInt32(txtCheckbox1.Text);
                int testIDFromCheckboxes = Convert.ToInt32(checkBox1.Tag);
                objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                objDOMaster_Procedures.ProcedureId = testIDFromCheckboxes;
                objDOMaster_Procedures.Flag = 5;
                DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];

                #region For loop used for assigning multiple test
                for (int i = 0; i < cnt; i++)
                {
                    objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                    objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                    objDOPatientIPDTests_Procedures.MasterHead = 2;//for HospProceduresAndVisits
                    objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                    objDOPatientIPDTests_Procedures.Test_ProceduresID = testIDFromCheckboxes;
                    objDOPatientIPDTests_Procedures.Charges = Convert.ToDecimal(dt.Rows[0]["HospCharge"]);
                    objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                    objDOPatientIPDTests_Procedures.Flag = 1;
                    objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                }
                #endregion
                //this is for coding purpose
                lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(cnt * Convert.ToDecimal(dt.Rows[0]["HospCharge"])));
            }
        }
        #endregion

        #region CheckBox2
        if (checkBox2.Checked)
        {
            if (txtCheckbox2.Text == "")
            {
                MessageBox.Show("Please Enter Any Value...");
                txtCheckbox2.BackColor = Color.Red;
                txtCheckbox2.Focus();
                return;//it is used for rechecking all (from treeview and combo)
            }
            else
            {
                int cnt = Convert.ToInt32(txtCheckbox2.Text);
                int testIDFromCheckboxes = Convert.ToInt32(checkBox2.Tag);
                objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                objDOMaster_Procedures.ProcedureId = testIDFromCheckboxes;
                objDOMaster_Procedures.Flag = 5;
                DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];

                #region For loop used for assigning multiple test
                for (int i = 0; i < cnt; i++)
                {
                    objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                    objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                    objDOPatientIPDTests_Procedures.MasterHead = 2;//for HospProceduresAndVisits
                    objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                    objDOPatientIPDTests_Procedures.Test_ProceduresID = testIDFromCheckboxes;
                    objDOPatientIPDTests_Procedures.Charges = Convert.ToDecimal(dt.Rows[0]["HospCharge"]);
                    objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                    objDOPatientIPDTests_Procedures.Flag = 1;
                    objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                }
                #endregion

                //this is for coding purpose
                lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(cnt * Convert.ToDecimal(dt.Rows[0]["HospCharge"])));
            }
        }
        #endregion

        #region CheckBox3
        if (checkBox3.Checked)
        {
            if (txtCheckbox3.Text == "")
            {
                MessageBox.Show("Please Enter Any Value...");
                txtCheckbox3.BackColor = Color.Red;
                txtCheckbox3.Focus();
                return;//it is used for rechecking all (from treeview and combo)
            }
            else
            {
                int cnt = Convert.ToInt32(txtCheckbox3.Text);
                int testIDFromCheckboxes = Convert.ToInt32(checkBox3.Tag);
                objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                objDOMaster_Procedures.ProcedureId = testIDFromCheckboxes;
                objDOMaster_Procedures.Flag = 5;
                DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];

                #region For loop used for assigning multiple test
                for (int i = 0; i < cnt; i++)
                {
                    objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                    objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                    objDOPatientIPDTests_Procedures.MasterHead = 2;//for HospProceduresAndVisits
                    objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                    objDOPatientIPDTests_Procedures.Test_ProceduresID = testIDFromCheckboxes;
                    objDOPatientIPDTests_Procedures.Charges = Convert.ToDecimal(dt.Rows[0]["HospCharge"]);
                    objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                    objDOPatientIPDTests_Procedures.Flag = 1;
                    objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                }
                #endregion

                //this is for coding purpose
                lblTotalCharges.Text = Convert.ToString(Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(cnt * Convert.ToDecimal(dt.Rows[0]["HospCharge"])));
            }
        }

        #endregion
        #endregion

       
            int ID_PatientIPDTests_Procedures;

            foreach (object i in lbAllTestIds.Items)
            {             
                int Test_ProceduresID = Convert.ToInt32(i);
                //find Charges & its MasterType
                if (Test_ProceduresID == 29 || Test_ProceduresID == 30)
                {
                    if (Convert.ToInt32(cmbVisitingConsultant.SelectedValue) == 0)
                    {
                        MessageBox.Show("Select Visiting Consultant Name");
                        flag_Save = 0;
                        break;
                    }
                    //else
                    //    flag_Save = 1;
                }
                
                if (flag_Save==1)
                {
                    #region For PatientIPDTests_Procedures
                    objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
                    objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

                    objDOMaster_Procedures.ProcedureId = Test_ProceduresID;
                    objDOMaster_Procedures.Flag = 5;
                    DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
                    decimal Charges = Convert.ToDecimal(dt.Rows[0]["HospCharge"]);

                    ID_PatientIPDTests_Procedures = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                    objDOPatientIPDTests_Procedures.ID = ID_PatientIPDTests_Procedures;
                    objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                    objDOPatientIPDTests_Procedures.MasterHead = 2;//for HospProceduresAndVisits
                    objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                    objDOPatientIPDTests_Procedures.Test_ProceduresID = Test_ProceduresID;
                    objDOPatientIPDTests_Procedures.Charges = Charges;
                    objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                    objDOPatientIPDTests_Procedures.Flag = 1;
                    objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
               
                    #endregion                     
                     
                    if (Test_ProceduresID == 29 || Test_ProceduresID == 30)
                    {
                        #region ForIPD_VisitingConsultant
               
                        objDOIPD_VisitingConsultant = new DOSpecalistHospitalSystem.DOIPD_VisitingConsultant();
                        objDALIPD_VisitingConsultant = new DALSpecalistHospitalSystem.DALIPD_VisitingConsultant();

                        objDOIPD_VisitingConsultant.Id = Convert.ToInt32(objDALIPD_VisitingConsultant.GetMaxCount());
                        objDOIPD_VisitingConsultant.PatientIPDTests_ProceduresID=ID_PatientIPDTests_Procedures;
                        objDOIPD_VisitingConsultant.IPDId = IPDPatientId_Public;
                        objDOIPD_VisitingConsultant.VisitDate = dtpAddedOn.Value;
                       
                            objDOIPD_VisitingConsultant.visitingConsultantId = Convert.ToInt32(cmbVisitingConsultant.SelectedValue);

                            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
                            objDOPatientIPD.PatientIPDID = IPDPatientId_Public;
                            objDOPatientIPD.Flag = 4;
                            DataTable dtt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];

                            objDOIPD_VisitingConsultant.RoomSegmentID = Convert.ToInt32(dtt.Rows[0]["RoomSegmentID"]);
                            objDOIPD_VisitingConsultant.BedNo = Convert.ToInt32(dtt.Rows[0]["BedNo"]);
                            objDOIPD_VisitingConsultant.Flag = 1;
                            objDALIPD_VisitingConsultant.Load(objDOIPD_VisitingConsultant);
                      
                        #endregion
                    }
                }              
            }

            #region For IPDBillingInfo table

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
            objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]) + Convert.ToDecimal(lblTotalCharges.Text);
            objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) + 0;
            objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]) + 0;
            objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]) + 0;
            objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]) + 0;
            objDOIPDBillingInfo.Flag = 2;
            objDALIPDBillingInfo.Load(objDOIPDBillingInfo);
            #endregion
            MessageBox.Show("Record Added Successfully...");

            this.Close();
        
      
    }
}

private void checkBox1_CheckedChanged(object sender, EventArgs e)
{
    if (checkBox1.Checked)
        txtCheckbox1.Enabled = true;
    else
    {
        txtCheckbox1.Text = "0";
        txtCheckbox1.Enabled = false;
    }
}

private void checkBox2_CheckedChanged(object sender, EventArgs e)
{
    if (checkBox2.Checked)
        txtCheckbox2.Enabled = true;
    else
    {
        txtCheckbox2.Text = "0";
        txtCheckbox2.Enabled = false;
    }
}

private void checkBox3_CheckedChanged(object sender, EventArgs e)
{
    if (checkBox3.Checked)
        txtCheckbox3.Enabled = true;
    else
    {
        txtCheckbox3.Text = "0";
        txtCheckbox3.Enabled = false;
    }
}

private void txtCheckbox1_Leave(object sender, EventArgs e)
{
    if(txtCheckbox1.Text=="")
       txtCheckbox1.Text="0";
}

private void txtCheckbox2_Leave(object sender, EventArgs e)
{
    if(txtCheckbox2.Text=="")
       txtCheckbox2.Text="0";
}

private void txtCheckbox3_Leave(object sender, EventArgs e)
{
    if(txtCheckbox3.Text=="")
       txtCheckbox3.Text="0";
}

private void txtCheckbox1_Enter(object sender, EventArgs e)
{
    txtCheckbox1.Text = "";
}

private void txtCheckbox2_Enter(object sender, EventArgs e)
{
    txtCheckbox2.Text = "";
}

private void txtCheckbox3_Enter(object sender, EventArgs e)
{
    txtCheckbox3.Text = "";
}

private void btnVerify_Click(object sender, EventArgs e)
{
    //it is only for showing the final total charges
    try
    {
        #region Find Right Side Total
        Total_Charges_RightSide = 0;
        int testIDFromCheckboxes=0;
        for (int cnt_ChkBox=1;cnt_ChkBox<=3;cnt_ChkBox++)
        {
            switch(cnt_ChkBox)
            {
                case 1:
                        testIDFromCheckboxes= Convert.ToInt32(checkBox1.Tag);
                break;
                case 2:
                        testIDFromCheckboxes= Convert.ToInt32(checkBox2.Tag);
                break;
                case 3:
                        testIDFromCheckboxes= Convert.ToInt32(checkBox3.Tag);
                break;
            }
            objDOMaster_Procedures = new DOSpecalistHospitalSystem.DOMaster_Procedures();
            objDALMaster_Procedures = new DALSpecalistHospitalSystem.DALMaster_Procedures();

            objDOMaster_Procedures.ProcedureId = testIDFromCheckboxes;
            objDOMaster_Procedures.Flag = 5;
            DataTable dt = objDALMaster_Procedures.Load(objDOMaster_Procedures).Tables[0];
            if (dt.Rows.Count > 0 && cnt_ChkBox == 1)
                Total_Charges_RightSide = Total_Charges_RightSide + (Convert.ToDecimal(dt.Rows[0]["HospCharge"]) * Convert.ToInt32(txtCheckbox1.Text));
            else if (dt.Rows.Count > 0 && cnt_ChkBox == 2)
                Total_Charges_RightSide = Total_Charges_RightSide + (Convert.ToDecimal(dt.Rows[0]["HospCharge"]) * Convert.ToInt32(txtCheckbox2.Text));
            else if (dt.Rows.Count > 0 && cnt_ChkBox == 3)
                Total_Charges_RightSide = Total_Charges_RightSide + (Convert.ToDecimal(dt.Rows[0]["HospCharge"]) * Convert.ToInt32(txtCheckbox3.Text));
        }

        #endregion

        lblTotalCharges.Text = Convert.ToString(Total_Charges_LeftSide + Total_Charges_RightSide);
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.ToString());
    }
}




}
    }


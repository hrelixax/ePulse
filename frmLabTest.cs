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
    public partial class frmLabTest : Form
    {
        public decimal _Lab_Amount;
    
        public decimal Lab_Amount
        {
            get
            {
                return _Lab_Amount;
            }
            //set
            //{
            //    _Lab_Amount = value;
            //}
        }
   
        public int LabTestId;

        //DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        //DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        //DOSpecalistHospitalSystem.DOPatient_LabTest objDOPatient_LabTest;
        //DALSpecalistHospitalSystem.DALPatient_LabTest objDALPatient_LabTest;

        DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
        DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;
        DOSpecalistHospitalSystem.DOAssignPatient_LabTest objDOAssignPatient_LabTest;
        DALSpecalistHospitalSystem.DALAssignPatient_LabTest objDALAssignPatient_LabTest;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOMaster_LabTestType objDOMaster_LabTestType;
        DALSpecalistHospitalSystem.DALMaster_LabTestType objDALMaster_LabTestType;

        DOSpecalistHospitalSystem.DOMaster_LabTest objDOMaster_LabTest;
        DALSpecalistHospitalSystem.DALMaster_LabTest objDALMaster_LabTest;

        public int OPDPatientId_Public;
        public int PatientId_Public;
        bool check;
        int flag1 ;
        decimal fee = 0;
        public int i=0;
        public int ConsultantId;
        public string OPDIDString;
      
        public frmLabTest()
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
        public int Flag_Filling_Grid;
        //for datagridview
        public frmLabTest(int OPDPatientId, int j)//here j is Flag_Filling_Grid flag for updatation
        {
            try
            {
                Flag_Filling_Grid = j;
                //////if (j == 1)//means restore all tests    
                //////{
                //////    Flag_Filling_Grid = 22;//flag for [SP_PatientOPD]                
                //////}
                //////else
                //////{
                //////    Flag_Filling_Grid = 7;//flag for [SP_PatientOPD]
                //////}
                OPDPatientId_Public = OPDPatientId;
                InitializeComponent();
           
               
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

       

       
        private void frmLabTest_Load(object sender, EventArgs e)
        {

            lbAllTestNames.Items.Clear();
            dataGridView1.DataSource = null;
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();

            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();

            objDOPatientOPD.PatientOPDId = OPDPatientId_Public;
            
            objDOPatientOPD.Flag = Flag_Filling_Grid;
            
            DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
            dataGridView1.DataSource = dt;
            PatientId_Public = Convert.ToInt32(dt.Rows[0]["PatientId"]);
            OPDIDString = Convert.ToString(dt.Rows[0]["OPDSrNo"]);
            ConsultantId = Convert.ToInt32(dt.Rows[0]["ConsultantId"]);
            ////eg.
            //objDOMaster_LabTest.Flag = 5;
            //dataGridView1.DataSource= objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];


            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();
            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            
            
            ////new
            objDOMaster_LabTestType.Flag=5;
            DataTable MasterTable =objDALMaster_LabTestType.Load(objDOMaster_LabTestType).Tables[0];
            int rn = MasterTable.Rows.Count;
            int LabTestTypeID = 0;
            for (int i = 0; i < rn; i++)
            {
                TreeNode t;
                t = new TreeNode(MasterTable.Rows[i]["LabTestTypeName"].ToString(), 0, 0);
                LabTestTypeID = Convert.ToInt32(MasterTable.Rows[i]["LabTestTypeId"]);
                //populatetree(i+1, t);
                populatetree(LabTestTypeID, t);
                treeView1.Nodes.Add(t);
                TreeViewHelper.hideCheck(treeView1, t);
            }
            //treeView1.CheckBoxes = true;
            //treeView1.ch

            gettestnames();
            dtpAddedOn.Value = System.DateTime.Now;
           
        }


        private void populatetree(int iLabtesttypeID,TreeNode t)
        {
            objDOMaster_LabTest.LabTestTypeId = iLabtesttypeID;
            objDOMaster_LabTest.Flag = 6;
            DataTable DT = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
            DT.DefaultView.Sort = "LabTestName asc";
            TreeNode t1;
            int cnt = DT.Rows.Count;
            for (int j = 0; j < cnt;j++ )
            {
                t1 = new TreeNode(DT.Rows[j]["LabTestName"].ToString(), 0, 0);
                t1.Tag = DT.Rows[j]["LabTestId"].ToString();//it is assign for getting fee at the last
                //t1.Text = DT.Rows[j]["LabTestName"].ToString();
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
            int LabTestId =Convert.ToInt32 (e.Node.Tag);
            string LabTestName = e.Node.Text;
            


            //now find its fee/charges
            objDOMaster_LabTest.LabTestId=LabTestId;
            objDOMaster_LabTest.Flag = 4;
            DataTable  dt1= objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
                
        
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
                    lbAllTestNames.Items.Add(e.Node.Text);
                    dataGridView2.DataSource = dt1;
                }
                else
                {
                    check = false;
                    lbAllTestIds.Items.Remove(e.Node.Tag);
                    lbAllTestNames.Items.Remove(e.Node.Text);
                    dataGridView2.DataSource = null;
                }
                //finding listbox
                switch (parent_node_name)
                {
                    case "NIDAN PATHOLOGY LAB":
                        if (check)
                        {
                            lbNIDAN_PATHOLOGY_LAB.Items.Add(LabTestName);
                        }
                        else
                        {
                            lbNIDAN_PATHOLOGY_LAB.Items.Remove(LabTestName);
                        }
                        break;
                    case "PANELS & PROFILES":
                        if (check)
                        {
                            lbPANELS_AND_PROFILES.Items.Add(LabTestName);
                        }
                        else
                        {
                            lbPANELS_AND_PROFILES.Items.Remove(LabTestName);
                        }
                        break;
                    case "SUBURBAN DIAGNOSTICS ":
                        if (check)
                        {
                            lbSUBURBAN_DIAGNOSTICS.Items.Add(LabTestName);
                        }
                        else
                        {
                            lbSUBURBAN_DIAGNOSTICS.Items.Remove(LabTestName);
                        }
                        break;
                }
              

                //final
                if (check)//|| flag1==0 )
                {
                    //adding charges to total  
                    lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) + Convert.ToDecimal(fee)).ToString();
                }
                else
                {
                    //subtracting charges from total                                       
                    lblTotalCharges.Text = (Convert.ToDecimal(lblTotalCharges.Text) - Convert.ToDecimal(fee)).ToString();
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

//KV assign old tree
public void gettestnames()
{
    objDOAssignPatient_LabTest = new DOSpecalistHospitalSystem.DOAssignPatient_LabTest();
    objDALAssignPatient_LabTest = new DALSpecalistHospitalSystem.DALAssignPatient_LabTest();

    objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
    objDOAssignPatient_LabTest.Flag = 6;
    DataTable dtLabTestName = objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest).Tables[0];
    int k;
    string[] arrLabTestName=new string[dtLabTestName.Rows.Count];
    for (k = 0; k < dtLabTestName.Rows.Count;k++ )
    {
        
        arrLabTestName[k] = dtLabTestName.Rows[k]["LabTestName"].ToString();
     
        CalculateNodes(this.treeView1.Nodes, arrLabTestName[k]);
    }
}

private void CalculateNodes(TreeNodeCollection treeNodeCollection,string LabTestNameForSearch)
{
    foreach (TreeNode node in treeNodeCollection)
    {        
           if (node.Nodes.Count > 0)
           {
               foreach (TreeNode t in node.Nodes )
               {
                   if (t.Text == LabTestNameForSearch)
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
                if(t.Checked==true)
                   t.Checked = false;                
            }
        }    
    }
    //lblTotalCharges.Text = "0.00";
    #region Clear All AssignedTests...
    objDOAssignPatient_LabTest = new DOSpecalistHospitalSystem.DOAssignPatient_LabTest();
    objDALAssignPatient_LabTest = new DALSpecalistHospitalSystem.DALAssignPatient_LabTest();
    objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
    objDOAssignPatient_LabTest.Flag = 8;
    objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest);
    lbAllTestIds.DataSource = null;
    #endregion Clear All AssignedTests

    //#region Clear LabBillingInfo...
    //    objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
    //    objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
    //    objDOLabBillingInfo.PatientId=PatientId_Public;
    //    objDOLabBillingInfo.Flag=8;
    //    objDALLabBillingInfo.Load(objDOLabBillingInfo);
    //#endregion Clear LabBillingInfo
}

private void txtSearch_TextChanged(object sender, EventArgs e)
{
    try
    {
        objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
        objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
        objDOMaster_LabTest.LabTestName = txtSearch.Text;
        objDOMaster_LabTest.Flag = 8;
        DataTable dt = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];

        lbSearch.DataSource = dt;
        lbSearch.DisplayMember = dt.Columns["LabTestName"].ToString();
        //lbSearch.ValueMember = dt.Columns["LabTestTypeId"].ToString();


        //--------
        //TreeNodeCollection t =treeView1.Nodes.Find(lbSearch.SelectedItem.ToString(), true);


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
        txtSearchTestTypeName.Clear();
        if (lbSearch.Text != "System.Data.DataRowView")
        {
            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
            objDOMaster_LabTest.LabTestName = lbSearch.Text;
            objDOMaster_LabTest.Flag = 9;
            DataTable dt = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
            txtSearchTestTypeName.Text = dt.Rows[0]["LabTestTypeName"].ToString();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.ToString());
    }
}

private void btnSave_Click(object sender, EventArgs e)
{
    if (lbAllTestIds.Items.Count > 0)
    {
        frmAddedOn o = new frmAddedOn();
        o.ShowDialog();//don't use o.show() here

        if (o.Flag_Save == true)
        {
            dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

            objDOAssignPatient_LabTest = new DOSpecalistHospitalSystem.DOAssignPatient_LabTest();
            objDALAssignPatient_LabTest = new DALSpecalistHospitalSystem.DALAssignPatient_LabTest();
            objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
            objDOAssignPatient_LabTest.Flag = 7;
            DataTable dtAssignLab = objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest).Tables[0];
            if (dtAssignLab.Rows.Count == 0)
            {
                int flag;
                //if (Flag_Filling_Grid == 7)
                //{
                    //1] For Patient_LabTest Table
                    foreach (object i in lbAllTestIds.Items)
                    {
                        int MaxCount = Convert.ToInt32(objDALAssignPatient_LabTest.GetMaxCount());
                        objDOAssignPatient_LabTest.Id = MaxCount;

                        objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
                        objDOAssignPatient_LabTest.IPDID = 0;
                        objDOAssignPatient_LabTest.LabTestId = Convert.ToInt32(i);
                        objDOAssignPatient_LabTest.TestDate = System.DateTime.Now;

                        objDOAssignPatient_LabTest.Flag = 1;
                        objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest);
                    }


               // }
            }
        else{
            //else//for update all tables
            //{
                objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
                objDOAssignPatient_LabTest.Flag = 8;
                objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest);

                foreach (object i in lbAllTestIds.Items)
                {
                    int MaxCount = Convert.ToInt32(objDALAssignPatient_LabTest.GetMaxCount());
                    objDOAssignPatient_LabTest.Id = MaxCount;

                    //objDOPatient_LabTest.Id = Id;
                    objDOAssignPatient_LabTest.OPDID = OPDPatientId_Public;
                    objDOAssignPatient_LabTest.IPDID = 0;
                    objDOAssignPatient_LabTest.LabTestId = Convert.ToInt32(i);
                    objDOAssignPatient_LabTest.TestDate = dtpAddedOn.Value;
                    objDOAssignPatient_LabTest.Flag = 1;
                    objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest);
                }


           // }

            }
            //giving total lab charges to fillOPD form
            decimal total = Convert.ToDecimal(lblTotalCharges.Text);
            _Lab_Amount = total;
            this.Close();
           
        }
    }
    else
    {

        this.Close();
    }
    try
    {


        #region//Check Insert or update condition

        objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
        objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
        objDOPatientLab.PatientOPdID = OPDPatientId_Public;
        objDOPatientLab.Flag = 5;
        DataTable dtPatientLab = objDALPatientLab.Load(objDOPatientLab).Tables[0];
        if (dtPatientLab.Rows.Count == 0)
        {
            objDOPatientLab.PatientID = PatientId_Public;
            objDOPatientLab.VisitDate = System.DateTime.Now;
            objDOPatientLab.PatientOPDIdWithSr = OPDIDString;
            objDOPatientLab.ConsultantID = ConsultantId;
            objDOPatientLab.IsCheckLab = 0;
            objDOPatientLab.Flag = 1;

            objDALPatientLab.Load(objDOPatientLab);
            MessageBox.Show("Patient Added to Lab Successfully..");
        }
        else
        {
            //MessageBox.Show("This patient is already present in Lab List");
            objDOPatientLab.PatientID = Convert.ToInt32(dtPatientLab.Rows[0]["PatientID"]);
            objDOPatientLab.VisitDate = Convert.ToDateTime(dtPatientLab.Rows[0]["VisitDate"]);
            objDOPatientLab.PatientOPdID = Convert.ToInt32(dtPatientLab.Rows[0]["PatientOPdID"]);
            objDOPatientLab.IsCheck = Convert.ToInt32(dtPatientLab.Rows[0]["IsCheck"]);
            objDOPatientLab.PatientOPDIdWithSr = Convert.ToString(dtPatientLab.Rows[0]["PatientOPDIdWithSr"]);
            objDOPatientLab.ConsultantID = Convert.ToInt32(dtPatientLab.Rows[0]["ConsultantID"]);
            objDOPatientLab.IsCheckLab = 0;
            objDOPatientLab.Flag = 2;
            objDALPatientLab.Load(objDOPatientLab);
            MessageBox.Show("Record Updated Successfully..");
        }

        #endregion



    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.ToString());
    }

          
}

private void lbAllTestIds_ValueMemberChanged(object sender, EventArgs e)
{
    try
    {

    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.ToString());
    }
}






}
    }


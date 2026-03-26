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
    public partial class frmOPDLabTest : Form
    {
        DOSpecalistHospitalSystem.DOMaster_LabTestType objDOMaster_LabTestType;
        DALSpecalistHospitalSystem.DALMaster_LabTestType objDALMaster_LabTestType;


        DOSpecalistHospitalSystem.DOMaster_LabTest objDOMaster_LabTest;
        DALSpecalistHospitalSystem.DALMaster_LabTest objDALMaster_LabTest;

        DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
        DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;

        DOSpecalistHospitalSystem.DOPatient_LabTest objDOPatient_LabTest;
        DALSpecalistHospitalSystem.DALPatient_LabTest objDALPatient_LabTest;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        DOSpecalistHospitalSystem.DOAssignPatient_LabTest objDOAssignPatient_LabTest;
        DALSpecalistHospitalSystem.DALAssignPatient_LabTest objDALAssignPatient_LabTest;

        public int Public_PatientOPDId;
        public int Public_PatientID;
        public int Public_LabID;
        public int Flag_Filling_Grid;
        DataTable dtPatientIntro;
        DataTable dtPatient;
        // public int OPDID;
        bool check;
        int flag1;
        decimal fee = 0;
        public int i = 0;
        public string OPDIDString;

        public frmOPDLabTest()
        {
            InitializeComponent();
        }
        public void UpdateTable(DataTable dtd)
        {


            objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
            objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
            
            objDOPatientLab.PatientOPdID= Convert.ToInt32(dtd.Rows[0]["PatientOPdID"]);
            objDOPatientLab.PatientID = Convert.ToInt32(dtd.Rows[0]["PatientID"]);



            objDOPatientLab.ConsultantID = Convert.ToInt32(dtd.Rows[0]["ConsultantID"]);

            //objDOPatientLab.IsCheck = Convert.ToInt32(dtd.Rows[0]["IsCheck"]);
            objDOPatientLab.IsCheckLab = Convert.ToInt32(dtd.Rows[0]["IsCheckLab"]);
            objDOPatientLab.PatientOPDIdWithSr = Convert.ToString(dtd.Rows[0]["PatientOPDIdWithSr"]);
            objDOPatientLab.Flag = 2;
            objDALPatientLab.Load(objDOPatientLab);

        }
        public frmOPDLabTest(int OPDID, int flag_update_checked)
        {
            try
            {
                InitializeComponent();

                Public_PatientOPDId = OPDID;

                // Public_PatientOPDId = PatientOPDId;
                #region//start to find PID
                objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
                objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
                objDOPatientLab.PatientOPdID = Public_PatientOPDId;
                objDOPatientLab.Flag = 5;
                DataTable Pdt = objDALPatientLab.Load(objDOPatientLab).Tables[0];
                Public_PatientID = Convert.ToInt32(Pdt.Rows[0]["PatientID"]);//for labcharges find PatientId as PID
                //  OPDCharges=Convert.ToInt32(Pdt.Rows[][])
                //End
                objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
                objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
                objDOPatientIntro.PatientId = Public_PatientID;
                objDOPatientIntro.Flag = 5;



                #endregion
               // Flag_Filling_Grid = 11;



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

       

        private void frmOPDLabTest_Load(object sender, EventArgs e)
        {
            lbAllTestNames.Items.Clear();
            objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
            objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
            objDOPatientLab.PatientOPdID = Public_PatientOPDId;
            DataTable dt= objDALPatientLab.Load(objDOPatientLab).Tables[0];
            dataGridView1.DataSource = dt;
           OPDIDString = Convert.ToString(dt.Rows[0]["PatientOPDIDWithSr"]);
            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();

            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
          
            ////new
            objDOMaster_LabTestType.Flag = 5;
            DataTable MasterTable = objDALMaster_LabTestType.Load(objDOMaster_LabTestType).Tables[0];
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
            dtpAddedOn.Value = System.DateTime.Now;

            objDOAssignPatient_LabTest = new DOSpecalistHospitalSystem.DOAssignPatient_LabTest();
            objDALAssignPatient_LabTest = new DALSpecalistHospitalSystem.DALAssignPatient_LabTest();
            objDOAssignPatient_LabTest.OPDID = Public_PatientOPDId;
            objDOAssignPatient_LabTest.Flag = 6;
            DataTable dtAssign = objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest).Tables[0];
            dataGridView3.DataSource = dtAssign;
            dataGridView3.Columns["LabTestId"].Visible = false;
        }

        private void populatetree(int iLabtesttypeID, TreeNode t)
        {
            objDOMaster_LabTest.LabTestTypeId = iLabtesttypeID;
            objDOMaster_LabTest.Flag = 6;
            DataTable DT = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
            DT.DefaultView.Sort = "LabTestName asc";
            TreeNode t1;
            int cnt = DT.Rows.Count;
            for (int j = 0; j < cnt; j++)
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
                int LabTestId = Convert.ToInt32(e.Node.Tag);
                string LabTestName = e.Node.Text;



                //now find its fee/charges
                objDOMaster_LabTest.LabTestId = LabTestId;
                objDOMaster_LabTest.Flag = 4;
                DataTable dt1 = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];


                //add new row

                fee = Convert.ToDecimal(dt1.Rows[i]["HospCharge"]);

                //getting parent node name
                string parent_node_name = "";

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

        public void gettestnames()
        {
            objDOPatient_LabTest = new DOSpecalistHospitalSystem.DOPatient_LabTest();
            objDALPatient_LabTest = new DALSpecalistHospitalSystem.DALPatient_LabTest();

            objDOPatient_LabTest.OPDID = Public_PatientOPDId;
            objDOPatient_LabTest.Flag = 6;
            DataTable dtLabTestName = objDALPatient_LabTest.Load(objDOPatient_LabTest).Tables[0];
            int k;
            string[] arrLabTestName = new string[dtLabTestName.Rows.Count];
            for (k = 0; k < dtLabTestName.Rows.Count; k++)
            {

                arrLabTestName[k] = dtLabTestName.Rows[k]["LabTestName"].ToString();

                CalculateNodes(this.treeView1.Nodes, arrLabTestName[k]);
            }
        }

        private void CalculateNodes(TreeNodeCollection treeNodeCollection, string LabTestNameForSearch)
        {
            foreach (TreeNode node in treeNodeCollection)
            {
                if (node.Nodes.Count > 0)
                {
                    foreach (TreeNode t in node.Nodes)
                    {
                        if (t.Text == LabTestNameForSearch)
                        {
                            t.Checked = true;
                            break;
                        }
                    }

                }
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

        private void btnClearAllTests_Click(object sender, EventArgs e)
        {
            foreach (TreeNode item in this.treeView1.Nodes)
            {
                if (item.Nodes.Count > 0)
                {
                    foreach (TreeNode t in item.Nodes)
                    {
                        if (t.Checked == true)
                            t.Checked = false;
                    }
                }
            }
            //lblTotalCharges.Text = "0.00";
            #region Clear All AssignedTests...
            objDOPatient_LabTest = new DOSpecalistHospitalSystem.DOPatient_LabTest();
            objDALPatient_LabTest = new DALSpecalistHospitalSystem.DALPatient_LabTest();
            objDOPatient_LabTest.OPDID = Public_PatientOPDId;
            objDOPatient_LabTest.Flag = 8;
            objDALPatient_LabTest.Load(objDOPatient_LabTest);
            lbAllTestIds.DataSource = null;
            #endregion Clear All AssignedTests

            #region Clear LabBillingInfo...
            objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
            objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
            objDOLabBillingInfo.PatientId = Public_PatientOPDId;
            objDOLabBillingInfo.Flag = 8;
            objDALLabBillingInfo.Load(objDOLabBillingInfo);
            #endregion Clear LabBillingInfo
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

        private void lbAllTestNames_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {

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

                    objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
                    objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
                    objDALPatient_LabTest = new DALSpecalistHospitalSystem.DALPatient_LabTest();
                    objDOPatient_LabTest = new DOSpecalistHospitalSystem.DOPatient_LabTest();


                    int flag;

                    //1] For Patient_LabTest Table
                    foreach (object i in lbAllTestIds.Items)
                    {
                        int MaxCount = Convert.ToInt32(objDALPatient_LabTest.GetMaxCount());
                        objDOPatient_LabTest.Id = MaxCount;

                        objDOPatient_LabTest.OPDID = Public_PatientOPDId;
                        objDOPatient_LabTest.IPDID = 0;
                        objDOPatient_LabTest.LabTestId = Convert.ToInt32(i);
                        objDOPatient_LabTest.TestDate = System.DateTime.Now;

                        objDOPatient_LabTest.Flag = 1;
                        objDALPatient_LabTest.Load(objDOPatient_LabTest);
                    }

                    objDOLabBillingInfo.OPDID = Public_PatientOPDId;
                    objDOLabBillingInfo.Flag = 10;
                    DataTable dtLabBillingInfo = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];

                   
                    //2] For LabBillingInfo Table
                    if (dtLabBillingInfo.Rows.Count ==0)
                    {
                        int MaxCount1 = Convert.ToInt32(objDALLabBillingInfo.GetMaxCount());
                        objDOLabBillingInfo.ID = MaxCount1;


                        objDOLabBillingInfo.PatientId = Public_PatientID;
                        objDOLabBillingInfo.OPDID = Public_PatientOPDId;
                        objDOLabBillingInfo.Amount = Convert.ToDecimal(lblTotalCharges.Text);
                        objDOLabBillingInfo.Balance = Convert.ToDecimal(lblTotalCharges.Text);
                        objDOLabBillingInfo.Concession = 0;
                        objDOLabBillingInfo.ConcessionAmount = 0;
                        objDOLabBillingInfo.ConcessionRemark = "";
                        objDOLabBillingInfo.Status = "";
                        objDOLabBillingInfo.VisitingDate = dtpAddedOn.Value;
                        objDOLabBillingInfo.PatientType = "Lab";
                        objDOLabBillingInfo.Flag = 1;
                        objDALLabBillingInfo.Load(objDOLabBillingInfo);

                    }
                    else
                    {
                        int Id = Convert.ToInt32(dtLabBillingInfo.Rows[0]["ID"]);

                        objDOLabBillingInfo.ID = Id;
                        objDOLabBillingInfo.PatientId = Public_PatientID;
                        objDOLabBillingInfo.OPDID = Public_PatientOPDId;
                        objDOLabBillingInfo.Amount = Convert.ToDecimal(lblTotalCharges.Text);
                        objDOLabBillingInfo.Balance = Convert.ToDecimal(lblTotalCharges.Text);
                        objDOLabBillingInfo.Concession = 0;
                        objDOLabBillingInfo.ConcessionAmount = 0;
                        objDOLabBillingInfo.ConcessionRemark = "";
                        objDOLabBillingInfo.Status = "";
                        objDOLabBillingInfo.VisitingDate = dtpAddedOn.Value;
                        objDOLabBillingInfo.PatientType = "Lab";
                        objDOLabBillingInfo.Flag = 2;
                        objDALLabBillingInfo.Load(objDOLabBillingInfo);
                    }

                    objDOPatient_LabTest.OPDID = Public_PatientOPDId;
                    objDOPatient_LabTest.Flag = 8;
                    objDALPatient_LabTest.Load(objDOPatient_LabTest);

                    foreach (object i in lbAllTestIds.Items)
                    {
                        int MaxCount = Convert.ToInt32(objDALPatient_LabTest.GetMaxCount());
                        objDOPatient_LabTest.Id = MaxCount;

                        //objDOPatient_LabTest.Id = Id;
                        objDOPatient_LabTest.OPDID = Public_PatientOPDId;
                        objDOPatient_LabTest.IPDID = 0;
                        objDOPatient_LabTest.LabTestId = Convert.ToInt32(i);
                        objDOPatient_LabTest.TestDate = dtpAddedOn.Value;
                        objDOPatient_LabTest.Flag = 1;
                        objDALPatient_LabTest.Load(objDOPatient_LabTest);
                    }

                    objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
                    objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
                    objDOPatientLab.PatientOPdID = Public_PatientOPDId;
                    objDOPatientLab.Flag = 7;
                    DataTable dt1 = objDALPatientLab.Load(objDOPatientLab).Tables[0];


                    dt1.Rows[0]["IscheckLab"] = 1;
                    UpdateTable(dt1);
                    

                    //giving total lab charges to fillOPD form
                    decimal total = Convert.ToDecimal(lblTotalCharges.Text);
                    // _Lab_Amount = total;
                    this.Close();

                }
            }
            else
            {
                objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
                objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();
                objDOLabBillingInfo.PatientId = Public_PatientID;
                objDOLabBillingInfo.Flag = 8;
                objDALLabBillingInfo.Load(objDOLabBillingInfo);



                this.Close();
            }

          

        }

       
    }
}

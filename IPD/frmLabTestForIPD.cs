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



namespace SpecalistHospitalSystem
{
    public partial class frmLabTestForIPD : Form
    {
        DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures objDOPatientIPDTests_Procedures;
        DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures objDALPatientIPDTests_Procedures;

        DOSpecalistHospitalSystem.DOIPDBillingInfo objDOIPDBillingInfo;
        DALSpecalistHospitalSystem.DALIPDBillingInfo objDALIPDBillingInfo;

        DOSpecalistHospitalSystem.DOIPDLabBillingInfo objDOIPDLabBillingInfo;
        DALSpecalistHospitalSystem.DALIPDLabBillingInfo objDALIPDLabBillingInfo;

        public decimal _Lab_Amount;
        public int receipt_no_IPDLabTest;
        public int LastNumber = 0;//for report condition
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

        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        DOSpecalistHospitalSystem.DOPatient_LabTest objDOPatient_LabTest;
        DALSpecalistHospitalSystem.DALPatient_LabTest objDALPatient_LabTest;



        DOSpecalistHospitalSystem.DOMaster_LabTestType objDOMaster_LabTestType;
        DALSpecalistHospitalSystem.DALMaster_LabTestType objDALMaster_LabTestType;

        DOSpecalistHospitalSystem.DOMaster_LabTest objDOMaster_LabTest;
        DALSpecalistHospitalSystem.DALMaster_LabTest objDALMaster_LabTest;

        public int IPDPatientId_Public;
        public int PatientId_Public;
        bool check;
        int flag1 ;
        decimal fee = 0;
        public int i=0;
        public int Flag_IPDForm;
        //This is for IPD
        public frmLabTestForIPD(DataTable dt)
        {
            try
            {
                InitializeComponent();
                dtpAddedOn.Value = System.DateTime.Now;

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
        private void frmLabTestForIPD_Load(object sender, EventArgs e)
        {
            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();

            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();           
            
            ////new
            objDOMaster_LabTestType.Flag=5;
            DataTable MasterTable =objDALMaster_LabTestType.Load(objDOMaster_LabTestType).Tables[0];
            int rn = MasterTable.Rows.Count;
            int LabTestTypeID = 0;
            for (int i = 0; i < rn; i++)
            {
                TreeNode t;
                t = new TreeNode(MasterTable.Rows[i]["LabTestTypeName"].ToString(),0,0);
                LabTestTypeID = Convert.ToInt32(MasterTable.Rows[i]["LabTestTypeId"]);
                //populatetree(i+1, t);
                populatetree(LabTestTypeID,t);
                treeView1.Nodes.Add(t);
                TreeViewHelper.hideCheck(treeView1, t);
            }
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

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            frmAddedOn o = new frmAddedOn();
            o.ShowDialog();//don't use o.show() here
            if (o.Flag_Save == true)
            {
                dtpAddedOn.Value = Convert.ToDateTime(o.dtAddedOn);

                objDOPatientIPDTests_Procedures = new DOSpecalistHospitalSystem.DOPatientIPDTests_Procedures();
                objDALPatientIPDTests_Procedures = new DALSpecalistHospitalSystem.DALPatientIPDTests_Procedures();


                LastNumber = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                int flag;
                //For IPDLabBillingInfo Table
                objDOIPDLabBillingInfo = new DOSpecalistHospitalSystem.DOIPDLabBillingInfo();
                objDALIPDLabBillingInfo = new DALSpecalistHospitalSystem.DALIPDLabBillingInfo();

                objDOIPDLabBillingInfo.ID = Convert.ToInt32(objDALIPDLabBillingInfo.GetMaxCount());
                receipt_no_IPDLabTest = Convert.ToInt32(objDALIPDLabBillingInfo.GetMaxCount());//for receiptno.
                objDOIPDLabBillingInfo.PatientIPDID = IPDPatientId_Public;
                objDOIPDLabBillingInfo.Amount = Convert.ToDecimal(lblTotalCharges.Text);
                objDOIPDLabBillingInfo.Date = dtpAddedOn.Value;
                objDOIPDLabBillingInfo.Receipt_Status = "Unpaid";
                objDOIPDLabBillingInfo.Remark2 = "";

                objDOIPDLabBillingInfo.Flag = 1;
                objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo);
                //1] For Patient_LabTest_Procedures Table
                foreach (object i in lbAllTestIds.Items)
                {
                    objDOPatientIPDTests_Procedures.ID = Convert.ToInt32(objDALPatientIPDTests_Procedures.GetMaxCount());
                    objDOPatientIPDTests_Procedures.PatientIPDID = IPDPatientId_Public;
                    objDOPatientIPDTests_Procedures.MasterHead = 1;//for Lab Test
                    objDOPatientIPDTests_Procedures.SubHead = 0;//for no subhead
                    objDOPatientIPDTests_Procedures.Test_ProceduresID = Convert.ToInt32(i);//for LabTestID

                    //finding charges for perticular lab test
                    objDOMaster_LabTest.LabTestId = Convert.ToInt32(i);
                    objDOMaster_LabTest.Flag = 4;
                    DataTable dtMaster_LabTest = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
                    decimal Charges = Convert.ToDecimal(dtMaster_LabTest.Rows[0]["HospCharge"]);


                    objDOPatientIPDTests_Procedures.Charges = Charges;
                    objDOPatientIPDTests_Procedures.Date = dtpAddedOn.Value;
                    objDOPatientIPDTests_Procedures.Receipt_Number = receipt_no_IPDLabTest;
                    objDOPatientIPDTests_Procedures.Flag = 1;
                    objDALPatientIPDTests_Procedures.Load(objDOPatientIPDTests_Procedures);
                }

                
                //find old record
                objDOIPDBillingInfo = new DOSpecalistHospitalSystem.DOIPDBillingInfo();
                objDALIPDBillingInfo = new DALSpecalistHospitalSystem.DALIPDBillingInfo();
                objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                objDOIPDBillingInfo.Flag = 6;
                DataTable dtIPDBillingInfo = objDALIPDBillingInfo.Load(objDOIPDBillingInfo).Tables[0];

                objDOIPDBillingInfo.ID = Convert.ToInt32(dtIPDBillingInfo.Rows[0]["ID"]);
                objDOIPDBillingInfo.PatientIPDID = IPDPatientId_Public;
                objDOIPDBillingInfo.RoomCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["RoomCharges"]) + 0;
                objDOIPDBillingInfo.LabTestCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["LabTestCharges"]) + Convert.ToDecimal(lblTotalCharges.Text);
                objDOIPDBillingInfo.HospProceduresAndVisitsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["HospProceduresAndVisitsCharges"]) + 0;
                objDOIPDBillingInfo.SurgicalProceduresCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["SurgicalProceduresCharges"]) + 0;
                objDOIPDBillingInfo.ECGAndRadiologyTestsCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["ECGAndRadiologyTestsCharges"]) + 0;
                objDOIPDBillingInfo.DrugsAndDisposablesCharges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["DrugsAndDisposablesCharges"]) + 0;
                objDOIPDBillingInfo.Emergency_Charges = Convert.ToDecimal(dtIPDBillingInfo.Rows[0]["Emergency_Charges"]) + 0;
                objDOIPDBillingInfo.Flag = 2;
                objDALIPDBillingInfo.Load(objDOIPDBillingInfo);

                MessageBox.Show("Record Added Successfully...");

                #region //write code for printing receipt...
                // for printing we have to create new form
                //done in FillIPDBilling Form

                ////2 for Login to server
                //    IPD.IPDReports.rptIPDLabPaymentReceipt cryRpt = new SpecalistHospitalSystem.IPD.IPDReports.rptIPDLabPaymentReceipt();
                //    TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                //    TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                //    ConnectionInfo crConnectionInfo = new ConnectionInfo();
                //    Tables CrTables;

                //    //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //    //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    //crConnectionInfo.UserID = "SSH1";
                //    //crConnectionInfo.Password = "SSH1";

                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    //crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    //crConnectionInfo.UserID = "SSH2";
                //    //crConnectionInfo.Password = "SSH2";

                //    //crConnectionInfo.IntegratedSecurity = true;
                //    //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //    crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                //    crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                //    crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                //    crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();

                //    CrTables = cryRpt.Database.Tables;
                //    foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                //    {
                //        crtableLogoninfo = CrTable.LogOnInfo;
                //        crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                //        CrTable.ApplyLogOnInfo(crtableLogoninfo);
                //    }

                //    //assign condition and parameter values to report
                //    cryRpt.RecordSelectionFormula = "{PatientIPDTests_Procedures.ID}>=" + LastNumber;
                //    cryRpt.SetParameterValue("ReceiptNo", receipt_no_IPDLabTest);                                

                //    cryRpt.SetParameterValue("PatientIPDID",IPDPatientId_Public);

                //    int n_InNumber = Convert.ToInt32(Convert.ToDecimal(lblTotalCharges.Text).ToString("0"));
                //    DigitToFigure ob = new DigitToFigure(n_InNumber);
                //    string N_InWord = ob.ToString();
                //    cryRpt.SetParameterValue("AmountInWord", N_InWord);

                //    cryRpt.SetParameterValue("Total_Amount", n_InNumber.ToString());

                //    objDOIPDLabBillingInfo.PatientIPDID=PatientId_Public;//it is used as PatientID in SP
                //    objDOIPDLabBillingInfo.Flag=7;
                //    DataTable dtPatientName=objDALIPDLabBillingInfo.Load(objDOIPDLabBillingInfo).Tables[0];
                //    cryRpt.SetParameterValue("PatientName", dtPatientName.Rows[0]["Name"].ToString());
                //    cryRpt.SetParameterValue("Date", dtpDateAndTime.Value);       
                //    IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                //    obj.crystalReportViewer1.ReportSource = cryRpt;
                //    obj.Refresh();
                //    obj.Show();

                #endregion
                this.Close();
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
////////    DataTable dtLabTestName=objDALPatient_LabTest.Load(objDOPatient_LabTest).Tables[0];
////////    int k;
////////    string[] arrLabTestName=new string[dtLabTestName.Rows.Count];
////////    for (k = 0; k < dtLabTestName.Rows.Count;k++ )
////////    {
        
////////        arrLabTestName[k] = dtLabTestName.Rows[k]["LabTestName"].ToString();
     
////////        CalculateNodes(this.treeView1.Nodes, arrLabTestName[k]);
////////    }
////////}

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
        lblTotalCharges.Text = "0";
    }
    #region Clear All AssignedTests...[May be same as Lab Tests Of OPD]
    //objDOPatient_LabTest = new DOSpecalistHospitalSystem.DOPatient_LabTest();
    //objDALPatient_LabTest = new DALSpecalistHospitalSystem.DALPatient_LabTest();
    //objDOPatient_LabTest.OPDID = OPDPatientId_Public;
    //objDOPatient_LabTest.Flag = 8;
    //objDALPatient_LabTest.Load(objDOPatient_LabTest);
    //lbAllTestIds.DataSource = null;
    #endregion Clear All AssignedTests
}

private void btnPrintBill_Click(object sender, EventArgs e)
{
    ///write code for crystal report labtest
}

private void txtSearch_TextChanged(object sender, EventArgs e)
{
    try
    {
        objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
        objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
        objDOMaster_LabTest.LabTestName=txtSearch.Text;
        objDOMaster_LabTest.Flag=8;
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

private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
{

}



}
    }


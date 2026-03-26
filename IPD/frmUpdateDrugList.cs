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
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmUpdateDrugList : Form
    {
        public bool Isloaded;

        DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details objDODrugs_Replacement_List_Details;
        DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details objDALDrugs_Replacement_List_Details;
        DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details_Temp objDODrugs_Replacement_List_Details_Temp;
        DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details_Temp objDALDrugs_Replacement_List_Details_Temp;
        DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType objDOMaster_SurgicalProcedureType;
        DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType objDALMaster_SurgicalProcedureType;
        DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details_IPDPatient objDODrugs_Replacement_List_Details_IPDPatient;
        DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details_IPDPatient objDALDrugs_Replacement_List_Details_IPDPatient;
        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        public frmUpdateDrugList()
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

        
        private int Public_IPDID;
        private DataTable dt;

        
        public frmUpdateDrugList(int IPDID)
        {
            try
            {
                InitializeComponent();
                
                Public_IPDID = IPDID;
                
                //----
                objDOMaster_Employee = new DOSpecalistHospitalSystem.DOMaster_Employee();
                objDALMaster_Employee = new DALSpecalistHospitalSystem.DALMaster_Employee();
                objDOMaster_Employee.Flag = 10;
                DataTable dtAssignBy = objDALMaster_Employee.Load(objDOMaster_Employee).Tables[0];
                cmbAssignBy.DataSource = dtAssignBy;
                cmbAssignBy.DisplayMember = "Name";
                cmbAssignBy.ValueMember = "EmpId";
                //----

                //--------------

                objDOMaster_SurgicalProcedureType = new DOSpecalistHospitalSystem.DOMaster_SurgicalProcedureType();
                objDALMaster_SurgicalProcedureType = new DALSpecalistHospitalSystem.DALMaster_SurgicalProcedureType();


                objDOMaster_SurgicalProcedureType.Flag = 5;
                DataTable DTmain = objDALMaster_SurgicalProcedureType.Load(objDOMaster_SurgicalProcedureType).Tables[0];
                cmbMainCategory.DataSource = DTmain;
                cmbMainCategory.DisplayMember = "Name";
                cmbMainCategory.ValueMember = "ID";

                //adding SELECT
                DataRow dr1;
                dr1 = DTmain.NewRow();
                dr1["Name"] = "Select Main Category";
                dr1["ID"] = 0;
                DTmain.Rows.Add(dr1);
                DTmain.DefaultView.Sort = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
        private void frmUpdateDrugList_Load(object sender, EventArgs e)
        {
            Isloaded = true;
        }

       

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {

                #region update table Drugs_Replacement_List_Details_Temp
                
                //delete all old rcords
                
                objDODrugs_Replacement_List_Details_Temp.Flag = 7;
                objDALDrugs_Replacement_List_Details_Temp.Load(objDODrugs_Replacement_List_Details_Temp);

                for (int dr_cnt = 0; dr_cnt < dataGridView1.Rows.Count-1;dr_cnt++ )
                {
                    objDODrugs_Replacement_List_Details_Temp.ID = objDALDrugs_Replacement_List_Details_Temp.GetMaxCount();
                    objDODrugs_Replacement_List_Details_Temp.TypeID = Convert.ToInt32(cmbMainCategory.SelectedValue);
                    objDODrugs_Replacement_List_Details_Temp.Name = dataGridView1["Name",dr_cnt].Value.ToString();
                    objDODrugs_Replacement_List_Details_Temp.Qty = dataGridView1["Qty",dr_cnt].Value.ToString();

                    objDODrugs_Replacement_List_Details_Temp.Flag = 1;
                    objDALDrugs_Replacement_List_Details_Temp.Load(objDODrugs_Replacement_List_Details_Temp);

                    //isnert same into Drugs_Replacement_List_IPDPatient
                    objDODrugs_Replacement_List_Details_IPDPatient.ID = objDALDrugs_Replacement_List_Details_IPDPatient.GetMaxCount();
                    objDODrugs_Replacement_List_Details_IPDPatient.IPDID = Public_IPDID;
                    objDODrugs_Replacement_List_Details_IPDPatient.Date = DateTime.Now;
                    objDODrugs_Replacement_List_Details_IPDPatient.DrugName = dataGridView1["Name", dr_cnt].Value.ToString();
                    objDODrugs_Replacement_List_Details_IPDPatient.Qty = dataGridView1["Qty", dr_cnt].Value.ToString();
                    objDODrugs_Replacement_List_Details_IPDPatient.AssignBy = Convert.ToInt32(cmbAssignBy.SelectedValue);
                    objDODrugs_Replacement_List_Details_IPDPatient.Flag = 1;
                    objDALDrugs_Replacement_List_Details_IPDPatient.Load(objDODrugs_Replacement_List_Details_IPDPatient);

                }
                

                #endregion

                #region //write code for printing list...

                //2 for Login to server
                IPD.IPDReports.rptDrugsReplacementList cryRpt = new IPD.IPDReports.rptDrugsReplacementList();
                TableLogOnInfos crtableLogoninfos = new TableLogOnInfos();
                TableLogOnInfo crtableLogoninfo = new TableLogOnInfo();
                ConnectionInfo crConnectionInfo = new ConnectionInfo();
                Tables CrTables;

                //crConnectionInfo.ServerName = "COMP-PC\SQLEXPRESS\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_Adarsh";
                //crConnectionInfo.UserID = "SSH1";
                //crConnectionInfo.Password = "SSH1";

                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                //crConnectionInfo.DatabaseName = "Db_Adarsh";
                //crConnectionInfo.UserID = "SSH2";
                //crConnectionInfo.Password = "SSH2";

                //crConnectionInfo.IntegratedSecurity = true;
                //crConnectionInfo.ServerName = "SERVER\\SQLEXPRESS";
                crConnectionInfo.ServerName = ConfigurationSettings.AppSettings["SreverName"].ToString();
                crConnectionInfo.DatabaseName = ConfigurationSettings.AppSettings["DatabaseName"].ToString();
                crConnectionInfo.UserID = ConfigurationSettings.AppSettings["UsernameForReport"].ToString();
                crConnectionInfo.Password = ConfigurationSettings.AppSettings["PasswordForReport"].ToString();


                CrTables = cryRpt.Database.Tables;
                foreach (CrystalDecisions.CrystalReports.Engine.Table CrTable in CrTables)
                {
                    crtableLogoninfo = CrTable.LogOnInfo;
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo;
                    CrTable.ApplyLogOnInfo(crtableLogoninfo);
                }

                //assign condition and parameter values to report
                cryRpt.SetParameterValue("AssignBy", cmbAssignBy.Text);

                //cryRpt.SetParameterValue("IPDID", Public_IPDID);
                //IPD.IPDReports.ReportViewerForm obj = new SpecalistHospitalSystem.IPD.IPDReports.ReportViewerForm();
                frmrptIPDSummary obj = new frmrptIPDSummary();
                obj.crystalReportViewer1.ReportSource = cryRpt;

                obj.Refresh();
                obj.Show();

                #endregion


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbMainCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (!Isloaded)
                {
                    
                }
                else
                {
                    objDODrugs_Replacement_List_Details = new DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details();
                    objDALDrugs_Replacement_List_Details = new DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details();

                    objDODrugs_Replacement_List_Details_Temp = new DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details_Temp();
                    objDALDrugs_Replacement_List_Details_Temp = new DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details_Temp();

                    objDODrugs_Replacement_List_Details_IPDPatient = new DOSpecalistHospitalSystem.DODrugs_Replacement_List_Details_IPDPatient();
                    objDALDrugs_Replacement_List_Details_IPDPatient = new DALSpecalistHospitalSystem.DALDrugs_Replacement_List_Details_IPDPatient();

                    objDODrugs_Replacement_List_Details.TypeID = Convert.ToInt32(cmbMainCategory.SelectedValue);
                    objDODrugs_Replacement_List_Details.Flag = 6;
                    dt = objDALDrugs_Replacement_List_Details.Load(objDODrugs_Replacement_List_Details).Tables[0];


                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                        dataGridView1.Columns["ID"].Visible = false;
                        dataGridView1.Columns["TypeID"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      
    }
}

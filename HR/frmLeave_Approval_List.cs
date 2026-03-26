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
    public partial class frmLeave_Approval_List : Form
    {

        DOSpecalistHospitalSystem.DOEMPLOYEE_MANAGEMENT objDOEMPLOYEE_MANAGEMENT;
        DALSpecalistHospitalSystem.DALEMPLOYEE_MANAGEMENT objDALEMPLOYEE_MANAGEMENT;

        DOSpecalistHospitalSystem.DOMASTER_DEPT objDOMASTER_DEPT;
        DALSpecalistHospitalSystem.DALMASTER_DEPT objDALMASTER_DEPT;

        DOSpecalistHospitalSystem.DOMASTER_GRADE objDOMASTER_GRADE;
        DALSpecalistHospitalSystem.DALMASTER_GRADE objDALMASTER_GRADE;

        DOSpecalistHospitalSystem.DOMaster_Role objDOMaster_Role;
        DALSpecalistHospitalSystem.DALMaster_Role objDALMaster_Role;

        DOSpecalistHospitalSystem.DOMaster_Employee objDOMaster_Employee;
        DALSpecalistHospitalSystem.DALMaster_Employee objDALMaster_Employee;

        DOSpecalistHospitalSystem.DOLEAVE_APPLICATION objDOLEAVE_APPLICATION;
        DALSpecalistHospitalSystem.DALLEAVE_APPLICATION objDALLEAVE_APPLICATION;


        private int IsLoaded = 0;
        private int Public_EmpID;
        public frmLeave_Approval_List(int Emp_ID)
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;                
                dtpToDate.Value = System.DateTime.Now;
                


                Public_EmpID = Emp_ID;
                IsLoaded = 1;
                objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();                
                objDOLEAVE_APPLICATION.Flag = 11;
                DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dtList;
                    dataGridView1.Columns["SrNo"].Visible = false;
                }
                else
                {
                    MessageBox.Show("Record Not Present...");
                }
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

       

     

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSearchBy.SelectedIndex == 0)//search between dates
                {
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                    objDOLEAVE_APPLICATION.DurationFrom = dtpFromDate.Value;
                    objDOLEAVE_APPLICATION.DurationTo = dtpToDate.Value;
                    objDOLEAVE_APPLICATION.Flag = 12;
                    DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    if (dtList.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtList;
                        dataGridView1.Columns["SrNo"].Visible = false;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("Record Not Present...");                        
                    }
                }
                else //search by emp names
                {
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                    objDOLEAVE_APPLICATION.TypeOfLeave = txtSearch.Text;//used as Emp Name in SP
                    objDOLEAVE_APPLICATION.Flag = 13;
                    DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    if (dtList.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dtList;
                        dataGridView1.Columns["SrNo"].Visible = false;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("Record Not Present...");                       
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsLoaded == 1)
            {                
                if (cmbSearchBy.SelectedIndex == 0)//search between dates
                {
                    txtSearch.Visible = false;
                    lblFrom.Visible = true;
                    lblTo.Visible = true;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;
                }
                else //search by emp names
                {
                    txtSearch.Visible = true;
                    lblFrom.Visible = false;
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int ID=Convert.ToInt32(dataGridView1.CurrentRow.Cells["SrNo"].Value);
            frmLeave_Approval o = new frmLeave_Approval(ID);
            o.Show();
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }
         
      

        
     
    }
}

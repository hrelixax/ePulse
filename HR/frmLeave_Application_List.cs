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
    public partial class frmLeave_Application_List : Form
    {
        DOSpecalistHospitalSystem.DOLEAVE_APPLICATION objDOLEAVE_APPLICATION;
        DALSpecalistHospitalSystem.DALLEAVE_APPLICATION objDALLEAVE_APPLICATION;

      
        private int Public_EmpID;
        public void FillDataGrid(DataTable dt)
        {
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                dataGridView1.Columns["SrNo"].Visible = false;
                for (int i=0;i<dt.Rows.Count;i++)
	            {
                    if (dt.Rows[i]["Status"].ToString() != "Approved")
                        dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Salmon;    
                    else
                        dataGridView1.Rows[i].DefaultCellStyle.BackColor = Color.Cyan;    
	            }
                
            }
            else
            {
                MessageBox.Show("Record Not Present...");
            }
        
        }
        public frmLeave_Application_List(int Emp_ID)
        {
            try
            {
                InitializeComponent();

                Public_EmpID = Emp_ID;


                //objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                //objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                //objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                //objDOLEAVE_APPLICATION.Flag = 9;//select all status 
                //DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                //FillDataGrid(dtList);
               
              
                //if (dtList.Rows.Count > 0)
                //{
                //    dataGridView1.DataSource = dtList;
                //    dataGridView1.Columns["SrNo"].Visible = false;
                //}
                //else
                //{
                //    MessageBox.Show("Record Not Present...");
                //}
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

       


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int ID=Convert.ToInt32(dataGridView1.CurrentRow.Cells["SrNo"].Value);
            frmLeave_Application o = new frmLeave_Application(Public_EmpID,ID);
            o.Show();
            //this.Close();
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            frmLeave_Application o = new frmLeave_Application(Public_EmpID, 0);
            o.Show();
            //passing ID=0 because new record should be inserted in Leave_Application Table...
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSearchBy.Text == "Show All")
                {
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                    objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                    objDOLEAVE_APPLICATION.Flag = 9;//select all status 
                    DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    FillDataGrid(dtList);
                    //if (dtList.Rows.Count > 0)
                    //{
                    //    dataGridView1.DataSource = dtList;
                    //    dataGridView1.Columns["SrNo"].Visible = false;
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Record Not Present...");
                    //}
                }
                else if(cmbSearchBy.Text=="Show Only Approved")
                {
                    objDOLEAVE_APPLICATION = new DOSpecalistHospitalSystem.DOLEAVE_APPLICATION();
                    objDALLEAVE_APPLICATION = new DALSpecalistHospitalSystem.DALLEAVE_APPLICATION();
                    objDOLEAVE_APPLICATION.EmpID = Public_EmpID;
                    objDOLEAVE_APPLICATION.Flag = 10;//select Only Approved
                    DataTable dtList = objDALLEAVE_APPLICATION.Load(objDOLEAVE_APPLICATION).Tables[0];
                    FillDataGrid(dtList);
                    //if (dtList.Rows.Count > 0)
                    //{
                    //    dataGridView1.DataSource = dtList;
                    //    dataGridView1.Columns["SrNo"].Visible = false;
                    //}
                    //else
                    //{
                    //    MessageBox.Show("Record Not Present...");
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        private void frmLeave_Application_List_Load(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

    }
}

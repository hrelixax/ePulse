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
    public partial class frmPending_Payments_IPD_Lab_PrintFill : Form
    {
        DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print objDOPending_Payments_IPD_Lab_Print;
        DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print objDALPending_Payments_IPD_Lab_Print;
        

        public int selectedby;
        public DataTable dt1;

        public frmPending_Payments_IPD_Lab_PrintFill()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
                fillDGV();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void fillDGV()
        {
            objDOPending_Payments_IPD_Lab_Print = new DOSpecalistHospitalSystem.DOPending_Payments_IPD_Lab_Print();
            objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();

            objDOPending_Payments_IPD_Lab_Print.Flag = 7;
            DataTable dt_for_DGV = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
            if (dt_for_DGV.Rows.Count == 0)
                MessageBox.Show("Record Not Found...");
            else
            {
                dataGridView1.DataSource = dt_for_DGV;

                //disable...
                //dataGridView1.Columns["ID"].Visible = false;
                //dataGridView1.Columns["Date"].Visible = false;
                dataGridView1.Columns["IPDID"].Visible = false;

            }
        }

      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
                objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
               
                if (cmbSearchBy.Text == "Select Here")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//By Patient Name
                    {
                        objDOPending_Payments_IPD_Lab_Print.Remark1 = txtPatientName.Text;//here @txtPatientName is used as PatientName	
                        objDOPending_Payments_IPD_Lab_Print.Flag =9;
                        DataTable dt_for_DGV= objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
                        if (dt_for_DGV.Rows.Count == 0)
                        {
                            MessageBox.Show("Record Not Found...");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {                           
                            dataGridView1.DataSource = null;
                            dataGridView1.DataSource = dt_for_DGV;
                                ////for hiding PatientOPDId
                                //dataGridView1.Columns["PatientOPDId"].Visible = false;
                                ////for hiding PatientId
                                //dataGridView1.Columns["PatientId"].Visible = false;     
                            dataGridView1.Columns["IPDID"].Visible = false;
                        }
                    }
                  
                    else if (selectedby == 1)//By IPDID
                    {
                        objDOPending_Payments_IPD_Lab_Print.IPDID = Convert.ToInt32(txtPatientName.Text);//here @txtPatientName is used as IPDID	
                        objDOPending_Payments_IPD_Lab_Print.Flag = 8;
                        DataTable dt_for_DGV = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
                        if (dt_for_DGV.Rows.Count == 0)
                        {
                            MessageBox.Show("Record Not Found...");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            dataGridView1.DataSource = null;
                            dataGridView1.DataSource = dt_for_DGV;
                            ////for hiding PatientOPDId
                            //dataGridView1.Columns["PatientOPDId"].Visible = false;
                            ////for hiding PatientId
                            //dataGridView1.Columns["PatientId"].Visible = false;    
                            dataGridView1.Columns["IPDID"].Visible = false;
                        }
                    }
                    else if (selectedby == 2)//By Between Dates
                    {
                        objDOPending_Payments_IPD_Lab_Print.Remark1 = dtpFromDate.Value.ToString();//here Remark1 is used as FromDate	
                        objDOPending_Payments_IPD_Lab_Print.Remark2 = dtpToDate.Value.ToString();//here Remark2 is used as ToDate
                        objDOPending_Payments_IPD_Lab_Print.Flag = 11;
                        DataTable dt_for_DGV = objDALPending_Payments_IPD_Lab_Print.Load(objDOPending_Payments_IPD_Lab_Print).Tables[0];
                        if (dt_for_DGV.Rows.Count == 0)
                        {
                            MessageBox.Show("Record Not Found...");
                            dataGridView1.DataSource = null;
                        }
                        else
                        {
                            dataGridView1.DataSource = null;
                            dataGridView1.DataSource = dt_for_DGV;
                            ////for hiding PatientOPDId
                            //dataGridView1.Columns["PatientOPDId"].Visible = false;
                            ////for hiding PatientId
                            //dataGridView1.Columns["PatientId"].Visible = false;    
                            dataGridView1.Columns["IPDID"].Visible = false;
                        }
                    }
                }        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

    
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            cmbSearchBy.Text = "Select Criteria Here";
            txtPatientName.Clear();
            lblTo.Visible = false;
            dtpFromDate.Visible = false;
            dtpToDate.Visible = false;
            txtPatientName.Visible = true;

            fillDGV();
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();
                objDALPending_Payments_IPD_Lab_Print = new DALSpecalistHospitalSystem.DALPending_Payments_IPD_Lab_Print();

                selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
                if (selectedby == 0||selectedby == 1)//By Name and IPDID
                {
                    lblTo.Visible = false;
                    dtpFromDate.Visible = false;
                    dtpToDate.Visible = false;
                    txtPatientName.Visible = true;
                }              
                else //By Between Dates 
                {
                    lblTo.Visible = true;
                    dtpFromDate.Visible = true;
                    dtpToDate.Visible = true;
                    txtPatientName.Visible = false;
                }                   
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

        private void cmbCriteria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            frmPending_Payments_IPD_Lab_Print o = new frmPending_Payments_IPD_Lab_Print(Convert.ToInt32(dataGridView1.CurrentRow.Cells["IPDID"].Value));
            o.Show();
        }

     

         
    
    }
}

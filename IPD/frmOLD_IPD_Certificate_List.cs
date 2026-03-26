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
    public partial class frmOLD_IPD_Certificate_List : Form
    {
        public int selectedby;
        public int PaticularPatientIPDID;
        public int PublicPatientIPDID;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public frmOLD_IPD_Certificate_List()
        {
            try
            {
                InitializeComponent();
                dtpFromDate.Value = System.DateTime.Now;
                dtpToDate.Value = System.DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      


        private void btnPrintSummary_Click(object sender, EventArgs e)
        {
            try
            {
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
                objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();

                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    if (selectedby == 0)//Between Dates
                    {
                        objDOPatientIPD.AdmissionDate = dtpFromDate.Value;//fromdate
                        objDOPatientIPD.DischargeDate = dtpToDate.Value;//todate
                        objDOPatientIPD.Flag = 13;
                       
                       
                    }
                    else if (selectedby == 1)//By Patient Name
                    {
                        /*here ConcessionRemark is considered as PatientName*/
                        objDOPatientIPD.Relation = txtSearch.Text;
                        objDOPatientIPD.Flag = 20;
                        //flag_Present = 1;
                    }
                    else if (selectedby == 2)//By Consultant Name
                    {
                        /*here ConcessionRemark is considered as PatientName*/
                        objDOPatientIPD.Relation = txtSearch.Text;
                        objDOPatientIPD.Flag = 21;
                        //flag_Present = 1;
                    }

                   

                    DataTable dt1 = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
                    if (dt1.Rows.Count != 0)//&& flag_Present == 1)
                    {
                        dt1.DefaultView.Sort = "AdmissionDate desc";
                        dataGridView1.DataSource = dt1;
                        dataGridView1.Columns["PatientIPDID"].Visible = false;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;
                        MessageBox.Show("Record Is Not Present!!!");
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
            try
            {
                dataGridView1.DataSource = null;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           

        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

      

        private void frmOLD_IPD_Certificate_List_Load(object sender, EventArgs e)
        {
            cmbSearchBy.SelectedIndex = 0;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                PublicPatientIPDID =Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientIPDID"].Value);
                int selectedrowIndex = dataGridView1.SelectedCells[0].RowIndex;
                DataGridViewRow mselectedRow = dataGridView1.Rows[selectedrowIndex];
                string id = (dataGridView1.CurrentRow.Cells[3].Value).ToString();
                PaticularPatientIPDID = Convert.ToInt32(id);
                string currentrow = dataGridView1.CurrentCell.Value.ToString();
                //int PentiantOPDID = (int)(mselectedRow.Cells[0].Value);
                string DischargeSummary = Convert.ToString(mselectedRow.Cells[1].Value);
                string OldAttacment = Convert.ToString(mselectedRow.Cells[2].Value);
                string OldCertificate = Convert.ToString(mselectedRow.Cells[3].Value);
                if (currentrow == "Old Certificate")
                {

                    frmPrint_OLD_IPD_Certificate o = new frmPrint_OLD_IPD_Certificate(PublicPatientIPDID);
                    o.Show();

                }
                if (currentrow == "Old Attachment")
                {
                
                    frmOLDIPDReports o1 = new frmOLDIPDReports(PublicPatientIPDID);
                    o1.Show();
                }
                if (currentrow == "Dis Summary")
                {

                    IPD.frmOldFillDischargeSummary o2 = new IPD.frmOldFillDischargeSummary(PublicPatientIPDID); 
                   
                    o2.Show();
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    
    }
}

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
    public partial class frmOldSonographySummary : Form
    {      

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        public int selectedby;

        public frmOldSonographySummary()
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

    

    

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            show_Hide_Dates();
        }

        private void show_Hide_Dates()
        {
            if (selectedby == 3)
            {
                lblEnterName.Visible = false;
                txtEnterName.Visible = false;

                lblFrom.Visible = true;
                lblTo.Visible = true;
                dtpFromDate.Visible = true;
                dtpToDate.Visible = true;                
            }
            else
            {
                lblEnterName.Visible = true;
                txtEnterName.Visible = true;

                lblFrom.Visible = false;
                lblTo.Visible = false;
                dtpFromDate.Visible = false;
                dtpToDate.Visible = false;
                
            }
        }


     
      

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//By Name
                {
                    //*here Summary is considered as PatientName
                    objDOPatientOPD.Summary = txtEnterName.Text;
                    objDOPatientOPD.Flag = 33;
                }
                else if (selectedby == 1)//By Referral Doc
                {
                    objDOPatientOPD.PatientId = Convert.ToInt32(txtEnterName.Text);
                    objDOPatientOPD.Flag = 34;                  
                }
                else if (selectedby == 2)//By Consultant
                {
                    objDOPatientOPD.PatientOPDId = Convert.ToInt32(txtEnterName.Text);
                    objDOPatientOPD.Flag = 35;
                }
                else 
                if (selectedby == 3)//By Between Dates
                {
                    string From_Date = dtpFromDate.Value.ToString();
                    string To_Date = dtpToDate.Value.ToString();

                    objDOPatientOPD.Summary = From_Date;//here summary is used as From_Date
                    objDOPatientOPD.Treatement = To_Date;//here treatement is used as To_Date

                    objDOPatientOPD.Flag = 28;//only Sonography is added in flag 17;

                }
                DataTable dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                if (dt1.Rows.Count != 0)
                {
                    dataGridView1.DataSource = dt1;
                    dt1.DefaultView.Sort = "VisitDate DESC";
                    dataGridView1.Columns["AddedOn"].Visible = false;
                }
                else
                    MessageBox.Show("Record Is Not Present!!!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmOldSonographySummary_Load(sender, e);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void frmOldSonographySummary_Load(object sender, EventArgs e)
        {
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            objDOPatientOPD.Flag = 27;//only Sonography is added in flag 13;
            DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
            dt.DefaultView.Sort = "VisitDate DESC";
            dataGridView1.DataSource = dt;
            //for hiding PatientOPDId
            dataGridView1.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            dataGridView1.Columns["PatientId"].Visible = false;
            dataGridView1.Columns["AddedOn"].Visible = false;

            dtpFromDate.Value = System.DateTime.Now;
            dtpToDate.Value = System.DateTime.Now;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
              
                #region NEW CODE FOR PDF
                //frmViewPDF o = new frmViewPDF("D:\\SSH_OLD_BILLS\\OLD_DISCHARGE_SUMMARY\\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");
                //frmViewPDF o = new frmViewPDF(@"\\COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS\OLD_DISCHARGE_SUMMARY\SSH_" + dataGridView1.CurrentRow.Cells["PatientIPDID"].Value + ".pdf");

                //string path = @"" + Properties.Settings.Default.OldBillsPath;//COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

                frmViewPDF o = new frmViewPDF(@path + @"\OLD_SONOGRAPHY\SSH_SNGRPHY_" + dataGridView1.CurrentRow.Cells["PatientOPDId"].Value + ".pdf");
                o.Show();
                #endregion


            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

         
    
    }
}

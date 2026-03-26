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
    public partial class frmOLD_OPD_Certificate_List : Form
    {
        public int selectedby;
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        public int Patient_Id_Public;
        public int PatientOPD_Id_Public;

        public frmOLD_OPD_Certificate_List()
        {
            InitializeComponent();

            try
            {
                objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                //selecting * from OPDBillingInfo with name using view2 for filling dgv [ all ]
                //objDOOPDBillingInfo.Flag = 7;//selecting all
                objDOOPDBillingInfo.Flag = 12;//selecting not paid any one [ OPD/LAB ] 
                DataTable dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];

                dt.DefaultView.Sort = "VisitDate desc";
                dataGridView1.DataSource = dt;
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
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

        private void frmOLD_OPD_Certificate_List_Load(object sender, EventArgs e)
        {
           
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if(selectedby==3)
                txtSearch.Visible = false;
            else
                txtSearch.Visible = true;
        }
     
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmOLD_OPD_Certificate_List_Load(sender, e);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int flag_Present=0;
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            objDOOPDBillingInfo=new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//Between Dates
                {
                    objDOOPDBillingInfo.VisitingDate = dtpFromDate.Value;
                    objDOOPDBillingInfo.ConcessionRemark = dtpToDate.Value.ToString();
                    objDOOPDBillingInfo.Flag = 14;
                }
                else if (selectedby == 1)//By Patient Name
                {   
                    /*here ConcessionRemark is considered as PatientName*/
                    objDOOPDBillingInfo.ConcessionRemark = txtSearch.Text;
                    objDOOPDBillingInfo.Flag = 10;
                    //flag_Present = 1;
                }
                else if (selectedby == 2)//By Consultant Name
                {
                    /*here ConcessionRemark is considered as PatientName*/
                    objDOOPDBillingInfo.ConcessionRemark = txtSearch.Text;
                    objDOOPDBillingInfo.Flag = 15;
                    //flag_Present = 1;
                }
            
                DataTable dt1 = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
                if (dt1.Rows.Count != 0 )//&& flag_Present == 1)
                {
                    dt1.DefaultView.Sort = "VisitDate desc";
                    dataGridView1.DataSource = dt1;
                }
                else
                {
                    dataGridView1.DataSource = null;
                    MessageBox.Show("Record Is Not Present!!!");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                PatientOPD_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                Patient_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);
                frmPrint_OLD_OPD_Certificate o = new frmPrint_OLD_OPD_Certificate(Patient_Id_Public, PatientOPD_Id_Public);
                o.Show();
                this.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

      
     
    }
}

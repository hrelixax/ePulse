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
    public partial class frmDHIS : Form
    {

        DOSpecalistHospitalSystem.DOPMC_DHIS_Master objDOPMC_DHIS_Master;
        DALSpecalistHospitalSystem.DALPMC_DHIS_Master objDALPMC_DHIS_Master;

        DOSpecalistHospitalSystem.DOPMC_DHIS_Detail objDOPMC_DHIS_Detail;
        DALSpecalistHospitalSystem.DALPMC_DHIS_Detail objDALPMC_DHIS_Detail;
        
        public bool Is_Load = false;

        public frmDHIS()
        {
            try
            {
                InitializeComponent();

                DeclareAllObj();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
       
        private void DeclareAllObj()
        {
            dtpDate.Value = DateTime.Now;

            objDOPMC_DHIS_Master = new DOSpecalistHospitalSystem.DOPMC_DHIS_Master();
            objDALPMC_DHIS_Master = new DALSpecalistHospitalSystem.DALPMC_DHIS_Master();

            objDOPMC_DHIS_Detail = new DOSpecalistHospitalSystem.DOPMC_DHIS_Detail();
            objDALPMC_DHIS_Detail = new DALSpecalistHospitalSystem.DALPMC_DHIS_Detail();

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
     
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
               

                //now insert data
                for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                {
                    objDOPMC_DHIS_Detail.ID=objDALPMC_DHIS_Detail.GetMaxCount();
                    objDOPMC_DHIS_Detail.Date = dtpDate.Value;
                    objDOPMC_DHIS_Detail.Name = Convert.ToString(dataGridView1["Name", i].Value);
                    objDOPMC_DHIS_Detail.Count = Convert.ToInt32(dataGridView1["Count", i].Value);                    

                    objDOPMC_DHIS_Detail.Flag = 1;
                    objDALPMC_DHIS_Detail.Load(objDOPMC_DHIS_Detail);
                }
                MessageBox.Show("Records Updated Successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (Is_Load)
            {               
                objDOPMC_DHIS_Master.Flag = 4;
                DataTable dt = objDALPMC_DHIS_Master.Load(objDOPMC_DHIS_Master).Tables[0];
                dataGridView1.DataSource = dt;

                //dataGridView1.Columns["ID"].Visible = false;
                //dataGridView1.Columns["Date"].Visible = false;
            }
        }

        private void frmDHIS_Load(object sender, EventArgs e)
        {
            Is_Load = true;
        }

      

    }
}

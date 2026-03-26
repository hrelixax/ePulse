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
    public partial class frmANCListOfOLDPatient : Form
    {
        public int selectedby;
        public int flag_update_checked;

        DOSpecalistHospitalSystem.DOANC_List objDOANC_List;
        DALSpecalistHospitalSystem.DALANC_List objDALANC_List;
        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;
        private int Public_OPDID;



        public frmANCListOfOLDPatient()
        {
            try
            {
                InitializeComponent();
                objDOANC_List = new DOSpecalistHospitalSystem.DOANC_List();
                objDALANC_List = new DALSpecalistHospitalSystem.DALANC_List();
                objDOANC_List.Flag = 8;
                dataGridView1.DataSource = objDALANC_List.Load(objDOANC_List).Tables[0];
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
            try
            {
                int OPDID=Convert.ToInt32(dataGridView1.CurrentRow.Cells["OPDID"].Value);
                 objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                 objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                 objDOPatientOPD.PatientOPDId= OPDID;
                 objDOPatientOPD.Flag = 22;
                 frmANCList o = new frmANCList(objDALPatientOPD.Load(objDOPatientOPD).Tables[0]);
                 o.Show();
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

      

  

      
     
      
    }
}

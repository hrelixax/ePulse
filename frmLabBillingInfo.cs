using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    public partial class frmLabBillingInfo : Form
    {
        public int selectedby;
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
        DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;

        DOSpecalistHospitalSystem.DOLabBillingInfo objDOLabBillingInfo;
        DALSpecalistHospitalSystem.DALLabBillingInfo objDALLabBillingInfo;

        public int Patient_Id_Public;
        public int PatientOPD_Id_Public;
        public int OPDPId;

        public frmLabBillingInfo()
        {
            InitializeComponent();
        }

        private void frmLabBillingInfo_Load(object sender, EventArgs e)
        {
            try
            {
                objDOLabBillingInfo = new DOSpecalistHospitalSystem.DOLabBillingInfo();
                objDALLabBillingInfo = new DALSpecalistHospitalSystem.DALLabBillingInfo();

                
                objDOLabBillingInfo.Flag = 15;
                DataTable dt = objDALLabBillingInfo.Load(objDOLabBillingInfo).Tables[0];

                dt.DefaultView.Sort = "VisitDate desc";
                dataGridView1.DataSource = dt;
               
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
                PatientOPD_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDID"].Value);
                Patient_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);
                frmLabBillingInfo_Print o = new frmLabBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);

                o.Show();
                this.Close();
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmLabBillingInfo_Load(sender, e);
        }
    }
}

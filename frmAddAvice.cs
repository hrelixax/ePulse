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
using System.Web.UI.WebControls;

namespace SpecalistHospitalSystem
{
    public partial class frmAddAvice : Form
    {
        private int Public_OPDID;
        private string Public_PatientName;
        public bool flag;
        public string message;

        DOSpecalistHospitalSystem.DODrugsAdvice objDODrugsAdvice;
        DALSpecalistHospitalSystem.DALDrugsAdvice objDALDrugsAdvice;

        DOSpecalistHospitalSystem.DOPatientAdvice objDOPatientAdvice;
        DALSpecalistHospitalSystem.DALPatientAdvice objDALPAtientAdvice;

        public frmAddAvice(DataTable dtDGV)
        {
            InitializeComponent();
            DGVPatientIntro.DataSource = dtDGV;
            //for hiding PatientOPDId
            DGVPatientIntro.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            DGVPatientIntro.Columns["PatientId"].Visible = false;
            Public_OPDID = Convert.ToInt32(dtDGV.Rows[0]["PatientOPDId"]);
            Public_PatientName = dtDGV.Rows[0]["PatientName"].ToString();

            objDODrugsAdvice = new DOSpecalistHospitalSystem.DODrugsAdvice();
            objDALDrugsAdvice = new DALSpecalistHospitalSystem.DALDrugsAdvice();
            objDODrugsAdvice.Flag = 5;
            DataTable dt = objDALDrugsAdvice.Load(objDODrugsAdvice).Tables[0];
            DGVTests.DataSource = dt;

        }

        private void frmAddAvice_Load(object sender, EventArgs e)
        {

        }

     
        private void btnSave_Click(object sender, EventArgs e)
        {
            objDOPatientAdvice = new DOSpecalistHospitalSystem.DOPatientAdvice();
            objDALPAtientAdvice = new DALSpecalistHospitalSystem.DALPatientAdvice();
            

            int[] TestIdArr = new int[DGVTests.Rows.Count];
            for (int i = 0; i < DGVTests.Rows.Count; i++)
            {

                if (Convert.ToBoolean(DGVTests["Assign", i].EditedFormattedValue))
                {
                    int Test_ProceduresID = Convert.ToInt32(DGVTests["ID", i].Value);
                    
                    message = Convert.ToString(DGVTests["Message", i].Value).ToString();

                    objDOPatientAdvice.ID = Convert.ToInt32(objDALPAtientAdvice.GetMaxCount());
                    objDOPatientAdvice.Assign = Convert.ToInt32(DGVTests["Assign", i].Value);
                    objDOPatientAdvice.PatientOPDID = Public_OPDID;
                   
                    objDOPatientAdvice.Message = message;
                    objDOPatientAdvice.Flag = 1;
                    objDALPAtientAdvice.Load(objDOPatientAdvice);

                }

                 
            }
            MessageBox.Show("Added Succuessfully");
            this.Close();
        }

        private void DGVTests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
       
       
    }
}

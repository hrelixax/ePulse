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
using System.Collections;

namespace SpecalistHospitalSystem
{
    public partial class frmViewPDF : Form
    {
        //this is for auto complete property
        AutoCompleteStringCollection namesCollection = new AutoCompleteStringCollection();

        DOSpecalistHospitalSystem.DOLogin objDOLogin;
        DALSpecalistHospitalSystem.DALLogin objDALLogin;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        

        
        public frmViewPDF(string s)
        {
            try
            {
                InitializeComponent();
               // axAcroPDF1.src = s;
                //axAcroPDF1.
                //axAcroPDF1.setShowScrollbars(true);
                //axAcroPDF1.Dock = DockStyle.Fill;
                
               // axAcroPDF1.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
       
         
      

        
     
    }
}

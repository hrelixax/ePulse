using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
namespace SpecalistHospitalSystem
{
    public partial class frmMaster_Issue_And_Collection_List : Form
    {

        DOSpecalistHospitalSystem.DOProcurement objDOProcurement;
        DALSpecalistHospitalSystem.DALProcurement objDALProcurement;

        DOSpecalistHospitalSystem.DOMaster_Vendor objDOMaster_Vendor;
        DALSpecalistHospitalSystem.DALMaster_Vendor objDALMaster_Vendor;

        DOSpecalistHospitalSystem.DOMaster_Demand objDOMaster_Demand;
        DALSpecalistHospitalSystem.DALMaster_Demand objDALMaster_Demand;

        public frmMaster_Issue_And_Collection_List()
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

        private void btnMasterIssue_Click(object sender, EventArgs e)
        {
            frmMaster_Issue o = new frmMaster_Issue();
            o.Show();
        }

        private void btnMasterCollection_Click(object sender, EventArgs e)
        {
            frmMaster_Collect_Items_From_Stations o = new frmMaster_Collect_Items_From_Stations();
            o.Show();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
 
      
    }
}

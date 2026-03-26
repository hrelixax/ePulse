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
    public partial class frmSearchLabTests : Form
    {


        public int LabTestId;

        public frmSearchLabTests(DataTable dt)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt;
                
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

       

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                LabTestId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["LabTestId"].Value);
                frmMaster_LabTests o = new frmMaster_LabTests(LabTestId, 1);//here 'true' is for update patient inrto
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

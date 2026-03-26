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
    public partial class frmSearchEmergency_Charges : Form
    {


        public int ID;

        public frmSearchEmergency_Charges(DataTable dt)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt;
                //for hiding From_Time & To_Time
                dataGridView1.Columns["From_Time"].Visible = false;
                dataGridView1.Columns["To_Time"].Visible = false;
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
                ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                frmMaster_Emergency_Charges o = new frmMaster_Emergency_Charges(ID, 1);//here '1' is for update patient inrto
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

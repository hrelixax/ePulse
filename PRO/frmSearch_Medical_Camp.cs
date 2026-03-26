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
    public partial class frmSearch_Medical_Camp : Form
    {


        public int ID;

        public frmSearch_Medical_Camp(DataTable dt, string s)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt;
               
                lblHeading.Text = s;  //this is for, which form should be display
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
                if (lblHeading.Text == "Search Medical Camp")
                {
                    frmMaster_Medical_Camp o = new frmMaster_Medical_Camp(ID);//here 'true' is for update patient inrto
                    o.Show();
                }
                else
                {
                    frmMaster_Call_Entry o1 = new frmMaster_Call_Entry(ID);//here 'true' is for update patient inrto
                    o1.Show();
                }
                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
     
    }
}

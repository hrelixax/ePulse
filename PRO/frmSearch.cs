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
    public partial class frmSearch : Form
    {


        public frmSearch(DataTable dt,string s)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt;
                lblHeading.Text = s;
                //if (lblHeading.Text == "Search Medical Camp")
                //{
                //    dataGridView1.Columns["Camp_Components"].Visible = false;
                //}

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
            if (lblHeading.Text == "Search Medical Camp")
            {
                frmMaster_Medical_Camp o = new frmMaster_Medical_Camp(Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value));
                o.Show();
                this.Close();
            }
            else
            {
                frmMaster_Call_Entry o = new frmMaster_Call_Entry(Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value));
                o.Show();
                this.Close();
            }
        }

       
      

        
     
    }
}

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
    public partial class frmSearchEmployeeInHR : Form
    {


     
        public string PublicFormName;

        public frmSearchEmployeeInHR(DataTable dt,string Formname)
        {
            try
            {
                InitializeComponent();
                dataGridView1.DataSource = dt;
                PublicFormName = Formname;        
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
                int EmpId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["EmpId"].Value);
                if (PublicFormName == "Role_Management")
                {
                    frmRole_Management o = new frmRole_Management(EmpId);
                    o.Show();
                }
                else if (PublicFormName == "Employee_Management")
                {
                    frmEmployee_Management o1 = new frmEmployee_Management(EmpId);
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

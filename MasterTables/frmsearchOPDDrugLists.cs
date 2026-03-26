using System;
using System.Data;
using System.Windows.Forms;

namespace SpecalistHospitalSystem.MasterTables
{
    public partial class frmsearchOPDDrugLists : Form
    {
        public int ID;

        public frmsearchOPDDrugLists()
        {
            InitializeComponent();
        }

        public frmsearchOPDDrugLists(DataTable dt)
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
                ID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                frmMaster_OPDDrugs o = new frmMaster_OPDDrugs(ID, 1);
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

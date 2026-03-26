using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;

namespace SpecalistHospitalSystem.MasterTables
{
    public partial class frmMaster_OPDDrugs : Form
    {
        DOSpecalistHospitalSystem.DOOPDDrugList objDOOPDDrugList;
        DALSpecalistHospitalSystem.DALOPDDrugList objDALOPDDrugList;

        public int selectedby;
        public int update = 0;
        public int ID_Public;

        public frmMaster_OPDDrugs()
        {
            InitializeComponent();
        }

        public frmMaster_OPDDrugs(int ID, int flag)
        {
            try
            {
                InitializeComponent();
                ID_Public = ID;

                objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();

                update = flag;
                objDOOPDDrugList.ID = ID;
                objDOOPDDrugList.Flag = 4;
                DataTable dtDrugList = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];

                txtID.Text = dtDrugList.Rows[0]["ID"].ToString();
                txtName.Text = dtDrugList.Rows[0]["DrugName"].ToString();
                txtDrugDesc.Text = dtDrugList.Rows[0]["DrugDesc"].ToString();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string must = "";

                if (txtID.Text == "")
                {
                    must += " ID";
                    txtID.BackColor = Color.Salmon;
                }
                else
                    txtID.BackColor = Color.White;
                if (txtName.Text == "")
                {
                    must += " Drug Name";
                    txtName.BackColor = Color.Salmon;
                }
                else
                    txtName.BackColor = Color.White;


                if (txtDrugDesc.Text == "")
                {
                    must += " Drug Description";
                    txtDrugDesc.BackColor = Color.Salmon;
                }
                else
                    txtDrugDesc.BackColor = Color.White;

                if (must == "")
                {
                    objDOOPDDrugList.DrugName = txtName.Text;
                    objDOOPDDrugList.DrugDesc = Convert.ToString(txtDrugDesc.Text);

                    if (update == 1)
                    {
                        objDOOPDDrugList.ID = ID_Public;
                        objDOOPDDrugList.Flag = 2;
                        MessageBox.Show("Record Updated Successfully...");
                    }
                    else
                    {
                        int MaxCount = Convert.ToInt32(objDALOPDDrugList.GetMaxCount());
                        objDOOPDDrugList.ID = MaxCount;
                        objDOOPDDrugList.Flag = 1;
                        MessageBox.Show("Record Added Successfully...");
                    }
                    objDALOPDDrugList.Load(objDOOPDDrugList);
                    ClearAll();
                }
                else
                    MessageBox.Show("Please fill the remaining values :- " + must);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void ClearAll()
        {
            txtID.Clear();
            txtName.Clear();
            txtDrugDesc.Clear();
            //clear all fields
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSearchBy.Text == "Select")
                {
                    MessageBox.Show("Select Search Criteria...");
                }
                else
                {
                    objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
                    objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
                    if (selectedby == 0)
                    {
                        objDOOPDDrugList.DrugName = txtSearch.Text;
                        objDOOPDDrugList.Flag = 7;
                    }
                    else
                    {
                        objDOOPDDrugList.ID = Convert.ToInt32(txtSearch.Text);
                        objDOOPDDrugList.Flag = 4;
                    }
                    DataTable dt = objDALOPDDrugList.Load(objDOOPDDrugList).Tables[0];
                    if (dt.Rows.Count != 0)
                    {
                        frmsearchOPDDrugLists o = new frmsearchOPDDrugLists(dt);
                        o.Show();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Record Is Not Present!!!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnCreateNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            objDOOPDDrugList = new DOSpecalistHospitalSystem.DOOPDDrugList();
            objDALOPDDrugList = new DALSpecalistHospitalSystem.DALOPDDrugList();
            txtID.Text = objDALOPDDrugList.GetMaxCount().ToString();
            update = 0;
        }
    }
}

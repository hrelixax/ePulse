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
    public partial class frmTDSDetails : Form
    {

        DOSpecalistHospitalSystem.DOTDSDetails objDOTDSDetails;
        DALSpecalistHospitalSystem.DALTDSDetails objDALTDSDetails;

        DOSpecalistHospitalSystem.DOMaster_ReferredDoc objDOMaster_ReferredDoc;
        DALSpecalistHospitalSystem.DALMaster_ReferredDoc objDALMaster_ReferredDoc;

        public bool Is_Load = false;

        public frmTDSDetails()
        {
            try
            {
                InitializeComponent();

                DeclareAllObj();

                FillCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
       
        private void DeclareAllObj()
        {
            objDOTDSDetails = new DOSpecalistHospitalSystem.DOTDSDetails();
            objDALTDSDetails = new DALSpecalistHospitalSystem.DALTDSDetails();

            objDOMaster_ReferredDoc = new DOSpecalistHospitalSystem.DOMaster_ReferredDoc();
            objDALMaster_ReferredDoc = new DALSpecalistHospitalSystem.DALMaster_ReferredDoc();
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
        public void FillCombo()
        {

            try
            {

                objDOMaster_ReferredDoc.Flag = 8;
                DataTable dt2 = objDALMaster_ReferredDoc.Load(objDOMaster_ReferredDoc).Tables[0];

                //-------------------------
                //adding SELF

                //DataRow drr1;
                //drr1 = dt2.NewRow();
                //drr1["RefDocId"] = "0";
                //drr1["Name"] = "Self";
                //dt2.Rows.Add(drr1);
                dt2.DefaultView.Sort = "Name asc";

                //-------------------------

                cmbRefferedBy.DataSource = dt2;
                cmbRefferedBy.DisplayMember = "Name";
                cmbRefferedBy.ValueMember = "RefDocId";
                //                cmbRefferedBy.Text = "Self";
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
                //delete old data
                objDOTDSDetails.RefDocID=Convert.ToInt32(cmbRefferedBy.SelectedValue);
                objDOTDSDetails.Flag=3;
                objDALTDSDetails.Load(objDOTDSDetails);

                //now insert data
                for (int i = 0; i < dataGridView1.Rows.Count-1; i++)
                {
                    objDOTDSDetails.RefDocID = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                    objDOTDSDetails.TDSFrom = Convert.ToDateTime(dataGridView1["TDSFrom", i].Value);
                    objDOTDSDetails.TDSTo = Convert.ToDateTime(dataGridView1["TDSTo", i].Value);                   
                    objDOTDSDetails.ChalanNo = dataGridView1["ChalanNo", i].Value.ToString();
                    objDOTDSDetails.ChalanDate = Convert.ToDateTime(dataGridView1["ChalanDate", i].Value);
                    objDOTDSDetails.ChalanAmount = Convert.ToDecimal(dataGridView1["ChalanAmount", i].Value);
                    objDOTDSDetails.Flag = 1;
                    objDALTDSDetails.Load(objDOTDSDetails);
                }
                MessageBox.Show("Records Updated Successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbRefferedBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Is_Load)
            {
                objDOTDSDetails.RefDocID = Convert.ToInt32(cmbRefferedBy.SelectedValue);
                objDOTDSDetails.Flag = 6;
                DataTable dt = objDALTDSDetails.Load(objDOTDSDetails).Tables[0];
                dataGridView1.DataSource = dt;

                dataGridView1.Columns["ID"].Visible = false;
                dataGridView1.Columns["RefDocID"].Visible = false;
            }
        }

        private void frmTDSDetails_Load(object sender, EventArgs e)
        {
            Is_Load = true;
        }

    }
}

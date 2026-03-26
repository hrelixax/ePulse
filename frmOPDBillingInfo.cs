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
    public partial class frmOPDBillingInfo : Form
    {
        public int selectedby;
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

     

        public int Patient_Id_Public;
        public int PatientOPD_Id_Public;
        public int OPDPId;
        public DataTable dt1;
        public string PatientStatus = "";

        public frmOPDBillingInfo()
        {
            InitializeComponent();
       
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

       

      

        private void frmOPDBillingInfo_Load(object sender, EventArgs e)
        {
            try
            {
                objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
                objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

                //selecting * from OPDBillingInfo with name using view2 for filling dgv [ all ]
                //objDOOPDBillingInfo.Flag = 7;//selecting all
                objDOOPDBillingInfo.Flag = 12;//selecting not paid any one [ OPD/LAB ] 
                DataTable dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
               
                dt.DefaultView.Sort = "VisitDate desc";
                dataGridView1.DataSource = dt;
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PID"].Visible = false;
                dataGridView1.Columns["PatientId"].Visible = false;
                //dataGridView1.Columns["LabAmount"].Visible = false;
                ////for hiding PatientId
                //dataGridView1.Columns["LabBalance"].Visible = false;
                dataGridView1.Columns["Address"].Visible = false;
                dataGridView1.Columns["City"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["Sex"].Visible = false;
                dataGridView1.Columns["State"].Visible = false;
                dataGridView1.Columns["Phone"].Visible = false;
                dataGridView1.Columns["FollowUpDate"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
            if(selectedby==3)
                txtSearch.Visible = false;
            else
                txtSearch.Visible = true;
        }
     
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmOPDBillingInfo_Load(sender, e);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int flag_Present=0;
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            if (cmbSearchBy.Text == "Select")
            {
                MessageBox.Show("Select Search Criteria...");
            }
            else
            {
                if (selectedby == 0)//By Name
                {
                    /*here ConcessionRemark is considered as PatientName*/
                    objDOOPDBillingInfo.ConcessionRemark = txtSearch.Text;
                    objDOOPDBillingInfo.Flag = 16;
                    flag_Present = 1;
                }
                else if (selectedby == 1)//By PatientId
                {
                    objDOPatientOPD.PatientId = Convert.ToInt32(txtSearch.Text);
                    objDOPatientOPD.Flag = 16;
                    DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        objDOOPDBillingInfo.OPDId = dt.Rows[0]["PatientOPDId"].ToString();
                        objDOOPDBillingInfo.Flag = 17;
                        flag_Present = 1;
                    }
                    else
                        flag_Present = 0;
                }
                //else if (selectedby == 2)//By PatientOPDId
                //{
                //    objDOOPDBillingInfo.OPDId = txtSearch.Text;
                //    objDOOPDBillingInfo.Flag = 9;
                //}
                //else if (selectedby == 3)
                //{
                //    objDOOPDBillingInfo.Flag = 12;//selecting not paid any one [ OPD/LAB ] 

                //}
                dt1 = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];

                if (dt1.Rows.Count != 0 && flag_Present == 1)
                {
                    dt1.DefaultView.Sort = "VisitDate desc";
                    dataGridView1.DataSource = dt1;
                }
                else
                {
                    dataGridView1.DataSource = null;
                    MessageBox.Show("Record Is Not Present!!!");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            PatientOPD_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
            Patient_Id_Public = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientId"].Value);
           
            int selectedrowIndex = dataGridView1.SelectedCells[0].RowIndex;
            DataGridViewRow mselectedRow = dataGridView1.Rows[selectedrowIndex];
            decimal Amount = Convert.ToDecimal(dataGridView1.CurrentRow.Cells[7].Value);
            
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;
                string columnName = this.dataGridView1.Columns[e.ColumnIndex].Name;
                if (columnName.Equals("btnStatus") == true)
                {

                    var senderGrid = (DataGridView)sender;
                    if (Amount == 0)
                    {

                        if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                        {

                            OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                            objDOOPDBillingInfo.OPDId = Convert.ToString(OPDPId);
                            objDOOPDBillingInfo.Flag = 18;
                            objDALOPDBillingInfo.Load(objDOOPDBillingInfo);
                            MessageBox.Show("Close Patient Status Successfully");
                            

                            frmOPDBillingInfo_Load(sender, e);

                        }
                    }
                    else
                    {
                        MessageBox.Show("Please Pay all balance amount");
                    }
                }
                
                if (columnName.Equals("OPDSr.No") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("PatientName") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("ConsultantName") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("OPDAmount") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("OPDBalance") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
                if (columnName.Equals("VisitDate") == true)
                {
                    try
                    {

                        frmOPDBillingInfo_Print o = new frmOPDBillingInfo_Print(PatientOPD_Id_Public, Patient_Id_Public);
                        o.Show();
                        this.Close();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            
            
        }

        private void btnCloseZeroAmount_Click(object sender, EventArgs e)
        {
            objDOOPDBillingInfo  = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();
            objDOOPDBillingInfo.Flag = 19;
            objDALOPDBillingInfo.Load(objDOOPDBillingInfo);
            btnRefresh_Click(sender, e);
        }

      
     
    }
}

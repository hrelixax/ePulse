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
using System.Configuration;

namespace SpecalistHospitalSystem
{
    public partial class frmLab : Form
    {

       DOSpecalistHospitalSystem.DOAssignPatient_LabTest objDOAssignPatient_LabTest;
       DALSpecalistHospitalSystem.DALAssignPatient_LabTest objDALAssignPatient_LabTest;
       DOSpecalistHospitalSystem.DOPatientLab objDOPatientLab;
       DALSpecalistHospitalSystem.DALPatientLab objDALPatientLab;

       DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
       DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

       DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
       DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;
        public int Public_OPDId;
         public int flag_update_checked;
        public frmLab()
        {
            InitializeComponent();
           
            //for hiding PatientOPDId
            //dataGridView1.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            //  dataGridView1.Columns["PatientId"].Visible = false;
            //dataGridView1.Columns["consultantId"].Visible = false;
            //dataGridView1.Columns["ReferredId"].Visible = false;
            //dataGridView1.Columns["AddedOn"].Visible = false;
        }

        private void frmLab_Load(object sender, EventArgs e)
        {
            objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
            objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
            objDOPatientLab.Flag = 6;
            DataTable dt = objDALPatientLab.Load(objDOPatientLab).Tables[0];


            dt.DefaultView.Sort = "PatientOPDId desc";
            dataGridView1.DataSource = dt;
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();

            objDOPatientLab = new DOSpecalistHospitalSystem.DOPatientLab();
            objDALPatientLab = new DALSpecalistHospitalSystem.DALPatientLab();
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string columnName = this.dataGridView1.Columns[e.ColumnIndex].Name;
            if (columnName.Equals("btnDelete") == true)
            {
                var senderGrid = (DataGridView)sender;

                if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
                {
                    Public_OPDId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                    
                    objDOPatientLab.PatientOPdID=Public_OPDId;
                   
                    objDOPatientLab.Flag=3;
                    objDALPatientLab.Load(objDOPatientLab);
                    objDOAssignPatient_LabTest = new DOSpecalistHospitalSystem.DOAssignPatient_LabTest();
                    objDALAssignPatient_LabTest = new DALSpecalistHospitalSystem.DALAssignPatient_LabTest();

                    objDOAssignPatient_LabTest.OPDID = Public_OPDId;
                    objDOAssignPatient_LabTest.Flag = 8;
                    objDALAssignPatient_LabTest.Load(objDOAssignPatient_LabTest);
                    MessageBox.Show("Record Deleted Successfully..");
                    frmLab_Load(sender, e);

                }
                //this.Load(object sender, EventArgs e);
            }


            if (columnName.Equals("PatientName") == true)
            {
                try
                {
                    Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                    frmOPDLabTest o = new frmOPDLabTest(Public_OPDId,flag_update_checked);
                   
                    
                    o.Show();
                    //                this.Close();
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
                    Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                    frmOPDLabTest o = new frmOPDLabTest(Public_OPDId, flag_update_checked);
                    o.Show();
                    //                this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (columnName.Equals("PatientOPdId") == true)
            {
                try
                {
                    Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                    frmOPDLabTest o = new frmOPDLabTest(Public_OPDId, flag_update_checked);
                    o.Show();
                    //                this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
           
           
            if (columnName.Equals("Address") == true)
            {
                try
                {
                     Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                     frmOPDLabTest o = new frmOPDLabTest(Public_OPDId, flag_update_checked);
                    o.Show();
                    //                this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
             if (columnName.Equals("Sex") == true)
            {
                try
                {
                    Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                    frmOPDLabTest o = new frmOPDLabTest(Public_OPDId, flag_update_checked);
                    
                    o.Show();
                    //                this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (columnName.Equals("Phone") == true)
            {
                try
                {
                    Public_OPDId  = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPdId"].Value);
                    frmOPDLabTest o = new frmOPDLabTest(Public_OPDId, flag_update_checked);
                    o.Show();
                    //                this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            frmLab_Load(sender, e);
          //  frmLab_Load(sender, e);
        }
        }
   }


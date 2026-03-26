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
    public partial class frmOPD : Form
    {
        public int selectedby;
        public int flag_update_checked;
        private string[] Month_Name;
        private int intPosition;
        private int Scrolling_Count;
        private int xPos;
        private int yPos;
        private int cc;


        DOSpecalistHospitalSystem.DOPatientOPD objDOPatientOPD;
        DALSpecalistHospitalSystem.DALPatientOPD objDALPatientOPD;

        DOSpecalistHospitalSystem.DOPatientIntro objDOPatientIntro;
        DALSpecalistHospitalSystem.DALPatientIntro objDALPatientIntro;
        DOSpecalistHospitalSystem.DOImportant_Notes objDOImportant_Notes;
        DALSpecalistHospitalSystem.DALImportant_Notes objDALImportant_Notes;

        public int OPDPId;

        public frmOPD()
        {
            try
            {
                InitializeComponent();
                Timer timer = new Timer();
                timer.Interval = (10 * 35000); // 10 secs
                timer.Tick += new EventHandler(timer1_Tick);
                timer.Start();

                #region Month
                Month_Name = new string[13];
                Month_Name[1] = "January";
                Month_Name[2] = "February";
                Month_Name[3] = "March";
                Month_Name[4] = "April";
                Month_Name[5] = "May";
                Month_Name[6] = "June";
                Month_Name[7] = "July";
                Month_Name[8] = "August";
                Month_Name[9] = "September";
                Month_Name[10] = "October";
                Month_Name[11] = "November";
                Month_Name[12] = "December";

                cc = this.Width;
                #endregion
              
                dtpFromDate.Value = DateTime.Now;
                dtpToDate.Value = DateTime.Now;

                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                objDOPatientOPD.Flag = 40;
               
                DataTable dt = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];
              
                dt.DefaultView.Sort = "PatientOPDId Asc";
              
                dataGridView1.DataSource = dt;

                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                //for hiding PatientOPDId
               // dataGridView1.Columns["OPDSrNO"].Visible = false;
                //for hiding PatientId
              //  dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView1.Columns["PId"].Visible = false;
                dataGridView1.Columns["consultantId"].Visible = false;
                dataGridView1.Columns["ReferredId"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;
                dataGridView1.Columns["City"].Visible = false;
                dataGridView1.Columns["State"].Visible = false;
                dataGridView1.Columns["Phone"].Visible = false;
                dataGridView1.Columns["RefDocName"].Visible = false;
                dataGridView1.Columns["Purpose"].Visible = false;
                dataGridView1.Refresh();



                objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
                objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
                objDOPatientOPD.Flag = 39;

                DataTable dt1 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

                dt.DefaultView.Sort = "PatientOPDId Asc";

                dataGridView2.DataSource = dt1;

                //for hiding PatientOPDId
                dataGridView2.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView2.Columns["PatientId"].Visible = false;
                //for hiding PatientOPDId
                // dataGridView1.Columns["OPDSrNO"].Visible = false;
                //for hiding PatientId
                //  dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView2.Columns["PId"].Visible = false;
                dataGridView2.Columns["consultantId"].Visible = false;
                dataGridView2.Columns["ReferredId"].Visible = false;
                dataGridView2.Columns["AddedOn"].Visible = false;
                dataGridView2.Columns["City"].Visible = false;
                dataGridView2.Columns["State"].Visible = false;
                dataGridView2.Columns["Phone"].Visible = false;
                dataGridView2.Columns["RefDocName"].Visible = false;
                dataGridView2.Columns["Purpose"].Visible = false;
                dataGridView2.Refresh();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {

        }

     

        private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            
        }

  

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedby = Convert.ToInt32(cmbSearchBy.SelectedIndex);
           
        }



        public  void frmOPD_Load(object sender, EventArgs e)
        {

            dtpFromDate.Value = DateTime.Now;
            dtpToDate.Value = DateTime.Now;
            Refresh_Scrolling_Text();

            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            objDOPatientOPD.Flag = 40;
            DataTable dt12 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

            // dt.DefaultView.Sort = "PatientOPDId desc";
            dataGridView1.DataSource = dt12;
           // dataGridView1.Columns[1].Width = 50;
            //for hiding PatientOPDId
            dataGridView1.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            dataGridView1.Columns["PatientId"].Visible = false;
            dataGridView1.Columns["consultantId"].Visible = false;
            //dataGridView1.Columns["Sex"].Visible = false;
            dataGridView1.Columns["ConsultantName"].Visible = false;
            dataGridView1.Columns["ReferredId"].Visible = false;
            dataGridView1.Columns["OPDSrNo"].Visible = false;
            dataGridView1.Columns["Address"].Visible = false;
            dataGridView1.Columns["AddedOn"].Visible = false;
            dataGridView1.Columns["Sex"].Visible = false;
            LoadSerial();
            dataGridView1.Refresh();
            int noOfRows = dataGridView1.RowCount;
            label9.Text = Convert.ToString(noOfRows);

            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();
            objDOPatientOPD.Flag = 39;
            DataTable dt11 = objDALPatientOPD.Load(objDOPatientOPD).Tables[0];

            dataGridView2.DataSource = dt11;
            dataGridView2.Columns["PatientOPDId"].Visible = false;
            //for hiding PatientId
            dataGridView2.Columns["PatientId"].Visible = false;
            dataGridView2.Columns["consultantId"].Visible = false;
            dataGridView2.Columns["ReferredId"].Visible = false;
            dataGridView2.Columns["AddedOn"].Visible = false;
            //dataGridView4.Columns["Sex"].Visible = false;
            dataGridView2.Columns["ConsultantName"].Visible = false;
            dataGridView2.Columns["OPDSrNo"].Visible = false;
            dataGridView2.Columns["Address"].Visible = false;
            dataGridView2.Columns["City"].Visible = false;
            dataGridView2.Columns["State"].Visible = false;
            dataGridView2.Columns["Phone"].Visible = false;
            dataGridView2.Columns["Purpose"].Visible = false;
            dataGridView2.Columns["PID"].Visible = false;
            dataGridView2.Columns["RefDocName"].Visible = false;
            dataGridView2.Columns["Sex"].Visible = false;
            LoadSerial1();
            dataGridView2.Refresh();
            int noOfRows1 = dataGridView2.RowCount;
            label12.Text = Convert.ToString(noOfRows1);
        }

        private void LoadSerial()
        {
            int i = 1;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            { row.Cells["SrNo"].Value = i; i++; }
        }
        private void LoadSerial1()
        {
            int i = 1;
            foreach (DataGridViewRow row in dataGridView2.Rows)
            { row.Cells["SrNo1"].Value = i; i++; }
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            objDOPatientIntro = new DOSpecalistHospitalSystem.DOPatientIntro();
            objDALPatientIntro = new DALSpecalistHospitalSystem.DALPatientIntro();
            objDOPatientOPD = new DOSpecalistHospitalSystem.DOPatientOPD();
            objDALPatientOPD = new DALSpecalistHospitalSystem.DALPatientOPD();

            if (selectedby == 0)//By Name With Date
            {
               // objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn=dtpFromDate.Value;
                objDOPatientIntro.EmailID=Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 15;
                flag_update_checked = 0;
            }
            else if (selectedby == 1)//By Consultant Name With Date
            {
              //  objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 16;
                flag_update_checked = 0;
            }
            else if (selectedby == 2)//By PatientId With Date
            {
               // objDOPatientIntro.PatientId =Convert.ToInt32( txtSearch.Text);
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 17;
                flag_update_checked = 0;
            }
            else if (selectedby == 3)//By Referral Doctor With Date
            {
                //objDOPatientIntro.PatientFName = txtSearch.Text;
                objDOPatientIntro.AddedOn = dtpFromDate.Value;
                objDOPatientIntro.EmailID = Convert.ToString(dtpToDate.Value);
                objDOPatientIntro.Flag = 18;
                flag_update_checked = 0;
            }

           
            DataTable dt1 = objDALPatientIntro.Load(objDOPatientIntro).Tables[0];
            if (dt1.Rows.Count != 0)
            {
                dataGridView1.DataSource = dt1;
                //dt1.DefaultView.Sort = "VisitDate desc";
                //for hiding PatientOPDId
                dataGridView1.Columns["PatientOPDId"].Visible = false;
                //for hiding PatientId
                dataGridView1.Columns["PatientId"].Visible = false;
                dataGridView1.Columns["consultantId"].Visible = false;
                dataGridView1.Columns["ReferredId"].Visible = false;
                dataGridView1.Columns["AddedOn"].Visible = false;
            }
            else
            {
                MessageBox.Show("Record Is Not Present!!!");
                dataGridView1.DataSource = null;
            }
        }

        public void btnRefresh_Click_1(object sender, EventArgs e)
        {
            frmOPD_Load(sender,e);
           
        }
       
        private void pnlMiddle_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


            try
            {
                OPDPId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PatientOPDId"].Value);
                frmFillOPD o = new frmFillOPD(OPDPId, flag_update_checked);
                o.Show();
                //                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Scrolling_Count++;
            if (Scrolling_Count == 5)
            {
                Refresh_Scrolling_Text();
            }
            if (xPos < -lblScrollingText.Text.Length * 5)
            {
                xPos = this.Width;
            }
            else
            {
                xPos = xPos - 5;
            }
            this.lblScrollingText.Location = new System.Drawing.Point(xPos, lblScrollingText.Location.Y);


        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnscrolling_Click(object sender, EventArgs e)
        {
            try
            {
                objDOImportant_Notes = new DOSpecalistHospitalSystem.DOImportant_Notes();
                objDALImportant_Notes = new DALSpecalistHospitalSystem.DALImportant_Notes();

                objDOImportant_Notes.Month = Month_Name[DateTime.Now.Month];
                objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
                objDOImportant_Notes.Flag = 6;
                DataTable dt = objDALImportant_Notes.Load(objDOImportant_Notes).Tables[0];

                if (dt.Rows.Count > 0)
                {
                    objDOImportant_Notes.ID = Convert.ToInt32(dt.Rows[0]["ID"]);
                    objDOImportant_Notes.Flag = 2;
                }
                else
                {
                    objDOImportant_Notes.ID = objDALImportant_Notes.GetMaxCount();
                    objDOImportant_Notes.Flag = 1;
                }


                objDOImportant_Notes.Month = Month_Name[DateTime.Now.Month];
                objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
                objDOImportant_Notes.Message = txtScrollingText.Text;
                objDOImportant_Notes.Remark1 = "";
                objDOImportant_Notes.Remark2 = "";
                objDALImportant_Notes.Load(objDOImportant_Notes);


                lblScrollingText.Text = txtScrollingText.Text;

                linkLabelEdit.Visible = true;
                txtScrollingText.Visible = false;
                btnscrolling.Visible = false;
                btnCancelScrollingText.Visible = false;
                this.lblScrollingText.Location = new System.Drawing.Point(this.Width, lblScrollingText.Location.Y);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void linkLabelForScrollingText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
        private void Refresh_Scrolling_Text()
        {
            objDOImportant_Notes = new DOSpecalistHospitalSystem.DOImportant_Notes();
            objDALImportant_Notes = new DALSpecalistHospitalSystem.DALImportant_Notes();

            objDOImportant_Notes.Month = Month_Name[DateTime.Now.Month];
            objDOImportant_Notes.Year = DateTime.Now.Year.ToString();
            objDOImportant_Notes.Flag = 6;
            DataTable dt = objDALImportant_Notes.Load(objDOImportant_Notes).Tables[0];
            if (dt.Rows.Count > 0)
            {
                lblScrollingText.Text = dt.Rows[0]["Message"].ToString();
                txtScrollingText.Text = lblScrollingText.Text;
            }
            TimerForScrollingText.Start();
            xPos = this.Width;
            yPos = this.Height - 150;
        }

        private void TimerForScrollingText_Tick(object sender, EventArgs e)
        {
                        

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblTime.Text = System.DateTime.Now.ToString();  
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            btnRefresh_Click_1(sender, e);
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            if (WindowState == FormWindowState.Maximized)
            {
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

            }
        }

      
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SpecalistHospitalSystem.IPD
{
    public partial class frmIPDScreen : Form
    {

        public int selectedby;
        public int flag_update_checked;
        private string[] Month_Name;
        private int intPosition;
        private int Scrolling_Count;
        private int xPos;
        private int yPos;
        private int cc;
        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;
        DOSpecalistHospitalSystem.DOImportant_Notes objDOImportant_Notes;
        DALSpecalistHospitalSystem.DALImportant_Notes objDALImportant_Notes;
        public DataTable dt;

        public frmIPDScreen()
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
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 5;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            dt.DefaultView.Sort = "AdmissionDate desc";
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;
        }

        private void frmIPDScreen_Load(object sender, EventArgs e)
        {
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.Flag = 26;
            dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            dt.DefaultView.Sort = "AdmissionDate desc";
            dataGridView1.DataSource = dt;
            LoadSerial();
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientIPDNumber"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;
            dataGridView1.Columns["IsCheck"].Visible = false;
            dataGridView1.Columns["TotalAmount"].Visible = false;
            dataGridView1.Columns["RefDocName"].Visible = false;
            dataGridView1.Columns["Paid"].Visible = false;
            //dataGridView1.Columns[""].Visible = false;
        }

        private void LoadSerial()
        {
            int i = 1;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            { row.Cells["SrNo"].Value = i; i++; }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblTime.Text = System.DateTime.Now.ToString();  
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
            timer1.Start();
           // TimerForScrollingText.Start();
            xPos = this.Width;
            yPos = this.Height - 150;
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

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            if (WindowState == FormWindowState.Maximized)
            {
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
              
            }
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            frmIPDScreen_Load(sender, e);
        }
        private void timer3_Tick(object sender, EventArgs e)
        {
            btn_refresh_Click(sender, e);
        }

       
    }
}

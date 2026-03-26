using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.Diagnostics;

namespace SpecalistHospitalSystem
{
    public partial class frmOLDOPDReports : Form
    {
       
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOAttach_OPD_Files objDOAttach_OPD_Files;
        DALSpecalistHospitalSystem.DALAttach_OPD_Files objDALAttach_OPD_Files;

        public int Public_OPDID;
        //default
        public frmOLDOPDReports()
        {
            InitializeComponent();

       
        }
        private void DeclareAllObjects()
        {
            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

            objDOAttach_OPD_Files = new DOSpecalistHospitalSystem.DOAttach_OPD_Files();
            objDALAttach_OPD_Files = new DALSpecalistHospitalSystem.DALAttach_OPD_Files();
        
        }
        public frmOLDOPDReports(int OPDID)
        {
            InitializeComponent();
            DeclareAllObjects();

            Public_OPDID = OPDID;
        
            objDOOPDBillingInfo.OPDId = Public_OPDID.ToString();
            objDOOPDBillingInfo.Flag = 9;
            DataTable dt = objDALOPDBillingInfo.Load(objDOOPDBillingInfo).Tables[0];
            dataGridView1.DataSource = dt;
            //hide
            dataGridView1.Columns["PatientOPDId"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;
            dataGridView1.Columns["OPDAmount"].Visible = false;
            dataGridView1.Columns["OPDBalance"].Visible = false;
            dataGridView1.Columns["LABAmount"].Visible = false;
            dataGridView1.Columns["LABBalance"].Visible = false;

            objDOAttach_OPD_Files.OPDID = Public_OPDID;
            objDOAttach_OPD_Files.Flag = 6;
            DataTable dtDetails = objDALAttach_OPD_Files.Load(objDOAttach_OPD_Files).Tables[0];
            if (dtDetails.Rows.Count > 0)
            {
                txtDesc1.Text = dtDetails.Rows[0]["Desc1"].ToString();
                txtDesc2.Text = dtDetails.Rows[0]["Desc2"].ToString();
                txtDesc3.Text = dtDetails.Rows[0]["Desc3"].ToString();
                txtDesc4.Text = dtDetails.Rows[0]["Desc4"].ToString();
                txtDesc5.Text = dtDetails.Rows[0]["Desc5"].ToString();
                txtRemark1.Text = dtDetails.Rows[0]["Remark1"].ToString();
                txtRemark2.Text = dtDetails.Rows[0]["Remark2"].ToString();
                txtRemark3.Text = dtDetails.Rows[0]["Remark3"].ToString();
                txtRemark4.Text = dtDetails.Rows[0]["Remark4"].ToString();
                txtRemark5.Text = dtDetails.Rows[0]["Remark5"].ToString();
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
                objDOAttach_OPD_Files.ID = objDALAttach_OPD_Files.GetMaxCount();
                objDOAttach_OPD_Files.OPDID = Public_OPDID;
                objDOAttach_OPD_Files.Desc1 = txtDesc1.Text;
                objDOAttach_OPD_Files.Desc2 = txtDesc2.Text;
                objDOAttach_OPD_Files.Desc3 = txtDesc3.Text;
                objDOAttach_OPD_Files.Desc4 = txtDesc4.Text;
                objDOAttach_OPD_Files.Desc5 = txtDesc5.Text;
                objDOAttach_OPD_Files.Remark1 = txtRemark1.Text;
                objDOAttach_OPD_Files.Remark2 = txtRemark2.Text;
                objDOAttach_OPD_Files.Remark3 = txtRemark3.Text;
                objDOAttach_OPD_Files.Remark4 = txtRemark4.Text;
                objDOAttach_OPD_Files.Remark5 = txtRemark5.Text;

                objDOAttach_OPD_Files.Flag = 1;
                objDALAttach_OPD_Files.Load(objDOAttach_OPD_Files);
                MessageBox.Show("Record Saved Successfully!!!");

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LLUploadReport1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File1");
        }

        private void LLUploadReport2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File2");
        }

        private void Fun_Upload_Files(string File_Name)
        {
            try
            {
                //openFileDialog1.ShowDialog();
                //String Src_File_Path = openFileDialog1.FileName;
                //string ext = Path.GetExtension(Src_File_Path);
                //string Dest_File_Path = ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID + "_" + File_Name + ext;
                
                //if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString()))
                //    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString()); 

                //File.Copy(Src_File_Path, Dest_File_Path, true);

                string File_Path = ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID + "_" + File_Name;

                string S=ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID ;
                
                string[] sArr = Directory.GetFiles(S,File_Name+"*");
                if (sArr.Length == 1)
                {
                    ProcessStartInfo p = new ProcessStartInfo(sArr[0]);
                    p.WindowStyle = ProcessWindowStyle.Maximized;
                    Process.Start(p);
                }
                else
                    MessageBox.Show("File Not Found.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LLUploadReport3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File3");
        }

        private void LLUploadReport4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File4");
        }

        private void LLUploadReport5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File5");
        }
        
     
    }
}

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
    public partial class frmOLDIPDReports : Form
    {
       
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOAttach_IPD_Files objDOAttach_IPD_Files;
        DALSpecalistHospitalSystem.DALAttach_IPD_Files objDALAttach_IPD_Files;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public int Public_IPDID;
        //default
        public frmOLDIPDReports()
        {
            InitializeComponent();

       
        }
        private void DeclareAllObjects()
        {
            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

            objDOAttach_IPD_Files = new DOSpecalistHospitalSystem.DOAttach_IPD_Files();
            objDALAttach_IPD_Files = new DALSpecalistHospitalSystem.DALAttach_IPD_Files();

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
        }
        public frmOLDIPDReports(int IPDID)
        {
            InitializeComponent();
            DeclareAllObjects();

            Public_IPDID = IPDID;

            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.PatientIPDID = IPDID;
            objDOPatientIPD.Flag = 26;
            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
          
            dataGridView1.DataSource = dt;
            dataGridView1.Columns["PatientIPDID"].Visible = false;
            dataGridView1.Columns["PatientId"].Visible = false;

            objDOAttach_IPD_Files.IPDID = Public_IPDID;
            objDOAttach_IPD_Files.Flag = 6;
            DataTable dtDetails = objDALAttach_IPD_Files.Load(objDOAttach_IPD_Files).Tables[0];
            if (dtDetails.Rows.Count > 0)
            {
                txtDesc1.Text = dtDetails.Rows[0]["Desc1"].ToString();
                txtDesc2.Text = dtDetails.Rows[0]["Desc2"].ToString();
                txtDesc3.Text = dtDetails.Rows[0]["Desc3"].ToString();
                txtDesc4.Text = dtDetails.Rows[0]["Desc4"].ToString();
                txtDesc5.Text = dtDetails.Rows[0]["Desc5"].ToString();
                txtDesc6.Text = dtDetails.Rows[0]["Desc6"].ToString();
                txtDesc7.Text = dtDetails.Rows[0]["Desc7"].ToString();
                txtDesc8.Text = dtDetails.Rows[0]["Desc8"].ToString();

                txtRemark1.Text = dtDetails.Rows[0]["Remark1"].ToString();
                txtRemark2.Text = dtDetails.Rows[0]["Remark2"].ToString();
                txtRemark3.Text = dtDetails.Rows[0]["Remark3"].ToString();
                txtRemark4.Text = dtDetails.Rows[0]["Remark4"].ToString();
                txtRemark5.Text = dtDetails.Rows[0]["Remark5"].ToString();
                txtRemark6.Text = dtDetails.Rows[0]["Remark6"].ToString();
                txtRemark7.Text = dtDetails.Rows[0]["Remark7"].ToString();
                txtRemark8.Text = dtDetails.Rows[0]["Remark8"].ToString();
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

                string File_Path = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID + "_" + File_Name;

                string S = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID;

                if (Directory.Exists(S))
                {

                    string[] sArr = Directory.GetFiles(S, File_Name + "*");

                    if (sArr.Length == 1)
                    {
                        ProcessStartInfo p = new ProcessStartInfo(sArr[0]);
                        p.WindowStyle = ProcessWindowStyle.Maximized;
                        Process.Start(p);
                    }
                    else
                        MessageBox.Show("File Not Found.");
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

        private void btnPrintDischargeSummary_Click(object sender, EventArgs e)
        {
            try
            {
                    //string path = @"" + Properties.Settings.Default.OldBillsPath;//COMP-PC\SQLEXPRESS\\D\SSH_OLD_BILLS
                    string path = @"" + System.Configuration.ConfigurationSettings.AppSettings["OldBillsPath"].ToString();

                    frmViewPDF o = new frmViewPDF(@path + @"\OLD_DISCHARGE_SUMMARY\SSH_" + Public_IPDID + ".pdf");
                    o.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LLUploadReport6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File6");
        }

        private void LLUploadReport7_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File7");
        }

        private void LLUploadReport8_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Fun_Upload_Files("File8");
        }

        private void frmOLDIPDReports_Load(object sender, EventArgs e)
        {

        }

     
        
     
    }
}

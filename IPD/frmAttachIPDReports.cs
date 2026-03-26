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

namespace SpecalistHospitalSystem
{
    public partial class frmAttachIPDReports : Form
    {
       
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOAttach_IPD_Files objDOAttach_IPD_Files;
        DALSpecalistHospitalSystem.DALAttach_IPD_Files objDALAttach_IPD_Files;

        DOSpecalistHospitalSystem.DOPatientIPD objDOPatientIPD;
        DALSpecalistHospitalSystem.DALPatientIPD objDALPatientIPD;

        public int Public_IPDID;
        //default
        public frmAttachIPDReports()
        {
            InitializeComponent();

       
        }
        private void DeclareAllObjects()
        {
            objDOOPDBillingInfo = new DOSpecalistHospitalSystem.DOOPDBillingInfo();
            objDALOPDBillingInfo = new DALSpecalistHospitalSystem.DALOPDBillingInfo();

            objDOAttach_IPD_Files = new DOSpecalistHospitalSystem.DOAttach_IPD_Files();
            objDALAttach_IPD_Files = new DALSpecalistHospitalSystem.DALAttach_IPD_Files();
        
        }
        public frmAttachIPDReports(int IPDID)
        {
            InitializeComponent();
            DeclareAllObjects();
            Public_IPDID = IPDID;
           // IPDPId_Public = IPDID;
            objDOPatientIPD = new DOSpecalistHospitalSystem.DOPatientIPD();
            objDALPatientIPD = new DALSpecalistHospitalSystem.DALPatientIPD();
            objDOPatientIPD.PatientIPDID = Public_IPDID;
            objDOPatientIPD.Flag = 8;
            DataTable dt = objDALPatientIPD.Load(objDOPatientIPD).Tables[0];
            dataGridView1.DataSource = dt;
           // dataGridView1.DataSource = dtPatientinfo;
           // Public_IPDID = IPDID;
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
                objDOAttach_IPD_Files.ID = objDALAttach_IPD_Files.GetMaxCount();
                objDOAttach_IPD_Files.IPDID = Public_IPDID;
                objDOAttach_IPD_Files.Desc1 = txtDesc1.Text;
                objDOAttach_IPD_Files.Desc2 = txtDesc2.Text;
                objDOAttach_IPD_Files.Desc3 = txtDesc3.Text;
                objDOAttach_IPD_Files.Desc4 = txtDesc4.Text;
                objDOAttach_IPD_Files.Desc5 = txtDesc5.Text;
                objDOAttach_IPD_Files.Desc6 = txtDesc6.Text;
                objDOAttach_IPD_Files.Desc7 = txtDesc7.Text;
                objDOAttach_IPD_Files.Desc8 = txtDesc8.Text;
                objDOAttach_IPD_Files.Remark1 = txtRemark1.Text;
                objDOAttach_IPD_Files.Remark2 = txtRemark2.Text;
                objDOAttach_IPD_Files.Remark3 = txtRemark3.Text;
                objDOAttach_IPD_Files.Remark4 = txtRemark4.Text;
                objDOAttach_IPD_Files.Remark5 = txtRemark5.Text;
                objDOAttach_IPD_Files.Remark6 = txtRemark6.Text;
                objDOAttach_IPD_Files.Remark7 = txtRemark7.Text;
                objDOAttach_IPD_Files.Remark8 = txtRemark8.Text;

                objDOAttach_IPD_Files.Flag = 1;
                objDALAttach_IPD_Files.Load(objDOAttach_IPD_Files);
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
                openFileDialog1.ShowDialog();
                String Src_File_Path = openFileDialog1.FileName;
                string ext = Path.GetExtension(Src_File_Path);
                string Dest_File_Path = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID + "\\" + File_Name + ext;

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString()))                
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString());

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID))
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID);
                
                //delete old files
                string S = ConfigurationSettings.AppSettings["AttachIPDFilesPath"].ToString() + "\\IPD_" + Public_IPDID;
                string[] sArr = Directory.GetFiles(S, File_Name + "*");
                if (sArr.Length > 0)
                {
                    for (int i = 0; i < sArr.Length; i++)
                        File.Delete(sArr[i]);
                }

                //copy new file

                File.Copy(Src_File_Path, Dest_File_Path, true);
                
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

        private void frmAttachIPDReports_Load(object sender, EventArgs e)
        {

        }
        
     
    }
}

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
    public partial class frmAttachOPDReports : Form
    {
       
        DOSpecalistHospitalSystem.DOOPDBillingInfo objDOOPDBillingInfo;
        DALSpecalistHospitalSystem.DALOPDBillingInfo objDALOPDBillingInfo;

        DOSpecalistHospitalSystem.DOAttach_OPD_Files objDOAttach_OPD_Files;
        DALSpecalistHospitalSystem.DALAttach_OPD_Files objDALAttach_OPD_Files;

        public int Public_OPDID;
        //default
        public frmAttachOPDReports()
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
        public frmAttachOPDReports(int OPDID)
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
                openFileDialog1.ShowDialog();
                String Src_File_Path = openFileDialog1.FileName;
                string ext = Path.GetExtension(Src_File_Path);
                string Dest_File_Path = ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID+"\\"+ File_Name + ext;

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString()))                
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString());

                if (!Directory.Exists(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID))
                    Directory.CreateDirectory(ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID);

                //delete old files
                string S=ConfigurationSettings.AppSettings["AttachOPDFilesPath"].ToString() + "\\OPD_" + Public_OPDID ;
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
        
     
    }
}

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
using System.IO;
using System.Diagnostics;

namespace SpecalistHospitalSystem
{
    public partial class frmPrint_OLD_OPD_Certificate : Form
    {
        
        public int Public_OPDID;
        public int Public_PatientID;
      

        public frmPrint_OLD_OPD_Certificate(int PatientID,int OPDID)
        {
            try
            {
                InitializeComponent();

                Public_PatientID = PatientID;
                Public_OPDID = OPDID;
                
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

     

      
       
        private void btnSickCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("SickCertificate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnPhysicalFitness_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("PhysicalFitness");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnFitnessCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("FitnessCertificate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnFitToTravelCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("FitToTravelCertificate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Fun_Open_Files(string File_Name)
        {
            try
            {
                string File_Path = ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString() + "\\OPD_" + Public_OPDID + "_" + File_Name;

                string S = ConfigurationSettings.AppSettings["OPDCertificateFilesPath"].ToString() + "\\OPD_" + Public_OPDID;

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

        private void btnMLC_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("MLCCertificate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnMedicalCertificate_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("MedicalCertificate");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
    }
}

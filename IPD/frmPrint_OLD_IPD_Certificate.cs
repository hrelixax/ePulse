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
    public partial class frmPrint_OLD_IPD_Certificate : Form
    {
        
        public int Public_IPDID;

      

        public frmPrint_OLD_IPD_Certificate(int IPDID)
        {
            try
            {
                InitializeComponent();
                        
                Public_IPDID = IPDID;
                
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

     

      
       
     
        private void Fun_Open_Files(string File_Name)
        {
            try
            {
                string File_Path = ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString() + "\\IPD_" + Public_IPDID + "_" + File_Name;

                string S = ConfigurationSettings.AppSettings["IPDCertificateFilesPath"].ToString() + "\\IPD_" + Public_IPDID;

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

        private void btnHighRiskConsent_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("HighRiskConsent");
            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }

        private void btnOTConsent_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("OTConsent");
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

        private void btnMLC_Click(object sender, EventArgs e)
        {
            try
            {
                Fun_Open_Files("MLC");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
      
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Management; //Need to manually add to the References
using System.IO;
using System.Security.Cryptography;
using System.Configuration;
namespace SpecalistHospitalSystem
{
    public partial class frmGetUniqueID : Form
    {
        const string hashkey = "password"; //key for HMAC function -- change!
        const int codelength = 6; // lenth of passcode
        static char[] ValidChars = {'2','3','4','5','6','7','8','9',
                   'A','B','C','D','E','F','G','H',
                   'J','K','L','M','N','P','Q',
                   'R','S','T','U','V','W','X','Y','Z'}; // len=32


        public frmGetUniqueID()
        {
            InitializeComponent();
        }

      

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        public string getUniqueID(string drive)
        {
            if (drive == string.Empty)
            {
                //Find first drive
                foreach (DriveInfo compDrive in DriveInfo.GetDrives())
                {
                    if (compDrive.IsReady)
                    {
                        drive = compDrive.RootDirectory.ToString();
                        break;
                    }
                }
            }

            if (drive.EndsWith(":\\"))
            {
                //C:\ -> C
                drive = drive.Substring(0, drive.Length - 2);
            }

            string volumeSerial = getVolumeSerial(drive);
            string cpuID = getCPUID();

            //Mix them up and remove some useless 0's
            return cpuID.Substring(13) + cpuID.Substring(1, 4) + volumeSerial + cpuID.Substring(4, 4);
        }

        private string getVolumeSerial(string drive)
        {
            ManagementObject disk = new ManagementObject(@"win32_logicaldisk.deviceid=""" + drive + @":""");
            disk.Get();

            string volumeSerial = disk["VolumeSerialNumber"].ToString();
            disk.Dispose();

            return volumeSerial;
        }

        private string getCPUID()
        {
            string cpuInfo = "";
            ManagementClass managClass = new ManagementClass("win32_processor");
            ManagementObjectCollection managCollec = managClass.GetInstances();

            foreach (ManagementObject managObj in managCollec)
            {
                if (cpuInfo == "")
                {
                    //Get only the first CPU's ID
                    cpuInfo = managObj.Properties["processorID"].Value.ToString();

                   
                    
                    break;
                }
            }

            return cpuInfo;
        }

        private void btnGenerateUniqueID_Click(object sender, EventArgs e)
        {            
            try
            {
                txtMachineKey.Text = getUniqueID("C");
               // ManagementClass m = new ManagementClass();
               // //MessageBox.Show(m.Properties["processorID"].Value.ToString());
               // //MessageBox.Show(m.Properties[.Value.ToString());
               // foreach (var item in m.Properties)
               // {
               //     MessageBox.Show(item.ToString());
               // }
               // string s;
               // s = System.Net.Dns.GetHostName();
               // MessageBox.Show(s);
               // s = Environment.MachineName.ToString();
               // MessageBox.Show(s);
               // System.Guid blankGuid = new System.Guid();
               // s = blankGuid.ToString();
               // MessageBox.Show(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
       
        }

        private void btnCheckSerialKey_Click(object sender, EventArgs e)
        {
            try
            {
                //Properties.Settings.Default.SerialKey = txtSerialKey.Text;
                //Properties.Settings.Default.Save();

                string Input_SerialKey = txtSerialKey.Text;
                //string Calculated_SerialKey = GetEncryptCode(txtMachineKey.Text);
                string Calculated_SerialKey = GetCodeForEmail(txtMachineKey.Text);

                #region Calculate SerialKey

                if (Input_SerialKey == Calculated_SerialKey)
                {
                    //ConfigurationSettings.AppSettings["SerialKey"] = Calculated_SerialKey;

                    //
                    string configPath = Path.Combine(System.Environment.CurrentDirectory, "SpecalistHospitalSystem.exe");
                    Configuration config = ConfigurationManager.OpenExeConfiguration(configPath);
                    config.AppSettings.Settings["SerialKey"].Value = Calculated_SerialKey;
                    config.Save();
                    //

                    MessageBox.Show("Serial Key Updated.");
                    this.Close();
                    //logic to login
                }
                else
                    MessageBox.Show("Please Enter Valid Serial Key.");

                #endregion

            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.ToString());
            }
        }
        string GetCodeForEmail(string address)
        {
            byte[] hash;
            using (HMACSHA1 sha1 = new HMACSHA1(ASCIIEncoding.ASCII.GetBytes(hashkey)))
                hash = sha1.ComputeHash(UTF8Encoding.UTF8.GetBytes(address));
            int startpos = hash[hash.Length - 1] % (hash.Length - codelength);
            StringBuilder passbuilder = new StringBuilder();
            for (int i = startpos; i < startpos + codelength; i++)
                passbuilder.Append(ValidChars[hash[i] % ValidChars.Length]);
            return passbuilder.ToString();
        }

        public string GenerateMachineKey()
        {
            string cpuInfo = string.Empty;
            ManagementClass mc = new ManagementClass("win32_processor");
            ManagementObjectCollection moc = mc.GetInstances();

            foreach (ManagementObject mo in moc)
            {
                if (cpuInfo == "")
                {
                    //Get only the first CPU's ID
                    cpuInfo = mo.Properties["processorID"].Value.ToString();
                    break;
                }
            }
            return cpuInfo.Substring(13, 3) + cpuInfo.Substring(0, 8) + cpuInfo.Substring(9, 3);

        }

        public string GetEncryptCode(string machinkey)
        {
            byte[] hash;
            using (HMACSHA1 sha1 = new HMACSHA1(ASCIIEncoding.ASCII.GetBytes(hashkey)))
                hash = sha1.ComputeHash(UTF8Encoding.UTF8.GetBytes(machinkey));
            int startpos = hash[hash.Length - 1] % (hash.Length - codelength);
            StringBuilder passbuilder = new StringBuilder();
            for (int i = startpos; i < startpos + codelength; i++)
                passbuilder.Append(ValidChars[hash[i] % ValidChars.Length]);
            return passbuilder.ToString();
        }
      
    }
}

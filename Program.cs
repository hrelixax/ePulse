using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SpecalistHospitalSystem
{
    static class Program
    {
        //public static string MyConnectionString;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            DBCommon.str = Properties.Settings.Default.ConnectionString;

            Application.Run(new frmLogin());
            //Application.Run(new frmSetConnectionString());
          
            //Application.Run(new frmMain());
            
        }
    }
}

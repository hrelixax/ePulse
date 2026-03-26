using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Collections;
namespace SpecalistHospitalSystem
{
    public partial class frmAddedOn : Form
    {
        public DateTime _dtAddedOn=System.DateTime.Now;
        public bool _Flag_Save = true;

        public DateTime dtAddedOn
        {
            get
            {
                return _dtAddedOn;
            }
            //set
            //{
            //    _Lab_Amount = value;
            //}
        }
        public bool Flag_Save
        {
            get
            {
                return _Flag_Save;
            }
            //set
            //{
            //    _Lab_Amount = value;
            //}
        }

        public frmAddedOn()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            _dtAddedOn = monthCalendar1.SelectionStart.Date + dateTimePicker1.Value.TimeOfDay;
            _Flag_Save = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _dtAddedOn = System.DateTime.Now;
            _Flag_Save = false;
            this.Close();
        }

      

     

    }
}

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
    public partial class TestForm1 : Form
    {
        DOSpecalistHospitalSystem.DOMaster_LabTestType objDOMaster_LabTestType;
        DALSpecalistHospitalSystem.DALMaster_LabTestType objDALMaster_LabTestType;

        DOSpecalistHospitalSystem.DOMaster_LabTest objDOMaster_LabTest;
        DALSpecalistHospitalSystem.DALMaster_LabTest objDALMaster_LabTest;

        BindingSource bs1;

        public TestForm1()
        {
            InitializeComponent();
            objDOMaster_LabTestType = new DOSpecalistHospitalSystem.DOMaster_LabTestType();
            objDALMaster_LabTestType = new DALSpecalistHospitalSystem.DALMaster_LabTestType();

            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
        }

        private void TestForm1_Load(object sender, EventArgs e)
        {
            objDOMaster_LabTest = new DOSpecalistHospitalSystem.DOMaster_LabTest();
            objDALMaster_LabTest = new DALSpecalistHospitalSystem.DALMaster_LabTest();
            objDOMaster_LabTest.LabTestName = textBox1.Text;
            objDOMaster_LabTest.Flag = 5;
            DataTable dt = objDALMaster_LabTest.Load(objDOMaster_LabTest).Tables[0];
            bs1 = new BindingSource();
            bs1.DataSource = dt;
           

            ////
            dataGridView1.DataSource = dt;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            bs1.Filter = "LabTestName like'" + textBox1.Text + "*'";
        }
    }
}

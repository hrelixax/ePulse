namespace SpecalistHospitalSystem
{
    partial class frmFillIPD
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFillIPD));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnPrintCertificate = new System.Windows.Forms.Button();
            this.btnPrintReplacementList = new System.Windows.Forms.Button();
            this.btnUpdateAllTests = new System.Windows.Forms.Button();
            this.btnShowAllTests = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnDrugsAndDisposables = new System.Windows.Forms.Button();
            this.lblPaidAdvancedAmount = new System.Windows.Forms.Label();
            this.lblCurrentTotalAmount = new System.Windows.Forms.Label();
            this.btnPatientTransfer = new System.Windows.Forms.Button();
            this.btnECGAndRadiologyTests = new System.Windows.Forms.Button();
            this.btnSurgicalProcedures = new System.Windows.Forms.Button();
            this.btnLabTest = new System.Windows.Forms.Button();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnHospProceduresAndVisits = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAttachIPDReport = new System.Windows.Forms.Button();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.btnAttachIPDReport);
            this.pnlMiddle.Controls.Add(this.btnPrintCertificate);
            this.pnlMiddle.Controls.Add(this.btnPrintReplacementList);
            this.pnlMiddle.Controls.Add(this.btnUpdateAllTests);
            this.pnlMiddle.Controls.Add(this.btnShowAllTests);
            this.pnlMiddle.Controls.Add(this.label2);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.btnDrugsAndDisposables);
            this.pnlMiddle.Controls.Add(this.lblPaidAdvancedAmount);
            this.pnlMiddle.Controls.Add(this.lblCurrentTotalAmount);
            this.pnlMiddle.Controls.Add(this.btnPatientTransfer);
            this.pnlMiddle.Controls.Add(this.btnECGAndRadiologyTests);
            this.pnlMiddle.Controls.Add(this.btnSurgicalProcedures);
            this.pnlMiddle.Controls.Add(this.btnLabTest);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.btnHospProceduresAndVisits);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(993, 553);
            this.pnlMiddle.TabIndex = 0;
            this.pnlMiddle.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMiddle_Paint);
            // 
            // btnPrintCertificate
            // 
            this.btnPrintCertificate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintCertificate.Location = new System.Drawing.Point(376, 401);
            this.btnPrintCertificate.Name = "btnPrintCertificate";
            this.btnPrintCertificate.Size = new System.Drawing.Size(252, 34);
            this.btnPrintCertificate.TabIndex = 160;
            this.btnPrintCertificate.Text = "Print Certificates";
            this.btnPrintCertificate.UseVisualStyleBackColor = true;
            this.btnPrintCertificate.Click += new System.EventHandler(this.btnPrintCertificate_Click);
            // 
            // btnPrintReplacementList
            // 
            this.btnPrintReplacementList.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReplacementList.Location = new System.Drawing.Point(118, 401);
            this.btnPrintReplacementList.Name = "btnPrintReplacementList";
            this.btnPrintReplacementList.Size = new System.Drawing.Size(252, 34);
            this.btnPrintReplacementList.TabIndex = 145;
            this.btnPrintReplacementList.Text = "Print Replacement List";
            this.btnPrintReplacementList.UseVisualStyleBackColor = true;
            this.btnPrintReplacementList.Click += new System.EventHandler(this.btnPrintReplacementList_Click);
            // 
            // btnUpdateAllTests
            // 
            this.btnUpdateAllTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateAllTests.Location = new System.Drawing.Point(118, 352);
            this.btnUpdateAllTests.Name = "btnUpdateAllTests";
            this.btnUpdateAllTests.Size = new System.Drawing.Size(252, 34);
            this.btnUpdateAllTests.TabIndex = 144;
            this.btnUpdateAllTests.Text = "Update/Print All Tests";
            this.btnUpdateAllTests.UseVisualStyleBackColor = true;
            this.btnUpdateAllTests.Click += new System.EventHandler(this.btnUpdateAllTests_Click);
            // 
            // btnShowAllTests
            // 
            this.btnShowAllTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllTests.Location = new System.Drawing.Point(376, 352);
            this.btnShowAllTests.Name = "btnShowAllTests";
            this.btnShowAllTests.Size = new System.Drawing.Size(252, 34);
            this.btnShowAllTests.TabIndex = 143;
            this.btnShowAllTests.Text = "Show All Tests";
            this.btnShowAllTests.UseVisualStyleBackColor = true;
            this.btnShowAllTests.Click += new System.EventHandler(this.btnShowAllTest_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(906, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 19);
            this.label2.TabIndex = 142;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(906, 113);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 19);
            this.label5.TabIndex = 141;
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnDrugsAndDisposables
            // 
            this.btnDrugsAndDisposables.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDrugsAndDisposables.Location = new System.Drawing.Point(635, 300);
            this.btnDrugsAndDisposables.Name = "btnDrugsAndDisposables";
            this.btnDrugsAndDisposables.Size = new System.Drawing.Size(252, 34);
            this.btnDrugsAndDisposables.TabIndex = 138;
            this.btnDrugsAndDisposables.Text = "Hospital Drugs";
            this.btnDrugsAndDisposables.UseVisualStyleBackColor = true;
            this.btnDrugsAndDisposables.Click += new System.EventHandler(this.btnDrugsAndDisposables_Click);
            // 
            // lblPaidAdvancedAmount
            // 
            this.lblPaidAdvancedAmount.AutoSize = true;
            this.lblPaidAdvancedAmount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaidAdvancedAmount.Location = new System.Drawing.Point(733, 128);
            this.lblPaidAdvancedAmount.Name = "lblPaidAdvancedAmount";
            this.lblPaidAdvancedAmount.Size = new System.Drawing.Size(166, 19);
            this.lblPaidAdvancedAmount.TabIndex = 137;
            this.lblPaidAdvancedAmount.Text = "Paid Advanced Amount :";
            // 
            // lblCurrentTotalAmount
            // 
            this.lblCurrentTotalAmount.AutoSize = true;
            this.lblCurrentTotalAmount.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentTotalAmount.Location = new System.Drawing.Point(733, 109);
            this.lblCurrentTotalAmount.Name = "lblCurrentTotalAmount";
            this.lblCurrentTotalAmount.Size = new System.Drawing.Size(167, 19);
            this.lblCurrentTotalAmount.TabIndex = 136;
            this.lblCurrentTotalAmount.Text = "Current Total Amount    :";
            // 
            // btnPatientTransfer
            // 
            this.btnPatientTransfer.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatientTransfer.Location = new System.Drawing.Point(118, 247);
            this.btnPatientTransfer.Name = "btnPatientTransfer";
            this.btnPatientTransfer.Size = new System.Drawing.Size(252, 34);
            this.btnPatientTransfer.TabIndex = 1;
            this.btnPatientTransfer.Text = "Patient Transfer";
            this.btnPatientTransfer.UseVisualStyleBackColor = true;
            this.btnPatientTransfer.Click += new System.EventHandler(this.btnPatientTransfer_Click);
            // 
            // btnECGAndRadiologyTests
            // 
            this.btnECGAndRadiologyTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnECGAndRadiologyTests.Location = new System.Drawing.Point(376, 300);
            this.btnECGAndRadiologyTests.Name = "btnECGAndRadiologyTests";
            this.btnECGAndRadiologyTests.Size = new System.Drawing.Size(252, 34);
            this.btnECGAndRadiologyTests.TabIndex = 5;
            this.btnECGAndRadiologyTests.Text = "ECG And Radiology Tests";
            this.btnECGAndRadiologyTests.UseVisualStyleBackColor = true;
            this.btnECGAndRadiologyTests.Click += new System.EventHandler(this.btnECGAndRadiologyTests_Click);
            // 
            // btnSurgicalProcedures
            // 
            this.btnSurgicalProcedures.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSurgicalProcedures.Location = new System.Drawing.Point(118, 300);
            this.btnSurgicalProcedures.Name = "btnSurgicalProcedures";
            this.btnSurgicalProcedures.Size = new System.Drawing.Size(252, 34);
            this.btnSurgicalProcedures.TabIndex = 4;
            this.btnSurgicalProcedures.Text = "Surgical Procedures";
            this.btnSurgicalProcedures.UseVisualStyleBackColor = true;
            this.btnSurgicalProcedures.Click += new System.EventHandler(this.btnSurgicalProcedures_Click);
            // 
            // btnLabTest
            // 
            this.btnLabTest.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLabTest.Location = new System.Drawing.Point(376, 247);
            this.btnLabTest.Name = "btnLabTest";
            this.btnLabTest.Size = new System.Drawing.Size(252, 34);
            this.btnLabTest.TabIndex = 2;
            this.btnLabTest.Text = "Lab Test";
            this.btnLabTest.UseVisualStyleBackColor = true;
            this.btnLabTest.Click += new System.EventHandler(this.btnLabTest_Click);
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(13, 125);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(163, 23);
            this.lblPatientInformation.TabIndex = 132;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(17, 149);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(964, 79);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnHospProceduresAndVisits
            // 
            this.btnHospProceduresAndVisits.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHospProceduresAndVisits.Location = new System.Drawing.Point(634, 247);
            this.btnHospProceduresAndVisits.Name = "btnHospProceduresAndVisits";
            this.btnHospProceduresAndVisits.Size = new System.Drawing.Size(252, 34);
            this.btnHospProceduresAndVisits.TabIndex = 3;
            this.btnHospProceduresAndVisits.Text = "Hosp Procedures And Visits";
            this.btnHospProceduresAndVisits.UseVisualStyleBackColor = true;
            this.btnHospProceduresAndVisits.Click += new System.EventHandler(this.btnHospProcedures_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(634, 401);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(252, 34);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(13, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(983, 2);
            this.label1.TabIndex = 13;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 583);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(993, 20);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.label4);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(993, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 27);
            this.label4.TabIndex = 13;
            this.label4.Text = "Fill IPD";
            // 
            // btnAttachIPDReport
            // 
            this.btnAttachIPDReport.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAttachIPDReport.Location = new System.Drawing.Point(635, 352);
            this.btnAttachIPDReport.Name = "btnAttachIPDReport";
            this.btnAttachIPDReport.Size = new System.Drawing.Size(252, 34);
            this.btnAttachIPDReport.TabIndex = 161;
            this.btnAttachIPDReport.Text = "Attach IPD Report";
            this.btnAttachIPDReport.UseVisualStyleBackColor = true;
            this.btnAttachIPDReport.Click += new System.EventHandler(this.btnAttachIPDReport_Click);
            // 
            // frmFillIPD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(993, 603);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmFillIPD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmFillIPD_Load_1);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnLabTest;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnHospProceduresAndVisits;
        private System.Windows.Forms.Button btnECGAndRadiologyTests;
        private System.Windows.Forms.Button btnSurgicalProcedures;
        private System.Windows.Forms.Button btnPatientTransfer;
        private System.Windows.Forms.Label lblPaidAdvancedAmount;
        private System.Windows.Forms.Label lblCurrentTotalAmount;
        private System.Windows.Forms.Button btnDrugsAndDisposables;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnShowAllTests;
        private System.Windows.Forms.Button btnUpdateAllTests;
        private System.Windows.Forms.Button btnPrintReplacementList;
        private System.Windows.Forms.Button btnPrintCertificate;
        private System.Windows.Forms.Button btnAttachIPDReport;
    }
}
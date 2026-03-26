namespace SpecalistHospitalSystem
{
    partial class frmOPDBillingInfo_Print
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOPDBillingInfo_Print));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnPrintPrescription = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtOPDBalance = new System.Windows.Forms.TextBox();
            this.txtOPDPaid = new System.Windows.Forms.TextBox();
            this.txtOPDTotalAmount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbAuthority = new System.Windows.Forms.ComboBox();
            this.lblAuthority = new System.Windows.Forms.Label();
            this.btnPrintLabBill = new System.Windows.Forms.Button();
            this.btnPrintOPDBill = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLabBalance = new System.Windows.Forms.TextBox();
            this.txtLabPaid = new System.Windows.Forms.TextBox();
            this.txtLabTotalAmount = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.btnPrintPrescription);
            this.pnlMiddle.Controls.Add(this.label14);
            this.pnlMiddle.Controls.Add(this.dtpDate);
            this.pnlMiddle.Controls.Add(this.label13);
            this.pnlMiddle.Controls.Add(this.txtRemark);
            this.pnlMiddle.Controls.Add(this.label12);
            this.pnlMiddle.Controls.Add(this.label11);
            this.pnlMiddle.Controls.Add(this.cmbPaymentMode);
            this.pnlMiddle.Controls.Add(this.groupBox1);
            this.pnlMiddle.Controls.Add(this.label10);
            this.pnlMiddle.Controls.Add(this.cmbAuthority);
            this.pnlMiddle.Controls.Add(this.lblAuthority);
            this.pnlMiddle.Controls.Add(this.btnPrintLabBill);
            this.pnlMiddle.Controls.Add(this.btnPrintOPDBill);
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(992, 515);
            this.pnlMiddle.TabIndex = 0;
            // 
            // btnPrintPrescription
            // 
            this.btnPrintPrescription.Enabled = false;
            this.btnPrintPrescription.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintPrescription.Location = new System.Drawing.Point(353, 481);
            this.btnPrintPrescription.Name = "btnPrintPrescription";
            this.btnPrintPrescription.Size = new System.Drawing.Size(290, 34);
            this.btnPrintPrescription.TabIndex = 215;
            this.btnPrintPrescription.Text = "Print Prescription";
            this.btnPrintPrescription.UseVisualStyleBackColor = true;
            this.btnPrintPrescription.Click += new System.EventHandler(this.btnPrintPrescription_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(676, 122);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(46, 23);
            this.label14.TabIndex = 214;
            this.label14.Text = "Date";
            this.label14.Visible = false;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(728, 122);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(172, 23);
            this.dtpDate.TabIndex = 213;
            this.dtpDate.Value = new System.DateTime(2012, 7, 31, 0, 0, 0, 0);
            this.dtpDate.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(438, 397);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(127, 23);
            this.label13.TabIndex = 212;
            this.label13.Text = "Payment Mode";
            // 
            // txtRemark
            // 
            this.txtRemark.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemark.Location = new System.Drawing.Point(760, 397);
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.Size = new System.Drawing.Size(146, 26);
            this.txtRemark.TabIndex = 211;
            this.txtRemark.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(685, 396);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 23);
            this.label12.TabIndex = 210;
            this.label12.Text = "Remark";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(9, 78);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(356, 15);
            this.label11.TabIndex = 139;
            this.label11.Text = "* Enter Both Amount At The Same Time Then Press \"Save\" Button ";
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "Cash",
            "Card",
            "Cheque"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(571, 397);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(107, 26);
            this.cmbPaymentMode.TabIndex = 209;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Silver;
            this.groupBox1.Controls.Add(this.txtOPDBalance);
            this.groupBox1.Controls.Add(this.txtOPDPaid);
            this.groupBox1.Controls.Add(this.txtOPDTotalAmount);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(291, 232);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(431, 156);
            this.groupBox1.TabIndex = 138;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "OPD BILLING";
            // 
            // txtOPDBalance
            // 
            this.txtOPDBalance.BackColor = System.Drawing.SystemColors.Control;
            this.txtOPDBalance.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOPDBalance.ForeColor = System.Drawing.Color.Black;
            this.txtOPDBalance.Location = new System.Drawing.Point(180, 123);
            this.txtOPDBalance.Name = "txtOPDBalance";
            this.txtOPDBalance.ReadOnly = true;
            this.txtOPDBalance.Size = new System.Drawing.Size(142, 23);
            this.txtOPDBalance.TabIndex = 144;
            this.txtOPDBalance.Text = "0";
            // 
            // txtOPDPaid
            // 
            this.txtOPDPaid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOPDPaid.Location = new System.Drawing.Point(180, 76);
            this.txtOPDPaid.Name = "txtOPDPaid";
            this.txtOPDPaid.Size = new System.Drawing.Size(142, 23);
            this.txtOPDPaid.TabIndex = 135;
            this.txtOPDPaid.Text = "0";
            // 
            // txtOPDTotalAmount
            // 
            this.txtOPDTotalAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOPDTotalAmount.Location = new System.Drawing.Point(180, 30);
            this.txtOPDTotalAmount.Name = "txtOPDTotalAmount";
            this.txtOPDTotalAmount.ReadOnly = true;
            this.txtOPDTotalAmount.Size = new System.Drawing.Size(142, 23);
            this.txtOPDTotalAmount.TabIndex = 143;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(105, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 23);
            this.label6.TabIndex = 139;
            this.label6.Text = "Balance";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(131, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 23);
            this.label5.TabIndex = 138;
            this.label5.Text = "Paid";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 23);
            this.label2.TabIndex = 137;
            this.label2.Text = "OPD Total Amount";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label10.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label10.Location = new System.Drawing.Point(145, 437);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(707, 1);
            this.label10.TabIndex = 136;
            // 
            // cmbAuthority
            // 
            this.cmbAuthority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthority.FormattingEnabled = true;
            this.cmbAuthority.Location = new System.Drawing.Point(182, 397);
            this.cmbAuthority.Name = "cmbAuthority";
            this.cmbAuthority.Size = new System.Drawing.Size(229, 31);
            this.cmbAuthority.TabIndex = 2;
            this.cmbAuthority.SelectedIndexChanged += new System.EventHandler(this.cmbAuthority_SelectedIndexChanged);
            // 
            // lblAuthority
            // 
            this.lblAuthority.AutoSize = true;
            this.lblAuthority.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuthority.Location = new System.Drawing.Point(93, 405);
            this.lblAuthority.Name = "lblAuthority";
            this.lblAuthority.Size = new System.Drawing.Size(83, 23);
            this.lblAuthority.TabIndex = 135;
            this.lblAuthority.Text = "Authority";
            // 
            // btnPrintLabBill
            // 
            this.btnPrintLabBill.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintLabBill.Location = new System.Drawing.Point(649, 444);
            this.btnPrintLabBill.Name = "btnPrintLabBill";
            this.btnPrintLabBill.Size = new System.Drawing.Size(142, 34);
            this.btnPrintLabBill.TabIndex = 6;
            this.btnPrintLabBill.Text = "Print Lab Bill";
            this.btnPrintLabBill.UseVisualStyleBackColor = true;
            this.btnPrintLabBill.Visible = false;
            this.btnPrintLabBill.Click += new System.EventHandler(this.btnPrintLabBill_Click);
            // 
            // btnPrintOPDBill
            // 
            this.btnPrintOPDBill.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintOPDBill.Location = new System.Drawing.Point(205, 444);
            this.btnPrintOPDBill.Name = "btnPrintOPDBill";
            this.btnPrintOPDBill.Size = new System.Drawing.Size(142, 34);
            this.btnPrintOPDBill.TabIndex = 3;
            this.btnPrintOPDBill.Text = "Print OPD Bill";
            this.btnPrintOPDBill.UseVisualStyleBackColor = true;
            this.btnPrintOPDBill.Visible = false;
            this.btnPrintOPDBill.Click += new System.EventHandler(this.btnPrintOPDBill_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(353, 444);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(142, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(85, 125);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(163, 23);
            this.lblPatientInformation.TabIndex = 121;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(501, 444);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(142, 34);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(89, 151);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(817, 75);
            this.dataGridView1.TabIndex = 15;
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
            // txtLabBalance
            // 
            this.txtLabBalance.BackColor = System.Drawing.SystemColors.Control;
            this.txtLabBalance.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLabBalance.ForeColor = System.Drawing.Color.Black;
            this.txtLabBalance.Location = new System.Drawing.Point(213, 3);
            this.txtLabBalance.Name = "txtLabBalance";
            this.txtLabBalance.ReadOnly = true;
            this.txtLabBalance.Size = new System.Drawing.Size(142, 23);
            this.txtLabBalance.TabIndex = 146;
            this.txtLabBalance.Text = "0";
            this.txtLabBalance.Visible = false;
            // 
            // txtLabPaid
            // 
            this.txtLabPaid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLabPaid.Location = new System.Drawing.Point(510, 3);
            this.txtLabPaid.Name = "txtLabPaid";
            this.txtLabPaid.Size = new System.Drawing.Size(142, 23);
            this.txtLabPaid.TabIndex = 136;
            this.txtLabPaid.Text = "0";
            this.txtLabPaid.Visible = false;
            // 
            // txtLabTotalAmount
            // 
            this.txtLabTotalAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLabTotalAmount.Location = new System.Drawing.Point(834, 3);
            this.txtLabTotalAmount.Name = "txtLabTotalAmount";
            this.txtLabTotalAmount.ReadOnly = true;
            this.txtLabTotalAmount.Size = new System.Drawing.Size(142, 23);
            this.txtLabTotalAmount.TabIndex = 145;
            this.txtLabTotalAmount.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(361, 3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 23);
            this.label7.TabIndex = 142;
            this.label7.Text = "Balance";
            this.label7.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(461, 3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 23);
            this.label8.TabIndex = 141;
            this.label8.Text = "Paid";
            this.label8.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(685, 5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(143, 23);
            this.label9.TabIndex = 140;
            this.label9.Text = "Lab Total Amount";
            this.label9.Visible = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 545);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(992, 20);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.txtLabBalance);
            this.pnlTop.Controls.Add(this.label4);
            this.pnlTop.Controls.Add(this.txtLabPaid);
            this.pnlTop.Controls.Add(this.label9);
            this.pnlTop.Controls.Add(this.txtLabTotalAmount);
            this.pnlTop.Controls.Add(this.label7);
            this.pnlTop.Controls.Add(this.label8);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(992, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(7, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(211, 27);
            this.label4.TabIndex = 14;
            this.label4.Text = "Fees Details";
            // 
            // frmOPDBillingInfo_Print
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(992, 565);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmOPDBillingInfo_Print";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmOPDBillingInfo_Load);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.Button btnPrintLabBill;
        private System.Windows.Forms.Button btnPrintOPDBill;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbAuthority;
        private System.Windows.Forms.Label lblAuthority;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtLabBalance;
        private System.Windows.Forms.TextBox txtLabPaid;
        private System.Windows.Forms.TextBox txtLabTotalAmount;
        private System.Windows.Forms.TextBox txtOPDBalance;
        private System.Windows.Forms.TextBox txtOPDPaid;
        private System.Windows.Forms.TextBox txtOPDTotalAmount;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnPrintPrescription;
    }
}
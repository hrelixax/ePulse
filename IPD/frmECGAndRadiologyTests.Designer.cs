namespace SpecalistHospitalSystem
{
    partial class FrmAddAdvice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAddAdvice));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.txtXRay = new System.Windows.Forms.TextBox();
            this.chkboxECG = new System.Windows.Forms.CheckBox();
            this.txtECG = new System.Windows.Forms.TextBox();
            this.chkBoxXRay = new System.Windows.Forms.CheckBox();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.lblAddedOn = new System.Windows.Forms.Label();
            this.btnVerify = new System.Windows.Forms.Button();
            this.DGVTests = new System.Windows.Forms.DataGridView();
            this.Assign = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Charges = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSave = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblAssignTests = new System.Windows.Forms.Label();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVTests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.txtXRay);
            this.pnlMiddle.Controls.Add(this.chkboxECG);
            this.pnlMiddle.Controls.Add(this.txtECG);
            this.pnlMiddle.Controls.Add(this.chkBoxXRay);
            this.pnlMiddle.Controls.Add(this.dtpAddedOn);
            this.pnlMiddle.Controls.Add(this.lblAddedOn);
            this.pnlMiddle.Controls.Add(this.btnVerify);
            this.pnlMiddle.Controls.Add(this.DGVTests);
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.label11);
            this.pnlMiddle.Controls.Add(this.label7);
            this.pnlMiddle.Controls.Add(this.lblTotalCharges);
            this.pnlMiddle.Controls.Add(this.lblTotal);
            this.pnlMiddle.Controls.Add(this.lblAssignTests);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 37);
            this.pnlMiddle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1344, 681);
            this.pnlMiddle.TabIndex = 0;
            // 
            // txtXRay
            // 
            this.txtXRay.Enabled = false;
            this.txtXRay.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXRay.Location = new System.Drawing.Point(679, 421);
            this.txtXRay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtXRay.Name = "txtXRay";
            this.txtXRay.Size = new System.Drawing.Size(48, 30);
            this.txtXRay.TabIndex = 205;
            this.txtXRay.Text = "0";
            this.txtXRay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkboxECG
            // 
            this.chkboxECG.AutoSize = true;
            this.chkboxECG.Location = new System.Drawing.Point(527, 454);
            this.chkboxECG.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkboxECG.Name = "chkboxECG";
            this.chkboxECG.Size = new System.Drawing.Size(139, 33);
            this.chkboxECG.TabIndex = 204;
            this.chkboxECG.Text = "checkBox2";
            this.chkboxECG.UseVisualStyleBackColor = true;
            this.chkboxECG.CheckedChanged += new System.EventHandler(this.chkboxECG_CheckedChanged);
            // 
            // txtECG
            // 
            this.txtECG.Enabled = false;
            this.txtECG.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtECG.Location = new System.Drawing.Point(679, 454);
            this.txtECG.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtECG.Name = "txtECG";
            this.txtECG.Size = new System.Drawing.Size(48, 30);
            this.txtECG.TabIndex = 203;
            this.txtECG.Text = "0";
            this.txtECG.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkBoxXRay
            // 
            this.chkBoxXRay.AutoSize = true;
            this.chkBoxXRay.Location = new System.Drawing.Point(527, 418);
            this.chkBoxXRay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkBoxXRay.Name = "chkBoxXRay";
            this.chkBoxXRay.Size = new System.Drawing.Size(139, 33);
            this.chkBoxXRay.TabIndex = 202;
            this.chkBoxXRay.Text = "checkBox1";
            this.chkBoxXRay.UseVisualStyleBackColor = true;
            this.chkBoxXRay.CheckedChanged += new System.EventHandler(this.chkBoxXRay_CheckedChanged);
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(679, 516);
            this.dtpAddedOn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpAddedOn.Name = "dtpAddedOn";
            this.dtpAddedOn.Size = new System.Drawing.Size(229, 27);
            this.dtpAddedOn.TabIndex = 165;
            this.dtpAddedOn.Value = new System.DateTime(2012, 7, 30, 0, 0, 0, 0);
            this.dtpAddedOn.Visible = false;
            // 
            // lblAddedOn
            // 
            this.lblAddedOn.AutoSize = true;
            this.lblAddedOn.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddedOn.Location = new System.Drawing.Point(559, 516);
            this.lblAddedOn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddedOn.Name = "lblAddedOn";
            this.lblAddedOn.Size = new System.Drawing.Size(112, 29);
            this.lblAddedOn.TabIndex = 166;
            this.lblAddedOn.Text = "Added On";
            this.lblAddedOn.Visible = false;
            // 
            // btnVerify
            // 
            this.btnVerify.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerify.Location = new System.Drawing.Point(444, 551);
            this.btnVerify.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(231, 42);
            this.btnVerify.TabIndex = 2;
            this.btnVerify.Text = "Verify";
            this.btnVerify.UseVisualStyleBackColor = true;
            this.btnVerify.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // DGVTests
            // 
            this.DGVTests.AllowUserToAddRows = false;
            this.DGVTests.AllowUserToDeleteRows = false;
            this.DGVTests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGVTests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVTests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Assign,
            this.ID,
            this.Column1,
            this.Charges});
            this.DGVTests.Location = new System.Drawing.Point(140, 217);
            this.DGVTests.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DGVTests.Name = "DGVTests";
            this.DGVTests.Size = new System.Drawing.Size(1063, 194);
            this.DGVTests.TabIndex = 1;
            // 
            // Assign
            // 
            this.Assign.HeaderText = "Assign";
            this.Assign.Name = "Assign";
            this.Assign.Width = 81;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.Width = 59;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Name";
            this.Column1.HeaderText = "Name";
            this.Column1.Name = "Column1";
            this.Column1.Width = 97;
            // 
            // Charges
            // 
            this.Charges.DataPropertyName = "Charges";
            this.Charges.HeaderText = "Charges";
            this.Charges.Name = "Charges";
            this.Charges.Width = 116;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(679, 551);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(231, 42);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label11.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label11.Location = new System.Drawing.Point(280, 490);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(775, 1);
            this.label11.TabIndex = 154;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(740, 599);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 29);
            this.label7.TabIndex = 141;
            this.label7.Text = "Rs.";
            // 
            // lblTotalCharges
            // 
            this.lblTotalCharges.AutoSize = true;
            this.lblTotalCharges.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCharges.ForeColor = System.Drawing.Color.Red;
            this.lblTotalCharges.Location = new System.Drawing.Point(780, 599);
            this.lblTotalCharges.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCharges.Name = "lblTotalCharges";
            this.lblTotalCharges.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTotalCharges.Size = new System.Drawing.Size(55, 29);
            this.lblTotalCharges.TabIndex = 140;
            this.lblTotalCharges.Text = "0.00";
            this.lblTotalCharges.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(685, 599);
            this.lblTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(62, 29);
            this.lblTotal.TabIndex = 139;
            this.lblTotal.Text = "Total";
            // 
            // lblAssignTests
            // 
            this.lblAssignTests.AutoSize = true;
            this.lblAssignTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignTests.Location = new System.Drawing.Point(135, 185);
            this.lblAssignTests.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAssignTests.Name = "lblAssignTests";
            this.lblAssignTests.Size = new System.Drawing.Size(128, 29);
            this.lblAssignTests.TabIndex = 133;
            this.lblAssignTests.Text = "Assign Tests";
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(135, 34);
            this.lblPatientInformation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(203, 29);
            this.lblPatientInformation.TabIndex = 132;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(140, 64);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1063, 97);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(444, 599);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(231, 42);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(17, 32);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1313, 2);
            this.label1.TabIndex = 13;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 717);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1280, 25);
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
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1280, 37);
            this.pnlTop.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(13, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(319, 33);
            this.label4.TabIndex = 13;
            this.label4.Text = "ECG And Radiology Tests";
            // 
            // frmECGAndRadiologyTests
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1280, 742);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmECGAndRadiologyTests";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmECGAndRadiologyTests_Load_1);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVTests)).EndInit();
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
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblAssignTests;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView DGVTests;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Assign;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Charges;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.Label lblAddedOn;
        private System.Windows.Forms.TextBox txtECG;
        private System.Windows.Forms.CheckBox chkBoxXRay;
        private System.Windows.Forms.TextBox txtXRay;
        private System.Windows.Forms.CheckBox chkboxECG;
    }
}
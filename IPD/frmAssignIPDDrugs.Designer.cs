namespace SpecalistHospitalSystem.IPD
{
    partial class frmAssignIPDDrugs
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.txtDrugName = new System.Windows.Forms.TextBox();
            this.cmbDurgsType = new System.Windows.Forms.ComboBox();
            this.txtDrugNames = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbDrugList = new System.Windows.Forms.ComboBox();
            this.chkBeforeDinner = new System.Windows.Forms.CheckBox();
            this.chkBeforeLunch = new System.Windows.Forms.CheckBox();
            this.chkBeforeBreakfast = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPacket = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDays = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.chkboxNightDose = new System.Windows.Forms.CheckBox();
            this.chkboxAfternoonDose = new System.Windows.Forms.CheckBox();
            this.chkboxMorningDose = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.DGVAssignDrugsDetails = new System.Windows.Forms.DataGridView();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.lblAddedOn = new System.Windows.Forms.Label();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.DGVPatientIntro = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAssignDrugsDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.label4);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1006, 30);
            this.pnlTop.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 27);
            this.label4.TabIndex = 13;
            this.label4.Text = "Assign IPD Drugs";
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.txtDrugName);
            this.pnlMiddle.Controls.Add(this.cmbDurgsType);
            this.pnlMiddle.Controls.Add(this.txtDrugNames);
            this.pnlMiddle.Controls.Add(this.label7);
            this.pnlMiddle.Controls.Add(this.cmbDrugList);
            this.pnlMiddle.Controls.Add(this.chkBeforeDinner);
            this.pnlMiddle.Controls.Add(this.chkBeforeLunch);
            this.pnlMiddle.Controls.Add(this.chkBeforeBreakfast);
            this.pnlMiddle.Controls.Add(this.label6);
            this.pnlMiddle.Controls.Add(this.txtPacket);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.txtDays);
            this.pnlMiddle.Controls.Add(this.label3);
            this.pnlMiddle.Controls.Add(this.txtQuantity);
            this.pnlMiddle.Controls.Add(this.chkboxNightDose);
            this.pnlMiddle.Controls.Add(this.chkboxAfternoonDose);
            this.pnlMiddle.Controls.Add(this.chkboxMorningDose);
            this.pnlMiddle.Controls.Add(this.label2);
            this.pnlMiddle.Controls.Add(this.btnAdd);
            this.pnlMiddle.Controls.Add(this.DGVAssignDrugsDetails);
            this.pnlMiddle.Controls.Add(this.dtpAddedOn);
            this.pnlMiddle.Controls.Add(this.lblAddedOn);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.DGVPatientIntro);
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1006, 576);
            this.pnlMiddle.TabIndex = 2;
            // 
            // txtDrugName
            // 
            this.txtDrugName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDrugName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugName.Location = new System.Drawing.Point(163, 185);
            this.txtDrugName.Multiline = true;
            this.txtDrugName.Name = "txtDrugName";
            this.txtDrugName.Size = new System.Drawing.Size(466, 60);
            this.txtDrugName.TabIndex = 205;
            // 
            // cmbDurgsType
            // 
            this.cmbDurgsType.FormattingEnabled = true;
            this.cmbDurgsType.Location = new System.Drawing.Point(14, 154);
            this.cmbDurgsType.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDurgsType.Name = "cmbDurgsType";
            this.cmbDurgsType.Size = new System.Drawing.Size(134, 27);
            this.cmbDurgsType.TabIndex = 197;
            // 
            // txtDrugNames
            // 
            this.txtDrugNames.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtDrugNames.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtDrugNames.Location = new System.Drawing.Point(163, 153);
            this.txtDrugNames.Name = "txtDrugNames";
            this.txtDrugNames.Size = new System.Drawing.Size(466, 27);
            this.txtDrugNames.TabIndex = 196;
            this.txtDrugNames.TextChanged += new System.EventHandler(this.txtDrugNames_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(13, 221);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 23);
            this.label7.TabIndex = 195;
            this.label7.Text = "Generic Selection";
            // 
            // cmbDrugList
            // 
            this.cmbDrugList.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDrugList.FormattingEnabled = true;
            this.cmbDrugList.Items.AddRange(new object[] {
            "Select",
            "After 5 days",
            "After 10 days",
            "After 1 week",
            "After 15 days",
            "After 1 month"});
            this.cmbDrugList.Location = new System.Drawing.Point(230, 25);
            this.cmbDrugList.Name = "cmbDrugList";
            this.cmbDrugList.Size = new System.Drawing.Size(254, 23);
            this.cmbDrugList.TabIndex = 194;
            this.cmbDrugList.Visible = false;
            this.cmbDrugList.SelectedIndexChanged += new System.EventHandler(this.cmbDrugList_SelectedIndexChanged);
            // 
            // chkBeforeDinner
            // 
            this.chkBeforeDinner.AutoSize = true;
            this.chkBeforeDinner.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeDinner.Location = new System.Drawing.Point(677, 202);
            this.chkBeforeDinner.Name = "chkBeforeDinner";
            this.chkBeforeDinner.Size = new System.Drawing.Size(97, 27);
            this.chkBeforeDinner.TabIndex = 193;
            this.chkBeforeDinner.Text = "संध्याकाळी ";
            this.chkBeforeDinner.UseVisualStyleBackColor = true;
            // 
            // chkBeforeLunch
            // 
            this.chkBeforeLunch.AutoSize = true;
            this.chkBeforeLunch.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeLunch.Location = new System.Drawing.Point(554, 25);
            this.chkBeforeLunch.Name = "chkBeforeLunch";
            this.chkBeforeLunch.Size = new System.Drawing.Size(74, 27);
            this.chkBeforeLunch.TabIndex = 192;
            this.chkBeforeLunch.Text = "सकाळी";
            this.chkBeforeLunch.UseVisualStyleBackColor = true;
            this.chkBeforeLunch.Visible = false;
            // 
            // chkBeforeBreakfast
            // 
            this.chkBeforeBreakfast.AutoSize = true;
            this.chkBeforeBreakfast.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeBreakfast.Location = new System.Drawing.Point(656, 25);
            this.chkBeforeBreakfast.Name = "chkBeforeBreakfast";
            this.chkBeforeBreakfast.Size = new System.Drawing.Size(157, 27);
            this.chkBeforeBreakfast.TabIndex = 191;
            this.chkBeforeBreakfast.Text = "Before Breakfast";
            this.chkBeforeBreakfast.UseVisualStyleBackColor = true;
            this.chkBeforeBreakfast.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(488, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 23);
            this.label6.TabIndex = 190;
            this.label6.Text = "Packet";
            this.label6.Visible = false;
            // 
            // txtPacket
            // 
            this.txtPacket.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPacket.Location = new System.Drawing.Point(554, 252);
            this.txtPacket.Name = "txtPacket";
            this.txtPacket.Size = new System.Drawing.Size(75, 23);
            this.txtPacket.TabIndex = 189;
            this.txtPacket.Text = "0";
            this.txtPacket.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(342, 249);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 23);
            this.label5.TabIndex = 188;
            this.label5.Text = "Days";
            // 
            // txtDays
            // 
            this.txtDays.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDays.Location = new System.Drawing.Point(396, 251);
            this.txtDays.Name = "txtDays";
            this.txtDays.Size = new System.Drawing.Size(75, 23);
            this.txtDays.TabIndex = 187;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(159, 248);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 23);
            this.label3.TabIndex = 186;
            this.label3.Text = "Quantity";
            this.label3.Visible = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(243, 251);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(75, 23);
            this.txtQuantity.TabIndex = 185;
            this.txtQuantity.Text = "0";
            this.txtQuantity.Visible = false;
            // 
            // chkboxNightDose
            // 
            this.chkboxNightDose.AutoSize = true;
            this.chkboxNightDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxNightDose.Location = new System.Drawing.Point(840, 202);
            this.chkboxNightDose.Name = "chkboxNightDose";
            this.chkboxNightDose.Size = new System.Drawing.Size(53, 27);
            this.chkboxNightDose.TabIndex = 184;
            this.chkboxNightDose.Text = "रात्री";
            this.chkboxNightDose.UseVisualStyleBackColor = true;
            // 
            // chkboxAfternoonDose
            // 
            this.chkboxAfternoonDose.AutoSize = true;
            this.chkboxAfternoonDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxAfternoonDose.Location = new System.Drawing.Point(840, 154);
            this.chkboxAfternoonDose.Name = "chkboxAfternoonDose";
            this.chkboxAfternoonDose.Size = new System.Drawing.Size(62, 27);
            this.chkboxAfternoonDose.TabIndex = 183;
            this.chkboxAfternoonDose.Text = "दुपारी";
            this.chkboxAfternoonDose.UseVisualStyleBackColor = true;
            // 
            // chkboxMorningDose
            // 
            this.chkboxMorningDose.AutoSize = true;
            this.chkboxMorningDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxMorningDose.Location = new System.Drawing.Point(677, 154);
            this.chkboxMorningDose.Name = "chkboxMorningDose";
            this.chkboxMorningDose.Size = new System.Drawing.Size(74, 27);
            this.chkboxMorningDose.TabIndex = 182;
            this.chkboxMorningDose.Text = "सकाळी";
            this.chkboxMorningDose.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(142, 23);
            this.label2.TabIndex = 180;
            this.label2.Text = "Enter Drug Name";
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(677, 235);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 34);
            this.btnAdd.TabIndex = 179;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // DGVAssignDrugsDetails
            // 
            this.DGVAssignDrugsDetails.AllowUserToAddRows = false;
            this.DGVAssignDrugsDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGVAssignDrugsDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVAssignDrugsDetails.Location = new System.Drawing.Point(14, 277);
            this.DGVAssignDrugsDetails.Name = "DGVAssignDrugsDetails";
            this.DGVAssignDrugsDetails.Size = new System.Drawing.Size(980, 234);
            this.DGVAssignDrugsDetails.TabIndex = 178;
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(107, 528);
            this.dtpAddedOn.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.dtpAddedOn.Name = "dtpAddedOn";
            this.dtpAddedOn.Size = new System.Drawing.Size(86, 23);
            this.dtpAddedOn.TabIndex = 165;
            this.dtpAddedOn.Value = new System.DateTime(2012, 1, 10, 0, 0, 0, 0);
            this.dtpAddedOn.Visible = false;
            // 
            // lblAddedOn
            // 
            this.lblAddedOn.AutoSize = true;
            this.lblAddedOn.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddedOn.Location = new System.Drawing.Point(13, 525);
            this.lblAddedOn.Name = "lblAddedOn";
            this.lblAddedOn.Size = new System.Drawing.Size(87, 23);
            this.lblAddedOn.TabIndex = 166;
            this.lblAddedOn.Text = "Added On";
            this.lblAddedOn.Visible = false;
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(14, 31);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(163, 23);
            this.lblPatientInformation.TabIndex = 138;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // DGVPatientIntro
            // 
            this.DGVPatientIntro.AllowUserToAddRows = false;
            this.DGVPatientIntro.AllowUserToDeleteRows = false;
            this.DGVPatientIntro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGVPatientIntro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPatientIntro.Location = new System.Drawing.Point(17, 58);
            this.DGVPatientIntro.Name = "DGVPatientIntro";
            this.DGVPatientIntro.ReadOnly = true;
            this.DGVPatientIntro.Size = new System.Drawing.Size(980, 90);
            this.DGVPatientIntro.TabIndex = 137;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(822, 517);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(911, 517);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(13, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(982, 2);
            this.label1.TabIndex = 13;
            // 
            // frmAssignIPDDrugs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 606);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlTop);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmAssignIPDDrugs";
            this.Text = "frmAssignIPDDrugs";
            this.Load += new System.EventHandler(this.frmAssignIPDDrugs_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAssignDrugsDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.TextBox txtDrugName;
        private System.Windows.Forms.ComboBox cmbDurgsType;
        private System.Windows.Forms.TextBox txtDrugNames;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbDrugList;
        private System.Windows.Forms.CheckBox chkBeforeDinner;
        private System.Windows.Forms.CheckBox chkBeforeLunch;
        private System.Windows.Forms.CheckBox chkBeforeBreakfast;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPacket;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDays;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.CheckBox chkboxNightDose;
        private System.Windows.Forms.CheckBox chkboxAfternoonDose;
        private System.Windows.Forms.CheckBox chkboxMorningDose;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView DGVAssignDrugsDetails;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.Label lblAddedOn;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.DataGridView DGVPatientIntro;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label1;
    }
}
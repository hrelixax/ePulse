namespace SpecalistHospitalSystem
{
    partial class frmAssignOPDDrugs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAssignOPDDrugs));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlDrugMaster = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbTestType = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnDurgsExit = new System.Windows.Forms.Button();
            this.btnSaveDrugs = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbDurgsInstruction = new System.Windows.Forms.ComboBox();
            this.cmbDays = new System.Windows.Forms.ComboBox();
            this.cmbQuantity = new System.Windows.Forms.ComboBox();
            this.cmbFollowUpDate = new System.Windows.Forms.ComboBox();
            this.dtpFollowUpDate = new System.Windows.Forms.DateTimePicker();
            this.lblFollowUpDate = new System.Windows.Forms.Label();
            this.txtDrugNames = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDrugTypeName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.DGVAssignDrugsDetails = new System.Windows.Forms.DataGridView();
            this.btnDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.lblAddedOn = new System.Windows.Forms.Label();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.DGVPatientIntro = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbSearch = new System.Windows.Forms.ListBox();
            this.cmbDrugList = new System.Windows.Forms.ComboBox();
            this.chkboxAfternoonDose = new System.Windows.Forms.CheckBox();
            this.chkboxNightDose = new System.Windows.Forms.CheckBox();
            this.chkboxMorningDose = new System.Windows.Forms.CheckBox();
            this.chkTsf2Times = new System.Windows.Forms.CheckBox();
            this.chkBeforeDinner = new System.Windows.Forms.CheckBox();
            this.chkBeforeLunch = new System.Windows.Forms.CheckBox();
            this.chkBeforeBreakfast = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPacket = new System.Windows.Forms.TextBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            this.pnlDrugMaster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAssignDrugsDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlMiddle.Controls.Add(this.btnRefresh);
            this.pnlMiddle.Controls.Add(this.pnlDrugMaster);
            this.pnlMiddle.Controls.Add(this.label8);
            this.pnlMiddle.Controls.Add(this.cmbDurgsInstruction);
            this.pnlMiddle.Controls.Add(this.cmbDays);
            this.pnlMiddle.Controls.Add(this.cmbQuantity);
            this.pnlMiddle.Controls.Add(this.cmbFollowUpDate);
            this.pnlMiddle.Controls.Add(this.dtpFollowUpDate);
            this.pnlMiddle.Controls.Add(this.lblFollowUpDate);
            this.pnlMiddle.Controls.Add(this.txtDrugNames);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.txtDrugTypeName);
            this.pnlMiddle.Controls.Add(this.label3);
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
            this.pnlMiddle.Size = new System.Drawing.Size(1047, 554);
            this.pnlMiddle.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Image = global::SpecalistHospitalSystem.Properties.Resources.Refresh34;
            this.btnRefresh.Location = new System.Drawing.Point(467, 28);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(23, 27);
            this.btnRefresh.TabIndex = 203;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlDrugMaster
            // 
            this.pnlDrugMaster.AutoSize = true;
            this.pnlDrugMaster.BackColor = System.Drawing.Color.PaleTurquoise;
            this.pnlDrugMaster.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDrugMaster.Controls.Add(this.label11);
            this.pnlDrugMaster.Controls.Add(this.cmbTestType);
            this.pnlDrugMaster.Controls.Add(this.label10);
            this.pnlDrugMaster.Controls.Add(this.txtName);
            this.pnlDrugMaster.Controls.Add(this.lblName);
            this.pnlDrugMaster.Controls.Add(this.btnDurgsExit);
            this.pnlDrugMaster.Controls.Add(this.btnSaveDrugs);
            this.pnlDrugMaster.Location = new System.Drawing.Point(362, 173);
            this.pnlDrugMaster.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDrugMaster.Name = "pnlDrugMaster";
            this.pnlDrugMaster.Size = new System.Drawing.Size(356, 155);
            this.pnlDrugMaster.TabIndex = 206;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(48, 75);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 23);
            this.label11.TabIndex = 177;
            this.label11.Text = "Drugs Type";
            // 
            // cmbTestType
            // 
            this.cmbTestType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTestType.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTestType.FormattingEnabled = true;
            this.cmbTestType.Location = new System.Drawing.Point(145, 76);
            this.cmbTestType.Name = "cmbTestType";
            this.cmbTestType.Size = new System.Drawing.Size(154, 26);
            this.cmbTestType.TabIndex = 130;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(141, 1);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 23);
            this.label10.TabIndex = 133;
            this.label10.Text = "ADD Drugs";
            // 
            // txtName
            // 
            this.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(145, 45);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(154, 23);
            this.txtName.TabIndex = 129;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(48, 43);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(97, 23);
            this.lblName.TabIndex = 130;
            this.lblName.Text = "Drug Name";
            // 
            // btnDurgsExit
            // 
            this.btnDurgsExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDurgsExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurgsExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDurgsExit.ForeColor = System.Drawing.Color.Red;
            this.btnDurgsExit.Location = new System.Drawing.Point(190, 114);
            this.btnDurgsExit.Name = "btnDurgsExit";
            this.btnDurgsExit.Size = new System.Drawing.Size(83, 34);
            this.btnDurgsExit.TabIndex = 132;
            this.btnDurgsExit.Text = "Exit";
            this.btnDurgsExit.UseVisualStyleBackColor = true;
            this.btnDurgsExit.Click += new System.EventHandler(this.btnDurgsExit_Click);
            // 
            // btnSaveDrugs
            // 
            this.btnSaveDrugs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDrugs.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDrugs.Location = new System.Drawing.Point(101, 114);
            this.btnSaveDrugs.Name = "btnSaveDrugs";
            this.btnSaveDrugs.Size = new System.Drawing.Size(83, 34);
            this.btnSaveDrugs.TabIndex = 131;
            this.btnSaveDrugs.Text = "Save";
            this.btnSaveDrugs.UseVisualStyleBackColor = true;
            this.btnSaveDrugs.Click += new System.EventHandler(this.btnSaveDrugs_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(54, 201);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 23);
            this.label8.TabIndex = 204;
            this.label8.Text = "Instruction";
            // 
            // cmbDurgsInstruction
            // 
            this.cmbDurgsInstruction.Font = new System.Drawing.Font("Calibri", 13.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDurgsInstruction.FormattingEnabled = true;
            this.cmbDurgsInstruction.Items.AddRange(new object[] {
            "Select",
            "After 5 days",
            "After 10 days",
            "After 1 week",
            "After 15 days",
            "After 1 month"});
            this.cmbDurgsInstruction.Location = new System.Drawing.Point(150, 199);
            this.cmbDurgsInstruction.Name = "cmbDurgsInstruction";
            this.cmbDurgsInstruction.Size = new System.Drawing.Size(568, 30);
            this.cmbDurgsInstruction.TabIndex = 5;
            // 
            // cmbDays
            // 
            this.cmbDays.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDays.FormattingEnabled = true;
            this.cmbDays.Items.AddRange(new object[] {
            "",
            "3",
            "5",
            "7",
            "10",
            "14",
            "15",
            "30"});
            this.cmbDays.Location = new System.Drawing.Point(651, 159);
            this.cmbDays.Name = "cmbDays";
            this.cmbDays.Size = new System.Drawing.Size(74, 23);
            this.cmbDays.TabIndex = 3;
            // 
            // cmbQuantity
            // 
            this.cmbQuantity.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbQuantity.FormattingEnabled = true;
            this.cmbQuantity.Items.AddRange(new object[] {
            "",
            "1",
            "5",
            "6",
            "7",
            "10",
            "15",
            "30",
            "40"});
            this.cmbQuantity.Location = new System.Drawing.Point(826, 159);
            this.cmbQuantity.Name = "cmbQuantity";
            this.cmbQuantity.Size = new System.Drawing.Size(74, 23);
            this.cmbQuantity.TabIndex = 4;
            // 
            // cmbFollowUpDate
            // 
            this.cmbFollowUpDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFollowUpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFollowUpDate.FormattingEnabled = true;
            this.cmbFollowUpDate.Items.AddRange(new object[] {
            "Select",
            "After 5 days",
            "After 10 days",
            "After 1 week",
            "After 15 days",
            "After 1 month"});
            this.cmbFollowUpDate.Location = new System.Drawing.Point(631, 518);
            this.cmbFollowUpDate.Name = "cmbFollowUpDate";
            this.cmbFollowUpDate.Size = new System.Drawing.Size(156, 23);
            this.cmbFollowUpDate.TabIndex = 7;
            this.cmbFollowUpDate.SelectedIndexChanged += new System.EventHandler(this.cmbFollowUpDate_SelectedIndexChanged);
            // 
            // dtpFollowUpDate
            // 
            this.dtpFollowUpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpFollowUpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFollowUpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFollowUpDate.Location = new System.Drawing.Point(461, 518);
            this.dtpFollowUpDate.Name = "dtpFollowUpDate";
            this.dtpFollowUpDate.Size = new System.Drawing.Size(156, 23);
            this.dtpFollowUpDate.TabIndex = 199;
            this.dtpFollowUpDate.Value = new System.DateTime(2021, 12, 31, 0, 0, 0, 0);
            // 
            // lblFollowUpDate
            // 
            this.lblFollowUpDate.AutoSize = true;
            this.lblFollowUpDate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFollowUpDate.Location = new System.Drawing.Point(322, 515);
            this.lblFollowUpDate.Name = "lblFollowUpDate";
            this.lblFollowUpDate.Size = new System.Drawing.Size(127, 23);
            this.lblFollowUpDate.TabIndex = 200;
            this.lblFollowUpDate.Text = "Follow Up Date";
            // 
            // txtDrugNames
            // 
            this.txtDrugNames.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtDrugNames.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtDrugNames.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDrugNames.Location = new System.Drawing.Point(150, 159);
            this.txtDrugNames.Name = "txtDrugNames";
            this.txtDrugNames.Size = new System.Drawing.Size(342, 27);
            this.txtDrugNames.TabIndex = 1;
            this.txtDrugNames.Click += new System.EventHandler(this.txtDrugNames_Click);
            this.txtDrugNames.TabIndexChanged += new System.EventHandler(this.txtDrugNames_TabIndexChanged);
            this.txtDrugNames.TextChanged += new System.EventHandler(this.txtDrugNames_TextChanged);
            this.txtDrugNames.Leave += new System.EventHandler(this.txtDrugNames_Leave);
            this.txtDrugNames.MouseLeave += new System.EventHandler(this.txtDrugNames_MouseLeave);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(600, 158);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 23);
            this.label5.TabIndex = 188;
            this.label5.Text = "Days";
            // 
            // txtDrugTypeName
            // 
            this.txtDrugTypeName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDrugTypeName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrugTypeName.Location = new System.Drawing.Point(490, 159);
            this.txtDrugTypeName.Multiline = true;
            this.txtDrugTypeName.Name = "txtDrugTypeName";
            this.txtDrugTypeName.Size = new System.Drawing.Size(104, 27);
            this.txtDrugTypeName.TabIndex = 2;
            this.txtDrugTypeName.Click += new System.EventHandler(this.txtDrugTypeName_Click);
            this.txtDrugTypeName.TextChanged += new System.EventHandler(this.txtDrugTypeName_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(739, 158);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 23);
            this.label3.TabIndex = 186;
            this.label3.Text = "Quantity";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(46, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 23);
            this.label2.TabIndex = 180;
            this.label2.Text = " Drug Name";
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(723, 197);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 34);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // DGVAssignDrugsDetails
            // 
            this.DGVAssignDrugsDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.DGVAssignDrugsDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DGVAssignDrugsDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGVAssignDrugsDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DGVAssignDrugsDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVAssignDrugsDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnDelete});
            this.DGVAssignDrugsDetails.Location = new System.Drawing.Point(124, 237);
            this.DGVAssignDrugsDetails.Name = "DGVAssignDrugsDetails";
            this.DGVAssignDrugsDetails.Size = new System.Drawing.Size(804, 271);
            this.DGVAssignDrugsDetails.TabIndex = 178;
            this.DGVAssignDrugsDetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVAssignDrugsDetails_CellContentClick);
            // 
            // btnDelete
            // 
            this.btnDelete.HeaderText = "Delete";
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseColumnTextForButtonValue = true;
            this.btnDelete.Width = 58;
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(96, 523);
            this.dtpAddedOn.MaxDate = new System.DateTime(2190, 12, 31, 0, 0, 0, 0);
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
            this.lblAddedOn.Location = new System.Drawing.Point(3, 523);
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
            this.lblPatientInformation.Location = new System.Drawing.Point(13, 32);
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
            this.DGVPatientIntro.Location = new System.Drawing.Point(14, 58);
            this.DGVPatientIntro.Name = "DGVPatientIntro";
            this.DGVPatientIntro.ReadOnly = true;
            this.DGVPatientIntro.Size = new System.Drawing.Size(1014, 90);
            this.DGVPatientIntro.TabIndex = 137;
            this.DGVPatientIntro.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPatientIntro_CellContentClick);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(798, 512);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(886, 512);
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
            this.label1.Location = new System.Drawing.Point(21, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(982, 2);
            this.label1.TabIndex = 13;
            // 
            // lbSearch
            // 
            this.lbSearch.Enabled = false;
            this.lbSearch.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSearch.FormattingEnabled = true;
            this.lbSearch.Location = new System.Drawing.Point(605, 3);
            this.lbSearch.Name = "lbSearch";
            this.lbSearch.ScrollAlwaysVisible = true;
            this.lbSearch.Size = new System.Drawing.Size(342, 30);
            this.lbSearch.TabIndex = 205;
            this.lbSearch.Visible = false;
            this.lbSearch.SelectedIndexChanged += new System.EventHandler(this.lbSearch_SelectedIndexChanged);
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
            this.cmbDrugList.Location = new System.Drawing.Point(626, 3);
            this.cmbDrugList.Name = "cmbDrugList";
            this.cmbDrugList.Size = new System.Drawing.Size(254, 23);
            this.cmbDrugList.TabIndex = 194;
            this.cmbDrugList.Visible = false;
            this.cmbDrugList.SelectedIndexChanged += new System.EventHandler(this.cmbDrugList_SelectedIndexChanged);
            // 
            // chkboxAfternoonDose
            // 
            this.chkboxAfternoonDose.AutoSize = true;
            this.chkboxAfternoonDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxAfternoonDose.Location = new System.Drawing.Point(138, 3);
            this.chkboxAfternoonDose.Name = "chkboxAfternoonDose";
            this.chkboxAfternoonDose.Size = new System.Drawing.Size(62, 27);
            this.chkboxAfternoonDose.TabIndex = 6;
            this.chkboxAfternoonDose.Text = "दुपारी";
            this.chkboxAfternoonDose.UseVisualStyleBackColor = true;
            this.chkboxAfternoonDose.Visible = false;
            // 
            // chkboxNightDose
            // 
            this.chkboxNightDose.AutoSize = true;
            this.chkboxNightDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxNightDose.Location = new System.Drawing.Point(275, 3);
            this.chkboxNightDose.Name = "chkboxNightDose";
            this.chkboxNightDose.Size = new System.Drawing.Size(53, 27);
            this.chkboxNightDose.TabIndex = 7;
            this.chkboxNightDose.Text = "रात्री";
            this.chkboxNightDose.UseVisualStyleBackColor = true;
            this.chkboxNightDose.Visible = false;
            // 
            // chkboxMorningDose
            // 
            this.chkboxMorningDose.AutoSize = true;
            this.chkboxMorningDose.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkboxMorningDose.Location = new System.Drawing.Point(63, 3);
            this.chkboxMorningDose.Name = "chkboxMorningDose";
            this.chkboxMorningDose.Size = new System.Drawing.Size(74, 27);
            this.chkboxMorningDose.TabIndex = 5;
            this.chkboxMorningDose.Text = "सकाळी";
            this.chkboxMorningDose.UseVisualStyleBackColor = true;
            this.chkboxMorningDose.Visible = false;
            // 
            // chkTsf2Times
            // 
            this.chkTsf2Times.AutoSize = true;
            this.chkTsf2Times.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTsf2Times.Location = new System.Drawing.Point(568, 0);
            this.chkTsf2Times.Name = "chkTsf2Times";
            this.chkTsf2Times.Size = new System.Drawing.Size(141, 27);
            this.chkTsf2Times.TabIndex = 8;
            this.chkTsf2Times.Text = "दोन चमचे दोन वेळा";
            this.chkTsf2Times.UseVisualStyleBackColor = true;
            this.chkTsf2Times.Visible = false;
            // 
            // chkBeforeDinner
            // 
            this.chkBeforeDinner.AutoSize = true;
            this.chkBeforeDinner.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeDinner.Location = new System.Drawing.Point(476, 3);
            this.chkBeforeDinner.Name = "chkBeforeDinner";
            this.chkBeforeDinner.Size = new System.Drawing.Size(89, 27);
            this.chkBeforeDinner.TabIndex = 4;
            this.chkBeforeDinner.Text = "जेवणानंतर";
            this.chkBeforeDinner.UseVisualStyleBackColor = true;
            this.chkBeforeDinner.Visible = false;
            // 
            // chkBeforeLunch
            // 
            this.chkBeforeLunch.AutoSize = true;
            this.chkBeforeLunch.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeLunch.Location = new System.Drawing.Point(368, 1);
            this.chkBeforeLunch.Name = "chkBeforeLunch";
            this.chkBeforeLunch.Size = new System.Drawing.Size(105, 27);
            this.chkBeforeLunch.TabIndex = 3;
            this.chkBeforeLunch.Text = "जेवणाअगोदर";
            this.chkBeforeLunch.UseVisualStyleBackColor = true;
            this.chkBeforeLunch.Visible = false;
            // 
            // chkBeforeBreakfast
            // 
            this.chkBeforeBreakfast.AutoSize = true;
            this.chkBeforeBreakfast.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBeforeBreakfast.Location = new System.Drawing.Point(275, 5);
            this.chkBeforeBreakfast.Name = "chkBeforeBreakfast";
            this.chkBeforeBreakfast.Size = new System.Drawing.Size(95, 27);
            this.chkBeforeBreakfast.TabIndex = 2;
            this.chkBeforeBreakfast.Text = "उपाशीपोटी";
            this.chkBeforeBreakfast.UseVisualStyleBackColor = true;
            this.chkBeforeBreakfast.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(565, -2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 23);
            this.label7.TabIndex = 195;
            this.label7.Text = "Generic Selection";
            this.label7.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(740, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 23);
            this.label6.TabIndex = 190;
            this.label6.Text = "Packet";
            this.label6.Visible = false;
            // 
            // txtPacket
            // 
            this.txtPacket.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPacket.Location = new System.Drawing.Point(805, 0);
            this.txtPacket.Name = "txtPacket";
            this.txtPacket.Size = new System.Drawing.Size(75, 23);
            this.txtPacket.TabIndex = 189;
            this.txtPacket.Text = "0";
            this.txtPacket.Visible = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlBottom.Location = new System.Drawing.Point(0, 584);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1047, 19);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.label4);
            this.pnlTop.Controls.Add(this.label6);
            this.pnlTop.Controls.Add(this.lbSearch);
            this.pnlTop.Controls.Add(this.chkTsf2Times);
            this.pnlTop.Controls.Add(this.txtPacket);
            this.pnlTop.Controls.Add(this.chkBeforeBreakfast);
            this.pnlTop.Controls.Add(this.chkBeforeLunch);
            this.pnlTop.Controls.Add(this.chkBeforeDinner);
            this.pnlTop.Controls.Add(this.label7);
            this.pnlTop.Controls.Add(this.chkboxNightDose);
            this.pnlTop.Controls.Add(this.cmbDrugList);
            this.pnlTop.Controls.Add(this.chkboxAfternoonDose);
            this.pnlTop.Controls.Add(this.chkboxMorningDose);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1047, 30);
            this.pnlTop.TabIndex = 0;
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
            this.label4.Text = "Assign OPD Drugs";
            // 
            // frmAssignOPDDrugs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1047, 603);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmAssignOPDDrugs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OPD";
            this.Load += new System.EventHandler(this.frmAssignOPDDrugs_Load);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            this.pnlDrugMaster.ResumeLayout(false);
            this.pnlDrugMaster.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAssignDrugsDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.DataGridView DGVPatientIntro;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.Label lblAddedOn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView DGVAssignDrugsDetails;
        private System.Windows.Forms.TextBox txtDrugTypeName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPacket;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbDrugList;
        private System.Windows.Forms.TextBox txtDrugNames;
        private System.Windows.Forms.CheckBox chkBeforeDinner;
        private System.Windows.Forms.CheckBox chkBeforeLunch;
        private System.Windows.Forms.CheckBox chkBeforeBreakfast;
        private System.Windows.Forms.CheckBox chkboxNightDose;
        private System.Windows.Forms.CheckBox chkboxAfternoonDose;
        private System.Windows.Forms.CheckBox chkboxMorningDose;
        private System.Windows.Forms.ComboBox cmbFollowUpDate;
        private System.Windows.Forms.DateTimePicker dtpFollowUpDate;
        private System.Windows.Forms.Label lblFollowUpDate;
        private System.Windows.Forms.CheckBox chkTsf2Times;
        private System.Windows.Forms.ComboBox cmbDays;
        private System.Windows.Forms.ComboBox cmbQuantity;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbDurgsInstruction;
        private System.Windows.Forms.ListBox lbSearch;
        private System.Windows.Forms.Panel pnlDrugMaster;
        private System.Windows.Forms.Button btnDurgsExit;
        private System.Windows.Forms.Button btnSaveDrugs;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbTestType;
        private System.Windows.Forms.DataGridViewButtonColumn btnDelete;
        private System.Windows.Forms.Button btnRefresh;
    }
}
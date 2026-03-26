namespace SpecalistHospitalSystem
{
    partial class frmIPDRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIPDRegistration));
            this.lblRemark = new System.Windows.Forms.Panel();
            this.dtpDOAdmission = new System.Windows.Forms.DateTimePicker();
            this.cmbMediclaim = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDODischarge = new System.Windows.Forms.DateTimePicker();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPrintConsentForm = new System.Windows.Forms.Button();
            this.btnPrintIPDPaper = new System.Windows.Forms.Button();
            this.cmbRefferedBy = new System.Windows.Forms.ComboBox();
            this.lblRefferedBy = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbConsultant = new System.Windows.Forms.ComboBox();
            this.lblConsultant = new System.Windows.Forms.Label();
            this.cmbBedNo = new System.Windows.Forms.ComboBox();
            this.lblBedNo = new System.Windows.Forms.Label();
            this.lblRoomSegment = new System.Windows.Forms.Label();
            this.cmbRoomSegment = new System.Windows.Forms.ComboBox();
            this.lblTypeOfAdmission = new System.Windows.Forms.Label();
            this.txtRelativeTeleNo = new System.Windows.Forms.TextBox();
            this.lblRelativeTeleNo = new System.Windows.Forms.Label();
            this.txtRelation = new System.Windows.Forms.TextBox();
            this.lblRelation = new System.Windows.Forms.Label();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtMName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.lblDODischarge = new System.Windows.Forms.Label();
            this.lblDOAdmission = new System.Windows.Forms.Label();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmbTypeOfAdmission = new System.Windows.Forms.ComboBox();
            this.txtIPDNo = new System.Windows.Forms.TextBox();
            this.lblPatientIPDNo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblFillOPD = new System.Windows.Forms.Label();
            this.imageFile = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnUploadPhoto = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.lblRemark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageFile)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRemark
            // 
            this.lblRemark.BackColor = System.Drawing.Color.White;
            this.lblRemark.Controls.Add(this.txtFilePath);
            this.lblRemark.Controls.Add(this.btnUploadPhoto);
            this.lblRemark.Controls.Add(this.imageFile);
            this.lblRemark.Controls.Add(this.dtpDOAdmission);
            this.lblRemark.Controls.Add(this.cmbMediclaim);
            this.lblRemark.Controls.Add(this.label3);
            this.lblRemark.Controls.Add(this.dtpDODischarge);
            this.lblRemark.Controls.Add(this.btnDelete);
            this.lblRemark.Controls.Add(this.btnPrintConsentForm);
            this.lblRemark.Controls.Add(this.btnPrintIPDPaper);
            this.lblRemark.Controls.Add(this.cmbRefferedBy);
            this.lblRemark.Controls.Add(this.lblRefferedBy);
            this.lblRemark.Controls.Add(this.btnExit);
            this.lblRemark.Controls.Add(this.btnSave);
            this.lblRemark.Controls.Add(this.label2);
            this.lblRemark.Controls.Add(this.cmbConsultant);
            this.lblRemark.Controls.Add(this.lblConsultant);
            this.lblRemark.Controls.Add(this.cmbBedNo);
            this.lblRemark.Controls.Add(this.lblBedNo);
            this.lblRemark.Controls.Add(this.lblRoomSegment);
            this.lblRemark.Controls.Add(this.cmbRoomSegment);
            this.lblRemark.Controls.Add(this.lblTypeOfAdmission);
            this.lblRemark.Controls.Add(this.txtRelativeTeleNo);
            this.lblRemark.Controls.Add(this.lblRelativeTeleNo);
            this.lblRemark.Controls.Add(this.txtRelation);
            this.lblRemark.Controls.Add(this.lblRelation);
            this.lblRemark.Controls.Add(this.txtLName);
            this.lblRemark.Controls.Add(this.txtMName);
            this.lblRemark.Controls.Add(this.lblName);
            this.lblRemark.Controls.Add(this.txtFName);
            this.lblRemark.Controls.Add(this.lblDODischarge);
            this.lblRemark.Controls.Add(this.lblDOAdmission);
            this.lblRemark.Controls.Add(this.lblPatientInformation);
            this.lblRemark.Controls.Add(this.dataGridView1);
            this.lblRemark.Controls.Add(this.cmbTypeOfAdmission);
            this.lblRemark.Controls.Add(this.txtIPDNo);
            this.lblRemark.Controls.Add(this.lblPatientIPDNo);
            this.lblRemark.Controls.Add(this.label1);
            this.lblRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemark.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemark.Location = new System.Drawing.Point(0, 30);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(1008, 553);
            this.lblRemark.TabIndex = 0;
            // 
            // dtpDOAdmission
            // 
            this.dtpDOAdmission.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpDOAdmission.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDOAdmission.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDOAdmission.Location = new System.Drawing.Point(217, 232);
            this.dtpDOAdmission.Name = "dtpDOAdmission";
            this.dtpDOAdmission.Size = new System.Drawing.Size(182, 26);
            this.dtpDOAdmission.TabIndex = 209;
            // 
            // cmbMediclaim
            // 
            this.cmbMediclaim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMediclaim.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMediclaim.FormattingEnabled = true;
            this.cmbMediclaim.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cmbMediclaim.Location = new System.Drawing.Point(217, 449);
            this.cmbMediclaim.Name = "cmbMediclaim";
            this.cmbMediclaim.Size = new System.Drawing.Size(68, 26);
            this.cmbMediclaim.TabIndex = 208;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(116, 449);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 23);
            this.label3.TabIndex = 207;
            this.label3.Text = "Mediclaim ";
            // 
            // dtpDODischarge
            // 
            this.dtpDODischarge.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpDODischarge.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDODischarge.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDODischarge.Location = new System.Drawing.Point(613, 230);
            this.dtpDODischarge.Name = "dtpDODischarge";
            this.dtpDODischarge.Size = new System.Drawing.Size(182, 26);
            this.dtpDODischarge.TabIndex = 203;
            // 
            // btnDelete
            // 
            this.btnDelete.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(616, 513);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(83, 34);
            this.btnDelete.TabIndex = 153;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnPrintConsentForm
            // 
            this.btnPrintConsentForm.Enabled = false;
            this.btnPrintConsentForm.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintConsentForm.Location = new System.Drawing.Point(613, 449);
            this.btnPrintConsentForm.Name = "btnPrintConsentForm";
            this.btnPrintConsentForm.Size = new System.Drawing.Size(188, 34);
            this.btnPrintConsentForm.TabIndex = 152;
            this.btnPrintConsentForm.Text = "Print Consent Form";
            this.btnPrintConsentForm.UseVisualStyleBackColor = true;
            this.btnPrintConsentForm.Visible = false;
            this.btnPrintConsentForm.Click += new System.EventHandler(this.btnPrintConsentForm_Click);
            // 
            // btnPrintIPDPaper
            // 
            this.btnPrintIPDPaper.Enabled = false;
            this.btnPrintIPDPaper.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintIPDPaper.Location = new System.Drawing.Point(613, 409);
            this.btnPrintIPDPaper.Name = "btnPrintIPDPaper";
            this.btnPrintIPDPaper.Size = new System.Drawing.Size(188, 34);
            this.btnPrintIPDPaper.TabIndex = 151;
            this.btnPrintIPDPaper.Text = "Print IPD Paper";
            this.btnPrintIPDPaper.UseVisualStyleBackColor = true;
            this.btnPrintIPDPaper.Visible = false;
            this.btnPrintIPDPaper.Click += new System.EventHandler(this.btnPrintIPDPaper_Click);
            // 
            // cmbRefferedBy
            // 
            this.cmbRefferedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRefferedBy.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRefferedBy.FormattingEnabled = true;
            this.cmbRefferedBy.Location = new System.Drawing.Point(217, 409);
            this.cmbRefferedBy.Name = "cmbRefferedBy";
            this.cmbRefferedBy.Size = new System.Drawing.Size(188, 26);
            this.cmbRefferedBy.TabIndex = 146;
            // 
            // lblRefferedBy
            // 
            this.lblRefferedBy.AutoSize = true;
            this.lblRefferedBy.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRefferedBy.Location = new System.Drawing.Point(117, 409);
            this.lblRefferedBy.Name = "lblRefferedBy";
            this.lblRefferedBy.Size = new System.Drawing.Size(98, 23);
            this.lblRefferedBy.TabIndex = 147;
            this.lblRefferedBy.Text = "Reffered By";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(794, 513);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 16;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(705, 513);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label2.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label2.Location = new System.Drawing.Point(88, 509);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(813, 1);
            this.label2.TabIndex = 145;
            // 
            // cmbConsultant
            // 
            this.cmbConsultant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConsultant.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbConsultant.FormattingEnabled = true;
            this.cmbConsultant.Location = new System.Drawing.Point(613, 375);
            this.cmbConsultant.Name = "cmbConsultant";
            this.cmbConsultant.Size = new System.Drawing.Size(188, 26);
            this.cmbConsultant.TabIndex = 14;
            // 
            // lblConsultant
            // 
            this.lblConsultant.AutoSize = true;
            this.lblConsultant.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultant.Location = new System.Drawing.Point(514, 378);
            this.lblConsultant.Name = "lblConsultant";
            this.lblConsultant.Size = new System.Drawing.Size(93, 23);
            this.lblConsultant.TabIndex = 139;
            this.lblConsultant.Text = "Consultant";
            // 
            // cmbBedNo
            // 
            this.cmbBedNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbBedNo.FormattingEnabled = true;
            this.cmbBedNo.Location = new System.Drawing.Point(217, 375);
            this.cmbBedNo.Name = "cmbBedNo";
            this.cmbBedNo.Size = new System.Drawing.Size(188, 23);
            this.cmbBedNo.TabIndex = 13;
            // 
            // lblBedNo
            // 
            this.lblBedNo.AutoSize = true;
            this.lblBedNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBedNo.Location = new System.Drawing.Point(141, 375);
            this.lblBedNo.Name = "lblBedNo";
            this.lblBedNo.Size = new System.Drawing.Size(70, 23);
            this.lblBedNo.TabIndex = 136;
            this.lblBedNo.Text = "Bed No.";
            // 
            // lblRoomSegment
            // 
            this.lblRoomSegment.AutoSize = true;
            this.lblRoomSegment.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomSegment.Location = new System.Drawing.Point(481, 340);
            this.lblRoomSegment.Name = "lblRoomSegment";
            this.lblRoomSegment.Size = new System.Drawing.Size(126, 23);
            this.lblRoomSegment.TabIndex = 135;
            this.lblRoomSegment.Text = "Room Segment";
            // 
            // cmbRoomSegment
            // 
            this.cmbRoomSegment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomSegment.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRoomSegment.FormattingEnabled = true;
            this.cmbRoomSegment.Location = new System.Drawing.Point(613, 337);
            this.cmbRoomSegment.Name = "cmbRoomSegment";
            this.cmbRoomSegment.Size = new System.Drawing.Size(188, 23);
            this.cmbRoomSegment.TabIndex = 11;
            this.cmbRoomSegment.SelectedIndexChanged += new System.EventHandler(this.cmbRoomSegment_SelectedIndexChanged);
            // 
            // lblTypeOfAdmission
            // 
            this.lblTypeOfAdmission.AutoSize = true;
            this.lblTypeOfAdmission.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeOfAdmission.Location = new System.Drawing.Point(58, 337);
            this.lblTypeOfAdmission.Name = "lblTypeOfAdmission";
            this.lblTypeOfAdmission.Size = new System.Drawing.Size(153, 23);
            this.lblTypeOfAdmission.TabIndex = 133;
            this.lblTypeOfAdmission.Text = "Type Of Admission";
            // 
            // txtRelativeTeleNo
            // 
            this.txtRelativeTeleNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRelativeTeleNo.Location = new System.Drawing.Point(613, 302);
            this.txtRelativeTeleNo.Name = "txtRelativeTeleNo";
            this.txtRelativeTeleNo.Size = new System.Drawing.Size(188, 23);
            this.txtRelativeTeleNo.TabIndex = 9;
            this.txtRelativeTeleNo.TextChanged += new System.EventHandler(this.txtRelativeTeleNo_TextChanged);
            this.txtRelativeTeleNo.Leave += new System.EventHandler(this.txtRelativeTeleNo_Leave);
            // 
            // lblRelativeTeleNo
            // 
            this.lblRelativeTeleNo.AutoSize = true;
            this.lblRelativeTeleNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelativeTeleNo.Location = new System.Drawing.Point(472, 302);
            this.lblRelativeTeleNo.Name = "lblRelativeTeleNo";
            this.lblRelativeTeleNo.Size = new System.Drawing.Size(135, 23);
            this.lblRelativeTeleNo.TabIndex = 131;
            this.lblRelativeTeleNo.Text = "Relative Tele No.";
            // 
            // txtRelation
            // 
            this.txtRelation.AutoCompleteCustomSource.AddRange(new string[] {
            "Brother",
            "Sister",
            "Husband",
            "Wife",
            "Father",
            "Mother",
            "Son",
            "Daughter",
            "Mother in low",
            "Uncle",
            "Grand father",
            "Grand mother",
            "Aunty",
            "Sister in Law",
            "Brother in low",
            "Other"});
            this.txtRelation.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtRelation.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtRelation.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRelation.Location = new System.Drawing.Point(217, 302);
            this.txtRelation.Name = "txtRelation";
            this.txtRelation.Size = new System.Drawing.Size(188, 23);
            this.txtRelation.TabIndex = 8;
            this.txtRelation.Leave += new System.EventHandler(this.txtRelation_Leave);
            // 
            // lblRelation
            // 
            this.lblRelation.AutoSize = true;
            this.lblRelation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelation.Location = new System.Drawing.Point(141, 302);
            this.lblRelation.Name = "lblRelation";
            this.lblRelation.Size = new System.Drawing.Size(73, 23);
            this.lblRelation.TabIndex = 129;
            this.lblRelation.Text = "Relation";
            // 
            // txtLName
            // 
            this.txtLName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLName.Location = new System.Drawing.Point(613, 268);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(188, 23);
            this.txtLName.TabIndex = 7;
            this.txtLName.Leave += new System.EventHandler(this.txtLName_Leave);
            // 
            // txtMName
            // 
            this.txtMName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMName.Location = new System.Drawing.Point(416, 268);
            this.txtMName.Name = "txtMName";
            this.txtMName.Size = new System.Drawing.Size(188, 23);
            this.txtMName.TabIndex = 6;
            this.txtMName.Leave += new System.EventHandler(this.txtMName_Leave);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(91, 268);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(120, 23);
            this.lblName.TabIndex = 128;
            this.lblName.Text = "Relative Name";
            // 
            // txtFName
            // 
            this.txtFName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFName.Location = new System.Drawing.Point(217, 268);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(188, 23);
            this.txtFName.TabIndex = 5;
            this.txtFName.Leave += new System.EventHandler(this.txtFName_Leave);
            // 
            // lblDODischarge
            // 
            this.lblDODischarge.AutoSize = true;
            this.lblDODischarge.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDODischarge.Location = new System.Drawing.Point(458, 232);
            this.lblDODischarge.Name = "lblDODischarge";
            this.lblDODischarge.Size = new System.Drawing.Size(149, 23);
            this.lblDODischarge.TabIndex = 124;
            this.lblDODischarge.Text = "Date Of Discharge";
            // 
            // lblDOAdmission
            // 
            this.lblDOAdmission.AutoSize = true;
            this.lblDOAdmission.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOAdmission.Location = new System.Drawing.Point(58, 232);
            this.lblDOAdmission.Name = "lblDOAdmission";
            this.lblDOAdmission.Size = new System.Drawing.Size(153, 23);
            this.lblDOAdmission.TabIndex = 121;
            this.lblDOAdmission.Text = "Date Of Admission";
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(54, 115);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(163, 23);
            this.lblPatientInformation.TabIndex = 120;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(58, 142);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(895, 70);
            this.dataGridView1.TabIndex = 118;
            // 
            // cmbTypeOfAdmission
            // 
            this.cmbTypeOfAdmission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTypeOfAdmission.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTypeOfAdmission.FormattingEnabled = true;
            this.cmbTypeOfAdmission.Location = new System.Drawing.Point(217, 337);
            this.cmbTypeOfAdmission.Name = "cmbTypeOfAdmission";
            this.cmbTypeOfAdmission.Size = new System.Drawing.Size(188, 23);
            this.cmbTypeOfAdmission.TabIndex = 10;
            // 
            // txtIPDNo
            // 
            this.txtIPDNo.Enabled = false;
            this.txtIPDNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIPDNo.Location = new System.Drawing.Point(799, 118);
            this.txtIPDNo.Name = "txtIPDNo";
            this.txtIPDNo.Size = new System.Drawing.Size(154, 23);
            this.txtIPDNo.TabIndex = 0;
            // 
            // lblPatientIPDNo
            // 
            this.lblPatientIPDNo.AutoSize = true;
            this.lblPatientIPDNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientIPDNo.Location = new System.Drawing.Point(665, 118);
            this.lblPatientIPDNo.Name = "lblPatientIPDNo";
            this.lblPatientIPDNo.Size = new System.Drawing.Size(128, 23);
            this.lblPatientIPDNo.TabIndex = 107;
            this.lblPatientIPDNo.Text = "Patient IPD No.";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(13, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(985, 2);
            this.label1.TabIndex = 13;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlBottom.Location = new System.Drawing.Point(0, 583);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1008, 20);
            this.pnlBottom.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.lblFillOPD);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1008, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // lblFillOPD
            // 
            this.lblFillOPD.BackColor = System.Drawing.Color.Transparent;
            this.lblFillOPD.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFillOPD.ForeColor = System.Drawing.Color.White;
            this.lblFillOPD.Location = new System.Drawing.Point(7, 3);
            this.lblFillOPD.Name = "lblFillOPD";
            this.lblFillOPD.Size = new System.Drawing.Size(235, 27);
            this.lblFillOPD.TabIndex = 14;
            this.lblFillOPD.Text = "IPD Registration";
            // 
            // imageFile
            // 
            this.imageFile.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.imageFile.Location = new System.Drawing.Point(807, 230);
            this.imageFile.Name = "imageFile";
            this.imageFile.Size = new System.Drawing.Size(191, 142);
            this.imageFile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imageFile.TabIndex = 210;
            this.imageFile.TabStop = false;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnUploadPhoto
            // 
            this.btnUploadPhoto.Location = new System.Drawing.Point(806, 418);
            this.btnUploadPhoto.Name = "btnUploadPhoto";
            this.btnUploadPhoto.Size = new System.Drawing.Size(190, 42);
            this.btnUploadPhoto.TabIndex = 211;
            this.btnUploadPhoto.Text = "Upload Photo";
            this.btnUploadPhoto.UseVisualStyleBackColor = true;
            this.btnUploadPhoto.Click += new System.EventHandler(this.btnUploadPhoto_Click);
            // 
            // txtFilePath
            // 
            this.txtFilePath.Location = new System.Drawing.Point(808, 379);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(190, 31);
            this.txtFilePath.TabIndex = 212;
            // 
            // frmIPDRegistration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1008, 603);
            this.Controls.Add(this.lblRemark);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmIPDRegistration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmIPDRegistration_Load);
            this.lblRemark.ResumeLayout(false);
            this.lblRemark.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imageFile)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel lblRemark;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFillOPD;
        private System.Windows.Forms.ComboBox cmbTypeOfAdmission;
        private System.Windows.Forms.TextBox txtIPDNo;
        private System.Windows.Forms.Label lblPatientIPDNo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.Label lblDOAdmission;
        private System.Windows.Forms.Label lblDODischarge;
        private System.Windows.Forms.TextBox txtRelation;
        private System.Windows.Forms.Label lblRelation;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtMName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.TextBox txtRelativeTeleNo;
        private System.Windows.Forms.Label lblRelativeTeleNo;
        private System.Windows.Forms.Label lblTypeOfAdmission;
        private System.Windows.Forms.Label lblRoomSegment;
        private System.Windows.Forms.ComboBox cmbRoomSegment;
        private System.Windows.Forms.ComboBox cmbBedNo;
        private System.Windows.Forms.Label lblBedNo;
        private System.Windows.Forms.ComboBox cmbConsultant;
        private System.Windows.Forms.Label lblConsultant;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbRefferedBy;
        private System.Windows.Forms.Label lblRefferedBy;
        private System.Windows.Forms.Button btnPrintConsentForm;
        private System.Windows.Forms.Button btnPrintIPDPaper;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DateTimePicker dtpDODischarge;
        private System.Windows.Forms.ComboBox cmbMediclaim;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDOAdmission;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Button btnUploadPhoto;
        private System.Windows.Forms.PictureBox imageFile;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}
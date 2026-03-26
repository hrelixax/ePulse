namespace SpecalistHospitalSystem
{
    partial class frmFillIPDDischarge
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFillIPDDischarge));
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblDignosis = new System.Windows.Forms.Label();
            this.lblChiefComplaints = new System.Windows.Forms.Label();
            this.lblPastHistory = new System.Windows.Forms.Label();
            this.lblPersonalHistory = new System.Windows.Forms.Label();
            this.lblFamilyHistory = new System.Windows.Forms.Label();
            this.lblDrugHistory = new System.Windows.Forms.Label();
            this.lblCourseInHospital = new System.Windows.Forms.Label();
            this.lblSpecialEvents_Procedures_Done = new System.Windows.Forms.Label();
            this.lblApprovedBy = new System.Windows.Forms.Label();
            this.lblConditionOnDischarge = new System.Windows.Forms.Label();
            this.cmbApprovedBy = new System.Windows.Forms.ComboBox();
            this.lblDischargeDate = new System.Windows.Forms.Label();
            this.dtpDischargeDate = new System.Windows.Forms.DateTimePicker();
            this.lblTreatmentGiven = new System.Windows.Forms.Label();
            this.lblF_U = new System.Windows.Forms.Label();
            this.btnPrintDischargeSummary = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_Diagnosis = new System.Windows.Forms.TabPage();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.tabPage_History_Clinical_Finding = new System.Windows.Forms.TabPage();
            this.txtHistory_Clinical_Finding = new System.Windows.Forms.TextBox();
            this.tabPage_Investigations = new System.Windows.Forms.TabPage();
            this.txtInvestigation = new System.Windows.Forms.TextBox();
            this.tabPage_Treatment_Given = new System.Windows.Forms.TabPage();
            this.txtTreatmentOnAdmission = new System.Windows.Forms.TextBox();
            this.tabProgressInHospital = new System.Windows.Forms.TabPage();
            this.txtProgress_In_Hospital = new System.Windows.Forms.TextBox();
            this.tabPatientConditionAtDischargeTime = new System.Windows.Forms.TabPage();
            this.txtPatientConditionAtDischargeTime = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpFollowUpDate = new System.Windows.Forms.DateTimePicker();
            this.lblMainCategory = new System.Windows.Forms.Label();
            this.cmbMainCategory = new System.Windows.Forms.ComboBox();
            this.LLAttachIPDReport = new System.Windows.Forms.LinkLabel();
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnAssignDrugs = new System.Windows.Forms.Button();
            this.tabTreatment_On_Discharge = new System.Windows.Forms.TabPage();
            this.txt_TreatmentOnDischarge = new System.Windows.Forms.TextBox();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage_Diagnosis.SuspendLayout();
            this.tabPage_History_Clinical_Finding.SuspendLayout();
            this.tabPage_Investigations.SuspendLayout();
            this.tabPage_Treatment_Given.SuspendLayout();
            this.tabProgressInHospital.SuspendLayout();
            this.tabPatientConditionAtDischargeTime.SuspendLayout();
            this.pnlMiddle.SuspendLayout();
            this.tabTreatment_On_Discharge.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBottom.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.faintbluebottom;
            this.pnlBottom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 583);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1024, 20);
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
            this.pnlTop.Size = new System.Drawing.Size(1024, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(10, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(173, 27);
            this.label4.TabIndex = 13;
            this.label4.Text = "Fill IPD Discharge";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(8, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(991, 2);
            this.label1.TabIndex = 13;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(9, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(990, 74);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(926, 484);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label2.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label2.Location = new System.Drawing.Point(19, 482);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(989, 1);
            this.label2.TabIndex = 148;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(837, 484);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 146;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblDignosis
            // 
            this.lblDignosis.AutoSize = true;
            this.lblDignosis.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDignosis.Location = new System.Drawing.Point(118, 179);
            this.lblDignosis.Name = "lblDignosis";
            this.lblDignosis.Size = new System.Drawing.Size(84, 23);
            this.lblDignosis.TabIndex = 154;
            this.lblDignosis.Text = "Diagnosis";
            // 
            // lblChiefComplaints
            // 
            this.lblChiefComplaints.AutoSize = true;
            this.lblChiefComplaints.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChiefComplaints.Location = new System.Drawing.Point(579, 176);
            this.lblChiefComplaints.Name = "lblChiefComplaints";
            this.lblChiefComplaints.Size = new System.Drawing.Size(139, 23);
            this.lblChiefComplaints.TabIndex = 156;
            this.lblChiefComplaints.Text = "Chief Complaints";
            // 
            // lblPastHistory
            // 
            this.lblPastHistory.AutoSize = true;
            this.lblPastHistory.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPastHistory.Location = new System.Drawing.Point(99, 216);
            this.lblPastHistory.Name = "lblPastHistory";
            this.lblPastHistory.Size = new System.Drawing.Size(103, 23);
            this.lblPastHistory.TabIndex = 158;
            this.lblPastHistory.Text = "Past History";
            // 
            // lblPersonalHistory
            // 
            this.lblPersonalHistory.AutoSize = true;
            this.lblPersonalHistory.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonalHistory.Location = new System.Drawing.Point(581, 220);
            this.lblPersonalHistory.Name = "lblPersonalHistory";
            this.lblPersonalHistory.Size = new System.Drawing.Size(137, 23);
            this.lblPersonalHistory.TabIndex = 160;
            this.lblPersonalHistory.Text = "Personal History";
            // 
            // lblFamilyHistory
            // 
            this.lblFamilyHistory.AutoSize = true;
            this.lblFamilyHistory.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFamilyHistory.Location = new System.Drawing.Point(83, 253);
            this.lblFamilyHistory.Name = "lblFamilyHistory";
            this.lblFamilyHistory.Size = new System.Drawing.Size(119, 23);
            this.lblFamilyHistory.TabIndex = 162;
            this.lblFamilyHistory.Text = "Family History";
            // 
            // lblDrugHistory
            // 
            this.lblDrugHistory.AutoSize = true;
            this.lblDrugHistory.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrugHistory.Location = new System.Drawing.Point(610, 255);
            this.lblDrugHistory.Name = "lblDrugHistory";
            this.lblDrugHistory.Size = new System.Drawing.Size(108, 23);
            this.lblDrugHistory.TabIndex = 164;
            this.lblDrugHistory.Text = "Drug History";
            // 
            // lblCourseInHospital
            // 
            this.lblCourseInHospital.AutoSize = true;
            this.lblCourseInHospital.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCourseInHospital.Location = new System.Drawing.Point(51, 292);
            this.lblCourseInHospital.Name = "lblCourseInHospital";
            this.lblCourseInHospital.Size = new System.Drawing.Size(151, 23);
            this.lblCourseInHospital.TabIndex = 166;
            this.lblCourseInHospital.Text = "Course In Hospital";
            // 
            // lblSpecialEvents_Procedures_Done
            // 
            this.lblSpecialEvents_Procedures_Done.AutoSize = true;
            this.lblSpecialEvents_Procedures_Done.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecialEvents_Procedures_Done.Location = new System.Drawing.Point(464, 292);
            this.lblSpecialEvents_Procedures_Done.Name = "lblSpecialEvents_Procedures_Done";
            this.lblSpecialEvents_Procedures_Done.Size = new System.Drawing.Size(258, 23);
            this.lblSpecialEvents_Procedures_Done.TabIndex = 168;
            this.lblSpecialEvents_Procedures_Done.Text = "Special Events/Procedures Done";
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApprovedBy.Location = new System.Drawing.Point(18, 490);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(109, 23);
            this.lblApprovedBy.TabIndex = 170;
            this.lblApprovedBy.Text = "Approved By";
            // 
            // lblConditionOnDischarge
            // 
            this.lblConditionOnDischarge.AutoSize = true;
            this.lblConditionOnDischarge.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConditionOnDischarge.Location = new System.Drawing.Point(10, 328);
            this.lblConditionOnDischarge.Name = "lblConditionOnDischarge";
            this.lblConditionOnDischarge.Size = new System.Drawing.Size(192, 23);
            this.lblConditionOnDischarge.TabIndex = 174;
            this.lblConditionOnDischarge.Text = "Condition On Discharge";
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApprovedBy.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.Location = new System.Drawing.Point(128, 488);
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            this.cmbApprovedBy.Size = new System.Drawing.Size(183, 26);
            this.cmbApprovedBy.TabIndex = 175;
            // 
            // lblDischargeDate
            // 
            this.lblDischargeDate.AutoSize = true;
            this.lblDischargeDate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDischargeDate.Location = new System.Drawing.Point(312, 486);
            this.lblDischargeDate.Name = "lblDischargeDate";
            this.lblDischargeDate.Size = new System.Drawing.Size(126, 23);
            this.lblDischargeDate.TabIndex = 176;
            this.lblDischargeDate.Text = "Discharge Date";
            // 
            // dtpDischargeDate
            // 
            this.dtpDischargeDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDischargeDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDischargeDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDischargeDate.Location = new System.Drawing.Point(437, 488);
            this.dtpDischargeDate.Name = "dtpDischargeDate";
            this.dtpDischargeDate.Size = new System.Drawing.Size(176, 23);
            this.dtpDischargeDate.TabIndex = 177;
            // 
            // lblTreatmentGiven
            // 
            this.lblTreatmentGiven.AutoSize = true;
            this.lblTreatmentGiven.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTreatmentGiven.Location = new System.Drawing.Point(581, 328);
            this.lblTreatmentGiven.Name = "lblTreatmentGiven";
            this.lblTreatmentGiven.Size = new System.Drawing.Size(137, 23);
            this.lblTreatmentGiven.TabIndex = 179;
            this.lblTreatmentGiven.Text = "Treatment Given";
            // 
            // lblF_U
            // 
            this.lblF_U.AutoSize = true;
            this.lblF_U.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblF_U.Location = new System.Drawing.Point(165, 363);
            this.lblF_U.Name = "lblF_U";
            this.lblF_U.Size = new System.Drawing.Size(37, 23);
            this.lblF_U.TabIndex = 181;
            this.lblF_U.Text = "F/U";
            // 
            // btnPrintDischargeSummary
            // 
            this.btnPrintDischargeSummary.Enabled = false;
            this.btnPrintDischargeSummary.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintDischargeSummary.Location = new System.Drawing.Point(614, 486);
            this.btnPrintDischargeSummary.Name = "btnPrintDischargeSummary";
            this.btnPrintDischargeSummary.Size = new System.Drawing.Size(217, 34);
            this.btnPrintDischargeSummary.TabIndex = 200;
            this.btnPrintDischargeSummary.Text = "Print Discharge Summary";
            this.btnPrintDischargeSummary.UseVisualStyleBackColor = true;
            this.btnPrintDischargeSummary.Click += new System.EventHandler(this.btnPrintDischargeSummary_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Appearance = System.Windows.Forms.TabAppearance.Buttons;
            this.tabControl1.Controls.Add(this.tabPage_Diagnosis);
            this.tabControl1.Controls.Add(this.tabPage_History_Clinical_Finding);
            this.tabControl1.Controls.Add(this.tabPage_Investigations);
            this.tabControl1.Controls.Add(this.tabPage_Treatment_Given);
            this.tabControl1.Controls.Add(this.tabProgressInHospital);
            this.tabControl1.Controls.Add(this.tabPatientConditionAtDischargeTime);
            this.tabControl1.Controls.Add(this.tabTreatment_On_Discharge);
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(14, 136);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(989, 342);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
            this.tabControl1.TabIndex = 201;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage_Diagnosis
            // 
            this.tabPage_Diagnosis.BackColor = System.Drawing.Color.PowderBlue;
            this.tabPage_Diagnosis.Controls.Add(this.txtDiagnosis);
            this.tabPage_Diagnosis.Location = new System.Drawing.Point(4, 27);
            this.tabPage_Diagnosis.Name = "tabPage_Diagnosis";
            this.tabPage_Diagnosis.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Diagnosis.Size = new System.Drawing.Size(981, 311);
            this.tabPage_Diagnosis.TabIndex = 13;
            this.tabPage_Diagnosis.Text = "Diagnosis";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDiagnosis.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiagnosis.Location = new System.Drawing.Point(4, 6);
            this.txtDiagnosis.MaxLength = 500000;
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Size = new System.Drawing.Size(971, 249);
            this.txtDiagnosis.TabIndex = 154;
            // 
            // tabPage_History_Clinical_Finding
            // 
            this.tabPage_History_Clinical_Finding.BackColor = System.Drawing.Color.PowderBlue;
            this.tabPage_History_Clinical_Finding.Controls.Add(this.txtHistory_Clinical_Finding);
            this.tabPage_History_Clinical_Finding.Location = new System.Drawing.Point(4, 27);
            this.tabPage_History_Clinical_Finding.Name = "tabPage_History_Clinical_Finding";
            this.tabPage_History_Clinical_Finding.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_History_Clinical_Finding.Size = new System.Drawing.Size(981, 311);
            this.tabPage_History_Clinical_Finding.TabIndex = 0;
            this.tabPage_History_Clinical_Finding.Text = "History And Clinical Finding";
            // 
            // txtHistory_Clinical_Finding
            // 
            this.txtHistory_Clinical_Finding.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtHistory_Clinical_Finding.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHistory_Clinical_Finding.Location = new System.Drawing.Point(6, 6);
            this.txtHistory_Clinical_Finding.MaxLength = 500000;
            this.txtHistory_Clinical_Finding.Multiline = true;
            this.txtHistory_Clinical_Finding.Name = "txtHistory_Clinical_Finding";
            this.txtHistory_Clinical_Finding.Size = new System.Drawing.Size(971, 249);
            this.txtHistory_Clinical_Finding.TabIndex = 153;
            this.txtHistory_Clinical_Finding.Text = "R";
            // 
            // tabPage_Investigations
            // 
            this.tabPage_Investigations.BackColor = System.Drawing.Color.PowderBlue;
            this.tabPage_Investigations.Controls.Add(this.txtInvestigation);
            this.tabPage_Investigations.Location = new System.Drawing.Point(4, 27);
            this.tabPage_Investigations.Name = "tabPage_Investigations";
            this.tabPage_Investigations.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Investigations.Size = new System.Drawing.Size(981, 311);
            this.tabPage_Investigations.TabIndex = 1;
            this.tabPage_Investigations.Text = "Investigations";
            // 
            // txtInvestigation
            // 
            this.txtInvestigation.Location = new System.Drawing.Point(5, 18);
            this.txtInvestigation.Margin = new System.Windows.Forms.Padding(2);
            this.txtInvestigation.MaxLength = 500000;
            this.txtInvestigation.Multiline = true;
            this.txtInvestigation.Name = "txtInvestigation";
            this.txtInvestigation.Size = new System.Drawing.Size(974, 249);
            this.txtInvestigation.TabIndex = 0;
            this.txtInvestigation.Text = "R";
            // 
            // tabPage_Treatment_Given
            // 
            this.tabPage_Treatment_Given.BackColor = System.Drawing.Color.PowderBlue;
            this.tabPage_Treatment_Given.Controls.Add(this.txtTreatmentOnAdmission);
            this.tabPage_Treatment_Given.Location = new System.Drawing.Point(4, 27);
            this.tabPage_Treatment_Given.Name = "tabPage_Treatment_Given";
            this.tabPage_Treatment_Given.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Treatment_Given.Size = new System.Drawing.Size(981, 311);
            this.tabPage_Treatment_Given.TabIndex = 6;
            this.tabPage_Treatment_Given.Text = "Treatment Given";
            // 
            // txtTreatmentOnAdmission
            // 
            this.txtTreatmentOnAdmission.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTreatmentOnAdmission.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTreatmentOnAdmission.Location = new System.Drawing.Point(6, 6);
            this.txtTreatmentOnAdmission.MaxLength = 500000;
            this.txtTreatmentOnAdmission.Multiline = true;
            this.txtTreatmentOnAdmission.Name = "txtTreatmentOnAdmission";
            this.txtTreatmentOnAdmission.Size = new System.Drawing.Size(971, 249);
            this.txtTreatmentOnAdmission.TabIndex = 165;
            this.txtTreatmentOnAdmission.Text = "R";
            // 
            // tabProgressInHospital
            // 
            this.tabProgressInHospital.BackColor = System.Drawing.Color.PowderBlue;
            this.tabProgressInHospital.Controls.Add(this.txtProgress_In_Hospital);
            this.tabProgressInHospital.Location = new System.Drawing.Point(4, 27);
            this.tabProgressInHospital.Name = "tabProgressInHospital";
            this.tabProgressInHospital.Size = new System.Drawing.Size(981, 311);
            this.tabProgressInHospital.TabIndex = 14;
            this.tabProgressInHospital.Text = "Progress In Hospital";
            // 
            // txtProgress_In_Hospital
            // 
            this.txtProgress_In_Hospital.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtProgress_In_Hospital.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProgress_In_Hospital.Location = new System.Drawing.Point(5, 3);
            this.txtProgress_In_Hospital.MaxLength = 500000;
            this.txtProgress_In_Hospital.Multiline = true;
            this.txtProgress_In_Hospital.Name = "txtProgress_In_Hospital";
            this.txtProgress_In_Hospital.Size = new System.Drawing.Size(971, 249);
            this.txtProgress_In_Hospital.TabIndex = 168;
            this.txtProgress_In_Hospital.Text = "R";
            // 
            // tabPatientConditionAtDischargeTime
            // 
            this.tabPatientConditionAtDischargeTime.BackColor = System.Drawing.Color.PowderBlue;
            this.tabPatientConditionAtDischargeTime.Controls.Add(this.txtPatientConditionAtDischargeTime);
            this.tabPatientConditionAtDischargeTime.Location = new System.Drawing.Point(4, 27);
            this.tabPatientConditionAtDischargeTime.Name = "tabPatientConditionAtDischargeTime";
            this.tabPatientConditionAtDischargeTime.Padding = new System.Windows.Forms.Padding(3);
            this.tabPatientConditionAtDischargeTime.Size = new System.Drawing.Size(981, 311);
            this.tabPatientConditionAtDischargeTime.TabIndex = 7;
            this.tabPatientConditionAtDischargeTime.Text = "Patients Condition at the time of discharge";
            // 
            // txtPatientConditionAtDischargeTime
            // 
            this.txtPatientConditionAtDischargeTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPatientConditionAtDischargeTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientConditionAtDischargeTime.Location = new System.Drawing.Point(6, 6);
            this.txtPatientConditionAtDischargeTime.MaxLength = 500000;
            this.txtPatientConditionAtDischargeTime.Multiline = true;
            this.txtPatientConditionAtDischargeTime.Name = "txtPatientConditionAtDischargeTime";
            this.txtPatientConditionAtDischargeTime.Size = new System.Drawing.Size(971, 249);
            this.txtPatientConditionAtDischargeTime.TabIndex = 167;
            this.txtPatientConditionAtDischargeTime.Text = "R";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(312, 519);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 23);
            this.label5.TabIndex = 202;
            this.label5.Text = "Follow Up Date";
            // 
            // dtpFollowUpDate
            // 
            this.dtpFollowUpDate.CustomFormat = "dd/MM/yyyy ";
            this.dtpFollowUpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFollowUpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFollowUpDate.Location = new System.Drawing.Point(437, 521);
            this.dtpFollowUpDate.Name = "dtpFollowUpDate";
            this.dtpFollowUpDate.Size = new System.Drawing.Size(176, 23);
            this.dtpFollowUpDate.TabIndex = 203;
            // 
            // lblMainCategory
            // 
            this.lblMainCategory.AutoSize = true;
            this.lblMainCategory.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainCategory.Location = new System.Drawing.Point(340, 99);
            this.lblMainCategory.Name = "lblMainCategory";
            this.lblMainCategory.Size = new System.Drawing.Size(143, 23);
            this.lblMainCategory.TabIndex = 204;
            this.lblMainCategory.Text = "Surgical Category";
            // 
            // cmbMainCategory
            // 
            this.cmbMainCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMainCategory.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMainCategory.FormattingEnabled = true;
            this.cmbMainCategory.Location = new System.Drawing.Point(485, 99);
            this.cmbMainCategory.Name = "cmbMainCategory";
            this.cmbMainCategory.Size = new System.Drawing.Size(251, 27);
            this.cmbMainCategory.TabIndex = 205;
            this.cmbMainCategory.SelectedIndexChanged += new System.EventHandler(this.cmbMainCategory_SelectedIndexChanged);
            // 
            // LLAttachIPDReport
            // 
            this.LLAttachIPDReport.AutoSize = true;
            this.LLAttachIPDReport.Enabled = false;
            this.LLAttachIPDReport.Location = new System.Drawing.Point(843, 103);
            this.LLAttachIPDReport.Name = "LLAttachIPDReport";
            this.LLAttachIPDReport.Size = new System.Drawing.Size(156, 23);
            this.LLAttachIPDReport.TabIndex = 206;
            this.LLAttachIPDReport.TabStop = true;
            this.LLAttachIPDReport.Text = "Attach IPD Reports";
            this.LLAttachIPDReport.Visible = false;
            this.LLAttachIPDReport.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LLAttachIPDReport_LinkClicked);
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.btnAssignDrugs);
            this.pnlMiddle.Controls.Add(this.LLAttachIPDReport);
            this.pnlMiddle.Controls.Add(this.cmbMainCategory);
            this.pnlMiddle.Controls.Add(this.lblMainCategory);
            this.pnlMiddle.Controls.Add(this.dtpFollowUpDate);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.tabControl1);
            this.pnlMiddle.Controls.Add(this.btnPrintDischargeSummary);
            this.pnlMiddle.Controls.Add(this.lblF_U);
            this.pnlMiddle.Controls.Add(this.lblTreatmentGiven);
            this.pnlMiddle.Controls.Add(this.dtpDischargeDate);
            this.pnlMiddle.Controls.Add(this.lblDischargeDate);
            this.pnlMiddle.Controls.Add(this.cmbApprovedBy);
            this.pnlMiddle.Controls.Add(this.lblConditionOnDischarge);
            this.pnlMiddle.Controls.Add(this.lblApprovedBy);
            this.pnlMiddle.Controls.Add(this.lblSpecialEvents_Procedures_Done);
            this.pnlMiddle.Controls.Add(this.lblCourseInHospital);
            this.pnlMiddle.Controls.Add(this.lblDrugHistory);
            this.pnlMiddle.Controls.Add(this.lblFamilyHistory);
            this.pnlMiddle.Controls.Add(this.lblPersonalHistory);
            this.pnlMiddle.Controls.Add(this.lblPastHistory);
            this.pnlMiddle.Controls.Add(this.lblChiefComplaints);
            this.pnlMiddle.Controls.Add(this.lblDignosis);
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.label2);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1024, 553);
            this.pnlMiddle.TabIndex = 0;
            // 
            // btnAssignDrugs
            // 
            this.btnAssignDrugs.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAssignDrugs.Location = new System.Drawing.Point(128, 515);
            this.btnAssignDrugs.Name = "btnAssignDrugs";
            this.btnAssignDrugs.Size = new System.Drawing.Size(182, 28);
            this.btnAssignDrugs.TabIndex = 207;
            this.btnAssignDrugs.Text = "Assign Pharmacy Drugs";
            this.btnAssignDrugs.UseVisualStyleBackColor = true;
            this.btnAssignDrugs.Click += new System.EventHandler(this.btnAssignDrugs_Click);
            // 
            // tabTreatment_On_Discharge
            // 
            this.tabTreatment_On_Discharge.BackColor = System.Drawing.Color.PowderBlue;
            this.tabTreatment_On_Discharge.Controls.Add(this.txt_TreatmentOnDischarge);
            this.tabTreatment_On_Discharge.Location = new System.Drawing.Point(4, 27);
            this.tabTreatment_On_Discharge.Name = "tabTreatment_On_Discharge";
            this.tabTreatment_On_Discharge.Padding = new System.Windows.Forms.Padding(3);
            this.tabTreatment_On_Discharge.Size = new System.Drawing.Size(981, 311);
            this.tabTreatment_On_Discharge.TabIndex = 15;
            this.tabTreatment_On_Discharge.Text = "Treatment On Discharge";
            // 
            // txt_TreatmentOnDischarge
            // 
            this.txt_TreatmentOnDischarge.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_TreatmentOnDischarge.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TreatmentOnDischarge.Location = new System.Drawing.Point(5, 6);
            this.txt_TreatmentOnDischarge.MaxLength = 500000;
            this.txt_TreatmentOnDischarge.Multiline = true;
            this.txt_TreatmentOnDischarge.Name = "txt_TreatmentOnDischarge";
            this.txt_TreatmentOnDischarge.Size = new System.Drawing.Size(971, 249);
            this.txt_TreatmentOnDischarge.TabIndex = 168;
            this.txt_TreatmentOnDischarge.Text = "R";
            // 
            // frmFillIPDDischarge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1024, 603);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmFillIPDDischarge";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmFillIPDDischarge_Load);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage_Diagnosis.ResumeLayout(false);
            this.tabPage_Diagnosis.PerformLayout();
            this.tabPage_History_Clinical_Finding.ResumeLayout(false);
            this.tabPage_History_Clinical_Finding.PerformLayout();
            this.tabPage_Investigations.ResumeLayout(false);
            this.tabPage_Investigations.PerformLayout();
            this.tabPage_Treatment_Given.ResumeLayout(false);
            this.tabPage_Treatment_Given.PerformLayout();
            this.tabProgressInHospital.ResumeLayout(false);
            this.tabProgressInHospital.PerformLayout();
            this.tabPatientConditionAtDischargeTime.ResumeLayout(false);
            this.tabPatientConditionAtDischargeTime.PerformLayout();
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            this.tabTreatment_On_Discharge.ResumeLayout(false);
            this.tabTreatment_On_Discharge.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblDignosis;
        private System.Windows.Forms.Label lblChiefComplaints;
        private System.Windows.Forms.Label lblPastHistory;
        private System.Windows.Forms.Label lblPersonalHistory;
        private System.Windows.Forms.Label lblFamilyHistory;
        private System.Windows.Forms.Label lblDrugHistory;
        private System.Windows.Forms.Label lblCourseInHospital;
        private System.Windows.Forms.Label lblSpecialEvents_Procedures_Done;
        private System.Windows.Forms.Label lblApprovedBy;
        private System.Windows.Forms.Label lblConditionOnDischarge;
        private System.Windows.Forms.ComboBox cmbApprovedBy;
        private System.Windows.Forms.Label lblDischargeDate;
        private System.Windows.Forms.DateTimePicker dtpDischargeDate;
        private System.Windows.Forms.Label lblTreatmentGiven;
        private System.Windows.Forms.Label lblF_U;
        private System.Windows.Forms.Button btnPrintDischargeSummary;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_Diagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.TabPage tabPage_History_Clinical_Finding;
        private System.Windows.Forms.TextBox txtHistory_Clinical_Finding;
        private System.Windows.Forms.TabPage tabPage_Investigations;
        private System.Windows.Forms.TabPage tabPage_Treatment_Given;
        private System.Windows.Forms.TextBox txtTreatmentOnAdmission;
        private System.Windows.Forms.TabPage tabPatientConditionAtDischargeTime;
        private System.Windows.Forms.TextBox txtPatientConditionAtDischargeTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpFollowUpDate;
        private System.Windows.Forms.Label lblMainCategory;
        private System.Windows.Forms.ComboBox cmbMainCategory;
        private System.Windows.Forms.LinkLabel LLAttachIPDReport;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.TextBox txtInvestigation;
        private System.Windows.Forms.Button btnAssignDrugs;
        private System.Windows.Forms.TabPage tabProgressInHospital;
        private System.Windows.Forms.TextBox txtProgress_In_Hospital;
        private System.Windows.Forms.TabPage tabTreatment_On_Discharge;
        private System.Windows.Forms.TextBox txt_TreatmentOnDischarge;
    }
}
namespace SpecalistHospitalSystem
{
    partial class frmLabTestForIPD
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLabTestForIPD));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.lbAllTestNames = new System.Windows.Forms.ListBox();
            this.lbSearch = new System.Windows.Forms.ListBox();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchTestTypeName = new System.Windows.Forms.TextBox();
            this.lblSelectDateAndTime = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnClearAllTests = new System.Windows.Forms.Button();
            this.lbAllTestIds = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSUBURBAN_DIAGNOSTICS = new System.Windows.Forms.Label();
            this.lblPANELS_AND_PROFILES = new System.Windows.Forms.Label();
            this.lblNIDAN_PATHOLOGY_LAB = new System.Windows.Forms.Label();
            this.lbSUBURBAN_DIAGNOSTICS = new System.Windows.Forms.ListBox();
            this.lbPANELS_AND_PROFILES = new System.Windows.Forms.ListBox();
            this.lbNIDAN_PATHOLOGY_LAB = new System.Windows.Forms.ListBox();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnSave = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.lblTotalCharges = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.lbAllTestNames);
            this.pnlMiddle.Controls.Add(this.lbSearch);
            this.pnlMiddle.Controls.Add(this.dtpAddedOn);
            this.pnlMiddle.Controls.Add(this.label8);
            this.pnlMiddle.Controls.Add(this.txtSearchTestTypeName);
            this.pnlMiddle.Controls.Add(this.lblSelectDateAndTime);
            this.pnlMiddle.Controls.Add(this.txtSearch);
            this.pnlMiddle.Controls.Add(this.btnClearAllTests);
            this.pnlMiddle.Controls.Add(this.lbAllTestIds);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.label2);
            this.pnlMiddle.Controls.Add(this.dataGridView2);
            this.pnlMiddle.Controls.Add(this.treeView1);
            this.pnlMiddle.Controls.Add(this.panel1);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.label7);
            this.pnlMiddle.Controls.Add(this.lblTotalCharges);
            this.pnlMiddle.Controls.Add(this.lblTotal);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1008, 553);
            this.pnlMiddle.TabIndex = 0;
            // 
            // lbAllTestNames
            // 
            this.lbAllTestNames.FormattingEnabled = true;
            this.lbAllTestNames.HorizontalScrollbar = true;
            this.lbAllTestNames.ItemHeight = 19;
            this.lbAllTestNames.Location = new System.Drawing.Point(406, 167);
            this.lbAllTestNames.Name = "lbAllTestNames";
            this.lbAllTestNames.Size = new System.Drawing.Size(439, 308);
            this.lbAllTestNames.TabIndex = 182;
            // 
            // lbSearch
            // 
            this.lbSearch.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSearch.FormattingEnabled = true;
            this.lbSearch.Location = new System.Drawing.Point(16, 60);
            this.lbSearch.Name = "lbSearch";
            this.lbSearch.ScrollAlwaysVisible = true;
            this.lbSearch.Size = new System.Drawing.Size(372, 95);
            this.lbSearch.TabIndex = 175;
            this.lbSearch.SelectedIndexChanged += new System.EventHandler(this.lbSearch_SelectedIndexChanged);
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(211, 501);
            this.dtpAddedOn.Name = "dtpAddedOn";
            this.dtpAddedOn.Size = new System.Drawing.Size(177, 23);
            this.dtpAddedOn.TabIndex = 159;
            this.dtpAddedOn.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 13);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(177, 23);
            this.label8.TabIndex = 174;
            this.label8.Text = "Search Test Type Here";
            // 
            // txtSearchTestTypeName
            // 
            this.txtSearchTestTypeName.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchTestTypeName.Location = new System.Drawing.Point(211, 39);
            this.txtSearchTestTypeName.Name = "txtSearchTestTypeName";
            this.txtSearchTestTypeName.Size = new System.Drawing.Size(176, 21);
            this.txtSearchTestTypeName.TabIndex = 173;
            // 
            // lblSelectDateAndTime
            // 
            this.lblSelectDateAndTime.AutoSize = true;
            this.lblSelectDateAndTime.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectDateAndTime.Location = new System.Drawing.Point(118, 501);
            this.lblSelectDateAndTime.Name = "lblSelectDateAndTime";
            this.lblSelectDateAndTime.Size = new System.Drawing.Size(87, 23);
            this.lblSelectDateAndTime.TabIndex = 158;
            this.lblSelectDateAndTime.Text = "Added On";
            this.lblSelectDateAndTime.Visible = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(16, 39);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(176, 21);
            this.txtSearch.TabIndex = 172;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // btnClearAllTests
            // 
            this.btnClearAllTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAllTests.Location = new System.Drawing.Point(16, 167);
            this.btnClearAllTests.Name = "btnClearAllTests";
            this.btnClearAllTests.Size = new System.Drawing.Size(373, 34);
            this.btnClearAllTests.TabIndex = 156;
            this.btnClearAllTests.Text = "Clear All Tests";
            this.btnClearAllTests.UseVisualStyleBackColor = true;
            this.btnClearAllTests.Click += new System.EventHandler(this.btnClearAllTests_Click);
            // 
            // lbAllTestIds
            // 
            this.lbAllTestIds.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbAllTestIds.FormattingEnabled = true;
            this.lbAllTestIds.ItemHeight = 19;
            this.lbAllTestIds.Location = new System.Drawing.Point(852, 283);
            this.lbAllTestIds.Name = "lbAllTestIds";
            this.lbAllTestIds.Size = new System.Drawing.Size(125, 38);
            this.lbAllTestIds.TabIndex = 154;
            this.lbAllTestIds.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(851, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 23);
            this.label5.TabIndex = 142;
            this.label5.Text = "All Lab Test Ids";
            this.label5.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(855, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(138, 23);
            this.label2.TabIndex = 141;
            this.label2.Text = "Test Information";
            this.label2.Visible = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(930, 182);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.Size = new System.Drawing.Size(63, 74);
            this.dataGridView2.TabIndex = 140;
            this.dataGridView2.Visible = false;
            // 
            // treeView1
            // 
            this.treeView1.CheckBoxes = true;
            this.treeView1.Location = new System.Drawing.Point(15, 207);
            this.treeView1.Name = "treeView1";
            this.treeView1.Size = new System.Drawing.Size(373, 268);
            this.treeView1.TabIndex = 0;
            this.treeView1.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterCheck);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.DarkGray;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblSUBURBAN_DIAGNOSTICS);
            this.panel1.Controls.Add(this.lblPANELS_AND_PROFILES);
            this.panel1.Controls.Add(this.lblNIDAN_PATHOLOGY_LAB);
            this.panel1.Controls.Add(this.lbSUBURBAN_DIAGNOSTICS);
            this.panel1.Controls.Add(this.lbPANELS_AND_PROFILES);
            this.panel1.Controls.Add(this.lbNIDAN_PATHOLOGY_LAB);
            this.panel1.Location = new System.Drawing.Point(942, 351);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(35, 76);
            this.panel1.TabIndex = 139;
            this.panel1.Visible = false;
            // 
            // lblSUBURBAN_DIAGNOSTICS
            // 
            this.lblSUBURBAN_DIAGNOSTICS.AutoSize = true;
            this.lblSUBURBAN_DIAGNOSTICS.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSUBURBAN_DIAGNOSTICS.Location = new System.Drawing.Point(280, 3);
            this.lblSUBURBAN_DIAGNOSTICS.Name = "lblSUBURBAN_DIAGNOSTICS";
            this.lblSUBURBAN_DIAGNOSTICS.Size = new System.Drawing.Size(144, 15);
            this.lblSUBURBAN_DIAGNOSTICS.TabIndex = 149;
            this.lblSUBURBAN_DIAGNOSTICS.Text = "SUBURBAN DIAGNOSTICS ";
            this.lblSUBURBAN_DIAGNOSTICS.Visible = false;
            // 
            // lblPANELS_AND_PROFILES
            // 
            this.lblPANELS_AND_PROFILES.AutoSize = true;
            this.lblPANELS_AND_PROFILES.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPANELS_AND_PROFILES.Location = new System.Drawing.Point(151, 3);
            this.lblPANELS_AND_PROFILES.Name = "lblPANELS_AND_PROFILES";
            this.lblPANELS_AND_PROFILES.Size = new System.Drawing.Size(124, 15);
            this.lblPANELS_AND_PROFILES.TabIndex = 148;
            this.lblPANELS_AND_PROFILES.Text = "PANELS AND PROFILES";
            this.lblPANELS_AND_PROFILES.Visible = false;
            // 
            // lblNIDAN_PATHOLOGY_LAB
            // 
            this.lblNIDAN_PATHOLOGY_LAB.AutoSize = true;
            this.lblNIDAN_PATHOLOGY_LAB.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNIDAN_PATHOLOGY_LAB.Location = new System.Drawing.Point(7, 3);
            this.lblNIDAN_PATHOLOGY_LAB.Name = "lblNIDAN_PATHOLOGY_LAB";
            this.lblNIDAN_PATHOLOGY_LAB.Size = new System.Drawing.Size(134, 15);
            this.lblNIDAN_PATHOLOGY_LAB.TabIndex = 147;
            this.lblNIDAN_PATHOLOGY_LAB.Text = "INIDAN PATHOLOGY LAB";
            this.lblNIDAN_PATHOLOGY_LAB.Visible = false;
            // 
            // lbSUBURBAN_DIAGNOSTICS
            // 
            this.lbSUBURBAN_DIAGNOSTICS.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSUBURBAN_DIAGNOSTICS.FormattingEnabled = true;
            this.lbSUBURBAN_DIAGNOSTICS.ItemHeight = 15;
            this.lbSUBURBAN_DIAGNOSTICS.Location = new System.Drawing.Point(290, 17);
            this.lbSUBURBAN_DIAGNOSTICS.Name = "lbSUBURBAN_DIAGNOSTICS";
            this.lbSUBURBAN_DIAGNOSTICS.Size = new System.Drawing.Size(121, 199);
            this.lbSUBURBAN_DIAGNOSTICS.TabIndex = 142;
            this.lbSUBURBAN_DIAGNOSTICS.Visible = false;
            // 
            // lbPANELS_AND_PROFILES
            // 
            this.lbPANELS_AND_PROFILES.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPANELS_AND_PROFILES.FormattingEnabled = true;
            this.lbPANELS_AND_PROFILES.ItemHeight = 15;
            this.lbPANELS_AND_PROFILES.Location = new System.Drawing.Point(152, 17);
            this.lbPANELS_AND_PROFILES.Name = "lbPANELS_AND_PROFILES";
            this.lbPANELS_AND_PROFILES.Size = new System.Drawing.Size(121, 199);
            this.lbPANELS_AND_PROFILES.TabIndex = 141;
            this.lbPANELS_AND_PROFILES.Visible = false;
            // 
            // lbNIDAN_PATHOLOGY_LAB
            // 
            this.lbNIDAN_PATHOLOGY_LAB.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNIDAN_PATHOLOGY_LAB.FormattingEnabled = true;
            this.lbNIDAN_PATHOLOGY_LAB.ItemHeight = 15;
            this.lbNIDAN_PATHOLOGY_LAB.Location = new System.Drawing.Point(12, 17);
            this.lbNIDAN_PATHOLOGY_LAB.Name = "lbNIDAN_PATHOLOGY_LAB";
            this.lbNIDAN_PATHOLOGY_LAB.Size = new System.Drawing.Size(121, 199);
            this.lbNIDAN_PATHOLOGY_LAB.TabIndex = 140;
            this.lbNIDAN_PATHOLOGY_LAB.Visible = false;
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(401, 39);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(163, 23);
            this.lblPatientInformation.TabIndex = 138;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(405, 65);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(588, 88);
            this.dataGridView1.TabIndex = 137;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(420, 519);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(478, 493);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(33, 23);
            this.label7.TabIndex = 135;
            this.label7.Text = "Rs.";
            // 
            // lblTotalCharges
            // 
            this.lblTotalCharges.AutoSize = true;
            this.lblTotalCharges.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCharges.ForeColor = System.Drawing.Color.Red;
            this.lblTotalCharges.Location = new System.Drawing.Point(506, 493);
            this.lblTotalCharges.Name = "lblTotalCharges";
            this.lblTotalCharges.Size = new System.Drawing.Size(20, 23);
            this.lblTotalCharges.TabIndex = 134;
            this.lblTotalCharges.Text = "0";
            this.lblTotalCharges.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(438, 493);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(46, 23);
            this.lblTotal.TabIndex = 133;
            this.lblTotal.Text = "Total";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(510, 519);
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
            this.label1.Location = new System.Drawing.Point(11, 490);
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
            this.pnlTop.Controls.Add(this.label4);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1008, 30);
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
            this.label4.Text = "Lab Test";
            // 
            // frmLabTestForIPD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(1008, 603);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(8, 118);
            this.Name = "frmLabTestForIPD";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmLabTestForIPD_Load);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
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
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTotalCharges;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ListBox lbPANELS_AND_PROFILES;
        private System.Windows.Forms.ListBox lbNIDAN_PATHOLOGY_LAB;
        private System.Windows.Forms.Label lblPANELS_AND_PROFILES;
        private System.Windows.Forms.Label lblNIDAN_PATHOLOGY_LAB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.ListBox lbAllTestIds;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnClearAllTests;
        private System.Windows.Forms.Label lblSelectDateAndTime;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.ListBox lbSearch;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSearchTestTypeName;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSUBURBAN_DIAGNOSTICS;
        private System.Windows.Forms.ListBox lbSUBURBAN_DIAGNOSTICS;
        private System.Windows.Forms.ListBox lbAllTestNames;
    }
}
namespace SpecalistHospitalSystem
{
    partial class frmPrint_Reprot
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrint_Reprot));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.lblToCallEntry = new System.Windows.Forms.Label();
            this.dtpToDateCallEntry = new System.Windows.Forms.DateTimePicker();
            this.btnRefreshForMedicalCamp = new System.Windows.Forms.Button();
            this.btnSearchForMedicalCamp = new System.Windows.Forms.Button();
            this.cmbSearchByForMedicalCamp = new System.Windows.Forms.ComboBox();
            this.lblSearchCriteriaForMedicalCamp = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dtpFromDateCallEntry = new System.Windows.Forms.DateTimePicker();
            this.cmbSearch_Doctor = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbSearchBy = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.lblToCallEntry);
            this.pnlMiddle.Controls.Add(this.dtpToDateCallEntry);
            this.pnlMiddle.Controls.Add(this.btnRefreshForMedicalCamp);
            this.pnlMiddle.Controls.Add(this.btnSearchForMedicalCamp);
            this.pnlMiddle.Controls.Add(this.cmbSearchByForMedicalCamp);
            this.pnlMiddle.Controls.Add(this.lblSearchCriteriaForMedicalCamp);
            this.pnlMiddle.Controls.Add(this.txtLocation);
            this.pnlMiddle.Controls.Add(this.lblTo);
            this.pnlMiddle.Controls.Add(this.dtpToDate);
            this.pnlMiddle.Controls.Add(this.dtpFromDate);
            this.pnlMiddle.Controls.Add(this.btnRefresh);
            this.pnlMiddle.Controls.Add(this.dtpFromDateCallEntry);
            this.pnlMiddle.Controls.Add(this.cmbSearch_Doctor);
            this.pnlMiddle.Controls.Add(this.lblSearch);
            this.pnlMiddle.Controls.Add(this.cmbSearchBy);
            this.pnlMiddle.Controls.Add(this.btnSearch);
            this.pnlMiddle.Controls.Add(this.btnPrint);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.dataGridView1);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1008, 553);
            this.pnlMiddle.TabIndex = 0;
            // 
            // lblToCallEntry
            // 
            this.lblToCallEntry.AutoSize = true;
            this.lblToCallEntry.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToCallEntry.Location = new System.Drawing.Point(541, 57);
            this.lblToCallEntry.Name = "lblToCallEntry";
            this.lblToCallEntry.Size = new System.Drawing.Size(27, 23);
            this.lblToCallEntry.TabIndex = 2;
            this.lblToCallEntry.Text = "To";
            // 
            // dtpToDateCallEntry
            // 
            this.dtpToDateCallEntry.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpToDateCallEntry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDateCallEntry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDateCallEntry.Location = new System.Drawing.Point(574, 55);
            this.dtpToDateCallEntry.Name = "dtpToDateCallEntry";
            this.dtpToDateCallEntry.Size = new System.Drawing.Size(91, 23);
            this.dtpToDateCallEntry.TabIndex = 3;
            this.dtpToDateCallEntry.Visible = false;
            // 
            // btnRefreshForMedicalCamp
            // 
            this.btnRefreshForMedicalCamp.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshForMedicalCamp.Image = global::SpecalistHospitalSystem.Properties.Resources.Refresh34;
            this.btnRefreshForMedicalCamp.Location = new System.Drawing.Point(810, 111);
            this.btnRefreshForMedicalCamp.Name = "btnRefreshForMedicalCamp";
            this.btnRefreshForMedicalCamp.Size = new System.Drawing.Size(23, 27);
            this.btnRefreshForMedicalCamp.TabIndex = 10;
            this.btnRefreshForMedicalCamp.UseVisualStyleBackColor = true;
            this.btnRefreshForMedicalCamp.Click += new System.EventHandler(this.btnRefreshForMedicalCamp_Click);
            // 
            // btnSearchForMedicalCamp
            // 
            this.btnSearchForMedicalCamp.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchForMedicalCamp.Image = global::SpecalistHospitalSystem.Properties.Resources.button_search_icon;
            this.btnSearchForMedicalCamp.Location = new System.Drawing.Point(780, 112);
            this.btnSearchForMedicalCamp.Name = "btnSearchForMedicalCamp";
            this.btnSearchForMedicalCamp.Size = new System.Drawing.Size(24, 26);
            this.btnSearchForMedicalCamp.TabIndex = 9;
            this.btnSearchForMedicalCamp.UseVisualStyleBackColor = true;
            this.btnSearchForMedicalCamp.Click += new System.EventHandler(this.btnSearchForMedicalCamp_Click);
            // 
            // cmbSearchByForMedicalCamp
            // 
            this.cmbSearchByForMedicalCamp.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearchByForMedicalCamp.FormattingEnabled = true;
            this.cmbSearchByForMedicalCamp.Items.AddRange(new object[] {
            "By Camp Date",
            "By Camp Location"});
            this.cmbSearchByForMedicalCamp.Location = new System.Drawing.Point(290, 115);
            this.cmbSearchByForMedicalCamp.Name = "cmbSearchByForMedicalCamp";
            this.cmbSearchByForMedicalCamp.Size = new System.Drawing.Size(154, 23);
            this.cmbSearchByForMedicalCamp.TabIndex = 6;
            this.cmbSearchByForMedicalCamp.Text = "Select";
            this.cmbSearchByForMedicalCamp.SelectedIndexChanged += new System.EventHandler(this.cmbSearchByForMedicalCamp_SelectedIndexChanged);
            // 
            // lblSearchCriteriaForMedicalCamp
            // 
            this.lblSearchCriteriaForMedicalCamp.AutoSize = true;
            this.lblSearchCriteriaForMedicalCamp.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchCriteriaForMedicalCamp.Location = new System.Drawing.Point(162, 115);
            this.lblSearchCriteriaForMedicalCamp.Name = "lblSearchCriteriaForMedicalCamp";
            this.lblSearchCriteriaForMedicalCamp.Size = new System.Drawing.Size(122, 23);
            this.lblSearchCriteriaForMedicalCamp.TabIndex = 204;
            this.lblSearchCriteriaForMedicalCamp.Text = "Search Criteria";
            // 
            // txtLocation
            // 
            this.txtLocation.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLocation.Location = new System.Drawing.Point(450, 115);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(324, 23);
            this.txtLocation.TabIndex = 8;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.Location = new System.Drawing.Point(585, 115);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(27, 23);
            this.lblTo.TabIndex = 202;
            this.lblTo.Text = "To";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToDate.Location = new System.Drawing.Point(618, 115);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(129, 23);
            this.dtpToDate.TabIndex = 201;
            this.dtpToDate.Visible = false;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpFromDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDate.Location = new System.Drawing.Point(450, 115);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(129, 23);
            this.dtpFromDate.TabIndex = 200;
            this.dtpFromDate.Visible = false;
            this.dtpFromDate.ValueChanged += new System.EventHandler(this.dtpFromDate_ValueChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Image = global::SpecalistHospitalSystem.Properties.Resources.Refresh34;
            this.btnRefresh.Location = new System.Drawing.Point(738, 54);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(23, 27);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dtpFromDateCallEntry
            // 
            this.dtpFromDateCallEntry.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpFromDateCallEntry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFromDateCallEntry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFromDateCallEntry.Location = new System.Drawing.Point(450, 56);
            this.dtpFromDateCallEntry.Name = "dtpFromDateCallEntry";
            this.dtpFromDateCallEntry.Size = new System.Drawing.Size(91, 23);
            this.dtpFromDateCallEntry.TabIndex = 1;
            this.dtpFromDateCallEntry.Visible = false;
            // 
            // cmbSearch_Doctor
            // 
            this.cmbSearch_Doctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearch_Doctor.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearch_Doctor.FormattingEnabled = true;
            this.cmbSearch_Doctor.Location = new System.Drawing.Point(450, 55);
            this.cmbSearch_Doctor.Name = "cmbSearch_Doctor";
            this.cmbSearch_Doctor.Size = new System.Drawing.Size(252, 26);
            this.cmbSearch_Doctor.TabIndex = 196;
            this.cmbSearch_Doctor.Visible = false;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(162, 57);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(122, 23);
            this.lblSearch.TabIndex = 195;
            this.lblSearch.Text = "Search Criteria";
            // 
            // cmbSearchBy
            // 
            this.cmbSearchBy.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSearchBy.FormattingEnabled = true;
            this.cmbSearchBy.Items.AddRange(new object[] {
            "By Doctor Name",
            "By Date"});
            this.cmbSearchBy.Location = new System.Drawing.Point(290, 57);
            this.cmbSearchBy.Name = "cmbSearchBy";
            this.cmbSearchBy.Size = new System.Drawing.Size(154, 23);
            this.cmbSearchBy.TabIndex = 0;
            this.cmbSearchBy.Text = "Select";
            this.cmbSearchBy.SelectedIndexChanged += new System.EventHandler(this.cmbSearchBy_SelectedIndexChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Image = global::SpecalistHospitalSystem.Properties.Resources.button_search_icon;
            this.btnSearch.Location = new System.Drawing.Point(708, 55);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(24, 26);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPrint.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(825, 513);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(83, 34);
            this.btnPrint.TabIndex = 12;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(914, 513);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 13;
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
            this.dataGridView1.Location = new System.Drawing.Point(16, 162);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(981, 345);
            this.dataGridView1.TabIndex = 11;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(13, 93);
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
            this.pnlTop.Controls.Add(this.lblHeading);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1008, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // lblHeading
            // 
            this.lblHeading.BackColor = System.Drawing.Color.Transparent;
            this.lblHeading.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(7, 3);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(211, 27);
            this.lblHeading.TabIndex = 14;
            this.lblHeading.Text = "Search Call Entry";
            // 
            // frmPrint_Reprot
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
            this.Name = "frmPrint_Reprot";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Master";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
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
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.ComboBox cmbSearch_Doctor;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.ComboBox cmbSearchBy;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DateTimePicker dtpFromDateCallEntry;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblSearchCriteriaForMedicalCamp;
        private System.Windows.Forms.ComboBox cmbSearchByForMedicalCamp;
        private System.Windows.Forms.Button btnRefreshForMedicalCamp;
        private System.Windows.Forms.Button btnSearchForMedicalCamp;
        private System.Windows.Forms.Label lblToCallEntry;
        private System.Windows.Forms.DateTimePicker dtpToDateCallEntry;
    }
}
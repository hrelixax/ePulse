namespace SpecalistHospitalSystem
{
    partial class frmAddAvice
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
            this.label1 = new System.Windows.Forms.Label();
            this.DGVPatientIntro = new System.Windows.Forms.DataGridView();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.lblAddedOn = new System.Windows.Forms.Label();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.DGVTests = new System.Windows.Forms.DataGridView();
            this.Assign = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAssignTests = new System.Windows.Forms.Label();
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVTests)).BeginInit();
            this.pnlMiddle.SuspendLayout();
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
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1348, 37);
            this.pnlTop.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(13, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(272, 33);
            this.label4.TabIndex = 13;
            this.label4.Text = "Add Advice";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(17, 18);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1309, 2);
            this.label1.TabIndex = 13;
            // 
            // DGVPatientIntro
            // 
            this.DGVPatientIntro.AllowUserToAddRows = false;
            this.DGVPatientIntro.AllowUserToDeleteRows = false;
            this.DGVPatientIntro.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DGVPatientIntro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVPatientIntro.Location = new System.Drawing.Point(23, 71);
            this.DGVPatientIntro.Margin = new System.Windows.Forms.Padding(4);
            this.DGVPatientIntro.Name = "DGVPatientIntro";
            this.DGVPatientIntro.ReadOnly = true;
            this.DGVPatientIntro.Size = new System.Drawing.Size(1307, 111);
            this.DGVPatientIntro.TabIndex = 137;
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(17, 41);
            this.lblPatientInformation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientInformation.Name = "lblPatientInformation";
            this.lblPatientInformation.Size = new System.Drawing.Size(203, 29);
            this.lblPatientInformation.TabIndex = 138;
            this.lblPatientInformation.Text = "Patient Information";
            // 
            // lblAddedOn
            // 
            this.lblAddedOn.AutoSize = true;
            this.lblAddedOn.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddedOn.Location = new System.Drawing.Point(17, 646);
            this.lblAddedOn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddedOn.Name = "lblAddedOn";
            this.lblAddedOn.Size = new System.Drawing.Size(112, 29);
            this.lblAddedOn.TabIndex = 166;
            this.lblAddedOn.Text = "Added On";
            this.lblAddedOn.Visible = false;
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(143, 650);
            this.dtpAddedOn.Margin = new System.Windows.Forms.Padding(4);
            this.dtpAddedOn.Name = "dtpAddedOn";
            this.dtpAddedOn.Size = new System.Drawing.Size(113, 27);
            this.dtpAddedOn.TabIndex = 165;
            this.dtpAddedOn.Value = new System.DateTime(2012, 1, 10, 0, 0, 0, 0);
            this.dtpAddedOn.Visible = false;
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
            this.Column1});
            this.DGVTests.Location = new System.Drawing.Point(19, 237);
            this.DGVTests.Margin = new System.Windows.Forms.Padding(4);
            this.DGVTests.Name = "DGVTests";
            this.DGVTests.Size = new System.Drawing.Size(1307, 334);
            this.DGVTests.TabIndex = 167;
            this.DGVTests.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVTests_CellContentClick);
            // 
            // Assign
            // 
            this.Assign.HeaderText = "Assign";
            this.Assign.Name = "Assign";
            this.Assign.Width = 69;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.Width = 52;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Name";
            this.Column1.HeaderText = "Message";
            this.Column1.Name = "Column1";
            this.Column1.Width = 107;
            // 
            // lblAssignTests
            // 
            this.lblAssignTests.AutoSize = true;
            this.lblAssignTests.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssignTests.Location = new System.Drawing.Point(18, 204);
            this.lblAssignTests.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAssignTests.Name = "lblAssignTests";
            this.lblAssignTests.Size = new System.Drawing.Size(181, 29);
            this.lblAssignTests.TabIndex = 168;
            this.lblAssignTests.Text = "Advice To Patient";
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.btnSave);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.lblAssignTests);
            this.pnlMiddle.Controls.Add(this.DGVTests);
            this.pnlMiddle.Controls.Add(this.dtpAddedOn);
            this.pnlMiddle.Controls.Add(this.lblAddedOn);
            this.pnlMiddle.Controls.Add(this.lblPatientInformation);
            this.pnlMiddle.Controls.Add(this.DGVPatientIntro);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 37);
            this.pnlMiddle.Margin = new System.Windows.Forms.Padding(4);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1348, 709);
            this.pnlMiddle.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(844, 633);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(231, 42);
            this.btnSave.TabIndex = 170;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(1095, 633);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(231, 42);
            this.btnExit.TabIndex = 169;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // frmAddAvice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1348, 746);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmAddAvice";
            this.Text = "frmAddAvice";
            this.Load += new System.EventHandler(this.frmAddAvice_Load);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGVPatientIntro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DGVTests)).EndInit();
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGVPatientIntro;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.Label lblAddedOn;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.DataGridView DGVTests;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Assign;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.Label lblAssignTests;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
    }
}
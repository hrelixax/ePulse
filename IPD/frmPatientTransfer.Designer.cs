namespace SpecalistHospitalSystem
{
    partial class frmPatientTransfer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPatientTransfer));
            this.lblRemark = new System.Windows.Forms.Panel();
            this.lblSelectDate = new System.Windows.Forms.Label();
            this.dtpAddedOn = new System.Windows.Forms.DateTimePicker();
            this.txtOldRoomSegment = new System.Windows.Forms.TextBox();
            this.lblNewBedNo = new System.Windows.Forms.Label();
            this.txtOldBedNo = new System.Windows.Forms.TextBox();
            this.lblOldRoomSegment = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbNewBedNo = new System.Windows.Forms.ComboBox();
            this.lblOldBedNo = new System.Windows.Forms.Label();
            this.lblNewRoomSegment = new System.Windows.Forms.Label();
            this.cmbNewRoomSegment = new System.Windows.Forms.ComboBox();
            this.lblPatientInformation = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblFillOPD = new System.Windows.Forms.Label();
            this.lblRemark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRemark
            // 
            this.lblRemark.BackColor = System.Drawing.Color.White;
            this.lblRemark.Controls.Add(this.lblSelectDate);
            this.lblRemark.Controls.Add(this.dtpAddedOn);
            this.lblRemark.Controls.Add(this.txtOldRoomSegment);
            this.lblRemark.Controls.Add(this.lblNewBedNo);
            this.lblRemark.Controls.Add(this.txtOldBedNo);
            this.lblRemark.Controls.Add(this.lblOldRoomSegment);
            this.lblRemark.Controls.Add(this.btnExit);
            this.lblRemark.Controls.Add(this.btnSave);
            this.lblRemark.Controls.Add(this.label2);
            this.lblRemark.Controls.Add(this.cmbNewBedNo);
            this.lblRemark.Controls.Add(this.lblOldBedNo);
            this.lblRemark.Controls.Add(this.lblNewRoomSegment);
            this.lblRemark.Controls.Add(this.cmbNewRoomSegment);
            this.lblRemark.Controls.Add(this.lblPatientInformation);
            this.lblRemark.Controls.Add(this.dataGridView1);
            this.lblRemark.Controls.Add(this.label1);
            this.lblRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemark.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemark.Location = new System.Drawing.Point(0, 30);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(1008, 553);
            this.lblRemark.TabIndex = 0;
            // 
            // lblSelectDate
            // 
            this.lblSelectDate.AutoSize = true;
            this.lblSelectDate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectDate.Location = new System.Drawing.Point(393, 54);
            this.lblSelectDate.Name = "lblSelectDate";
            this.lblSelectDate.Size = new System.Drawing.Size(95, 23);
            this.lblSelectDate.TabIndex = 151;
            this.lblSelectDate.Text = "Select Date";
            this.lblSelectDate.Visible = false;
            // 
            // dtpAddedOn
            // 
            this.dtpAddedOn.CustomFormat = "dd/MM/yyyy hh:mm:ss tt";
            this.dtpAddedOn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAddedOn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddedOn.Location = new System.Drawing.Point(506, 54);
            this.dtpAddedOn.Name = "dtpAddedOn";
            this.dtpAddedOn.Size = new System.Drawing.Size(196, 23);
            this.dtpAddedOn.TabIndex = 150;
            this.dtpAddedOn.Value = new System.DateTime(2012, 7, 30, 0, 0, 0, 0);
            this.dtpAddedOn.Visible = false;
            // 
            // txtOldRoomSegment
            // 
            this.txtOldRoomSegment.Enabled = false;
            this.txtOldRoomSegment.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOldRoomSegment.Location = new System.Drawing.Point(302, 255);
            this.txtOldRoomSegment.Name = "txtOldRoomSegment";
            this.txtOldRoomSegment.Size = new System.Drawing.Size(160, 23);
            this.txtOldRoomSegment.TabIndex = 1;
            // 
            // lblNewBedNo
            // 
            this.lblNewBedNo.AutoSize = true;
            this.lblNewBedNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewBedNo.Location = new System.Drawing.Point(543, 299);
            this.lblNewBedNo.Name = "lblNewBedNo";
            this.lblNewBedNo.Size = new System.Drawing.Size(109, 23);
            this.lblNewBedNo.TabIndex = 149;
            this.lblNewBedNo.Text = "New Bed No.";
            // 
            // txtOldBedNo
            // 
            this.txtOldBedNo.Enabled = false;
            this.txtOldBedNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOldBedNo.Location = new System.Drawing.Point(302, 296);
            this.txtOldBedNo.Name = "txtOldBedNo";
            this.txtOldBedNo.Size = new System.Drawing.Size(160, 23);
            this.txtOldBedNo.TabIndex = 148;
            // 
            // lblOldRoomSegment
            // 
            this.lblOldRoomSegment.AutoSize = true;
            this.lblOldRoomSegment.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOldRoomSegment.Location = new System.Drawing.Point(139, 251);
            this.lblOldRoomSegment.Name = "lblOldRoomSegment";
            this.lblOldRoomSegment.Size = new System.Drawing.Size(157, 23);
            this.lblOldRoomSegment.TabIndex = 146;
            this.lblOldRoomSegment.Text = "Old Room Segment";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(738, 355);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(649, 355);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label2.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label2.Location = new System.Drawing.Point(92, 351);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(813, 1);
            this.label2.TabIndex = 145;
            // 
            // cmbNewBedNo
            // 
            this.cmbNewBedNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbNewBedNo.FormattingEnabled = true;
            this.cmbNewBedNo.Location = new System.Drawing.Point(661, 299);
            this.cmbNewBedNo.Name = "cmbNewBedNo";
            this.cmbNewBedNo.Size = new System.Drawing.Size(160, 23);
            this.cmbNewBedNo.TabIndex = 3;
            // 
            // lblOldBedNo
            // 
            this.lblOldBedNo.AutoSize = true;
            this.lblOldBedNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOldBedNo.Location = new System.Drawing.Point(195, 296);
            this.lblOldBedNo.Name = "lblOldBedNo";
            this.lblOldBedNo.Size = new System.Drawing.Size(101, 23);
            this.lblOldBedNo.TabIndex = 136;
            this.lblOldBedNo.Text = "Old Bed No.";
            // 
            // lblNewRoomSegment
            // 
            this.lblNewRoomSegment.AutoSize = true;
            this.lblNewRoomSegment.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewRoomSegment.Location = new System.Drawing.Point(479, 251);
            this.lblNewRoomSegment.Name = "lblNewRoomSegment";
            this.lblNewRoomSegment.Size = new System.Drawing.Size(165, 23);
            this.lblNewRoomSegment.TabIndex = 135;
            this.lblNewRoomSegment.Text = "New Room Segment";
            // 
            // cmbNewRoomSegment
            // 
            this.cmbNewRoomSegment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewRoomSegment.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbNewRoomSegment.FormattingEnabled = true;
            this.cmbNewRoomSegment.Location = new System.Drawing.Point(662, 251);
            this.cmbNewRoomSegment.Name = "cmbNewRoomSegment";
            this.cmbNewRoomSegment.Size = new System.Drawing.Size(160, 23);
            this.cmbNewRoomSegment.TabIndex = 1;
            this.cmbNewRoomSegment.SelectedIndexChanged += new System.EventHandler(this.cmbNewRoomSegment_SelectedIndexChanged);
            // 
            // lblPatientInformation
            // 
            this.lblPatientInformation.AutoSize = true;
            this.lblPatientInformation.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientInformation.Location = new System.Drawing.Point(54, 128);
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
            this.dataGridView1.Location = new System.Drawing.Point(58, 155);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(899, 70);
            this.dataGridView1.TabIndex = 0;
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
            this.lblFillOPD.Location = new System.Drawing.Point(7, 1);
            this.lblFillOPD.Name = "lblFillOPD";
            this.lblFillOPD.Size = new System.Drawing.Size(183, 27);
            this.lblFillOPD.TabIndex = 14;
            this.lblFillOPD.Text = "Patient Transfer";
            // 
            // frmPatientTransfer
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
            this.Name = "frmPatientTransfer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPD";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmPatientTransfer_Load);
            this.lblRemark.ResumeLayout(false);
            this.lblRemark.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel lblRemark;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFillOPD;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblPatientInformation;
        private System.Windows.Forms.Label lblNewRoomSegment;
        private System.Windows.Forms.ComboBox cmbNewRoomSegment;
        private System.Windows.Forms.ComboBox cmbNewBedNo;
        private System.Windows.Forms.Label lblOldBedNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblOldRoomSegment;
        private System.Windows.Forms.TextBox txtOldBedNo;
        private System.Windows.Forms.Label lblNewBedNo;
        private System.Windows.Forms.TextBox txtOldRoomSegment;
        private System.Windows.Forms.DateTimePicker dtpAddedOn;
        private System.Windows.Forms.Label lblSelectDate;
    }
}
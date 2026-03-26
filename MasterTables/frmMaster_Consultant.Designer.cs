namespace SpecalistHospitalSystem
{
    partial class frmMaster_Consultant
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMaster_Consultant));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.btnPrintAll = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnShiftToConsultantNames = new System.Windows.Forms.Button();
            this.lbConsultantNames = new System.Windows.Forms.ListBox();
            this.lbEmployeeNames = new System.Windows.Forms.ListBox();
            this.lblConsultantNames = new System.Windows.Forms.Label();
            this.lblEmployeeNames = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlMiddle.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.White;
            this.pnlMiddle.Controls.Add(this.btnPrintAll);
            this.pnlMiddle.Controls.Add(this.label5);
            this.pnlMiddle.Controls.Add(this.btnShiftToConsultantNames);
            this.pnlMiddle.Controls.Add(this.lbConsultantNames);
            this.pnlMiddle.Controls.Add(this.lbEmployeeNames);
            this.pnlMiddle.Controls.Add(this.lblConsultantNames);
            this.pnlMiddle.Controls.Add(this.lblEmployeeNames);
            this.pnlMiddle.Controls.Add(this.btnExit);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(1008, 553);
            this.pnlMiddle.TabIndex = 0;
            // 
            // btnPrintAll
            // 
            this.btnPrintAll.AccessibleName = "";
            this.btnPrintAll.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintAll.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPrintAll.Location = new System.Drawing.Point(867, 418);
            this.btnPrintAll.Name = "btnPrintAll";
            this.btnPrintAll.Size = new System.Drawing.Size(83, 34);
            this.btnPrintAll.TabIndex = 156;
            this.btnPrintAll.Text = "Print All";
            this.btnPrintAll.UseVisualStyleBackColor = true;
            this.btnPrintAll.Click += new System.EventHandler(this.btnPrintAll_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label5.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label5.Location = new System.Drawing.Point(59, 413);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(891, 2);
            this.label5.TabIndex = 155;
            // 
            // btnShiftToConsultantNames
            // 
            this.btnShiftToConsultantNames.AccessibleName = "";
            this.btnShiftToConsultantNames.Font = new System.Drawing.Font("Calibri", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShiftToConsultantNames.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnShiftToConsultantNames.Location = new System.Drawing.Point(461, 242);
            this.btnShiftToConsultantNames.Name = "btnShiftToConsultantNames";
            this.btnShiftToConsultantNames.Size = new System.Drawing.Size(87, 58);
            this.btnShiftToConsultantNames.TabIndex = 1;
            this.btnShiftToConsultantNames.Text = ">";
            this.btnShiftToConsultantNames.UseVisualStyleBackColor = true;
            this.btnShiftToConsultantNames.Click += new System.EventHandler(this.btnShiftToConsultantNames_Click);
            // 
            // lbConsultantNames
            // 
            this.lbConsultantNames.FormattingEnabled = true;
            this.lbConsultantNames.ItemHeight = 23;
            this.lbConsultantNames.Location = new System.Drawing.Point(554, 138);
            this.lbConsultantNames.Name = "lbConsultantNames";
            this.lbConsultantNames.Size = new System.Drawing.Size(270, 257);
            this.lbConsultantNames.TabIndex = 2;
            // 
            // lbEmployeeNames
            // 
            this.lbEmployeeNames.FormattingEnabled = true;
            this.lbEmployeeNames.ItemHeight = 23;
            this.lbEmployeeNames.Location = new System.Drawing.Point(185, 138);
            this.lbEmployeeNames.Name = "lbEmployeeNames";
            this.lbEmployeeNames.Size = new System.Drawing.Size(270, 257);
            this.lbEmployeeNames.TabIndex = 0;
            // 
            // lblConsultantNames
            // 
            this.lblConsultantNames.AutoSize = true;
            this.lblConsultantNames.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultantNames.Location = new System.Drawing.Point(550, 112);
            this.lblConsultantNames.Name = "lblConsultantNames";
            this.lblConsultantNames.Size = new System.Drawing.Size(150, 23);
            this.lblConsultantNames.TabIndex = 127;
            this.lblConsultantNames.Text = "Consultant Names";
            // 
            // lblEmployeeNames
            // 
            this.lblEmployeeNames.AutoSize = true;
            this.lblEmployeeNames.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeNames.Location = new System.Drawing.Point(181, 112);
            this.lblEmployeeNames.Name = "lblEmployeeNames";
            this.lblEmployeeNames.Size = new System.Drawing.Size(142, 23);
            this.lblEmployeeNames.TabIndex = 126;
            this.lblEmployeeNames.Text = "Employee Names";
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(779, 418);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(13, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(982, 2);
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
            this.label4.Location = new System.Drawing.Point(7, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(211, 27);
            this.label4.TabIndex = 14;
            this.label4.Text = "Master Consultant";
            // 
            // frmMaster_Consultant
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
            this.Name = "frmMaster_Consultant";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Master";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmMaster_Consultant_Load);
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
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
        private System.Windows.Forms.Label lblConsultantNames;
        private System.Windows.Forms.Label lblEmployeeNames;
        private System.Windows.Forms.ListBox lbConsultantNames;
        private System.Windows.Forms.ListBox lbEmployeeNames;
        private System.Windows.Forms.Button btnShiftToConsultantNames;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnPrintAll;
    }
}
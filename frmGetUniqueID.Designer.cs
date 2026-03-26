namespace SpecalistHospitalSystem
{
    partial class frmGetUniqueID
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGetUniqueID));
            this.pnlMiddle = new System.Windows.Forms.Panel();
            this.txtSerialKey = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCheckSerialKey = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnGenerateUniqueID = new System.Windows.Forms.Button();
            this.txtMachineKey = new System.Windows.Forms.TextBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Timer_SystemDateTime = new System.Windows.Forms.Timer(this.components);
            this.pnlMiddle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMiddle
            // 
            this.pnlMiddle.BackColor = System.Drawing.Color.Transparent;
            this.pnlMiddle.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor1;
            this.pnlMiddle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlMiddle.Controls.Add(this.txtSerialKey);
            this.pnlMiddle.Controls.Add(this.label2);
            this.pnlMiddle.Controls.Add(this.label1);
            this.pnlMiddle.Controls.Add(this.btnCheckSerialKey);
            this.pnlMiddle.Controls.Add(this.label3);
            this.pnlMiddle.Controls.Add(this.pictureBox1);
            this.pnlMiddle.Controls.Add(this.btnCancel);
            this.pnlMiddle.Controls.Add(this.btnGenerateUniqueID);
            this.pnlMiddle.Controls.Add(this.txtMachineKey);
            this.pnlMiddle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMiddle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMiddle.Location = new System.Drawing.Point(0, 30);
            this.pnlMiddle.Name = "pnlMiddle";
            this.pnlMiddle.Size = new System.Drawing.Size(481, 213);
            this.pnlMiddle.TabIndex = 0;
            // 
            // txtSerialKey
            // 
            this.txtSerialKey.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtSerialKey.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtSerialKey.BackColor = System.Drawing.Color.LightSkyBlue;
            this.txtSerialKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSerialKey.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSerialKey.ForeColor = System.Drawing.Color.Black;
            this.txtSerialKey.Location = new System.Drawing.Point(267, 72);
            this.txtSerialKey.Name = "txtSerialKey";
            this.txtSerialKey.Size = new System.Drawing.Size(202, 27);
            this.txtSerialKey.TabIndex = 123;
            this.txtSerialKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(174, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 28);
            this.label2.TabIndex = 122;
            this.label2.Text = "Serial Key";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(174, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 28);
            this.label1.TabIndex = 15;
            this.label1.Text = "Unique ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCheckSerialKey
            // 
            this.btnCheckSerialKey.BackColor = System.Drawing.Color.Transparent;
            this.btnCheckSerialKey.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCheckSerialKey.BackgroundImage")));
            this.btnCheckSerialKey.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCheckSerialKey.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckSerialKey.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCheckSerialKey.Location = new System.Drawing.Point(267, 129);
            this.btnCheckSerialKey.Name = "btnCheckSerialKey";
            this.btnCheckSerialKey.Size = new System.Drawing.Size(202, 22);
            this.btnCheckSerialKey.TabIndex = 121;
            this.btnCheckSerialKey.Text = "Check Serial Key";
            this.btnCheckSerialKey.UseVisualStyleBackColor = false;
            this.btnCheckSerialKey.Click += new System.EventHandler(this.btnCheckSerialKey_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(82, 195);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(388, 15);
            this.label3.TabIndex = 15;
            this.label3.Text = "Project By : MARS Medisciences Pvt Ltd | www.marsmedisciences.com";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SpecalistHospitalSystem.Properties.Resources.logo_Main_Screen1;
            this.pictureBox1.Location = new System.Drawing.Point(3, 23);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(165, 149);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 120;
            this.pictureBox1.TabStop = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Transparent;
            this.btnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCancel.BackgroundImage")));
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Location = new System.Drawing.Point(267, 157);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(202, 22);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Exit";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnGenerateUniqueID
            // 
            this.btnGenerateUniqueID.BackColor = System.Drawing.Color.Transparent;
            this.btnGenerateUniqueID.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGenerateUniqueID.BackgroundImage")));
            this.btnGenerateUniqueID.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnGenerateUniqueID.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateUniqueID.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnGenerateUniqueID.Location = new System.Drawing.Point(267, 101);
            this.btnGenerateUniqueID.Name = "btnGenerateUniqueID";
            this.btnGenerateUniqueID.Size = new System.Drawing.Size(202, 22);
            this.btnGenerateUniqueID.TabIndex = 3;
            this.btnGenerateUniqueID.Text = "Generate Unique ID";
            this.btnGenerateUniqueID.UseVisualStyleBackColor = false;
            this.btnGenerateUniqueID.Click += new System.EventHandler(this.btnGenerateUniqueID_Click);
            // 
            // txtMachineKey
            // 
            this.txtMachineKey.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txtMachineKey.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtMachineKey.BackColor = System.Drawing.Color.LightSkyBlue;
            this.txtMachineKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMachineKey.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMachineKey.ForeColor = System.Drawing.Color.Black;
            this.txtMachineKey.Location = new System.Drawing.Point(268, 39);
            this.txtMachineKey.Name = "txtMachineKey";
            this.txtMachineKey.Size = new System.Drawing.Size(202, 27);
            this.txtMachineKey.TabIndex = 1;
            this.txtMachineKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlTop.BackgroundImage = global::SpecalistHospitalSystem.Properties.Resources.bgcolor_hr;
            this.pnlTop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlTop.Controls.Add(this.label5);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(481, 30);
            this.pnlTop.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Calibri", 15.75F);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(-1, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 28);
            this.label5.TabIndex = 14;
            this.label5.Text = "Get Unique ID";
            // 
            // timer1
            // 
            this.timer1.Interval = 150;
            // 
            // Timer_SystemDateTime
            // 
            this.Timer_SystemDateTime.Enabled = true;
            this.Timer_SystemDateTime.Interval = 1000;
            // 
            // frmGetUniqueID
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightCoral;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(481, 243);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.pnlTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmGetUniqueID";
            this.Opacity = 0.95D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.TransparencyKey = System.Drawing.Color.LightCoral;
            this.pnlMiddle.ResumeLayout(false);
            this.pnlMiddle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMiddle;
        private System.Windows.Forms.Button btnGenerateUniqueID;
        private System.Windows.Forms.TextBox txtMachineKey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer Timer_SystemDateTime;
        private System.Windows.Forms.TextBox txtSerialKey;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCheckSerialKey;
    }
}
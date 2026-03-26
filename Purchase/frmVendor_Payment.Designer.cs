namespace SpecalistHospitalSystem
{
    partial class frmVendor_Payment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVendor_Payment));
            this.lblRemark = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtChequeAddressee = new System.Windows.Forms.TextBox();
            this.lblChequeAddressee = new System.Windows.Forms.Label();
            this.txtCreditPeriod = new System.Windows.Forms.TextBox();
            this.lblCreditPeriod = new System.Windows.Forms.Label();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.txtBillInvoiceNo = new System.Windows.Forms.TextBox();
            this.txtOrderNo = new System.Windows.Forms.TextBox();
            this.lblCompany = new System.Windows.Forms.Label();
            this.lblBillInvoiceNo = new System.Windows.Forms.Label();
            this.cmbCompany = new System.Windows.Forms.ComboBox();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.lblID = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtPaymentRemark = new System.Windows.Forms.TextBox();
            this.lblPaymentRemark = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.txtPaidAmount = new System.Windows.Forms.TextBox();
            this.lblPaidAmount = new System.Windows.Forms.Label();
            this.txtAdjustmentsRemarks = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.txtAmountAdjustments = new System.Windows.Forms.TextBox();
            this.lblAmountAdjustments = new System.Windows.Forms.Label();
            this.dtpPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.lblPaymentDate = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTotalCost = new System.Windows.Forms.Button();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.DGVItems = new System.Windows.Forms.DataGridView();
            this.ItemType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ItemDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Tax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnExit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblRemark.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVItems)).BeginInit();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRemark
            // 
            this.lblRemark.BackColor = System.Drawing.Color.White;
            this.lblRemark.Controls.Add(this.panel1);
            this.lblRemark.Controls.Add(this.lblTotal);
            this.lblRemark.Controls.Add(this.txtPaymentRemark);
            this.lblRemark.Controls.Add(this.lblPaymentRemark);
            this.lblRemark.Controls.Add(this.label13);
            this.lblRemark.Controls.Add(this.cmbPaymentMode);
            this.lblRemark.Controls.Add(this.txtPaidAmount);
            this.lblRemark.Controls.Add(this.lblPaidAmount);
            this.lblRemark.Controls.Add(this.txtAdjustmentsRemarks);
            this.lblRemark.Controls.Add(this.lblRemarks);
            this.lblRemark.Controls.Add(this.txtAmountAdjustments);
            this.lblRemark.Controls.Add(this.lblAmountAdjustments);
            this.lblRemark.Controls.Add(this.dtpPaymentDate);
            this.lblRemark.Controls.Add(this.lblPaymentDate);
            this.lblRemark.Controls.Add(this.label2);
            this.lblRemark.Controls.Add(this.btnTotalCost);
            this.lblRemark.Controls.Add(this.lblTotalCost);
            this.lblRemark.Controls.Add(this.DGVItems);
            this.lblRemark.Controls.Add(this.btnExit);
            this.lblRemark.Controls.Add(this.label1);
            this.lblRemark.Controls.Add(this.btnSave);
            this.lblRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemark.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemark.Location = new System.Drawing.Point(0, 30);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(1008, 553);
            this.lblRemark.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.Controls.Add(this.txtChequeAddressee);
            this.panel1.Controls.Add(this.lblChequeAddressee);
            this.panel1.Controls.Add(this.txtCreditPeriod);
            this.panel1.Controls.Add(this.lblCreditPeriod);
            this.panel1.Controls.Add(this.lblDeliveryDate);
            this.panel1.Controls.Add(this.txtBillInvoiceNo);
            this.panel1.Controls.Add(this.txtOrderNo);
            this.panel1.Controls.Add(this.lblCompany);
            this.panel1.Controls.Add(this.lblBillInvoiceNo);
            this.panel1.Controls.Add(this.dtpDeliveryDate);
            this.panel1.Controls.Add(this.cmbCompany);
            this.panel1.Controls.Add(this.lblID);
            this.panel1.Location = new System.Drawing.Point(17, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(977, 76);
            this.panel1.TabIndex = 218;
            // 
            // txtChequeAddressee
            // 
            this.txtChequeAddressee.Enabled = false;
            this.txtChequeAddressee.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChequeAddressee.Location = new System.Drawing.Point(437, 43);
            this.txtChequeAddressee.Name = "txtChequeAddressee";
            this.txtChequeAddressee.Size = new System.Drawing.Size(256, 23);
            this.txtChequeAddressee.TabIndex = 202;
            // 
            // lblChequeAddressee
            // 
            this.lblChequeAddressee.AutoSize = true;
            this.lblChequeAddressee.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChequeAddressee.Location = new System.Drawing.Point(311, 40);
            this.lblChequeAddressee.Name = "lblChequeAddressee";
            this.lblChequeAddressee.Size = new System.Drawing.Size(125, 23);
            this.lblChequeAddressee.TabIndex = 203;
            this.lblChequeAddressee.Text = "Chq Addressee";
            // 
            // txtCreditPeriod
            // 
            this.txtCreditPeriod.Enabled = false;
            this.txtCreditPeriod.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCreditPeriod.Location = new System.Drawing.Point(832, 43);
            this.txtCreditPeriod.Name = "txtCreditPeriod";
            this.txtCreditPeriod.Size = new System.Drawing.Size(108, 23);
            this.txtCreditPeriod.TabIndex = 4;
            // 
            // lblCreditPeriod
            // 
            this.lblCreditPeriod.AutoSize = true;
            this.lblCreditPeriod.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreditPeriod.Location = new System.Drawing.Point(716, 40);
            this.lblCreditPeriod.Name = "lblCreditPeriod";
            this.lblCreditPeriod.Size = new System.Drawing.Size(110, 23);
            this.lblCreditPeriod.TabIndex = 201;
            this.lblCreditPeriod.Text = "Credit Period";
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryDate.Location = new System.Drawing.Point(713, 11);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(113, 23);
            this.lblDeliveryDate.TabIndex = 200;
            this.lblDeliveryDate.Text = "Delivery Date";
            // 
            // txtBillInvoiceNo
            // 
            this.txtBillInvoiceNo.Enabled = false;
            this.txtBillInvoiceNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillInvoiceNo.Location = new System.Drawing.Point(144, 43);
            this.txtBillInvoiceNo.Name = "txtBillInvoiceNo";
            this.txtBillInvoiceNo.Size = new System.Drawing.Size(139, 23);
            this.txtBillInvoiceNo.TabIndex = 1;
            // 
            // txtOrderNo
            // 
            this.txtOrderNo.Enabled = false;
            this.txtOrderNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOrderNo.Location = new System.Drawing.Point(144, 14);
            this.txtOrderNo.Name = "txtOrderNo";
            this.txtOrderNo.Size = new System.Drawing.Size(140, 23);
            this.txtOrderNo.TabIndex = 0;
            // 
            // lblCompany
            // 
            this.lblCompany.AutoSize = true;
            this.lblCompany.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompany.Location = new System.Drawing.Point(304, 14);
            this.lblCompany.Name = "lblCompany";
            this.lblCompany.Size = new System.Drawing.Size(132, 23);
            this.lblCompany.TabIndex = 197;
            this.lblCompany.Text = "Company Name";
            // 
            // lblBillInvoiceNo
            // 
            this.lblBillInvoiceNo.AutoSize = true;
            this.lblBillInvoiceNo.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillInvoiceNo.Location = new System.Drawing.Point(16, 40);
            this.lblBillInvoiceNo.Name = "lblBillInvoiceNo";
            this.lblBillInvoiceNo.Size = new System.Drawing.Size(126, 23);
            this.lblBillInvoiceNo.TabIndex = 196;
            this.lblBillInvoiceNo.Text = "Bill/Invoice No.";
            // 
            // cmbCompany
            // 
            this.cmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompany.Enabled = false;
            this.cmbCompany.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCompany.FormattingEnabled = true;
            this.cmbCompany.Items.AddRange(new object[] {
            "Cheque",
            "Cash",
            "NEFT"});
            this.cmbCompany.Location = new System.Drawing.Point(437, 14);
            this.cmbCompany.Name = "cmbCompany";
            this.cmbCompany.Size = new System.Drawing.Size(256, 26);
            this.cmbCompany.TabIndex = 3;
            // 
            // dtpDeliveryDate
            // 
            this.dtpDeliveryDate.Enabled = false;
            this.dtpDeliveryDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeliveryDate.Location = new System.Drawing.Point(832, 11);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Size = new System.Drawing.Size(108, 23);
            this.dtpDeliveryDate.TabIndex = 2;
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(55, 11);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(87, 23);
            this.lblID.TabIndex = 195;
            this.lblID.Text = "Order No.";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(90, 360);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(84, 23);
            this.lblTotal.TabIndex = 217;
            this.lblTotal.Text = "Total Cost";
            // 
            // txtPaymentRemark
            // 
            this.txtPaymentRemark.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaymentRemark.Location = new System.Drawing.Point(603, 461);
            this.txtPaymentRemark.Name = "txtPaymentRemark";
            this.txtPaymentRemark.Size = new System.Drawing.Size(391, 23);
            this.txtPaymentRemark.TabIndex = 7;
            // 
            // lblPaymentRemark
            // 
            this.lblPaymentRemark.AutoSize = true;
            this.lblPaymentRemark.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentRemark.Location = new System.Drawing.Point(460, 461);
            this.lblPaymentRemark.Name = "lblPaymentRemark";
            this.lblPaymentRemark.Size = new System.Drawing.Size(141, 23);
            this.lblPaymentRemark.TabIndex = 215;
            this.lblPaymentRemark.Text = "Payment Remark";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(47, 461);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(127, 23);
            this.label13.TabIndex = 214;
            this.label13.Text = "Payment Mode";
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "Cash",
            "Cheque",
            "NEFT"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(178, 461);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(107, 26);
            this.cmbPaymentMode.TabIndex = 6;
            // 
            // txtPaidAmount
            // 
            this.txtPaidAmount.Enabled = false;
            this.txtPaidAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaidAmount.Location = new System.Drawing.Point(176, 428);
            this.txtPaidAmount.Name = "txtPaidAmount";
            this.txtPaidAmount.Size = new System.Drawing.Size(266, 23);
            this.txtPaidAmount.TabIndex = 5;
            // 
            // lblPaidAmount
            // 
            this.lblPaidAmount.AutoSize = true;
            this.lblPaidAmount.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaidAmount.Location = new System.Drawing.Point(65, 428);
            this.lblPaidAmount.Name = "lblPaidAmount";
            this.lblPaidAmount.Size = new System.Drawing.Size(109, 23);
            this.lblPaidAmount.TabIndex = 199;
            this.lblPaidAmount.Text = "Paid Amount";
            // 
            // txtAdjustmentsRemarks
            // 
            this.txtAdjustmentsRemarks.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdjustmentsRemarks.Location = new System.Drawing.Point(603, 395);
            this.txtAdjustmentsRemarks.Multiline = true;
            this.txtAdjustmentsRemarks.Name = "txtAdjustmentsRemarks";
            this.txtAdjustmentsRemarks.Size = new System.Drawing.Size(391, 56);
            this.txtAdjustmentsRemarks.TabIndex = 4;
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarks.Location = new System.Drawing.Point(487, 395);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(112, 23);
            this.lblRemarks.TabIndex = 197;
            this.lblRemarks.Text = "Adj. Remarks";
            // 
            // txtAmountAdjustments
            // 
            this.txtAmountAdjustments.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmountAdjustments.Location = new System.Drawing.Point(176, 395);
            this.txtAmountAdjustments.Name = "txtAmountAdjustments";
            this.txtAmountAdjustments.Size = new System.Drawing.Size(266, 23);
            this.txtAmountAdjustments.TabIndex = 3;
            this.txtAmountAdjustments.Leave += new System.EventHandler(this.txtAmountAdjustments_Leave);
            // 
            // lblAmountAdjustments
            // 
            this.lblAmountAdjustments.AutoSize = true;
            this.lblAmountAdjustments.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountAdjustments.Location = new System.Drawing.Point(0, 392);
            this.lblAmountAdjustments.Name = "lblAmountAdjustments";
            this.lblAmountAdjustments.Size = new System.Drawing.Size(174, 23);
            this.lblAmountAdjustments.TabIndex = 195;
            this.lblAmountAdjustments.Text = "Amount Adjustments";
            // 
            // dtpPaymentDate
            // 
            this.dtpPaymentDate.Enabled = false;
            this.dtpPaymentDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPaymentDate.Location = new System.Drawing.Point(603, 360);
            this.dtpPaymentDate.Name = "dtpPaymentDate";
            this.dtpPaymentDate.Size = new System.Drawing.Size(108, 23);
            this.dtpPaymentDate.TabIndex = 2;
            // 
            // lblPaymentDate
            // 
            this.lblPaymentDate.AutoSize = true;
            this.lblPaymentDate.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaymentDate.Location = new System.Drawing.Point(481, 360);
            this.lblPaymentDate.Name = "lblPaymentDate";
            this.lblPaymentDate.Size = new System.Drawing.Size(118, 23);
            this.lblPaymentDate.TabIndex = 193;
            this.lblPaymentDate.Text = "Payment Date";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label2.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label2.Location = new System.Drawing.Point(14, 501);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(980, 2);
            this.label2.TabIndex = 190;
            // 
            // btnTotalCost
            // 
            this.btnTotalCost.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTotalCost.Location = new System.Drawing.Point(6, 359);
            this.btnTotalCost.Name = "btnTotalCost";
            this.btnTotalCost.Size = new System.Drawing.Size(32, 24);
            this.btnTotalCost.TabIndex = 189;
            this.btnTotalCost.Text = "Calculate Total Cost";
            this.btnTotalCost.UseVisualStyleBackColor = true;
            this.btnTotalCost.Visible = false;
            this.btnTotalCost.Click += new System.EventHandler(this.btnTotalCost_Click);
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.Location = new System.Drawing.Point(176, 360);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(84, 23);
            this.lblTotalCost.TabIndex = 1;
            this.lblTotalCost.Text = "Total Cost";
            // 
            // DGVItems
            // 
            this.DGVItems.AllowUserToOrderColumns = true;
            this.DGVItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.DGVItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.DGVItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ItemType,
            this.ItemName,
            this.ItemDetails,
            this.Quantity,
            this.Rate,
            this.Tax,
            this.Cost,
            this.Remarks});
            this.DGVItems.Enabled = false;
            this.DGVItems.Location = new System.Drawing.Point(17, 101);
            this.DGVItems.Name = "DGVItems";
            this.DGVItems.Size = new System.Drawing.Size(977, 246);
            this.DGVItems.TabIndex = 0;
            this.DGVItems.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVItems_CellEndEdit);
            this.DGVItems.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.DGVItems_RowsAdded);
            // 
            // ItemType
            // 
            this.ItemType.HeaderText = "ItemType";
            this.ItemType.Name = "ItemType";
            this.ItemType.Width = 57;
            // 
            // ItemName
            // 
            this.ItemName.HeaderText = "ItemName";
            this.ItemName.Name = "ItemName";
            this.ItemName.Width = 82;
            // 
            // ItemDetails
            // 
            this.ItemDetails.HeaderText = "ItemDetails";
            this.ItemDetails.Name = "ItemDetails";
            this.ItemDetails.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ItemDetails.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ItemDetails.Width = 69;
            // 
            // Quantity
            // 
            this.Quantity.HeaderText = "Quantity";
            this.Quantity.Name = "Quantity";
            this.Quantity.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Quantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Quantity.Width = 53;
            // 
            // Rate
            // 
            this.Rate.HeaderText = "Rate";
            this.Rate.Name = "Rate";
            this.Rate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Rate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Rate.Width = 35;
            // 
            // Tax
            // 
            this.Tax.HeaderText = "Tax";
            this.Tax.Name = "Tax";
            this.Tax.ReadOnly = true;
            this.Tax.Width = 47;
            // 
            // Cost
            // 
            this.Cost.HeaderText = "Cost";
            this.Cost.Name = "Cost";
            this.Cost.ReadOnly = true;
            this.Cost.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Cost.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Cost.Width = 34;
            // 
            // Remarks
            // 
            this.Remarks.HeaderText = "Remarks";
            this.Remarks.Name = "Remarks";
            this.Remarks.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Remarks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Remarks.Width = 54;
            // 
            // btnExit
            // 
            this.btnExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnExit.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Red;
            this.btnExit.Location = new System.Drawing.Point(911, 506);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(83, 34);
            this.btnExit.TabIndex = 9;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.label1.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.label1.Location = new System.Drawing.Point(14, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(980, 2);
            this.label1.TabIndex = 13;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(822, 506);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.pnlTop.BackColor = System.Drawing.Color.Transparent;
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
            this.lblHeading.Size = new System.Drawing.Size(271, 27);
            this.lblHeading.TabIndex = 14;
            this.lblHeading.Text = "Vendor Payment";
            // 
            // frmVendor_Payment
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
            this.Name = "frmVendor_Payment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase";
            this.TransparencyKey = System.Drawing.Color.SteelBlue;
            this.Load += new System.EventHandler(this.frmMaster_Demand_Load);
            this.lblRemark.ResumeLayout(false);
            this.lblRemark.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGVItems)).EndInit();
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel lblRemark;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.DataGridView DGVItems;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Button btnTotalCost;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAdjustmentsRemarks;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtAmountAdjustments;
        private System.Windows.Forms.Label lblAmountAdjustments;
        private System.Windows.Forms.DateTimePicker dtpPaymentDate;
        private System.Windows.Forms.Label lblPaymentDate;
        private System.Windows.Forms.TextBox txtPaidAmount;
        private System.Windows.Forms.Label lblPaidAmount;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.TextBox txtPaymentRemark;
        private System.Windows.Forms.Label lblPaymentRemark;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtCreditPeriod;
        private System.Windows.Forms.Label lblCreditPeriod;
        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.TextBox txtBillInvoiceNo;
        private System.Windows.Forms.TextBox txtOrderNo;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label lblBillInvoiceNo;
        private System.Windows.Forms.ComboBox cmbCompany;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.DataGridViewComboBoxColumn ItemType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ItemDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Tax;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cost;
        private System.Windows.Forms.DataGridViewTextBoxColumn Remarks;
        private System.Windows.Forms.TextBox txtChequeAddressee;
        private System.Windows.Forms.Label lblChequeAddressee;
    }
}
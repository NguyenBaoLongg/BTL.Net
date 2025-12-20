namespace CafeManagement.Forms
{
    partial class fmBill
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
            txtSearch = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel4 = new Panel();
            tableLayoutPanel11 = new TableLayoutPanel();
            panel10 = new Panel();
            tableLayoutPanel7 = new TableLayoutPanel();
            label2 = new Label();
            tableLayoutPanel8 = new TableLayoutPanel();
            label12 = new Label();
            lblCheckIn = new Label();
            lblCheckOut = new Label();
            label9 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            lblBillID = new Label();
            lblBillTable = new Label();
            dgvBillDetails = new DataGridView();
            tableLayoutPanel4 = new TableLayoutPanel();
            label13 = new Label();
            lblPriceTemp = new Label();
            tableLayoutPanel13 = new TableLayoutPanel();
            lblPriceSale = new Label();
            label5 = new Label();
            tableLayoutPanel5 = new TableLayoutPanel();
            lblTotalPrice = new Label();
            label1 = new Label();
            btnExportBill = new Button();
            panel9 = new Panel();
            tableLayoutPanel9 = new TableLayoutPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            label8 = new Label();
            panelOrderItem = new FlowLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel11.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBillDetails).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel13.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            panel9.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Bottom;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.ForeColor = Color.Silver;
            txtSearch.Location = new Point(74, 73);
            txtSearch.Margin = new Padding(3, 10, 3, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm mã HĐ, tên bàn";
            txtSearch.Size = new Size(225, 29);
            txtSearch.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37.26852F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62.73148F));
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Controls.Add(panel9, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.16949F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            tableLayoutPanel1.Size = new Size(1055, 792);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Font = new Font("Microsoft Sans Serif", 8.25F);
            panel1.Location = new Point(403, 3);
            panel1.Margin = new Padding(10, 3, 3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(649, 771);
            panel1.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(panel4, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel11, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel13, 0, 3);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel5, 0, 4);
            tableLayoutPanel2.Controls.Add(btnExportBill, 0, 5);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(3, 20, 20, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 99.99999F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(649, 771);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Bottom;
            panel4.BackColor = Color.Silver;
            panel4.Location = new Point(111, 605);
            panel4.Margin = new Padding(3, 10, 3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(427, 1);
            panel4.TabIndex = 16;
            // 
            // tableLayoutPanel11
            // 
            tableLayoutPanel11.ColumnCount = 1;
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.Controls.Add(panel10, 0, 2);
            tableLayoutPanel11.Controls.Add(tableLayoutPanel7, 0, 0);
            tableLayoutPanel11.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel11.Controls.Add(dgvBillDetails, 0, 3);
            tableLayoutPanel11.Dock = DockStyle.Fill;
            tableLayoutPanel11.Location = new Point(3, 3);
            tableLayoutPanel11.Name = "tableLayoutPanel11";
            tableLayoutPanel11.RowCount = 4;
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 13F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 433F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel11.Size = new Size(643, 589);
            tableLayoutPanel11.TabIndex = 0;
            // 
            // panel10
            // 
            panel10.Anchor = AnchorStyles.Bottom;
            panel10.BackColor = Color.Silver;
            panel10.Location = new Point(108, 111);
            panel10.Margin = new Padding(3, 10, 3, 3);
            panel10.Name = "panel10";
            panel10.Size = new Size(427, 1);
            panel10.TabIndex = 7;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(label2, 0, 0);
            tableLayoutPanel7.Controls.Add(tableLayoutPanel8, 1, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 3);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel7.Size = new Size(637, 68);
            tableLayoutPanel7.TabIndex = 10;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 15);
            label2.Margin = new Padding(20, 0, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(222, 37);
            label2.TabIndex = 4;
            label2.Text = "Chi tiết hóa đơn";
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 2;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.Controls.Add(label12, 0, 1);
            tableLayoutPanel8.Controls.Add(lblCheckIn, 1, 0);
            tableLayoutPanel8.Controls.Add(lblCheckOut, 1, 1);
            tableLayoutPanel8.Controls.Add(label9, 0, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(321, 3);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 2;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.Size = new Size(313, 62);
            tableLayoutPanel8.TabIndex = 5;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.None;
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Silver;
            label12.Location = new Point(40, 38);
            label12.Margin = new Padding(3, 0, 10, 0);
            label12.Name = "label12";
            label12.Size = new Size(69, 17);
            label12.TabIndex = 7;
            label12.Text = "Check out";
            // 
            // lblCheckIn
            // 
            lblCheckIn.Anchor = AnchorStyles.Right;
            lblCheckIn.AutoSize = true;
            lblCheckIn.BackColor = Color.Transparent;
            lblCheckIn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckIn.ForeColor = Color.Silver;
            lblCheckIn.Location = new Point(196, 7);
            lblCheckIn.Margin = new Padding(3, 0, 10, 0);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(107, 17);
            lblCheckIn.TabIndex = 5;
            lblCheckIn.Text = "04/12/2025 08:30";
            // 
            // lblCheckOut
            // 
            lblCheckOut.Anchor = AnchorStyles.Right;
            lblCheckOut.AutoSize = true;
            lblCheckOut.BackColor = Color.Transparent;
            lblCheckOut.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCheckOut.ForeColor = Color.Silver;
            lblCheckOut.Location = new Point(196, 38);
            lblCheckOut.Margin = new Padding(3, 0, 10, 0);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(107, 17);
            lblCheckOut.TabIndex = 6;
            lblCheckOut.Text = "04/12/2025 08:30";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.None;
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Silver;
            label9.Location = new Point(45, 7);
            label9.Margin = new Padding(3, 0, 10, 0);
            label9.Name = "label9";
            label9.Size = new Size(59, 17);
            label9.TabIndex = 4;
            label9.Text = "Check in";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(lblBillID, 0, 0);
            tableLayoutPanel3.Controls.Add(lblBillTable, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 77);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(637, 21);
            tableLayoutPanel3.TabIndex = 10;
            // 
            // lblBillID
            // 
            lblBillID.Anchor = AnchorStyles.Left;
            lblBillID.AutoSize = true;
            lblBillID.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBillID.ForeColor = Color.RebeccaPurple;
            lblBillID.Location = new Point(20, 1);
            lblBillID.Margin = new Padding(20, 0, 3, 0);
            lblBillID.Name = "lblBillID";
            lblBillID.Size = new Size(17, 19);
            lblBillID.TabIndex = 4;
            lblBillID.Text = "#";
            // 
            // lblBillTable
            // 
            lblBillTable.Anchor = AnchorStyles.Right;
            lblBillTable.AutoSize = true;
            lblBillTable.BackColor = Color.Transparent;
            lblBillTable.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillTable.ForeColor = Color.Silver;
            lblBillTable.Location = new Point(592, 2);
            lblBillTable.Margin = new Padding(3, 0, 10, 0);
            lblBillTable.Name = "lblBillTable";
            lblBillTable.Size = new Size(35, 17);
            lblBillTable.TabIndex = 2;
            lblBillTable.Text = "Bàn ";
            // 
            // dgvBillDetails
            // 
            dgvBillDetails.BackgroundColor = Color.White;
            dgvBillDetails.BorderStyle = BorderStyle.None;
            dgvBillDetails.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvBillDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBillDetails.Dock = DockStyle.Fill;
            dgvBillDetails.Location = new Point(10, 117);
            dgvBillDetails.Margin = new Padding(10, 3, 3, 3);
            dgvBillDetails.Name = "dgvBillDetails";
            dgvBillDetails.RowTemplate.Height = 40;
            dgvBillDetails.Size = new Size(630, 469);
            dgvBillDetails.TabIndex = 11;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.CausesValidation = false;
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(label13, 0, 0);
            tableLayoutPanel4.Controls.Add(lblPriceTemp, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Bottom;
            tableLayoutPanel4.Location = new Point(3, 606);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(643, 24);
            tableLayoutPanel4.TabIndex = 14;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Left;
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.DimGray;
            label13.Location = new Point(20, 1);
            label13.Margin = new Padding(20, 0, 3, 0);
            label13.Name = "label13";
            label13.Size = new Size(73, 21);
            label13.TabIndex = 2;
            label13.Text = "Tạm tính";
            // 
            // lblPriceTemp
            // 
            lblPriceTemp.Anchor = AnchorStyles.Right;
            lblPriceTemp.AutoSize = true;
            lblPriceTemp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriceTemp.ForeColor = Color.DimGray;
            lblPriceTemp.Location = new Point(576, 1);
            lblPriceTemp.Name = "lblPriceTemp";
            lblPriceTemp.Size = new Size(64, 21);
            lblPriceTemp.TabIndex = 2;
            lblPriceTemp.Text = "0,000 đ";
            // 
            // tableLayoutPanel13
            // 
            tableLayoutPanel13.ColumnCount = 2;
            tableLayoutPanel13.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel13.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel13.Controls.Add(lblPriceSale, 1, 0);
            tableLayoutPanel13.Controls.Add(label5, 0, 0);
            tableLayoutPanel13.Dock = DockStyle.Bottom;
            tableLayoutPanel13.Location = new Point(3, 636);
            tableLayoutPanel13.Name = "tableLayoutPanel13";
            tableLayoutPanel13.RowCount = 1;
            tableLayoutPanel13.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel13.Size = new Size(643, 26);
            tableLayoutPanel13.TabIndex = 15;
            // 
            // lblPriceSale
            // 
            lblPriceSale.Anchor = AnchorStyles.Right;
            lblPriceSale.AutoSize = true;
            lblPriceSale.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblPriceSale.ForeColor = Color.Black;
            lblPriceSale.Location = new Point(562, 0);
            lblPriceSale.Name = "lblPriceSale";
            lblPriceSale.Size = new Size(78, 25);
            lblPriceSale.TabIndex = 4;
            lblPriceSale.Text = "0,000 đ";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(20, 0);
            label5.Margin = new Padding(20, 0, 3, 0);
            label5.Name = "label5";
            label5.Size = new Size(114, 25);
            label5.TabIndex = 3;
            label5.Text = "Khuyến mại";
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(lblTotalPrice, 1, 0);
            tableLayoutPanel5.Controls.Add(label1, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Bottom;
            tableLayoutPanel5.Location = new Point(3, 669);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(643, 33);
            tableLayoutPanel5.TabIndex = 17;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Anchor = AnchorStyles.Right;
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTotalPrice.ForeColor = Color.RebeccaPurple;
            lblTotalPrice.Location = new Point(556, 2);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(84, 28);
            lblTotalPrice.TabIndex = 4;
            lblTotalPrice.Text = "0,000 đ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label1.ForeColor = Color.RebeccaPurple;
            label1.Location = new Point(20, 0);
            label1.Margin = new Padding(20, 0, 3, 0);
            label1.Name = "label1";
            label1.Size = new Size(170, 28);
            label1.TabIndex = 3;
            label1.Text = "Tổng thanh toán";
            // 
            // btnExportBill
            // 
            btnExportBill.Anchor = AnchorStyles.None;
            btnExportBill.BackColor = Color.RebeccaPurple;
            btnExportBill.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnExportBill.ForeColor = SystemColors.Control;
            btnExportBill.Location = new Point(202, 709);
            btnExportBill.Name = "btnExportBill";
            btnExportBill.Size = new Size(245, 57);
            btnExportBill.TabIndex = 18;
            btnExportBill.Text = "Xuất Hóa Đơn";
            btnExportBill.UseVisualStyleBackColor = false;
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(tableLayoutPanel9);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(10, 3);
            panel9.Margin = new Padding(10, 3, 3, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(380, 771);
            panel9.TabIndex = 7;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 1;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel9.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(0, 0);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Absolute, 59F));
            tableLayoutPanel9.Size = new Size(380, 771);
            tableLayoutPanel9.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel6.Controls.Add(txtSearch, 0, 1);
            tableLayoutPanel6.Controls.Add(label8, 0, 0);
            tableLayoutPanel6.Controls.Add(panelOrderItem, 0, 2);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 3;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 77F));
            tableLayoutPanel6.Size = new Size(374, 765);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Bottom;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(84, 21);
            label8.Margin = new Padding(20, 0, 3, 0);
            label8.Name = "label8";
            label8.Size = new Size(222, 37);
            label8.TabIndex = 4;
            label8.Text = "Chi tiết hóa đơn";
            // 
            // panelOrderItem
            // 
            panelOrderItem.Anchor = AnchorStyles.Top;
            panelOrderItem.AutoScroll = true;
            panelOrderItem.AutoSize = true;
            panelOrderItem.FlowDirection = FlowDirection.TopDown;
            panelOrderItem.Location = new Point(3, 108);
            panelOrderItem.MinimumSize = new Size(368, 654);
            panelOrderItem.Name = "panelOrderItem";
            panelOrderItem.Size = new Size(368, 654);
            panelOrderItem.TabIndex = 5;
            panelOrderItem.WrapContents = false;
            // 
            // fmBill
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 243, 248);
            Controls.Add(tableLayoutPanel1);
            Name = "fmBill";
            Size = new Size(1055, 792);
            Load += fmBill_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel11.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel7.PerformLayout();
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBillDetails).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel13.ResumeLayout(false);
            tableLayoutPanel13.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            panel9.ResumeLayout(false);
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtSearch;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel9;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel9;
        private Label label8;
        private TableLayoutPanel tableLayoutPanel4;
        private Label label13;
        private Label lblPriceTemp;
        private TableLayoutPanel tableLayoutPanel13;
        private TableLayoutPanel tableLayoutPanel6;
        private Panel panel4;
        private TableLayoutPanel tableLayoutPanel11;
        private Panel panel10;
        private TableLayoutPanel tableLayoutPanel7;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel3;
        private Label lblBillID;
        private Label lblBillTable;
        private FlowLayoutPanel panelOrderItem;
        private DataGridView dgvBillDetails;
        private TableLayoutPanel tableLayoutPanel8;
        private Label lblCheckIn;
        private Label label9;
        private Label lblPriceSale;
        private Label label5;
        private Label label12;
        private Label lblCheckOut;
        private TableLayoutPanel tableLayoutPanel5;
        private Label lblTotalPrice;
        private Label label1;
        private Button btnExportBill;
    }
}
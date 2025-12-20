namespace btl
{
    partial class fmAnalysis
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
            panel5 = new Panel();
            panelTopSellingProducts = new FlowLayoutPanel();
            label7 = new Label();
            panel3 = new Panel();
            tableLayoutPanel15 = new TableLayoutPanel();
            panel4 = new Panel();
            lblcompareTotalRevenue = new Label();
            label4 = new Label();
            lbltotalRevenue = new Label();
            tableLayoutPanel5 = new TableLayoutPanel();
            label3 = new Label();
            tableLayoutPanel11 = new TableLayoutPanel();
            yearBtn = new Button();
            monthBtn = new Button();
            dayBtn = new Button();
            lblTime = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            chartDisplay = new Panel();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel15.SuspendLayout();
            panel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel11.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel5
            // 
            panel5.BorderStyle = BorderStyle.FixedSingle;
            panel5.Controls.Add(panelTopSellingProducts);
            panel5.Controls.Add(label7);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(4, 290);
            panel5.Margin = new Padding(4, 3, 4, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(299, 279);
            panel5.TabIndex = 14;
            // 
            // panelTopSellingProducts
            // 
            panelTopSellingProducts.Location = new Point(3, 28);
            panelTopSellingProducts.Name = "panelTopSellingProducts";
            panelTopSellingProducts.Size = new Size(295, 250);
            panelTopSellingProducts.TabIndex = 7;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(4, 5);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 6;
            label7.Text = "Món bán chạy";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Controls.Add(tableLayoutPanel15);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(4, 108);
            panel3.Margin = new Padding(4, 20, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(299, 176);
            panel3.TabIndex = 13;
            // 
            // tableLayoutPanel15
            // 
            tableLayoutPanel15.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            tableLayoutPanel15.BackColor = Color.RoyalBlue;
            tableLayoutPanel15.ColumnCount = 1;
            tableLayoutPanel15.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 299F));
            tableLayoutPanel15.Controls.Add(panel4, 0, 2);
            tableLayoutPanel15.Controls.Add(label4, 0, 0);
            tableLayoutPanel15.Controls.Add(lbltotalRevenue, 0, 1);
            tableLayoutPanel15.Location = new Point(0, -3);
            tableLayoutPanel15.Name = "tableLayoutPanel15";
            tableLayoutPanel15.RowCount = 3;
            tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel15.Size = new Size(299, 178);
            tableLayoutPanel15.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.None;
            panel4.BackColor = Color.White;
            panel4.Controls.Add(lblcompareTotalRevenue);
            panel4.Location = new Point(23, 110);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(253, 50);
            panel4.TabIndex = 3;
            // 
            // lblcompareTotalRevenue
            // 
            lblcompareTotalRevenue.Dock = DockStyle.Fill;
            lblcompareTotalRevenue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblcompareTotalRevenue.Location = new Point(0, 0);
            lblcompareTotalRevenue.Name = "lblcompareTotalRevenue";
            lblcompareTotalRevenue.Size = new Size(253, 50);
            lblcompareTotalRevenue.TabIndex = 0;
            lblcompareTotalRevenue.Text = "+15% so với hôm qua";
            lblcompareTotalRevenue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(15, 11);
            label4.Margin = new Padding(15, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(200, 20);
            label4.TabIndex = 2;
            label4.Text = "Tổng doanh thu trong ngày";
            // 
            // lbltotalRevenue
            // 
            lbltotalRevenue.AutoSize = true;
            lbltotalRevenue.Dock = DockStyle.Fill;
            lbltotalRevenue.Font = new Font("Segoe UI Semibold", 30F, FontStyle.Bold);
            lbltotalRevenue.ForeColor = Color.White;
            lbltotalRevenue.Location = new Point(3, 43);
            lbltotalRevenue.Name = "lbltotalRevenue";
            lbltotalRevenue.Size = new Size(293, 50);
            lbltotalRevenue.TabIndex = 4;
            lbltotalRevenue.Text = "Tổng doanh thu";
            lbltotalRevenue.TextAlign = ContentAlignment.MiddleCenter;
            lbltotalRevenue.Click += label5_Click;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 201F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 544F));
            tableLayoutPanel5.Controls.Add(label3, 0, 0);
            tableLayoutPanel5.Controls.Add(tableLayoutPanel11, 1, 0);
            tableLayoutPanel5.Dock = DockStyle.Top;
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            tableLayoutPanel5.Size = new Size(743, 57);
            tableLayoutPanel5.TabIndex = 0;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            label3.Location = new Point(12, 21);
            label3.Margin = new Padding(4, 10, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(176, 24);
            label3.TabIndex = 2;
            label3.Text = "Biểu đồ doanh số";
            // 
            // tableLayoutPanel11
            // 
            tableLayoutPanel11.Anchor = AnchorStyles.Right;
            tableLayoutPanel11.ColumnCount = 3;
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            tableLayoutPanel11.Controls.Add(yearBtn, 2, 0);
            tableLayoutPanel11.Controls.Add(monthBtn, 1, 0);
            tableLayoutPanel11.Controls.Add(dayBtn, 0, 0);
            tableLayoutPanel11.Location = new Point(473, 5);
            tableLayoutPanel11.Name = "tableLayoutPanel11";
            tableLayoutPanel11.RowCount = 1;
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel11.Size = new Size(269, 47);
            tableLayoutPanel11.TabIndex = 3;
            // 
            // yearBtn
            // 
            yearBtn.Anchor = AnchorStyles.None;
            yearBtn.FlatAppearance.BorderSize = 0;
            yearBtn.FlatStyle = FlatStyle.Flat;
            yearBtn.Font = new Font("Microsoft Tai Le", 10F);
            yearBtn.Location = new Point(211, 10);
            yearBtn.Margin = new Padding(4, 10, 4, 0);
            yearBtn.Name = "yearBtn";
            yearBtn.Size = new Size(53, 37);
            yearBtn.TabIndex = 4;
            yearBtn.Text = "Năm";
            yearBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            yearBtn.UseVisualStyleBackColor = true;
            yearBtn.Click += yearBtn_Click_1;
            // 
            // monthBtn
            // 
            monthBtn.Anchor = AnchorStyles.None;
            monthBtn.FlatAppearance.BorderSize = 0;
            monthBtn.FlatStyle = FlatStyle.Flat;
            monthBtn.Font = new Font("Microsoft Tai Le", 10F);
            monthBtn.Location = new Point(117, 10);
            monthBtn.Margin = new Padding(4, 10, 4, 0);
            monthBtn.Name = "monthBtn";
            monthBtn.Size = new Size(74, 37);
            monthBtn.TabIndex = 4;
            monthBtn.Text = "Tháng";
            monthBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            monthBtn.UseVisualStyleBackColor = true;
            monthBtn.Click += monthBtn_Click_1;
            // 
            // dayBtn
            // 
            dayBtn.Anchor = AnchorStyles.None;
            dayBtn.BackColor = Color.White;
            dayBtn.FlatAppearance.BorderSize = 0;
            dayBtn.FlatStyle = FlatStyle.Flat;
            dayBtn.Font = new Font("Microsoft Tai Le", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dayBtn.ForeColor = Color.Black;
            dayBtn.Location = new Point(14, 10);
            dayBtn.Margin = new Padding(4, 10, 4, 0);
            dayBtn.Name = "dayBtn";
            dayBtn.Size = new Size(74, 37);
            dayBtn.TabIndex = 4;
            dayBtn.Text = "Ngày";
            dayBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
            dayBtn.UseVisualStyleBackColor = false;
            dayBtn.Click += dayBtn_Click_1;
            // 
            // lblTime
            // 
            lblTime.Anchor = AnchorStyles.None;
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTime.ForeColor = Color.FromArgb(164, 163, 168);
            lblTime.Location = new Point(69, 46);
            lblTime.Margin = new Padding(15, 0, 4, 15);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(196, 16);
            lblTime.TabIndex = 8;
            lblTime.Text = "Hôm nay, 04 Tháng 12 2025";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Bold);
            label1.Location = new Point(31, 3);
            label1.Margin = new Padding(15, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(272, 31);
            label1.TabIndex = 9;
            label1.Text = "Thống kê doanh thu";
            label1.Click += label1_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 345F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel6, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1106, 721);
            tableLayoutPanel1.TabIndex = 15;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 1;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 307F));
            tableLayoutPanel6.Controls.Add(panel3, 0, 1);
            tableLayoutPanel6.Controls.Add(panel5, 0, 2);
            tableLayoutPanel6.Location = new Point(764, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 3;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 199F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 179F));
            tableLayoutPanel6.Size = new Size(307, 572);
            tableLayoutPanel6.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 11.8881121F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 88.1118851F));
            tableLayoutPanel2.Size = new Size(755, 715);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.AutoSize = true;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 251F));
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Controls.Add(lblTime, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Left;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Margin = new Padding(3, 3, 3, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel3.Size = new Size(324, 82);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.BackColor = Color.White;
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 0);
            tableLayoutPanel4.Controls.Add(chartDisplay, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Top;
            tableLayoutPanel4.Location = new Point(3, 88);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 421F));
            tableLayoutPanel4.Size = new Size(749, 484);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // chartDisplay
            // 
            chartDisplay.Location = new Point(3, 66);
            chartDisplay.Name = "chartDisplay";
            chartDisplay.Size = new Size(743, 415);
            chartDisplay.TabIndex = 1;
            // 
            // fmAnalysis
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(244, 243, 248);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "fmAnalysis";
            Size = new Size(1106, 721);
            Load += fmAnalysis_Load;
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            tableLayoutPanel15.ResumeLayout(false);
            tableLayoutPanel15.PerformLayout();
            panel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            tableLayoutPanel11.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button yearBtn;
        private System.Windows.Forms.Button monthBtn;
        private System.Windows.Forms.Button dayBtn;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel15;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel11;
        private Panel chartDisplay;
        private Label lbltotalRevenue;
        private FlowLayoutPanel panelTopSellingProducts;
        private Label lblcompareTotalRevenue;
    }
}
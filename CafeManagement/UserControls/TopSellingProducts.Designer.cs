namespace CafeManagement.UserControls
{
    partial class TopSellingProducts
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TopSellingProducts));
            pictureBox2 = new PictureBox();
            tableLayoutPanel10 = new TableLayoutPanel();
            lblAmount = new Label();
            lblNameProduct = new Label();
            labelStt = new Label();
            tableLayoutPanel9 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tableLayoutPanel10.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.None;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(44, 11);
            pictureBox2.Margin = new Padding(4, 3, 4, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(69, 45);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 9;
            pictureBox2.TabStop = false;
            // 
            // tableLayoutPanel10
            // 
            tableLayoutPanel10.AutoSize = true;
            tableLayoutPanel10.ColumnCount = 1;
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            tableLayoutPanel10.Controls.Add(lblNameProduct, 0, 0);
            tableLayoutPanel10.Controls.Add(lblAmount, 0, 1);
            tableLayoutPanel10.Dock = DockStyle.Left;
            tableLayoutPanel10.Location = new Point(124, 3);
            tableLayoutPanel10.Name = "tableLayoutPanel10";
            tableLayoutPanel10.RowCount = 2;
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Absolute, 11F));
            tableLayoutPanel10.Size = new Size(146, 58);
            tableLayoutPanel10.TabIndex = 10;
            // 
            // lblAmount
            // 
            lblAmount.Anchor = AnchorStyles.Left;
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAmount.ForeColor = Color.FromArgb(164, 163, 168);
            lblAmount.Location = new Point(4, 35);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(64, 16);
            lblAmount.TabIndex = 8;
            lblAmount.Text = "20.000 đ";
            // 
            // lblNameProduct
            // 
            lblNameProduct.Anchor = AnchorStyles.Left;
            lblNameProduct.AutoSize = true;
            lblNameProduct.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNameProduct.Location = new Point(4, 4);
            lblNameProduct.Margin = new Padding(4, 0, 4, 0);
            lblNameProduct.Name = "lblNameProduct";
            lblNameProduct.Size = new Size(85, 20);
            lblNameProduct.TabIndex = 10;
            lblNameProduct.Text = "Cafe Đen";
            // 
            // labelStt
            // 
            labelStt.Anchor = AnchorStyles.Right;
            labelStt.AutoSize = true;
            labelStt.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelStt.ForeColor = Color.FromArgb(164, 163, 168);
            labelStt.Location = new Point(7, 23);
            labelStt.Margin = new Padding(4, 0, 4, 0);
            labelStt.Name = "labelStt";
            labelStt.Size = new Size(26, 18);
            labelStt.TabIndex = 8;
            labelStt.Text = "#1";
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 3;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tableLayoutPanel9.Controls.Add(labelStt, 0, 0);
            tableLayoutPanel9.Controls.Add(tableLayoutPanel10, 2, 0);
            tableLayoutPanel9.Controls.Add(pictureBox2, 1, 0);
            tableLayoutPanel9.Location = new Point(3, 3);
            tableLayoutPanel9.Margin = new Padding(0);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Size = new Size(291, 64);
            tableLayoutPanel9.TabIndex = 8;
            // 
            // TopSellingProducts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel9);
            Name = "TopSellingProducts";
            Size = new Size(295, 67);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tableLayoutPanel10.ResumeLayout(false);
            tableLayoutPanel10.PerformLayout();
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel9.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox2;
        private TableLayoutPanel tableLayoutPanel10;
        private Label lblNameProduct;
        private Label lblAmount;
        private Label labelStt;
        private TableLayoutPanel tableLayoutPanel9;
    }
}

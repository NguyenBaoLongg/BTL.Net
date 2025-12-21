namespace CafeManagement.UserControls.Products
{
    partial class ucProductPage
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
            splitContainer1 = new SplitContainer();
            panelLeft = new Panel();
            flowCategory = new FlowLayoutPanel();
            panelLeftHeader = new Panel();
            lblCategoryTitle = new Label();
            btnAddCategory = new Button();
            panelRight = new Panel();
            flowProduct = new FlowLayoutPanel();
            panelRightHeader = new Panel();
            lblProductTitle = new Label();
            btnAddProduct = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panelLeft.SuspendLayout();
            panelLeftHeader.SuspendLayout();
            panelRight.SuspendLayout();
            panelRightHeader.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panelLeft);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panelRight);
            splitContainer1.Size = new Size(539, 518);
            splitContainer1.SplitterDistance = 178;
            splitContainer1.TabIndex = 0;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(flowCategory);
            panelLeft.Controls.Add(panelLeftHeader);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(178, 518);
            panelLeft.TabIndex = 0;
            // 
            // flowCategory
            // 
            flowCategory.AutoScroll = true;
            flowCategory.Dock = DockStyle.Fill;
            flowCategory.FlowDirection = FlowDirection.TopDown;
            flowCategory.Location = new Point(0, 84);
            flowCategory.Name = "flowCategory";
            flowCategory.Padding = new Padding(5);
            flowCategory.Size = new Size(178, 434);
            flowCategory.TabIndex = 4;
            flowCategory.WrapContents = false;
            // 
            // panelLeftHeader
            // 
            panelLeftHeader.Controls.Add(lblCategoryTitle);
            panelLeftHeader.Controls.Add(btnAddCategory);
            panelLeftHeader.Dock = DockStyle.Top;
            panelLeftHeader.Location = new Point(0, 0);
            panelLeftHeader.Name = "panelLeftHeader";
            panelLeftHeader.Size = new Size(178, 84);
            panelLeftHeader.TabIndex = 3;
            // 
            // lblCategoryTitle
            // 
            lblCategoryTitle.AutoSize = true;
            lblCategoryTitle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoryTitle.Location = new Point(19, 28);
            lblCategoryTitle.Name = "lblCategoryTitle";
            lblCategoryTitle.Size = new Size(101, 25);
            lblCategoryTitle.TabIndex = 0;
            lblCategoryTitle.Text = "Danh Mục";
            lblCategoryTitle.Click += lblCategoryTitle_Click;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCategory.BackColor = Color.MediumPurple;
            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddCategory.ForeColor = Color.White;
            btnAddCategory.Location = new Point(126, 23);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(35, 35);
            btnAddCategory.TabIndex = 1;
            btnAddCategory.Text = "+";
            btnAddCategory.UseVisualStyleBackColor = false;
            btnAddCategory.Click += btnAddCategory_Click;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(flowProduct);
            panelRight.Controls.Add(panelRightHeader);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(0, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(357, 518);
            panelRight.TabIndex = 0;
            panelRight.Paint += panelRight_Paint;
            // 
            // flowProduct
            // 
            flowProduct.AutoScroll = true;
            flowProduct.Dock = DockStyle.Fill;
            flowProduct.Location = new Point(0, 84);
            flowProduct.Name = "flowProduct";
            flowProduct.Size = new Size(357, 434);
            flowProduct.TabIndex = 4;
            // 
            // panelRightHeader
            // 
            panelRightHeader.Controls.Add(lblProductTitle);
            panelRightHeader.Controls.Add(btnAddProduct);
            panelRightHeader.Dock = DockStyle.Top;
            panelRightHeader.Location = new Point(0, 0);
            panelRightHeader.Name = "panelRightHeader";
            panelRightHeader.Size = new Size(357, 84);
            panelRightHeader.TabIndex = 3;
            // 
            // lblProductTitle
            // 
            lblProductTitle.AutoSize = true;
            lblProductTitle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductTitle.Location = new Point(31, 28);
            lblProductTitle.Name = "lblProductTitle";
            lblProductTitle.Size = new Size(145, 25);
            lblProductTitle.TabIndex = 0;
            lblProductTitle.Text = "Danh sách món";
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = Color.MediumPurple;
            btnAddProduct.Dock = DockStyle.Right;
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(246, 0);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(111, 84);
            btnAddProduct.TabIndex = 1;
            btnAddProduct.Text = "+ Thêm món";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // ucProductPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(splitContainer1);
            Name = "ucProductPage";
            Size = new Size(539, 518);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            panelLeftHeader.ResumeLayout(false);
            panelLeftHeader.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRightHeader.ResumeLayout(false);
            panelRightHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Panel panelLeft;
        private Label lblCategoryTitle;
        private Panel panelRight;
        private Button btnAddCategory;
        private Label lblProductTitle;
        private Button btnAddProduct;
        private Panel panelRightHeader;
        private FlowLayoutPanel flowProduct;
        private Panel panelLeftHeader;
        private FlowLayoutPanel flowCategory;
    }
}

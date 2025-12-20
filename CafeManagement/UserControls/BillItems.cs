using System;
using System.Windows.Forms;

namespace CafeManagement.UserControls
{
    public partial class BillItems : UserControl
    {
        // 🔥 Sự kiện gửi OrderID về form cha
        public event Action<int> OnBillClicked;

        private int _orderId;

        public BillItems()
        {
            InitializeComponent();

            // 🔥 Bắt click cho toàn bộ control
            RegisterClickEvent(this);

        }

        // ===== Gán dữ liệu =====
        public void SetData(int orderId, DateTime checkout, string tableName, decimal total)
        {
            _orderId = orderId;

            lblBillID.Text = orderId.ToString();
            lblBillTime.Text = checkout.ToString("dd/MM/yyyy HH:mm");
            lblBillTable.Text = tableName;
            lblTotalPrice.Text = total.ToString("N0") + " đ";
        }

        // ===== Khi click =====
        private void BillItem_Click(object sender, EventArgs e)
        {
            OnBillClicked?.Invoke(_orderId);
        }

        private void InitializeComponent()
        {
            lblBillID = new Label();
            lblBillTime = new Label();
            lblBillTable = new Label();
            lblTotalPrice = new Label();
            SuspendLayout();
            // 
            // lblBillID
            // 
            lblBillID.AutoSize = true;
            lblBillID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillID.ForeColor = Color.FromArgb(101, 64, 116);
            lblBillID.Location = new Point(17, 9);
            lblBillID.Name = "lblBillID";
            lblBillID.Size = new Size(27, 21);
            lblBillID.TabIndex = 0;
            lblBillID.Text = "ID";
            lblBillID.Click += label1_Click;
            // 
            // lblBillTime
            // 
            lblBillTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblBillTime.AutoSize = true;
            lblBillTime.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillTime.ForeColor = Color.Gray;
            lblBillTime.Location = new Point(195, 9);
            lblBillTime.Name = "lblBillTime";
            lblBillTime.Size = new Size(137, 21);
            lblBillTime.TabIndex = 0;
            lblBillTime.Text = "04/12/2025 08:30";
            // 
            // lblBillTable
            // 
            lblBillTable.AutoSize = true;
            lblBillTable.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBillTable.ForeColor = Color.Black;
            lblBillTable.Location = new Point(17, 42);
            lblBillTable.Name = "lblBillTable";
            lblBillTable.Size = new Size(52, 21);
            lblBillTable.TabIndex = 0;
            lblBillTable.Text = "Bàn 5";
            lblBillTable.Click += label1_Click;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.ForeColor = Color.FromArgb(101, 64, 116);
            lblTotalPrice.Location = new Point(228, 35);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(98, 30);
            lblTotalPrice.TabIndex = 0;
            lblTotalPrice.Text = "45,000 đ";
            lblTotalPrice.Click += label1_Click;
            // 
            // BillItems
            // 
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblBillTime);
            Controls.Add(lblBillTable);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblBillID);
            Name = "BillItems";
            Size = new Size(338, 76);
            ResumeLayout(false);
            PerformLayout();

        }

        // ===== Đệ quy gán click cho tất cả control con =====
        private void RegisterClickEvent(Control control)
        {
            control.Click += BillItem_Click;

            foreach (Control child in control.Controls)
            {
                RegisterClickEvent(child);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private Label lblBillID;
        private Label lblBillTime;
        private Label lblBillTable;
        private Label lblTotalPrice;
    }
}

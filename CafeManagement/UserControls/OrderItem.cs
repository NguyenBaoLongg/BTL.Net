using CafeManagement.Models;

namespace CafeManagement.UserControls
{
    public partial class OrderItem : UserControl
    {
        private Product? product;

        public Product? Product
        {
            get => product;
            set
            {
                product = value;

                if (product != null)
                {
                    // Hiển thị tên sản phẩm
                    lblProductName.Text = product.ProductName;

                    // Hiển thị giá
                    lblPrice.Text = product.Price.ToString("N0") + " VND";

                    // Load ảnh sản phẩm từ URL
                    if (!string.IsNullOrEmpty(product.ImageURL))
                    {
                        try
                        {
                            imgProduct.SizeMode = PictureBoxSizeMode.Zoom;  // tránh méo ảnh
                            imgProduct.LoadAsync(product.ImageURL);       // Load ảnh URL không treo UI
                        }
                        catch
                        {
                            imgProduct.Image = null; // tránh crash nếu lỗi
                        }
                    }
                    else
                    {
                        imgProduct.Image = null;
                    }
                }
            }
        }

        private int quantity = 1;
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                tbAmount.Text = quantity.ToString(); // cập nhật textbox hiển thị số lượng
            }
        }

        public event EventHandler? Removed;
        public event EventHandler? QuantityChanged;

        public OrderItem()
        {
            InitializeComponent();

            // Đồng bộ textbox khi người dùng nhập tay
            tbAmount.Leave += (s, e) => ParseAndSetQuantityFromTextbox();
            tbAmount.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    ParseAndSetQuantityFromTextbox();
                    e.SuppressKeyPress = true;
                }
            };

        }
        private void ParseAndSetQuantityFromTextbox()
        {
            int parsed;
            if (!int.TryParse(tbAmount.Text, out parsed) || parsed < 1)
                parsed = 1;

            if (parsed != quantity)
            {
                quantity = parsed;
                tbAmount.Text = quantity.ToString();
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnDecrease_Click(object sender, EventArgs e)
        {
            if (Quantity > 1)
            {
                Quantity--;
                QuantityChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                Removed?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnIncrease_Click(object sender, EventArgs e)
        {
            Quantity++;
            QuantityChanged?.Invoke(this, EventArgs.Empty);
        }

        private void lblProductName_Click(object sender, EventArgs e)
        {

        }
    }
}

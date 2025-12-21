using System;
using System.Drawing;
using System.Windows.Forms;
using CafeManagement.DAO;
using CafeManagement.Helpers;

namespace CafeManagement.Forms.Product
{
    public partial class AddProductForm : Form
    {
        // categoryId được truyền từ màn danh mục/sản phẩm
        private int categoryId = -1;

        // productId > 0 => chế độ sửa; productId <= 0 => chế độ thêm
        private int productId = -1;

        public AddProductForm()
        {
            InitializeComponent();
            ConfigurePriceControl();
        }

        // Thêm sản phẩm theo Category
        public AddProductForm(int cateId) : this()
        {
            categoryId = cateId;
        }

        // Sửa sản phẩm (để khớp ucProductCard gọi new AddProductForm(categoryId, productId))
        public AddProductForm(int cateId, int prodId) : this(cateId)
        {
            productId = prodId;

            // (tuỳ chọn) đổi title form để dễ hiểu
            this.Text = "Sửa sản phẩm";
        }

        private void ConfigurePriceControl()
        {
            // NumericUpDown mặc định Maximum = 100 nên nhập giá > 100 sẽ bị tự “tụt” về 100.
            nudPrice.Minimum = 0;
            nudPrice.Maximum = 1_000_000_000m; // 1 tỷ
            nudPrice.DecimalPlaces = 0;
            nudPrice.ThousandsSeparator = true;
            nudPrice.Increment = 1000m;
        }

        // Public properties để ucProductCard/ucProductPage prefill dữ liệu
        public string ProductName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        public decimal ProductPrice
        {
            get => nudPrice.Value;
            set
            {
                // Tránh crash nếu DB có giá lớn hơn Maximum hiện tại
                EnsurePriceInRange(value);
                nudPrice.Value = value;
            }
        }

        public Image? ProductImage
        {
            get => picImage.Image;
            set => picImage.Image = value;
        }

        private void EnsurePriceInRange(decimal value)
        {
            if (value < nudPrice.Minimum) nudPrice.Minimum = value;
            if (value > nudPrice.Maximum) nudPrice.Maximum = value;
        }

        private void btnChooseImg_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picImage.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Tên sản phẩm không được để trống");
                return;
            }

            if (categoryId <= 0)
            {
                MessageBox.Show("Danh mục sản phẩm không hợp lệ");
                return;
            }

            decimal price = nudPrice.Value;

            // Nếu có ảnh thì convert => byte[]
            byte[]? imgBytes = null;
            if (picImage.Image != null)
            {
                imgBytes = ImageHelper.ImageToBytes(picImage.Image);
            }

            try
            {
                if (productId > 0)
                {
                    // EDIT MODE: nếu không chọn ảnh mới (imgBytes null) => ProductDAO.Update sẽ giữ ảnh cũ
                    new ProductDAO().Update(productId, name, price, imgBytes, categoryId);
                }
                else
                {
                    // ADD MODE: bắt buộc phải có ảnh
                    if (imgBytes == null || imgBytes.Length == 0)
                    {
                        MessageBox.Show("Bạn phải chọn ảnh sản phẩm");
                        return;
                    }

                    new ProductDAO().Insert(name, price, imgBytes, categoryId);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu sản phẩm: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
        }
    }
}

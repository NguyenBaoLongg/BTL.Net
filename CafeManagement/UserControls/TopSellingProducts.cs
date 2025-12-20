using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafeManagement.UserControls
{
    public partial class TopSellingProducts : UserControl
    {
        public TopSellingProducts()
        {
            InitializeComponent();
        }

        public void SetData(int stt, string productName, string imageUrl, int totalSold)
        {
            // Số thứ tự
            labelStt.Text = stt.ToString();

            // Tên sản phẩm
            lblNameProduct.Text = productName;

            // Số lượng đã bán
            lblAmount.Text = $"{totalSold} đã bán";

            // Load ảnh từ URL
            try
            {
                pictureBox2.Load(imageUrl);
                pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                pictureBox2.Image = null; // hoặc ảnh mặc định
            }
        }
    }
}

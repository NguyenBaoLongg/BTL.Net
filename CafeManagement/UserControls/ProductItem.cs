using CafeManagement.Helpers;
using CafeManagement.Models;
using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace CafeManagement.UserControls
{
    public partial class ProductItem : UserControl
    {
        public event EventHandler? AddClicked;

        public ProductItem()
        {
            InitializeComponent();
        }

        private Product? product;

        public Product? Product
        {
            get => product;
            set
            {
                product = value;
                UpdateUI();
            }
        }

        private async void UpdateUI()
        {
            if (product == null)
            {
                lbProductName.Text = "Product";
                lbPrice.Text = "0";
                imgProduct.Image = null;
                return;
            }

            lbProductName.Text = product.ProductName;
            lbPrice.Text = product.Price.ToString("N0") + " đ";

            imgProduct.Image = null;

            if (string.IsNullOrEmpty(product.ImageURL))
                return;

            // 1) base64
            try
            {
                if (product.ImageURL.Length > 100)
                {
                    var bytes = Convert.FromBase64String(product.ImageURL);
                    var img = ImageHelper.BytesToImage(bytes);
                    if (img != null) imgProduct.Image = img;
                    return;
                }
            }
            catch { }

            // 2) local file
            try
            {
                if (File.Exists(product.ImageURL))
                {
                    imgProduct.Image = Image.FromFile(product.ImageURL);
                    return;
                }
            }
            catch { }

            // 3) HTTP(s) URL
            try
            {
                if (Uri.IsWellFormedUriString(product.ImageURL, UriKind.Absolute))
                {
                    var bytes = await Task.Run(async () =>
                    {
                        using var httpClient = new HttpClient();
                        return await httpClient.GetByteArrayAsync(product.ImageURL);
                    });

                    using var ms = new MemoryStream(bytes);
                    var img = Image.FromStream(ms);

                    if (imgProduct.IsHandleCreated)
                        imgProduct.Invoke((MethodInvoker)(() => imgProduct.Image = img));

                    return;
                }
            }
            catch
            {
                if (imgProduct.IsHandleCreated)
                    imgProduct.Invoke((MethodInvoker)(() => imgProduct.Image = null));
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}

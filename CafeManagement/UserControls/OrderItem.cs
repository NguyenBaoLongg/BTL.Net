using CafeManagement.Helpers;
using CafeManagement.Models;
using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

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
                    lblProductName.Text = product.ProductName;
                    lblPrice.Text = product.Price.ToString("N0") + " VND";

                    LoadProductImageAsync();
                }
            }
        }

        private async void LoadProductImageAsync()
        {
            imgProduct.Image = null;
            imgProduct.SizeMode = PictureBoxSizeMode.Zoom;

            if (product == null || string.IsNullOrEmpty(product.ImageURL))
                return;

            // base64
            try
            {
                if (product.ImageURL.Length > 100)
                {
                    var bytes = Convert.FromBase64String(product.ImageURL);
                    imgProduct.Image = ImageHelper.BytesToImage(bytes);
                    return;
                }
            }
            catch { }

            // local file
            try
            {
                if (File.Exists(product.ImageURL))
                {
                    imgProduct.Image = Image.FromFile(product.ImageURL);
                    return;
                }
            }
            catch { }

            // http(s)
            try
            {
                if (Uri.IsWellFormedUriString(product.ImageURL, UriKind.Absolute))
                {
                    using var httpClient = new HttpClient();
                    var bytes = await httpClient.GetByteArrayAsync(product.ImageURL);
                    using var ms = new MemoryStream(bytes);
                    imgProduct.Image = Image.FromStream(ms);
                    return;
                }
            }
            catch
            {
                imgProduct.Image = null;
            }
        }

        private int quantity = 1;
        public int Quantity
        {
            get => quantity;
            set
            {
                quantity = value;
                tbAmount.Text = quantity.ToString();
            }
        }

        public event EventHandler? Removed;
        public event EventHandler? QuantityChanged;

        public OrderItem()
        {
            InitializeComponent();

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
            if (!int.TryParse(tbAmount.Text, out int parsed) || parsed < 1)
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

﻿using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using CafeManagement.DAO;
using CafeManagement.Forms.Product;
using CafeManagement.Models;
using CafeManagement.Helpers;

namespace CafeManagement.UserControls.Products
{
    public partial class ucProductCard : UserControl
    {
        private Product product;
        public event EventHandler? OnEditClick;
        public event EventHandler? OnProductDeleted;

        public ucProductCard(Product prod)
        {
            InitializeComponent();
            product = prod;
            LoadData();
        }

        private void LoadData()
        {
            lblName.Text = product.Name;
            lblPrice.Text = product.Price.ToString("C");

            picImage.Image = null;

            // First try explicit byte[] in Product.Image
            try
            {
                if (product.Image != null && product.Image.Length > 0)
                {
                    picImage.Image = ImageHelper.BytesToImage(product.Image);
                    return;
                }
            }
            catch { }

            if (!string.IsNullOrEmpty(product.ImageURL))
            {
                // Try base64
                try
                {
                    if (product.ImageURL.Length > 100)
                    {
                        var bytes = Convert.FromBase64String(product.ImageURL);
                        picImage.Image = ImageHelper.BytesToImage(bytes);
                        return;
                    }
                }
                catch { }

                // Try local file
                try
                {
                    if (File.Exists(product.ImageURL))
                    {
                        picImage.Image = Image.FromFile(product.ImageURL);
                        return;
                    }
                }
                catch { }

                // Try HTTP(s)
                try
                {
                    if (Uri.IsWellFormedUriString(product.ImageURL, UriKind.Absolute))
                    {
                        Task.Run(async () =>
                        {
                            try
                            {
                                using var http = new HttpClient();
                                var bytes = await http.GetByteArrayAsync(product.ImageURL);
                                using var ms = new MemoryStream(bytes);
                                var img = Image.FromStream(ms);
                                picImage.Invoke((MethodInvoker)(() => picImage.Image = img));
                            }
                            catch { }
                        });
                        return;
                    }
                }
                catch { }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var form = new AddProductForm(product.CategoryId, product.Id)
            {
                ProductName = product.Name,
                ProductPrice = product.Price
            };

            // Prefill current image if we have it
            if (picImage.Image != null)
                form.ProductImage = (Image)picImage.Image.Clone();

            if (form.ShowDialog() == DialogResult.OK)
            {
                var updated = new ProductDAO().GetById(product.Id);
                if (updated != null)
                {
                    product = updated;
                    LoadData();
                }
                OnEditClick?.Invoke(this, EventArgs.Empty);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                new ProductDAO().Delete(product.Id);
                OnProductDeleted?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

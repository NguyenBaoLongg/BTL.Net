using CafeManagement.DAO;
using CafeManagement.Models;
using CafeManagement.UserControls;
using System.Data;
using CafeManagement.Forms.Product;
using CafeManagement.UserControls.Products;
using ProductModel = CafeManagement.Models.Product;


using Table = CafeManagement.Models.Table;

namespace CafeManagement.Forms
{
    public partial class ucCashier : UserControl
    {
        private ProductDAO productDAO = new ProductDAO();
        private TableDAO tableDAO = new TableDAO();
        private CategoryDAO categoryDAO = new CategoryDAO();

        private List<OrderItem> orderList = new List<OrderItem>();

        private string currentSearchKeyword = ""; // Từ khóa tìm kiếm hiện tại
        private int? currentCategoryId = null; // Danh mục hiện tại, có thể là null nếu không chọn danh mục

        private Button? selectedTable = null; // Lưu bàn đang chọn
        private Button? selectedCategory = null; // lưu danh mục đang chọn
        public ucCashier()
        {
            InitializeComponent();

            LoadTables();       // Load bàn
            LoadCategories();   // Load danh mục (mặc định All)
            LoadProducts();     // Load tất cả sản phẩm

            numDiscount.ValueChanged += (s, e) => UpdateTotalPrice();

        }

        private void LoadTables()
        {
            panelTables.Controls.Clear(); // Xóa các item cũ trong panelTables
            panelTables.AutoScroll = true;
            panelTables.FlowDirection = FlowDirection.LeftToRight; // Hiển thị các button theo chiều ngang
            panelTables.WrapContents = true; // Cho phép xuống dòng khi không đủ chỗ

            List<Table> tables = tableDAO.GetAllTables(); // Lấy tất cả bàn từ database

            foreach (var table in tables)
            {
                Button btnTable = new Button
                {
                    Text = table.TableName,
                    Width = 95,
                    Height = 95,
                    Margin = new Padding(12),
                    FlatStyle = FlatStyle.Flat, // Sử dụng phong cách phẳng để loại bỏ hiệu ứng 3D
                    FlatAppearance = { BorderSize = 1, BorderColor = Color.Gray }, // Viền đơn giản với màu xám
                    Anchor = AnchorStyles.Left | AnchorStyles.Top,
                    Dock = DockStyle.None
                };

                // Màu mặc định (Trống = trắng, có khách = đỏ)
                btnTable.BackColor = table.Status ? Color.Red : Color.White;

                // Sự kiện click khi chọn bàn
                btnTable.Click += (s, e) =>
                {
                    if (s is Button clickedButton)
                    {
                        var tableStatus = table.Status;

                        // Nếu đang có order chưa lưu ở bàn cũ, confirm đổi bàn
                        if (!ConfirmChangeTable()) return;

                        // Nếu bàn đỏ, confirm thao tác
                        if (!ConfirmTableOccupied(table)) return;

                        // Reset màu bàn trước đó nếu có
                        if (selectedTable != null)
                        {
                            var prevTable = selectedTable.Tag as Table;
                            selectedTable.BackColor = prevTable?.Status == true ? Color.Red : Color.White;
                            ResetInfoBill();
                        }

                        clickedButton.BackColor = Color.LightBlue;
                        clickedButton.Tag = table;

                        selectedTable = clickedButton;

                        lblTitleTable.Text = table.TableName;

                        panelOrders.Controls.Clear();
                        orderList.Clear();

                        // Nếu click vào bàn có order chưa thanh toán và orderList hiện tại không rỗng (vừa thêm sản phẩm "Mang đi")
                        var unpaidOrder = new OrderDAO().GetUnpaidOrderByTable(table.TableID);

                        if (unpaidOrder != null && unpaidOrder.Status == 0)
                        {
                            LoadOrderDetails(unpaidOrder.OrderID);

                            // Load discount từ DB
                            numDiscount.Value = unpaidOrder.Discount;
                        }
                    }
                };

                // Lưu bàn vào Tag để khi cần reset lại màu sắc
                btnTable.Tag = table;

                // Thêm button vào panelTables
                panelTables.Controls.Add(btnTable);
            }
        }

        private void LoadOrderDetails(int orderId)
        {
            var details = new OrderDetailDAO().GetOrderDetails(orderId);

            foreach (var d in details)
            {
                var product = productDAO.GetProductById(d.ProductID);

                OrderItem item = new OrderItem
                {
                    Product = product,
                    Quantity = d.Amount
                };

                item.Removed += (s, e) =>
                {
                    orderList.Remove(item);
                    panelOrders.Controls.Remove(item);
                    UpdateTotalPrice();
                };

                item.QuantityChanged += (s, e) =>
                {
                    UpdateTotalPrice();
                };

                orderList.Add(item);
                panelOrders.Controls.Add(item);
            }

            UpdateTotalPrice();
        }

        private void LoadCategories()
        {
            panelCategories.Controls.Clear(); // Xóa các item cũ trong panelCategories
            panelCategories.AutoScroll = true; // Cho phép cuộn khi vượt quá kích thước
            panelCategories.FlowDirection = FlowDirection.LeftToRight; // Hiển thị các button theo chiều ngang
            panelCategories.WrapContents = true; // Cho phép xuống dòng khi không đủ chỗ

            // Button "Tất cả" để hiển thị tất cả sản phẩm
            Button btnAll = new Button
            {
                Text = "Tất cả",
                Width = 100,
                Height = 40,
                Margin = new Padding(10),
                BackColor = Color.LightBlue, // Màu mặc định cho "Tất cả"
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 1, BorderColor = Color.Gray },
                Dock = DockStyle.None
            };

            selectedCategory = btnAll; // Mặc định chọn "Tất cả" khi load lần đầu

            // Sự kiện khi chọn "Tất cả"
            btnAll.Click += (s, e) =>
            {
                if (selectedCategory != null) selectedCategory.BackColor = Color.White; // Reset màu cũ
                btnAll.BackColor = Color.LightBlue; // Màu xanh cho button đang chọn
                selectedCategory = btnAll;
                LoadProducts(); // Load tất cả sản phẩm
            };
            panelCategories.Controls.Add(btnAll);

            // Load danh mục từ database
            List<Category> categories = categoryDAO.GetAllCategories();

            foreach (var cat in categories)
            {
                Button btn = new Button
                {
                    Text = cat.CategoryName,
                    Width = 100,
                    Height = 40,
                    Margin = new Padding(10),
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    FlatAppearance = { BorderSize = 1, BorderColor = Color.Gray },
                    Tag = cat,
                    Dock = DockStyle.None
                };

                // Sự kiện click vào button danh mục
                btn.Click += (s, e) =>
                {
                    if (selectedCategory != null) selectedCategory.BackColor = Color.White; // Reset màu cũ
                    btn.BackColor = Color.LightBlue; // Màu xanh cho button đang chọn
                    selectedCategory = btn;

                    if (btn.Tag is Category selectedCat)
                    {
                        LoadProducts(selectedCat.CategoryID); // Load sản phẩm theo danh mục
                    }
                };

                panelCategories.Controls.Add(btn);
            }

            // SEARCH BOX
            searchBox.TextChanged += (s, e) =>
            {
                // Khi có sự thay đổi trong ô tìm kiếm, gọi phương thức SearchProducts
                SearchProducts(searchBox.Text);
            };
        }

        // Load sản phẩm theo category (gọi RefreshProducts)
        private void LoadProducts(int? categoryId = null)
        {
            currentCategoryId = categoryId; // Lưu category đang chọn
            RefreshProducts(); // Load theo category + từ khóa hiện tại
        }

        // Search sản phẩm
        public void SearchProducts(string keyword)
        {
            currentSearchKeyword = keyword; // Lưu từ khóa
            RefreshProducts(); // Load theo category + từ khóa hiện tại
        }

        // QUẢN LÝ ORDER
        private void AddToOrder(ProductModel product)
        {
            var existing = orderList.FirstOrDefault(o => o.Product != null && o.Product.ProductID == product.ProductID);

            if (existing != null)
            {
                existing.Quantity += 1; // Tăng số lượng nếu đã có
                UpdateTotalPrice();
                return;
            }

            // Nếu chưa có, tạo OrderItem mới
            OrderItem newItem = new OrderItem
            {
                Product = product,
                Quantity = 1
            };

            // Khi bấm nút xóa trong OrderItem
            newItem.Removed += (s, e) =>
            {
                orderList.Remove(newItem);
                panelOrders.Controls.Remove(newItem);
                UpdateTotalPrice();
            };

            // Khi tăng giảm số lượng trong OrderItem
            newItem.QuantityChanged += (s, e) =>
            {
                UpdateTotalPrice();
            };

            orderList.Add(newItem);
            panelOrders.Controls.Add(newItem);
            UpdateTotalPrice();
        }

        // REFRESH SẢN PHẨM (category + search)
        private void RefreshProducts()
        {
            panelProducts.Controls.Clear();
            panelProducts.AutoScroll = true;
            panelProducts.WrapContents = true;
            panelProducts.FlowDirection = FlowDirection.LeftToRight;

            List<ProductModel> products = productDAO.GetAllProducts();

            if (currentCategoryId.HasValue)
                products = products.Where(p => p.CategoryID == currentCategoryId.Value).ToList();

            if (!string.IsNullOrWhiteSpace(currentSearchKeyword))
                products = products.Where(p => p.ProductName.Contains(currentSearchKeyword, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var p in products)
            {
                ProductItem item = new ProductItem
                {
                    Product = p,
                    Width = 180,
                    Height = 240,
                    Margin = new Padding(10)
                };
                item.AddClicked += (s, e) => AddToOrder(p);
                panelProducts.Controls.Add(item);
            }
        }

        private void UpdateTotalPrice()
        {
            if (orderList.Count == 0)
            {
                lblTmpTotalPrice.Text = "0 VNĐ";
                lblTotalPrice.Text = "0 VNĐ";
                return;
            }

            decimal total = orderList
                .Where(o => o.Product != null)
                .Sum(o => o.Product!.Price * o.Quantity); // giả sử Price là decimal

            // Hiển thị giá gốc
            lblTmpTotalPrice.Text = $"{total:N0} VNĐ";

            // Áp dụng discount (decimal)
            decimal discountPercent = numDiscount.Value; // giữ decimal
            decimal totalAfterDiscount = total - (total * discountPercent / 100);

            lblTotalPrice.Text = $"{totalAfterDiscount:N0} VNĐ";
        }

        // THANH TOÁN
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (orderList.Count == 0)
            {
                MessageBox.Show("Vui lòng có món để thanh toán!", "Thông báo");
                return;
            }

            Table table;

            if (selectedTable == null)
            {
                // Nếu không chọn bàn → sử dụng bàn "Mang đi" (TableID = 0)
                table = tableDAO.GetTableById(0);
            }
            else
            {
                table = selectedTable.Tag as Table;
            }

            var orderDAO = new OrderDAO();

            // Xác nhận thanh toán
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thanh toán?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm != DialogResult.Yes)
                return;

            // Lấy order chưa thanh toán hiện tại
            var unpaidOrder = orderDAO.GetUnpaidOrderByTable(table.TableID);

            // Nếu chưa có order, tạo mới
            if (unpaidOrder == null)
            {
                unpaidOrder = new Order
                {
                    TableID = table.TableID,
                    CheckIn = DateTime.Now,
                    Status = 0, // chưa thanh toán
                    Discount = numDiscount.Value
                };
                unpaidOrder.OrderID = orderDAO.AddOrder(unpaidOrder);
            }

            // 1. Tạo danh sách chi tiết order từ orderList
            List<OrderDetail> details = orderList.Select(o => new OrderDetail
            {
                OrderID = unpaidOrder.OrderID,
                ProductID = o.Product.ProductID,
                Amount = o.Quantity
            }).ToList();

            // 2. Tính tổng tiền và áp dụng discount
            decimal total = orderList.Sum(o => o.Product.Price * o.Quantity);
            decimal discountPercent = numDiscount.Value; // lấy discount hiện tại
            decimal totalAfterDiscount = total - (total * discountPercent / 100);

            // 3. Cập nhật order trong DB và object hiện tại
            orderDAO.UpdateOrder(unpaidOrder.OrderID, totalAfterDiscount, 1, numDiscount.Value);
            unpaidOrder.TotalPrice = totalAfterDiscount;
            unpaidOrder.Status = 1; // đã thanh toán
            unpaidOrder.Discount = discountPercent;

            // 4. Xóa cũ và thêm mới order details
            orderDAO.DeleteDetailsByOrder(unpaidOrder.OrderID);
            new OrderDetailDAO().AddOrderDetails(details);

            // 5. Tăng số lượng bán sản phẩm
            foreach (var item in orderList)
            {
                productDAO.IncreaseQuantitySold(item.Product.ProductID, item.Quantity);
            }

            // 6. Thông báo hoàn tất
            MessageBox.Show("Thanh toán hoàn tất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 7. Hiển thị hóa đơn
            BillForm billForm = new BillForm();
            billForm.LoadBill(unpaidOrder, details, orderList);
            billForm.ShowDialog();

            // Cập nhật trạng thái bàn
            tableDAO.UpdateTableStatus(table.TableID, false); // bàn trống
            table.Status = true;

            // Reset UI sau khi thanh toán
            ResetInfoBill();

            // Reload danh sách bàn
            LoadTables();
        }

        private void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo");
                return;
            }

            var table = selectedTable.Tag as Table;

            // Nếu có món hoặc bàn đang đỏ → xác nhận lưu
            if (orderList.Count > 0 || !table.Status)
            {
                var confirm = MessageBox.Show(
                    "Bạn có muốn lưu order cho bàn này không?",
                    "Xác nhận lưu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                    return; // không lưu nếu từ chối
            }

            // Lưu bàn = đang phục vụ
            tableDAO.UpdateTableStatus(table.TableID, true);
            table.Status = false;
            selectedTable.BackColor = Color.Red;

            // Nếu không có món → chỉ lưu trạng thái bàn
            if (orderList.Count == 0)
            {
                MessageBox.Show("Đã lưu trạng thái bàn.", "Thông báo");

                selectedTable = null;
                numDiscount.Value = 0;
                lblTitleTable.Text = "Chọn bàn";

                return;
            }

            var orderDAO = new OrderDAO();

            // Kiểm tra có Order cũ chưa thanh toán không
            var unpaid = orderDAO.GetUnpaidOrderByTable(table.TableID);
            int orderId;
            Order currentOrder;

            if (unpaid == null)
            {
                // Tạo Order mới
                currentOrder = new Order
                {
                    TableID = table.TableID,
                    CheckIn = DateTime.Now,
                    Status = 0
                };
                orderId = orderDAO.AddOrder(currentOrder);
                currentOrder.OrderID = orderId;
            }
            else
            {
                currentOrder = unpaid;
                orderId = unpaid.OrderID;
            }

            // Lưu order details (ghi đè)
            new OrderDetailDAO().DeleteDetailsByOrder(orderId);

            List<OrderDetail> details = orderList
                .Select(o => new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = o.Product.ProductID,
                    Amount = o.Quantity
                }).ToList();

            new OrderDetailDAO().AddOrderDetails(details);

            // Cập nhật tổng tiền ngay cả khi chưa thanh toán
            decimal total = orderList.Sum(o => o.Product.Price * o.Quantity);
            decimal discountPercent = numDiscount.Value;
            decimal totalAfterDiscount = total - (total * discountPercent / 100);
            orderDAO.UpdateOrder(orderId, totalAfterDiscount, currentOrder.Status, discountPercent);
            currentOrder.TotalPrice = totalAfterDiscount;
            currentOrder.Discount = discountPercent;

            MessageBox.Show($"Đã lưu order cho {table.TableName}", "Thông báo");

            ResetInfoBill();
        }

        // Đặt lại thông tin hóa đơn
        public void ResetInfoBill()
        {
            orderList.Clear();
            panelOrders.Controls.Clear();
            lblTmpTotalPrice.Text = "0 VNĐ";
            lblTotalPrice.Text = "0 VNĐ";
            numDiscount.Value = 0;
            lblTitleTable.Text = "Chọn bàn";
            selectedTable = null;
        }

        private bool ConfirmChangeTable()
        {
            if (orderList.Count > 0 && selectedTable != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có order chưa lưu ở {selectedTable.Text}, đổi bàn sẽ mất dữ liệu. Bạn có muốn tiếp tục?",
                    "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return result == DialogResult.Yes;
            }
            return true;
        }

        private bool ConfirmTableOccupied(Table table)
        {
            if (table.Status)
            {
                var result = MessageBox.Show(
                    $"{table.TableName} đang có order chưa thanh toán. Bạn có truy cập vào?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                return result == DialogResult.Yes;
            }
            return true;
        }

        private void panelProducts_Paint(object sender, PaintEventArgs e)
        {

        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

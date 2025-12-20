using CafeManagement.Models;
using CafeManagement.UserControls;
using iText.IO.Font;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.Diagnostics;


namespace CafeManagement.Forms
{
    public partial class BillForm : Form
    {

        private Order? currentOrder;

        public BillForm()
        {
            InitializeComponent();

            // Tạo cột nếu chưa có
            if (dgvOrders.Columns.Count == 0)
            {
                dgvOrders.Columns.Add("STT", "STT");
                dgvOrders.Columns.Add("ProductName", "Tên sản phẩm");
                dgvOrders.Columns.Add("Quantity", "SL");
                dgvOrders.Columns.Add("TotalPrice", "Thành tiền");
            }

        }

        // Load dữ liệu hóa đơn
        public void LoadBill(Order order, List<OrderDetail> orderDetails, List<OrderItem> orderItems)
        {
            dgvOrders.Rows.Clear();
            currentOrder = order; // Lưu order để in

            lblTable.Text = "Bàn: " + order.TableID;
            lblDate.Text = "Ngày: " + order.CheckIn.ToString("dd/MM/yyyy HH:mm");

            int stt = 1;
            foreach (var item in orderItems)
            {
                if (item.Product != null)
                {
                    dgvOrders.Rows.Add(
                        stt,
                        item.Product.ProductName,
                        item.Quantity,
                        (item.Product.Price * item.Quantity).ToString("N0") + " VNĐ"
                    );
                    stt++;
                }
            }

            lblDiscount.Text = "Giảm giá: " + order.Discount + " %";

            // Tính giá gốc tạm thời từ TotalPrice đã giảm
            decimal tmpTotalPrice = order.Discount > 0
                ? order.TotalPrice / (1 - order.Discount / 100m)
                : order.TotalPrice;

            lblTmpTotalPrice.Text = "Giá gốc: " + tmpTotalPrice.ToString("N0") + " VNĐ";

            // Hiển thị tổng tiền đã giảm
            lblTotalPrice.Text = "Tổng: " + order.TotalPrice.ToString("N0") + " VNĐ";
        }

        private void ExportBillToPDF()
        {
            try
            {
                // Kiểm tra đã có hóa đơn chưa
                if (currentOrder == null) return;

                // Chọn nơi lưu file
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF file (*.pdf)|*.pdf";
                save.FileName = $"HoaDon_Ban{currentOrder.TableID}.pdf";

                if (save.ShowDialog() != DialogResult.OK) return;

                // Khởi tạo pdf
                PdfWriter writer = new PdfWriter(save.FileName);
                PdfDocument pdf = new PdfDocument(writer);
                Document doc = new Document(pdf);

                // Lấy font Arial từ Windows (hỗ trợ Unicode)
                string fontPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    "arial.ttf"
                );

                PdfFont font = PdfFontFactory.CreateFont(
                    fontPath,
                    PdfEncodings.IDENTITY_H, // Encoding Unicode
                    PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED
                );

                doc.Add(new Paragraph("COFFEE SHOP")
                    .SetFont(font)
                    .SetFontSize(26)
                    .SetFontColor(new DeviceRgb(255, 20, 147)) // DeepPink
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(5));

                doc.Add(new Paragraph("Since 2025 • Hotline: 0123 456 789")
                    .SetFont(font)
                    .SetFontSize(10)
                    .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(15));

                doc.Add(new Paragraph("HÓA ĐƠN THANH TOÁN")
                    .SetFont(font)
                    .SetFontSize(16)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(10));
                
                doc.Add(new Paragraph("--------------------------------------------------")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontColor(iText.Kernel.Colors.ColorConstants.GRAY)
                    .SetMarginBottom(10));

                // Thông tin bàn và ngày
                doc.Add(new Paragraph($"Bàn: {currentOrder.TableID}").SetFont(font));
                doc.Add(new Paragraph($"Ngày: {currentOrder.CheckIn:dd/MM/yyyy HH:mm}")
                    .SetFont(font)
                    .SetMarginBottom(5));

                // Bảng hóa đơn
                iText.Layout.Element.Table table =
                    new iText.Layout.Element.Table(4).UseAllAvailableWidth();

                // Header
                table.AddHeaderCell(new Cell().Add(new Paragraph("STT").SetFont(font)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Tên sản phẩm").SetFont(font)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("SL").SetFont(font)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Thành tiền").SetFont(font)));

                // Dữ liệu từ DataGridView
                foreach (DataGridViewRow row in dgvOrders.Rows)
                {
                    if (row.Cells[1].Value != null)
                    {
                        table.AddCell(new Cell().Add(
                            new Paragraph(row.Cells[0].Value.ToString()).SetFont(font)));

                        table.AddCell(new Cell().Add(
                            new Paragraph(row.Cells[1].Value.ToString()).SetFont(font)));

                        table.AddCell(new Cell().Add(
                            new Paragraph(row.Cells[2].Value.ToString()).SetFont(font)));

                        table.AddCell(new Cell().Add(
                            new Paragraph(row.Cells[3].Value.ToString()).SetFont(font)));
                    }
                }

                doc.Add(table);

                // Giá gốc tính lại
                decimal tmpTotalPrice = currentOrder.Discount > 0
                    ? currentOrder.TotalPrice / (1 - currentOrder.Discount / 100m)
                    : currentOrder.TotalPrice;

                // Hiển thị discount và giá gốc
                doc.Add(new Paragraph($"Giảm giá: {currentOrder.Discount} %")
                    .SetFont(font)
                    .SetMarginTop(15)
                    .SetTextAlignment(TextAlignment.RIGHT));
                doc.Add(new Paragraph($"Giá gốc: {tmpTotalPrice:N0} VNĐ")
                    .SetFont(font)
                    .SetMarginBottom(5)
                    .SetTextAlignment(TextAlignment.RIGHT));

                // Tổng tiền đã giảm
                doc.Add(new Paragraph($"Tổng tiền: {currentOrder.TotalPrice:N0} VNĐ")
                    .SetFont(font)
                    .SetFontSize(17)
                    .SetFontColor(iText.Kernel.Colors.ColorConstants.RED)
                    .SetTextAlignment(TextAlignment.RIGHT));

                // Đóng file pdf
                doc.Close();

                // mở pdf sau khi xuất file
                Process.Start(new ProcessStartInfo
                {
                    FileName = save.FileName,
                    UseShellExecute = true
                });

                // Đóng form hóa đơn sau khi xuất
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi xuất PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            ExportBillToPDF();
        }
    }
}

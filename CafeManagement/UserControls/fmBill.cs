using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

// alias Path để tránh xung đột
using IOPath = System.IO.Path;

// ===== iText7 =====
using iText.Kernel.Pdf;
using iText.Kernel.Font;
using iText.IO.Font;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using CafeManagement.UserControls;
using CafeManagement.DAO;

namespace CafeManagement.Forms
{
    public partial class fmBill : UserControl
    {
        private BillItems selectedBillItem = null;
        public fmBill()
        {
            InitializeComponent();
            InitializeSearch();
        }

        private void fmBill_Load(object sender, EventArgs e)
        {
            LoadBills();
            btnExportBill.Click += btnExportBill_Click;
        }

        private void InitializeSearch()
        {
            txtSearch.TextChanged += (s, e) =>
            {
                string keyword = txtSearch.Text.Trim();
                LoadBills(keyword); // Load hóa đơn theo keyword realtime
            };
        }


        private void LoadBills(string keyword = "")
        {
            panelOrderItem.Controls.Clear(); // Xóa các BillItems cũ
            selectedBillItem = null; // Reset BillItem đang chọn

            DataTable dt;

            if (string.IsNullOrEmpty(keyword))
                dt = BillDAO.Instance.GetPaidBills(); // load tất cả
            else
                dt = BillDAO.Instance.SearchPaidBills(keyword); // load theo tìm kiếm

            foreach (DataRow row in dt.Rows)
            {
                BillItems item = new BillItems
                {
                    Width = panelOrderItem.Width - 20,
                    Margin = new Padding(5)
                };

                item.SetData(
                    Convert.ToInt32(row["OrderID"]),
                    Convert.ToDateTime(row["CheckOut"]),
                    row["TableName"].ToString(),
                    Convert.ToDecimal(row["TotalPrice"])
                );

                // Khi click vào BillItem, hiển thị chi tiết hóa đơn
                item.OnBillClicked += (orderId) =>
                {
                    LoadBillDetails(orderId);
                };

                panelOrderItem.Controls.Add(item);
            }
        }
        private void btnExportBill_Click(object sender, EventArgs e)
        {
            ExportBillToPDF();
        }


        private void LoadBillDetails(int orderId)
        {
            // ===== 1. Thông tin hóa đơn =====
            DataRow bill = BillDAO.Instance.GetBillInfo(orderId);
            if (bill == null) return;

            lblBillID.Text = bill["OrderID"].ToString();
            lblBillTable.Text = bill["TableName"].ToString();
            lblCheckIn.Text = Convert.ToDateTime(bill["CheckIn"]).ToString("dd/MM/yyyy HH:mm");
            lblCheckOut.Text = Convert.ToDateTime(bill["CheckOut"]).ToString("dd/MM/yyyy HH:mm");

            decimal discount = Convert.ToDecimal(bill["Discount"]);
            decimal totalAfter = Convert.ToDecimal(bill["TotalPrice"]);

            // ===== 2. Chi tiết món =====
            // Lấy dữ liệu chi tiết hóa đơn
            DataTable dtDetails = BillDAO.Instance.GetBillDetails(orderId);
            dgvBillDetails.DataSource = dtDetails;

            dgvBillDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Giữ chế độ Fill
            dgvBillDetails.RowHeadersVisible = false;
            dgvBillDetails.AllowUserToResizeRows = false;
            dgvBillDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBillDetails.ReadOnly = true;
            dgvBillDetails.MultiSelect = false;

            dgvBillDetails.DefaultCellStyle.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            dgvBillDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            dgvBillDetails.EnableHeadersVisualStyles = false;
            dgvBillDetails.RowTemplate.Height = 48;
            dgvBillDetails.DefaultCellStyle.Padding = new Padding(5, 8, 5, 8);

            // Chỉ cần Refresh và ClearSelection
            dgvBillDetails.Refresh();
            dgvBillDetails.ClearSelection();



            decimal totalTemp = 0;
            foreach (DataRow row in dtDetails.Rows)
                totalTemp += Convert.ToDecimal(row["TotalItemPrice"]);

            lblPriceTemp.Text = totalTemp.ToString("N0") + " đ";
            lblPriceSale.Text = discount.ToString("N0") + " %";
            lblTotalPrice.Text = totalAfter.ToString("N0") + " đ";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            LoadBills(keyword);
        }



        private void ExportBillToPDF()
        {
            try
            {
                // Kiểm tra có dữ liệu không
                if (dgvBillDetails.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có dữ liệu hóa đơn!");
                    return;
                }

                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "PDF file (*.pdf)|*.pdf";
                save.FileName = $"HoaDon_{lblBillID.Text}.pdf";

                if (save.ShowDialog() != DialogResult.OK) return;

                // ===== PDF =====
                PdfWriter writer = new PdfWriter(save.FileName);
                PdfDocument pdf = new PdfDocument(writer);
                Document doc = new Document(pdf);

                // ===== FONT =====
                string fontRegularPath = IOPath.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    "arial.ttf"
                );

                string fontBoldPath = IOPath.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
                    "arialbd.ttf"
                );

                PdfFont font = PdfFontFactory.CreateFont(
                    fontRegularPath,
                    PdfEncodings.IDENTITY_H,
                    PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED
                );

                PdfFont fontBold = PdfFontFactory.CreateFont(
                    fontBoldPath,
                    PdfEncodings.IDENTITY_H,
                    PdfFontFactory.EmbeddingStrategy.PREFER_EMBEDDED
                );

                // ===== TITLE =====
                doc.Add(new Paragraph("COFFEE SHOP")
                    .SetFont(fontBold)
                    .SetFontSize(22)
                    .SetFontColor(ColorConstants.PINK)
                    .SetTextAlignment(TextAlignment.CENTER));

                doc.Add(new Paragraph("HÓA ĐƠN THANH TOÁN")
                    .SetFont(fontBold)
                    .SetFontSize(16)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(15));

                // ===== INFO =====
                doc.Add(new Paragraph($"Mã hóa đơn: {lblBillID.Text}").SetFont(font));
                doc.Add(new Paragraph($"Bàn: {lblBillTable.Text}").SetFont(font));
                doc.Add(new Paragraph($"Check In: {lblCheckIn.Text}").SetFont(font));
                doc.Add(new Paragraph($"Check Out: {lblCheckOut.Text}").SetFont(font));
                doc.Add(new Paragraph(" "));

                // ===== TABLE =====
                Table table = new Table(5).UseAllAvailableWidth();

                table.AddHeaderCell(new Cell().Add(new Paragraph("STT").SetFont(fontBold)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Tên món").SetFont(fontBold)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("SL").SetFont(fontBold)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Đơn giá").SetFont(fontBold)));
                table.AddHeaderCell(new Cell().Add(new Paragraph("Thành tiền").SetFont(fontBold)));

                int stt = 1;
                foreach (DataGridViewRow row in dgvBillDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    table.AddCell(new Cell().Add(new Paragraph(stt.ToString()).SetFont(font)));
                    table.AddCell(new Cell().Add(new Paragraph(row.Cells["ProductName"].Value.ToString()).SetFont(font)));
                    table.AddCell(new Cell().Add(new Paragraph(row.Cells["Amount"].Value.ToString()).SetFont(font)));
                    table.AddCell(new Cell().Add(new Paragraph(row.Cells["Price"].Value.ToString()).SetFont(font)));
                    table.AddCell(new Cell().Add(new Paragraph(row.Cells["TotalItemPrice"].Value.ToString()).SetFont(font)));

                    stt++;
                }

                doc.Add(table);
                doc.Add(new Paragraph(" "));

                // ===== TOTAL =====
                doc.Add(new Paragraph($"Tạm tính: {lblPriceTemp.Text}")
                    .SetFont(font)
                    .SetTextAlignment(TextAlignment.RIGHT));

                doc.Add(new Paragraph($"Giảm giá: {lblPriceSale.Text}")
                    .SetFont(font)
                    .SetTextAlignment(TextAlignment.RIGHT));

                doc.Add(new Paragraph($"TỔNG THANH TOÁN: {lblTotalPrice.Text}")
                    .SetFont(fontBold)
                    .SetFontSize(16)
                    .SetFontColor(ColorConstants.RED)
                    .SetTextAlignment(TextAlignment.RIGHT));

                doc.Close();

                Process.Start(new ProcessStartInfo
                {
                    FileName = save.FileName,
                    UseShellExecute = true
                });

                MessageBox.Show("Xuất PDF thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi PDF");
            }
        }



    }
}

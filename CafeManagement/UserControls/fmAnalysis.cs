using CafeManagement.DAO;
using CafeManagement.UserControls;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace btl
{
    public partial class fmAnalysis : UserControl
    {
        private Chart chart1;
        private decimal totalRevenueTodayValue;
        private decimal compareRevenuePercent;

        public fmAnalysis()
        {
            InitializeComponent();
            this.Load += fmAnalysis_Load;
        }

        // ================= LOAD =================
        private void fmAnalysis_Load(object sender, EventArgs e)
        {
            InitChart();

            LoadChart_DoanhThuTheoNgay();
            LoadRevenueSummary();
            LoadCurrentTime();
            LoadTopSellingProducts();
        }

        // ================= INIT CHART =================
        private void InitChart()
        {
            chart1 = new Chart();
            chart1.Dock = DockStyle.Fill;
            chart1.BackColor = Color.White;

            chartDisplay.Controls.Clear();
            chartDisplay.Controls.Add(chart1);
        }

        // ================= RESET CHART =================
        private void ResetChart(string title)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            ChartArea area = new ChartArea("Main");
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            chart1.ChartAreas.Add(area);
            chart1.Titles.Add(title);
        }

        // ================= THEO NGÀY =================
        private void LoadChart_DoanhThuTheoNgay()
        {
            ResetChart(" Doanh thu theo ngày");

            Series series = CreateSeries();

            DataTable dt = AnalysisDAO.Instance.GetRevenueByDay();

            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(
                    Convert.ToDateTime(row["RevenueDate"]).ToString("dd/MM"),
                    Convert.ToDecimal(row["TotalRevenue"])
                );
            }

            chart1.Series.Add(series);
        }

        // ================= THEO THÁNG =================
        private void LoadChart_DoanhThuTheoThang()
        {
            ResetChart(" Doanh thu theo tháng");

            Series series = CreateSeries();

            DataTable dt = AnalysisDAO.Instance.GetRevenueByMonth();

            foreach (DataRow row in dt.Rows)
            {
                string label = $"{row["RevenueMonth"]}/{row["RevenueYear"]}";
                series.Points.AddXY(label, Convert.ToDecimal(row["TotalRevenue"]));
            }

            chart1.Series.Add(series);
        }

        // ================= THEO NĂM =================
        private void LoadChart_DoanhThuTheoNam()
        {
            ResetChart(" Doanh thu theo năm");

            Series series = CreateSeries();

            DataTable dt = AnalysisDAO.Instance.GetRevenueByYear();

            foreach (DataRow row in dt.Rows)
            {
                series.Points.AddXY(
                    row["RevenueYear"].ToString(),
                    Convert.ToDecimal(row["TotalRevenue"])
                );
            }

            chart1.Series.Add(series);
        }

        // ================= CREATE SERIES =================
        private Series CreateSeries()
        {
            return new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.MediumSlateBlue
            };
        }


        private void SetActiveButton(Button activeBtn)
        {
            // Danh sách các nút filter
            Button[] buttons = { dayBtn, monthBtn, yearBtn };

            foreach (Button btn in buttons)
            {
                if (btn == activeBtn)
                {
                    // NÚT ĐANG ĐƯỢC CHỌN
                    btn.BackColor = Color.FromArgb(244, 232, 255);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(140, 109, 157);
                    btn.Font = new Font("Microsoft Tai Le", 10, FontStyle.Bold);
                }
                else
                {
                    // NÚT BÌNH THƯỜNG
                    btn.BackColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.Black;
                    btn.Font = new Font("Microsoft Tai Le", 10, FontStyle.Regular);
                }
            }
        }


        // ================= BUTTON EVENTS =================

        private void dayBtn_Click_1(object sender, EventArgs e)
        {
            SetActiveButton(dayBtn);
            LoadChart_DoanhThuTheoNgay();
        }

        private void monthBtn_Click_1(object sender, EventArgs e)
        {
            SetActiveButton(monthBtn);
            LoadChart_DoanhThuTheoThang();
        }

        private void yearBtn_Click_1(object sender, EventArgs e)
        {
            SetActiveButton(yearBtn);
            LoadChart_DoanhThuTheoNam();
        }

        private void LoadRevenueSummary()
        {
            totalRevenueTodayValue = AnalysisDAO.Instance.GetTotalRevenueToday();
            compareRevenuePercent = AnalysisDAO.Instance.CompareRevenueTodayWithYesterday();

            // Tổng doanh thu hôm nay
            lbltotalRevenue.Text = totalRevenueTodayValue.ToString("N0") + " đ";

            // So sánh với hôm qua
            if (compareRevenuePercent >= 0)
            {
                lblcompareTotalRevenue.Text = "+" + compareRevenuePercent.ToString("0.##") + "% so với hôm qua";
                lblcompareTotalRevenue.ForeColor = Color.Green;
            }
            else
            {
                lblcompareTotalRevenue.Text = compareRevenuePercent.ToString("0.##") + "% so với hôm qua";
                lblcompareTotalRevenue.ForeColor = Color.Red;
            }
        }

        private void LoadCurrentTime()
        {
            DateTime now = DateTime.Now;

            lblTime.Text = $"Hôm nay, ngày {now.Day}, tháng {now.Month}, năm {now.Year}";
        }

        private void LoadTopSellingProducts()
        {
            panelTopSellingProducts.Controls.Clear();

            DataTable dt = AnalysisDAO.Instance.GetTop3BestSellingProducts();

            int stt = 1;
            foreach (DataRow row in dt.Rows)
            {
                TopSellingProducts item = new TopSellingProducts();
                item.Width = panelTopSellingProducts.Width - 20;
                item.Margin = new Padding(5);

                item.SetData(
                    stt,
                    row["ProductName"].ToString(),
                    row["ImageURL"].ToString(), // đúng tên cột
                    Convert.ToInt32(row["TotalSold"])
                );

                panelTopSellingProducts.Controls.Add(item);
                stt++;
            }
        }




        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

using Microsoft.Data.SqlClient;
using System.Data;

namespace CafeManagement.DAO
{
    public class AnalysisDAO
    {
        private static AnalysisDAO instance;
        public static AnalysisDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new AnalysisDAO();
                return instance;
            }
        }

        private string connectionString =
            "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        public DataTable GetRevenueByDay()
        {
            DataTable dt = new DataTable();

            string query = @"
                SELECT 
                    CONVERT(date, o.CheckOut) AS RevenueDate,
                    SUM(od.Amount * p.Price) AS TotalRevenue
                FROM Orders o
                JOIN OrderDetails od ON o.OrderID = od.OrderID
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE o.Status = 1
                  AND o.CheckOut IS NOT NULL
                GROUP BY CONVERT(date, o.CheckOut)
                ORDER BY RevenueDate";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        public DataTable GetRevenueByMonth()
        {
            string sql = @"
                SELECT 
                    YEAR(o.CheckIn) AS RevenueYear,
                    MONTH(o.CheckIn) AS RevenueMonth,
                    SUM(od.Amount * p.Price) AS TotalRevenue
                FROM Orders o
                JOIN OrderDetails od ON o.OrderID = od.OrderID
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE o.Status = 1
                GROUP BY YEAR(o.CheckIn), MONTH(o.CheckIn)
                ORDER BY RevenueYear, RevenueMonth";

            return ExecuteQuery(sql);
        }

        // ================= DOANH THU THEO NĂM =================
        public DataTable GetRevenueByYear()
        {
            string sql = @"
                SELECT 
                    YEAR(o.CheckIn) AS RevenueYear,
                    SUM(od.Amount * p.Price) AS TotalRevenue
                FROM Orders o
                JOIN OrderDetails od ON o.OrderID = od.OrderID
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE o.Status = 1
                GROUP BY YEAR(o.CheckIn)
                ORDER BY RevenueYear";

            return ExecuteQuery(sql);
        }

        // ================= TỔNG DOANH THU HÔM NAY =================
        public decimal GetTotalRevenueToday()
        {
            string sql = @"
                SELECT 
                    ISNULL(SUM(od.Amount * p.Price), 0)
                FROM Orders o
                JOIN OrderDetails od ON o.OrderID = od.OrderID
                JOIN Products p ON od.ProductID = p.ProductID
                WHERE o.Status = 1
                  AND CAST(o.CheckOut AS DATE) = CAST(GETDATE() AS DATE)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        // ================= TỔNG DOANH THU HÔM QUA =================
        public decimal CompareRevenueTodayWithYesterday()
        {
            string sql = @"
                DECLARE @Today DECIMAL(18,2) = (
                    SELECT ISNULL(SUM(od.Amount * p.Price), 0)
                    FROM Orders o
                    JOIN OrderDetails od ON o.OrderID = od.OrderID
                    JOIN Products p ON od.ProductID = p.ProductID
                    WHERE o.Status = 1
                      AND CAST(o.CheckOut AS DATE) = CAST(GETDATE() AS DATE)
                );

                DECLARE @Yesterday DECIMAL(18,2) = (
                    SELECT ISNULL(SUM(od.Amount * p.Price), 0)
                    FROM Orders o
                    JOIN OrderDetails od ON o.OrderID = od.OrderID
                    JOIN Products p ON od.ProductID = p.ProductID
                    WHERE o.Status = 1
                      AND CAST(o.CheckOut AS DATE) = CAST(DATEADD(DAY, -1, GETDATE()) AS DATE)
                );

                SELECT 
                    CASE 
                        WHEN @Yesterday = 0 THEN 100
                        ELSE ((@Today - @Yesterday) / @Yesterday) * 100
                    END";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public DataTable GetTop3BestSellingProducts()
        {
            DataTable dt = new DataTable();

            string sql = @"
        SELECT TOP 3
            p.ProductID,
            p.ProductName,
            p.Price,
            p.ImageURL,
            SUM(od.Amount) AS TotalSold
        FROM OrderDetails od
        JOIN Products p ON od.ProductID = p.ProductID
        JOIN Orders o ON od.OrderID = o.OrderID
        WHERE o.Status = 1
        GROUP BY p.ProductID, p.ProductName, p.Price, p.ImageURL
        ORDER BY TotalSold DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                conn.Open();
                da.Fill(dt);
            }

            return dt;
        }



        private DataTable ExecuteQuery(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }
    }
}

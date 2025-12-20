using Microsoft.Data.SqlClient;
using System.Data;

namespace CafeManagement.DAO
{
    public class BillDAO
    {
        private static BillDAO instance;
        public static BillDAO Instance
        {
            get
            {
                if (instance == null)
                    instance = new BillDAO();
                return instance;
            }
        }

        private string connectionString =
            "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        // ✅ Lấy danh sách bill đã thanh toán
        public DataTable GetPaidBills()
        {
            string sql = @"
                SELECT 
                    o.OrderID,
                    o.CheckOut,
                    t.TableName,
                    o.TotalPrice
                FROM Orders o
                JOIN TableCafe t ON o.TableID = t.TableID
                WHERE o.Status = 1
                ORDER BY o.CheckOut DESC";

            return ExecuteQuery(sql);
        }

        // ✅ Lấy chi tiết 1 bill
        public DataTable GetBillDetails(int orderId)
        {
            string sql = @"
        SELECT 
            p.ProductName,
            od.Amount,
            p.Price,
            (od.Amount * p.Price) AS TotalItemPrice
        FROM OrderDetails od
        JOIN Products p ON od.ProductID = p.ProductID
        WHERE od.OrderID = @OrderID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public DataRow GetBillInfo(int orderId)
        {
            string sql = @"
        SELECT 
            o.OrderID,
            o.CheckIn,
            o.CheckOut,
            t.TableName,
            o.TotalPrice,
            o.Discount
        FROM Orders o
        JOIN TableCafe t ON o.TableID = t.TableID
        WHERE o.OrderID = @OrderID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public DataTable SearchBills(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT OrderID, TableName, Total FROM Bills " +
                               "WHERE OrderID LIKE @keyword OR TableName LIKE @keyword";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable SearchPaidBills(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"
            SELECT 
                o.OrderID,
                o.CheckOut,
                t.TableName,
                o.TotalPrice
            FROM Orders o
            JOIN TableCafe t ON o.TableID = t.TableID
            WHERE o.Status = 1 
              AND (CAST(o.OrderID AS NVARCHAR) LIKE @keyword OR t.TableName LIKE @keyword)
            ORDER BY o.CheckOut DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }




        private DataTable ExecuteQuery(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }

            return dt;
        }
    }
}

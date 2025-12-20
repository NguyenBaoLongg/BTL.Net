using CafeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CafeManagement.DAO
{
    internal class OrderDAO
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; Integrated Security=True; TrustServerCertificate=True;";

        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Orders";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    orders.Add(new Order
                    {
                        OrderID = (int)reader["OrderID"],
                        CheckIn = (DateTime)reader["CheckIn"],
                        CheckOut = reader["CheckOut"] as DateTime?,
                        TableID = (int)reader["TableID"],
                        Discount = (decimal)reader["Discount"],
                        TotalPrice = (decimal)reader["TotalPrice"],
                        Status = (int)reader["Status"]
                    });
                }
            }

            return orders;
        }

        // Thêm Order mới, trả về OrderID vừa tạo
        public int AddOrder(Order order)
        {
            int orderId = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Orders (CheckIn, TableID, Discount, TotalPrice, Status)
                                 VALUES (@CheckIn, @TableID, @Discount, @TotalPrice, @Status);
                                 SELECT SCOPE_IDENTITY();"; // Lấy OrderID vừa tạo
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CheckIn", order.CheckIn);
                    cmd.Parameters.AddWithValue("@TableID", order.TableID);
                    cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = order.Discount;
                    cmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = order.TotalPrice;
                    cmd.Parameters.AddWithValue("@Status", order.Status);

                    orderId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            return orderId;
        }

        // Cập nhật tổng tiền, discount và trạng thái khi thanh toán hoặc lưu order
        public void UpdateOrder(int orderId, decimal totalPrice, int status = 1, decimal discount = 0.00m)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Orders 
                         SET TotalPrice = @TotalPrice, 
                             Status = @Status, 
                             Discount = @Discount, 
                             CheckOut = CASE WHEN @Status = 1 THEN GETDATE() ELSE CheckOut END
                         WHERE OrderID = @OrderID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Thêm mỗi tham số **1 lần duy nhất**
                    cmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = totalPrice;
                    cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = discount;
                    cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                    cmd.Parameters.Add("@OrderID", SqlDbType.Int).Value = orderId;

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // Để lấy đơn hàng chưa thanh toán theo TableID
        public Order? GetUnpaidOrderByTable(int tableId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TOP 1 * FROM Orders WHERE TableID = @id AND Status = 0 ORDER BY CheckIn DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", tableId);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Order
                    {
                        OrderID = (int)reader["OrderID"],
                        TableID = (int)reader["TableID"],
                        TotalPrice = (decimal)reader["TotalPrice"],
                        Discount = (decimal)reader["Discount"],
                        CheckIn = (DateTime)reader["CheckIn"],
                        Status = (int)reader["Status"]
                    };
                }
                return null;
            }
        }

        // Xóa tất cả chi tiết order theo OrderID
        public void DeleteDetailsByOrder(int orderId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM OrderDetails WHERE OrderID = @orderId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}

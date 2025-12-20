using CafeManagement.Models;
using Microsoft.Data.SqlClient;

namespace CafeManagement.DAO
{
    internal class OrderDetailDAO
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; Integrated Security=True; TrustServerCertificate=True;";

        public List<OrderDetail> GetAllOrderDetails()
        {
            List<OrderDetail> orderDetails = new List<OrderDetail>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM OrderDetails";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    orderDetails.Add(new OrderDetail
                    {
                        OrderDetailID = (int)reader["OrderDetailID"],
                        OrderID = (int)reader["OrderID"],
                        ProductID = (int)reader["ProductID"],
                        Amount = (int)reader["Amount"]
                    });
                }
            }

            return orderDetails;
        }

        // Thêm danh sách chi tiết order
        public void AddOrderDetails(List<OrderDetail> details)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                foreach (var d in details)
                {
                    string query = "INSERT INTO OrderDetails (OrderID, ProductID, Amount) VALUES (@orderId, @productId, @amount)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@orderId", d.OrderID);
                    cmd.Parameters.AddWithValue("@productId", d.ProductID);
                    cmd.Parameters.AddWithValue("@amount", d.Amount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Lấy tất cả chi tiết order theo OrderID
        public List<OrderDetail> GetOrderDetails(int orderId)
        {
            List<OrderDetail> list = new List<OrderDetail>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM OrderDetails WHERE OrderID = @orderId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@orderId", orderId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    OrderDetail od = new OrderDetail
                    {
                        OrderID = (int)reader["OrderID"],
                        ProductID = (int)reader["ProductID"],
                        Amount = (int)reader["Amount"]
                    };
                    list.Add(od);
                }
            }
            return list;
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

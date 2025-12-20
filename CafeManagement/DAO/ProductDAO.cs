using CafeManagement.Models;
using Microsoft.Data.SqlClient;

namespace CafeManagement.DAO
{
    internal class ProductDAO
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        // Lấy sản phẩm theo ID
        public Product GetProductById(int productId)
        {
            Product? product = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE ProductID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", productId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    product = new Product
                    {
                        ProductID = (int)reader["ProductID"],
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        Price = (decimal)reader["Price"],
                        CategoryID = (int)reader["CategoryID"],
                        ImageURL = reader["ImageURL"] as string ?? string.Empty
                    };
                }
            }
            return product;
        }

        public List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = (int)reader["ProductID"],
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        CategoryID = (int)reader["CategoryID"],
                        Status = (bool)reader["Status"],
                        // Kiểm tra nếu Price là DBNull, và chuyển từ int sang decimal
                        Price = (decimal)reader["Price"],
                        ImageURL = reader["ImageURL"] as string ?? string.Empty,
                        QuantitySold = (int)reader["QuantitySold"],

                    });

                }
            }

            return products;
        }
        public List<Product> GetProductsByCategory(int categoryId)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE CategoryID = @CategoryID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = (int)reader["ProductID"],
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        CategoryID = (int)reader["CategoryID"],
                        Status = (bool)reader["Status"],
                        // Kiểm tra nếu Price là DBNull, và chuyển đổi đúng kiểu
                        Price = (decimal)reader["Price"],
                        ImageURL = reader["ImageURL"] as string ?? string.Empty,
                        QuantitySold = (int)reader["QuantitySold"]
                    });

                }
            }

            return products;
        }

        public List<Product> GetProductsByName(string productName)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE ProductName LIKE @ProductName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductName", "%" + productName + "%");  // Tìm kiếm theo tên sản phẩm

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = (int)reader["ProductID"],
                        ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                        CategoryID = (int)reader["CategoryID"],
                        Status = (bool)reader["Status"],
                        Price = (decimal)reader["Price"],
                        ImageURL = reader["ImageURL"] as string ?? string.Empty,
                        QuantitySold = (int)reader["QuantitySold"],
                    });
                }
            }

            return products;
        }

        public void IncreaseQuantitySold(int productId, int amount)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Products SET QuantitySold = QuantitySold + @Amount WHERE ProductID = @ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                cmd.ExecuteNonQuery();
            }
        }

    }
}
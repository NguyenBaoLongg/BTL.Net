using CafeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CafeManagement.DAO
{
    internal class ProductDAO
    {
        private readonly string connectionString =
            "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        public Product? GetProductById(int productId) => GetById(productId);

        public Product? GetById(int id)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "SELECT * FROM Products WHERE ProductID = @id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Product
            {
                ProductID = (int)reader["ProductID"],
                ProductName = reader["ProductName"] as string ?? string.Empty,
                Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? 0.00m : Convert.ToDecimal(reader["Price"]),
                CategoryID = (int)reader["CategoryID"],
                Status = (bool)reader["Status"],
                ImageURL = reader["ImageURL"] as string ?? string.Empty, // có thể là URL hoặc base64
                QuantitySold = reader.IsDBNull(reader.GetOrdinal("QuantitySold")) ? 0 : Convert.ToInt32(reader["QuantitySold"])
            };
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "SELECT * FROM Products";
            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductID = (int)reader["ProductID"],
                    ProductName = reader["ProductName"] as string ?? string.Empty,
                    CategoryID = (int)reader["CategoryID"],
                    Status = (bool)reader["Status"],
                    Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? 0.00m : Convert.ToDecimal(reader["Price"]),
                    ImageURL = reader["ImageURL"] as string ?? string.Empty,
                    QuantitySold = reader.IsDBNull(reader.GetOrdinal("QuantitySold")) ? 0 : Convert.ToInt32(reader["QuantitySold"])
                });
            }

            return products;
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            var products = new List<Product>();

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "SELECT * FROM Products WHERE CategoryID = @CategoryID";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryId;

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductID = (int)reader["ProductID"],
                    ProductName = reader["ProductName"] as string ?? string.Empty,
                    CategoryID = (int)reader["CategoryID"],
                    Status = (bool)reader["Status"],
                    Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? 0.00m : Convert.ToDecimal(reader["Price"]),
                    ImageURL = reader["ImageURL"] as string ?? string.Empty,
                    QuantitySold = reader.IsDBNull(reader.GetOrdinal("QuantitySold")) ? 0 : Convert.ToInt32(reader["QuantitySold"])
                });
            }

            return products;
        }

        public List<Product> GetProductsByName(string productName)
        {
            var products = new List<Product>();

            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "SELECT * FROM Products WHERE ProductName LIKE @ProductName";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 200).Value = "%" + productName + "%";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    ProductID = (int)reader["ProductID"],
                    ProductName = reader["ProductName"] as string ?? string.Empty,
                    CategoryID = (int)reader["CategoryID"],
                    Status = (bool)reader["Status"],
                    Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? 0.00m : Convert.ToDecimal(reader["Price"]),
                    ImageURL = reader["ImageURL"] as string ?? string.Empty,
                    QuantitySold = reader.IsDBNull(reader.GetOrdinal("QuantitySold")) ? 0 : Convert.ToInt32(reader["QuantitySold"])
                });
            }

            return products;
        }

        // Lưu ảnh dưới dạng base64 string trong cột ImageURL (yêu cầu ImageURL là NVARCHAR(MAX))
        public void Insert(string name, decimal price, byte[]? imageBytes, int categoryId)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query =
                "INSERT INTO Products (ProductName, Price, ImageURL, CategoryID, Status) " +
                "VALUES (@name, @price, @image, @categoryId, 1)";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;

            var pPrice = cmd.Parameters.Add("@price", SqlDbType.Decimal);
            pPrice.Precision = 18;
            pPrice.Scale = 2;
            pPrice.Value = price;

            // NVARCHAR(MAX) => size = -1
            string? imageBase64 = EncodeImageToBase64(imageBytes);
            cmd.Parameters.Add("@image", SqlDbType.NVarChar, -1).Value =
                string.IsNullOrEmpty(imageBase64) ? (object)DBNull.Value : imageBase64;

            cmd.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId;

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Update: nếu KHÔNG chọn ảnh mới (imageBytes null/empty) thì GIỮ nguyên ImageURL cũ.
        /// </summary>
        public void Update(int id, string name, decimal price, byte[]? imageBytes, int categoryId)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            bool hasNewImage = imageBytes != null && imageBytes.Length > 0;

            string query = hasNewImage
                ? "UPDATE Products SET ProductName=@name, Price=@price, ImageURL=@image, CategoryID=@categoryId WHERE ProductID=@id"
                : "UPDATE Products SET ProductName=@name, Price=@price, CategoryID=@categoryId WHERE ProductID=@id";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;

            var pPrice = cmd.Parameters.Add("@price", SqlDbType.Decimal);
            pPrice.Precision = 18;
            pPrice.Scale = 2;
            pPrice.Value = price;

            if (hasNewImage)
            {
                string? imageBase64 = EncodeImageToBase64(imageBytes);
                cmd.Parameters.Add("@image", SqlDbType.NVarChar, -1).Value =
                    string.IsNullOrEmpty(imageBase64) ? (object)DBNull.Value : imageBase64;
            }

            cmd.Parameters.Add("@categoryId", SqlDbType.Int).Value = categoryId;

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "DELETE FROM Products WHERE ProductID = @id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.ExecuteNonQuery();
        }

        public void IncreaseQuantitySold(int productId, int amount)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            const string query = "UPDATE Products SET QuantitySold = QuantitySold + @Amount WHERE ProductID = @ProductID";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@Amount", SqlDbType.Int).Value = amount;
            cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;
            cmd.ExecuteNonQuery();
        }

        private static string? EncodeImageToBase64(byte[]? imageBytes)
        {
            if (imageBytes == null || imageBytes.Length == 0) return null;
            return Convert.ToBase64String(imageBytes);
        }
    }
}

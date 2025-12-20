using CafeManagement.Models;
using Microsoft.Data.SqlClient;

namespace CafeManagement.DAO
{
    internal class TableDAO
    {
        private string connectionString = "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; Integrated Security=True; TrustServerCertificate=True;";

        public List<Table> GetAllTables()
        {
            List<Table> tables = new List<Table>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM TableCafe";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    tables.Add(new Table
                    {
                        TableID = (int)reader["TableID"],
                        TableName = reader["TableName"] as string ?? string.Empty,
                        Status = (bool)reader["Status"]
                    });
                }
            }

            return tables;
        }

        // Lấy bàn theo ID
        public Table GetTableById(int tableId)
        {
            Table table = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TableID, TableName, Status FROM TableCafe WHERE TableID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", tableId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            table = new Table
                            {
                                TableID = reader.GetInt32(0),
                                TableName = reader.GetString(1),
                                Status = reader.GetBoolean(2)
                            };
                        }
                    }
                }
            }

            return table;
        }

        // Cập nhật trạng thái bàn
        public void UpdateTableStatus(int tableId, bool status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE TableCafe SET Status = @status WHERE TableID = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@id", tableId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}

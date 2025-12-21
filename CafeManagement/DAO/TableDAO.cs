using CafeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CafeManagement.DAO
{
    internal class TableDAO
    {
        private readonly string connectionString =
            "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        public List<Table> GetAllTables()
        {
            List<Table> tables = new();

            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "SELECT * FROM TableCafe";
            using SqlCommand cmd = new(query, conn);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                tables.Add(new Table
                {
                    TableID = (int)reader["TableID"],
                    TableName = reader["TableName"] as string ?? string.Empty,
                    Status = (bool)reader["Status"] // true=Trống, false=Có khách
                });
            }

            return tables;
        }

        
        // ===== CRUD for Settings page =====

        public void InsertTable(string name)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "INSERT INTO TableCafe (TableName, Status) VALUES (@Name, 0)";
            using SqlCommand cmd = new(query, conn);
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = name;
            cmd.ExecuteNonQuery();
        }


        public void UpdateTable(int id, string newName, bool status)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "UPDATE TableCafe SET TableName=@Name, Status=@Status WHERE TableID=@ID";
            using SqlCommand cmd = new(query, conn);

            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = newName;
            cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public void DeleteTable(int id)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "DELETE FROM TableCafe WHERE TableID=@ID";
            using SqlCommand cmd = new(query, conn);
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
            cmd.ExecuteNonQuery();
        }

        public void UpdateTableStatus(int id, bool status)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "UPDATE TableCafe SET Status=@Status WHERE TableID=@ID";
            using SqlCommand cmd = new(query, conn);

            cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = status;
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

            cmd.ExecuteNonQuery();
        }

        public Table? GetTableById(int id)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();

            const string query = "SELECT * FROM TableCafe WHERE TableID=@ID";
            using SqlCommand cmd = new(query, conn);
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new Table
            {
                TableID = (int)reader["TableID"],
                TableName = reader["TableName"] as string ?? string.Empty,
                Status = (bool)reader["Status"]
            };
        }
    }
}

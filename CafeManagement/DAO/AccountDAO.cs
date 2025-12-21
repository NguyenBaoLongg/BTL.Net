using CafeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace CafeManagement.DAO
{
    internal class AccountDAO
    {
        // Allow both: new AccountDAO() and AccountDAO.Instance
        private static AccountDAO? instance;
        public static AccountDAO Instance => instance ??= new AccountDAO();

        private readonly string connectionString =
            "Server=localhost\\SQLEXPRESS; Database=CafeManagement; Integrated Security=True; TrustServerCertificate=True;";

        public List<Account> GetAllAccounts()
        {
            List<Account> accounts = new List<Account>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Accounts";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    accounts.Add(new Account
                    {
                        UserName = reader["UserName"] as string ?? string.Empty,
                        DisplayName = reader["DisplayName"] as string ?? string.Empty,
                        Password = reader["Password"] as string ?? string.Empty,
                        RoleID = (int)reader["RoleID"]
                    });
                }
            }

            return accounts;
        }

        public Account? CheckLogin(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Accounts WHERE UserName = @user AND Password = @pass";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", HashPassword(password));

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Account
                    {
                        UserName = reader["UserName"] as string ?? string.Empty,
                        DisplayName = reader["DisplayName"] as string ?? string.Empty,
                        Password = reader["Password"] as string ?? string.Empty,
                        RoleID = (int)reader["RoleID"]
                    };
                }

                return null;
            }
        }

        // ===========================
        // Employee management helpers
        // ===========================

        private bool UsernameExists(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Accounts WHERE UserName = @username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public bool CreateAccount(string username, string fullname, string password, int roleId)
        {
            if (UsernameExists(username))
                return false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Accounts(UserName, DisplayName, Password, RoleID)
                                 VALUES(@username, @fullname, @password, @roleId)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@fullname", fullname);
                cmd.Parameters.AddWithValue("@password", HashPassword(password));
                cmd.Parameters.AddWithValue("@roleId", roleId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool DeleteAccount(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Accounts WHERE UserName=@username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Account? GetAccountByUsername(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Accounts WHERE UserName=@username";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Account
                    {
                        UserName = reader["UserName"]?.ToString() ?? string.Empty,
                        DisplayName = reader["DisplayName"]?.ToString() ?? string.Empty,
                        Password = reader["Password"]?.ToString() ?? string.Empty,
                        RoleID = (int)reader["RoleID"]
                    };
                }

                return null;
            }
        }

        public bool UpdateAccount(string username, string displayName, string password, int roleId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query;
                if (string.IsNullOrEmpty(password))
                {
                    query = "UPDATE Accounts SET DisplayName=@displayName, RoleID=@roleId WHERE UserName=@username";
                }
                else
                {
                    query = "UPDATE Accounts SET DisplayName=@displayName, Password=@password, RoleID=@roleId WHERE UserName=@username";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@displayName", displayName);
                cmd.Parameters.AddWithValue("@roleId", roleId);

                if (!string.IsNullOrEmpty(password))
                    cmd.Parameters.AddWithValue("@password", HashPassword(password));

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Hash password
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("X2")); // X2 để giống với CONVERT(...,2) trong SQL
                return builder.ToString();
            }
        }

    }
}
using System.Data.SqlClient;
using MealoraFastFoods.Models;
using System;

namespace MealoraFastFoods.DAL
{
    public class UserDAL
    {
        public bool RegisterUser(User user, string plainPassword)
        {
            string hashedPassword = HashPassword(plainPassword);
            string query = @"
                INSERT INTO Users (Username, Email, PasswordHash, FullName, PhoneNumber, Address, Role) 
                VALUES (@Username, @Email, @PasswordHash, @FullName, @PhoneNumber, @Address, @Role)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                cmd.Parameters.AddWithValue("@FullName", user.FullName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", user.Address ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Role", user.Role ?? "Customer");

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public User AuthenticateUser(string username, string password)
        {
            string query = "SELECT UserID, Username, Email, PasswordHash, FullName, PhoneNumber, Address, Role FROM Users WHERE Username = @Username";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string storedHash = reader["PasswordHash"].ToString();
                        if (VerifyPassword(password, storedHash))
                        {
                            return new User
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Username = reader["Username"].ToString(),
                                Email = reader["Email"].ToString(),
                                FullName = reader["FullName"]?.ToString(),
                                PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                Address = reader["Address"]?.ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                    return null;
                }
            }
        }

        public User GetUserById(int userId)
        {
            string query = "SELECT UserID, Username, Email, FullName, PhoneNumber, Address, Role FROM Users WHERE UserID = @UserID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            UserID = Convert.ToInt32(reader["UserID"]),
                            Username = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            FullName = reader["FullName"]?.ToString(),
                            PhoneNumber = reader["PhoneNumber"]?.ToString(),
                            Address = reader["Address"]?.ToString(),
                            Role = reader["Role"].ToString()
                        };
                    }
                    return null;
                }
            }
        }

        public bool UpdateUserProfile(User user)
        {
            string query = "UPDATE Users SET Email=@Email, FullName=@FullName, PhoneNumber=@PhoneNumber, Address=@Address WHERE UserID=@UserID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", user.UserID);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@FullName", user.FullName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", user.Address ?? (object)DBNull.Value);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            string computedHash = HashPassword(password);
            return computedHash == storedHash;
        }
    }
}
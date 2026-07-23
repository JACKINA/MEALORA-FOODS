using System.Data.SqlClient;
using System.Collections.Generic;
using MealoraFastFoods.Models;
using System;

namespace MealoraFastFoods.DAL
{
    public class MenuDAL
    {
        public List<MenuItem> GetAllMenuItems()
        {
            List<MenuItem> items = new List<MenuItem>();
            string query = @"
                SELECT m.ItemID, m.CategoryID, c.CategoryName, m.ItemName, m.Description, 
                       m.Price, m.ImageURL, m.IsAvailable, m.CreatedAt
                FROM MenuItems m
                INNER JOIN Categories c ON m.CategoryID = c.CategoryID
                WHERE m.IsAvailable = 1";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new MenuItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            ItemName = reader["ItemName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }
            return items;
        }

        public MenuItem GetMenuItemById(int itemId)
        {
            string query = @"
                SELECT m.ItemID, m.CategoryID, c.CategoryName, m.ItemName, m.Description, 
                       m.Price, m.ImageURL, m.IsAvailable, m.CreatedAt
                FROM MenuItems m
                INNER JOIN Categories c ON m.CategoryID = c.CategoryID
                WHERE m.ItemID = @ItemID";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ItemID", itemId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new MenuItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            ItemName = reader["ItemName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        };
                    }
                    return null;
                }
            }
        }

        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            string query = "SELECT CategoryID, CategoryName, Description FROM Categories WHERE IsActive = 1";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Description = reader["Description"].ToString()
                        });
                    }
                }
            }
            return categories;
        }

        public List<MenuItem> GetMenuItemsByCategory(int categoryId)
        {
            List<MenuItem> items = new List<MenuItem>();
            string query = @"
                SELECT m.ItemID, m.CategoryID, c.CategoryName, m.ItemName, m.Description, 
                       m.Price, m.ImageURL, m.IsAvailable, m.CreatedAt
                FROM MenuItems m
                INNER JOIN Categories c ON m.CategoryID = c.CategoryID
                WHERE m.CategoryID = @CategoryID AND m.IsAvailable = 1";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new MenuItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            ItemName = reader["ItemName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            ImageURL = reader["ImageURL"].ToString(),
                            IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }
            return items;
        }

        // Admin: Add, Update, Delete
        public bool AddMenuItem(MenuItem item)
        {
            string query = @"INSERT INTO MenuItems (CategoryID, ItemName, Description, Price, ImageURL, IsAvailable)
                             VALUES (@CategoryID, @ItemName, @Description, @Price, @ImageURL, @IsAvailable)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CategoryID", item.CategoryID);
                cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                cmd.Parameters.AddWithValue("@Description", item.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@ImageURL", item.ImageURL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IsAvailable", item.IsAvailable);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateMenuItem(MenuItem item)
        {
            string query = @"UPDATE MenuItems SET CategoryID=@CategoryID, ItemName=@ItemName, Description=@Description,
                             Price=@Price, ImageURL=@ImageURL, IsAvailable=@IsAvailable WHERE ItemID=@ItemID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CategoryID", item.CategoryID);
                cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                cmd.Parameters.AddWithValue("@Description", item.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Price", item.Price);
                cmd.Parameters.AddWithValue("@ImageURL", item.ImageURL ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@IsAvailable", item.IsAvailable);
                cmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteMenuItem(int itemId)
        {
            string query = "DELETE FROM MenuItems WHERE ItemID = @ItemID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ItemID", itemId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Category GetCategoryById(int categoryId)
        {
            string query = "SELECT CategoryID, CategoryName, Description FROM Categories WHERE CategoryID = @CategoryID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Category
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Description = reader["Description"].ToString()
                        };
                    }
                    return null;
                }
            }
        }
    }
}
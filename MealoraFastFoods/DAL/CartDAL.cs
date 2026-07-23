using System.Data.SqlClient;
using System.Collections.Generic;
using MealoraFastFoods.Models;
using System;

namespace MealoraFastFoods.DAL
{
    public class CartDAL
    {
        public void AddToCart(string sessionId, int itemId, int quantity = 1)
        {
            string checkQuery = "SELECT CartItemID, Quantity FROM CartItems WHERE SessionID = @SessionID AND ItemID = @ItemID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@SessionID", sessionId);
                    checkCmd.Parameters.AddWithValue("@ItemID", itemId);
                    using (SqlDataReader reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int cartItemId = Convert.ToInt32(reader["CartItemID"]);
                            int currentQty = Convert.ToInt32(reader["Quantity"]);
                            reader.Close();
                            string updateQuery = "UPDATE CartItems SET Quantity = @Quantity WHERE CartItemID = @CartItemID";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@Quantity", currentQty + quantity);
                                updateCmd.Parameters.AddWithValue("@CartItemID", cartItemId);
                                updateCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            reader.Close();
                            string insertQuery = "INSERT INTO CartItems (SessionID, ItemID, Quantity) VALUES (@SESSIONID, @ItemID, @Quantity)";
                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@SessionID", sessionId);
                                insertCmd.Parameters.AddWithValue("@ItemID", itemId);
                                insertCmd.Parameters.AddWithValue("@Quantity", quantity);
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
        }

        public List<CartItem> GetCartItems(string sessionId)
        {
            List<CartItem> cartItems = new List<CartItem>();
            string query = @"
        SELECT ci.ItemID, mi.ItemName, mi.Price, ci.Quantity
        FROM CartItems ci
        INNER JOIN MenuItems mi ON ci.ItemID = mi.ItemID
        WHERE ci.SessionID = @SESSIONID";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cartItems.Add(new CartItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            ItemName = reader["ItemName"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Quantity = Convert.ToInt32(reader["Quantity"])
                        });
                    }
                }
            }
            return cartItems;
        }

        public void UpdateCartItemQuantity(string sessionId, int itemId, int quantity)
        {
            string query = "UPDATE CartItems SET Quantity = @Quantity WHERE SessionID = @SessionID AND ItemID = @ItemID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                cmd.Parameters.AddWithValue("@ItemID", itemId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveFromCart(string sessionId, int itemId)
        {
            string query = "DELETE FROM CartItems WHERE SessionID = @SessionID AND ItemID = @ItemID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                cmd.Parameters.AddWithValue("@ItemID", itemId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ClearCart(string sessionId)
        {
            string query = "DELETE FROM CartItems WHERE SESSIONID = @SESSIONID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public decimal GetCartTotal(string sessionId)
        {
            string query = @"
                SELECT SUM(ci.Quantity * mi.Price) AS Total
                FROM CartItems ci
                INNER JOIN MenuItems mi ON ci.ItemID = mi.ItemID
                WHERE ci.SessionID = @SESSIONID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        public int GetCartItemCount(string sessionId)
        {
            string query = "SELECT ISNULL(SUM(Quantity), 0) FROM CartItems WHERE SESSIONID = @SESSIONID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SessionID", sessionId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
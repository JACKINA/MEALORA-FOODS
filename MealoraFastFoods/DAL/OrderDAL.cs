using System.Data.SqlClient;
using System.Collections.Generic;
using MealoraFastFoods.Models;
using System;

namespace MealoraFastFoods.DAL
{
    public class OrderDAL
    {
        public int PlaceOrder(Order order, string sessionId)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        CartDAL cartDAL = new CartDAL();
                        List<CartItem> cartItems = cartDAL.GetCartItems(sessionId);
                        if (cartItems.Count == 0) throw new Exception("Cart is empty");

                        decimal total = 0;
                        foreach (var item in cartItems) total += item.Subtotal;

                        string orderQuery = @"
                            INSERT INTO Orders (UserID, TotalAmount, PaymentMethod, ShippingAddress, SpecialInstructions)
                            VALUES (@UserID, @TotalAmount, @PaymentMethod, @ShippingAddress, @SpecialInstructions);
                            SELECT SCOPE_IDENTITY();";
                        int orderId;
                        using (SqlCommand orderCmd = new SqlCommand(orderQuery, conn, transaction))
                        {
                            orderCmd.Parameters.AddWithValue("@UserID", order.UserID);
                            orderCmd.Parameters.AddWithValue("@TotalAmount", total);
                            orderCmd.Parameters.AddWithValue("@PaymentMethod", order.PaymentMethod ?? (object)DBNull.Value);
                            orderCmd.Parameters.AddWithValue("@ShippingAddress", order.ShippingAddress ?? (object)DBNull.Value);
                            orderCmd.Parameters.AddWithValue("@SpecialInstructions", order.SpecialInstructions ?? (object)DBNull.Value);
                            orderId = Convert.ToInt32(orderCmd.ExecuteScalar());
                        }

                        string itemQuery = @"
                            INSERT INTO OrderItems (OrderID, ItemID, Quantity, UnitPrice)
                            VALUES (@OrderID, @ItemID, @Quantity, @UnitPrice)";
                        foreach (var cartItem in cartItems)
                        {
                            using (SqlCommand itemCmd = new SqlCommand(itemQuery, conn, transaction))
                            {
                                itemCmd.Parameters.AddWithValue("@OrderID", orderId);
                                itemCmd.Parameters.AddWithValue("@ItemID", cartItem.ItemID);
                                itemCmd.Parameters.AddWithValue("@Quantity", cartItem.Quantity);
                                itemCmd.Parameters.AddWithValue("@UnitPrice", cartItem.Price);
                                itemCmd.ExecuteNonQuery();
                            }
                        }

                        cartDAL.ClearCart(sessionId);
                        transaction.Commit();
                        return orderId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<Order> GetUserOrders(int userId)
        {
            List<Order> orders = new List<Order>();
            string query = @"
                SELECT OrderID, OrderDate, TotalAmount, OrderStatus, PaymentMethod, ShippingAddress, SpecialInstructions
                FROM Orders WHERE UserID = @UserID ORDER BY OrderDate DESC";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            UserID = userId,
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            OrderStatus = reader["OrderStatus"].ToString(),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            ShippingAddress = reader["ShippingAddress"].ToString(),
                            SpecialInstructions = reader["SpecialInstructions"].ToString()
                        });
                    }
                }
            }
            return orders;
        }

        public Order GetOrderDetails(int orderId)
        {
            Order order = null;
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string orderQuery = "SELECT * FROM Orders WHERE OrderID = @OrderID";
                using (SqlCommand cmd = new SqlCommand(orderQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new Order
                            {
                                OrderID = Convert.ToInt32(reader["OrderID"]),
                                UserID = Convert.ToInt32(reader["UserID"]),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                OrderStatus = reader["OrderStatus"].ToString(),
                                PaymentMethod = reader["PaymentMethod"].ToString(),
                                ShippingAddress = reader["ShippingAddress"].ToString(),
                                SpecialInstructions = reader["SpecialInstructions"].ToString(),
                                OrderItems = new List<OrderItem>()
                            };
                        }
                    }
                }

                if (order != null)
                {
                    string itemsQuery = @"
                        SELECT oi.OrderItemID, oi.OrderID, oi.ItemID, mi.ItemName, oi.Quantity, oi.UnitPrice, oi.Subtotal
                        FROM OrderItems oi
                        INNER JOIN MenuItems mi ON oi.ItemID = mi.ItemID
                        WHERE oi.OrderID = @OrderID";
                    using (SqlCommand cmd = new SqlCommand(itemsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                order.OrderItems.Add(new OrderItem
                                {
                                    OrderItemID = Convert.ToInt32(reader["OrderItemID"]),
                                    OrderID = Convert.ToInt32(reader["OrderID"]),
                                    ItemID = Convert.ToInt32(reader["ItemID"]),
                                    ItemName = reader["ItemName"].ToString(),
                                    Quantity = Convert.ToInt32(reader["Quantity"]),
                                    UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                    Subtotal = Convert.ToDecimal(reader["Subtotal"])
                                });
                            }
                        }
                    }
                }
            }
            return order;
        }

        // Admin methods
        public List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            string query = "SELECT * FROM Orders ORDER BY OrderDate DESC";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            UserID = Convert.ToInt32(reader["UserID"]),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            OrderStatus = reader["OrderStatus"].ToString(),
                            PaymentMethod = reader["PaymentMethod"].ToString(),
                            ShippingAddress = reader["ShippingAddress"].ToString(),
                            SpecialInstructions = reader["SpecialInstructions"].ToString()
                        });
                    }
                }
            }
            return orders;
        }

        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            string query = "UPDATE Orders SET OrderStatus = @OrderStatus WHERE OrderID = @OrderID";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderStatus", newStatus);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int GetPendingOrdersCount()
        {
            string query = "SELECT COUNT(*) FROM Orders WHERE OrderStatus = 'Pending'";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int GetTotalOrdersCount()
        {
            string query = "SELECT COUNT(*) FROM Orders";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public decimal GetTotalRevenue()
        {
            string query = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Orders WHERE OrderStatus != 'Cancelled'";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
    }
}
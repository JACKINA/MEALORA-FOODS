using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods.Admin
{
    public partial class OrderDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || ((User)Session["User"]).Role != "Admin")
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                    Response.Redirect("~/Admin/ManageOrders.aspx");

                int orderId = Convert.ToInt32(Request.QueryString["id"]);
                LoadOrderDetails(orderId);
            }
        }

        private void LoadOrderDetails(int orderId)
        {
            OrderDAL dal = new OrderDAL();
            UserDAL userDAL = new UserDAL();
            Order order = dal.GetOrderDetails(orderId);

            if (order == null)
                Response.Redirect("~/Admin/ManageOrders.aspx");

            User customer = userDAL.GetUserById(order.UserID);

            OrderIDLabel.Text = order.OrderID.ToString();
            OrderDateLabel.Text = order.OrderDate.ToString("dd/MM/yyyy hh:mm tt");
            CustomerLabel.Text = customer != null ? (customer.FullName ?? customer.Username) : "Unknown";
            StatusLabel.Text = order.OrderStatus;
            PaymentLabel.Text = order.PaymentMethod;
            AddressLabel.Text = order.ShippingAddress;
            TotalLabel.Text = "UGX " + order.TotalAmount.ToString("N0");

            OrderItemsGridView.DataSource = order.OrderItems;
            OrderItemsGridView.DataBind();
        }
    }
}
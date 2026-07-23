using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class OrderDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] == null)
                    Response.Redirect("~/MyOrders.aspx");

                int orderId = Convert.ToInt32(Request.QueryString["id"]);
                LoadOrderDetails(orderId);
            }
        }

        private void LoadOrderDetails(int orderId)
        {
            OrderDAL dal = new OrderDAL();
            Order order = dal.GetOrderDetails(orderId);

            if (order == null)
                Response.Redirect("~/MyOrders.aspx");

            OrderIDLabel.Text = order.OrderID.ToString();
            OrderDateLabel.Text = order.OrderDate.ToString("dd/MM/yyyy hh:mm tt");
            StatusLabel.Text = order.OrderStatus;
            PaymentLabel.Text = order.PaymentMethod;
            AddressLabel.Text = order.ShippingAddress;
            InstructionsLabel.Text = order.SpecialInstructions;
            TotalLabel.Text = "UGX " + order.TotalAmount.ToString("N0");

            OrderItemsGridView.DataSource = order.OrderItems;
            OrderItemsGridView.DataBind();
        }
    }
}
using System;
using System.Collections.Generic;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class Checkout : System.Web.UI.Page
    {
        private CartDAL cartDAL = new CartDAL();
        private OrderDAL orderDAL = new OrderDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
                Response.Redirect("Login.aspx?returnUrl=Checkout.aspx");
            if (!IsPostBack)
            {
                LoadOrderSummary();
                LoadUserInfo();
            }
        }

        private void LoadOrderSummary()
        {
            var items = cartDAL.GetCartItems(Session.SessionID);
            OrderItemsRepeater.DataSource = items;
            OrderItemsRepeater.DataBind();
            TotalLabel.Text = cartDAL.GetCartTotal(Session.SessionID).ToString("C2");
        }

        private void LoadUserInfo()
        {
            User u = (User)Session["User"];
            FullNameBox.Text = u.FullName;
            PhoneBox.Text = u.PhoneNumber;
            AddressBox.Text = u.Address;
        }

        protected void PlaceOrderBtn_Click(object sender, EventArgs e)
        {
            User current = (User)Session["User"];
            Order order = new Order
            {
                UserID = current.UserID,
                PaymentMethod = PaymentMethodList.SelectedValue,
                ShippingAddress = AddressBox.Text,
                SpecialInstructions = InstructionsBox.Text
            };
            int orderId = orderDAL.PlaceOrder(order, Session.SessionID);
            Response.Redirect("OrderConfirmation.aspx?id=" + orderId);
        }
    }
}
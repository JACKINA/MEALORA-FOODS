using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class Cart : System.Web.UI.Page
    {
        private CartDAL cartDAL = new CartDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadCart();
        }

        private void LoadCart()
        {
            List<CartItem> items = cartDAL.GetCartItems(Session.SessionID);
            CartGridView.DataSource = items;
            CartGridView.DataBind();
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal subtotal = cartDAL.GetCartTotal(Session.SessionID);
            decimal delivery = 5000m;
            decimal tax = subtotal * 0.10m;
            decimal grandTotal = subtotal + delivery + tax;
            SubtotalLabel.Text = subtotal.ToString("N0");
            TaxLabel.Text = tax.ToString("N0");
            TotalLabel.Text = grandTotal.ToString("N0");
        }

        protected void CartGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Prefer locating the GridViewRow from the CommandSource's NamingContainer
            if (e.CommandSource is Control src)
            {
                var row = src.NamingContainer as GridViewRow;
                if (row == null) return;
                var hf = row.FindControl("ItemIDHidden") as HiddenField;
                if (hf == null) return;
                if (!int.TryParse(hf.Value, out int itemId)) return;

                if (e.CommandName == "RemoveItem")
                {
                    cartDAL.RemoveFromCart(Session.SessionID, itemId);
                }
                else if (e.CommandName == "UpdateItem")
                {
                    var qtyBox = row.FindControl("QuantityBox") as TextBox;
                    int newQty = qtyBox != null && int.TryParse(qtyBox.Text, out int q) ? q : 0;
                    if (newQty > 0) cartDAL.UpdateCartItemQuantity(Session.SessionID, itemId, newQty);
                    else cartDAL.RemoveFromCart(Session.SessionID, itemId);
                }

                LoadCart();
            }
        }

        protected void CartGridView_RowDataBound(object sender, GridViewRowEventArgs e) { }

        protected void CheckoutBtn_Click(object sender, EventArgs e)
        {
            if (Session["User"] == null)
                Response.Redirect("Login.aspx?returnUrl=Checkout.aspx");
            else
                Response.Redirect("Checkout.aspx");
        }
    }
}
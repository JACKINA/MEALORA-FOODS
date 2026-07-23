using System;
using System.Collections.Generic;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class MyOrders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null) Response.Redirect("Login.aspx");
            if (!IsPostBack)
            {
                OrderDAL dal = new OrderDAL();
                User user = (User)Session["User"];
                List<Order> orders = dal.GetUserOrders(user.UserID);
                OrdersGridView.DataSource = orders;
                OrdersGridView.DataBind();
            }
        }

        protected void OrdersGridView_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
                Response.Redirect("~/OrderDetails.aspx?id=" + e.CommandArgument);
        }
    }
}
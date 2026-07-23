using System;
using System.Collections.Generic;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods.Admin
{
    public partial class Default : System.Web.UI.Page
    {
        OrderDAL orderDAL = new OrderDAL();
        MenuDAL menuDAL = new MenuDAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || ((User)Session["User"]).Role != "Admin") Response.Redirect("~/Login.aspx");
            if (!IsPostBack)
            {
                TotalOrdersLabel.Text = orderDAL.GetTotalOrdersCount().ToString();
                PendingOrdersLabel.Text = orderDAL.GetPendingOrdersCount().ToString();
                RevenueLabel.Text = orderDAL.GetTotalRevenue().ToString("C0");
                MenuItemsLabel.Text = menuDAL.GetAllMenuItems().Count.ToString();

                var orders = orderDAL.GetAllOrders();
                if (orders.Count > 10) orders = orders.GetRange(0, 10);
                RecentOrdersGridView.DataSource = orders;
                RecentOrdersGridView.DataBind();
            }
        }

        protected void RecentOrdersGridView_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ManageOrder")
                Response.Redirect("ManageOrders.aspx?orderid=" + e.CommandArgument);
        }
    }
}
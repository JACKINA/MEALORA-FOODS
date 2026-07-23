using System;
using System.Data;
using System.Web.UI.WebControls;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods.Admin
{
    public partial class ManageOrders : System.Web.UI.Page
    {
        OrderDAL orderDAL = new OrderDAL();
        UserDAL userDAL = new UserDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || ((User)Session["User"]).Role != "Admin") Response.Redirect("~/Login.aspx");
            if (!IsPostBack) LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = orderDAL.GetAllOrders();
            DataTable dt = new DataTable();
            dt.Columns.Add("OrderID", typeof(int));
            dt.Columns.Add("OrderDate", typeof(DateTime));
            dt.Columns.Add("Customer", typeof(string));
            dt.Columns.Add("Total", typeof(decimal));
            dt.Columns.Add("OrderStatus", typeof(string));
            foreach (var o in orders)
            {
                User cust = userDAL.GetUserById(o.UserID);
                string customerName = cust != null ? (cust.FullName ?? cust.Username) : $"User {o.UserID}";
                dt.Rows.Add(o.OrderID, o.OrderDate, customerName, o.TotalAmount, o.OrderStatus);
            }
            OrdersGridView.DataSource = dt;
            OrdersGridView.DataBind();
        }

        protected void OrdersGridView_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView row = (DataRowView)e.Row.DataItem;
                DropDownList ddl = (DropDownList)e.Row.FindControl("StatusDropDown");
                ddl.SelectedValue = row["OrderStatus"].ToString();
            }
        }

        protected void StatusChanged(object sender, EventArgs e)
        {
            DropDownList ddl = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddl.NamingContainer;
            int orderId = Convert.ToInt32(((HiddenField)row.FindControl("OrderIDHidden")).Value);
            orderDAL.UpdateOrderStatus(orderId, ddl.SelectedValue);
            LoadOrders();
        }

        protected void OrdersGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
                Response.Redirect("~/Admin/OrderDetails.aspx?id=" + e.CommandArgument);
        }
    }
}
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace MealoraFastFoods
{
    public partial class Menu : System.Web.UI.Page
    {
        private MenuDAL menuDAL = new MenuDAL();
        private CartDAL cartDAL = new CartDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                int categoryId = 0;
                if (int.TryParse(Request.QueryString["category"], out int q)) categoryId = q;
                LoadMenuItems(categoryId);
            }
        }

        private void LoadCategories()
        {
            CategoriesRepeater.DataSource = menuDAL.GetAllCategories();
            CategoriesRepeater.DataBind();
        }

        private void LoadMenuItems(int categoryId = 0)
        {
            List<MealoraFastFoods.Models.MenuItem> items = categoryId > 0 ? menuDAL.GetMenuItemsByCategory(categoryId) : menuDAL.GetAllMenuItems();
            MenuItemsRepeater.DataSource = items;
            MenuItemsRepeater.DataBind();
        }

        protected void CategoriesRepeater_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
            {
                var li = (HtmlGenericControl)e.Item.FindControl("CategoryLi");
                var data = (dynamic)e.Item.DataItem; // Category has CategoryName and CategoryID
                string name = (data.CategoryName ?? "").ToString().ToLower().Replace(" ", "-");
                li.Attributes["data-filter"] = "." + name;
            }
        }

        protected void MenuItemsRepeater_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == System.Web.UI.WebControls.ListItemType.Item || e.Item.ItemType == System.Web.UI.WebControls.ListItemType.AlternatingItem)
            {
                var div = (HtmlGenericControl)e.Item.FindControl("ItemDiv");
                var data = (dynamic)e.Item.DataItem; // MenuItem has CategoryName
                string name = (data.CategoryName ?? "").ToString().ToLower().Replace(" ", "-");
                // append the sanitized category class
                div.Attributes["class"] = (div.Attributes["class"] ?? "") + " " + name;
            }
        }

        // Not using CommandButtons for categories; client-side links handle filtering.
        protected void AddToCart_Click(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            int itemId = Convert.ToInt32(btn.CommandArgument);
            Control container = btn.NamingContainer;
            TextBox quantityBox = (TextBox)container.FindControl("QuantityBox");
            int quantity = int.TryParse(quantityBox.Text, out int q) ? q : 1;
            cartDAL.AddToCart(Session.SessionID, itemId, quantity);
            Response.Redirect("Cart.aspx");
        }
    }
}
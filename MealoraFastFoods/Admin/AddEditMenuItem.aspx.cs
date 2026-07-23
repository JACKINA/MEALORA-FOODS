using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods.Admin
{
    public partial class AddEditMenuItem : System.Web.UI.Page
    {
        MenuDAL menuDAL = new MenuDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || ((User)Session["User"]).Role != "Admin")
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
            {
                LoadCategories();

                // check if editing
                if (Request.QueryString["id"] != null)
                {
                    int id = Convert.ToInt32(Request.QueryString["id"]);
                    LoadItem(id);
                }
            }
        }

        private void LoadCategories()
        {
            CategoryList.DataSource = menuDAL.GetAllCategories();
            CategoryList.DataBind();
        }

        private void LoadItem(int id)
        {
            MenuItem item = menuDAL.GetMenuItemById(id);
            if (item != null)
            {
                PageTitle.Text = "Edit Item";
                ItemIDHidden.Value = id.ToString();
                ItemNameBox.Text = item.ItemName;
                DescriptionBox.Text = item.Description;
                PriceBox.Text = item.Price.ToString();
                ImageUrlBox.Text = item.ImageURL;
                AvailableCheck.Checked = item.IsAvailable;
                CategoryList.SelectedValue = item.CategoryID.ToString();
            }
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                MenuItem item = new MenuItem();
                item.ItemID = Convert.ToInt32(ItemIDHidden.Value);
                item.CategoryID = Convert.ToInt32(CategoryList.SelectedValue);
                item.ItemName = ItemNameBox.Text.Trim();
                item.Description = DescriptionBox.Text.Trim();
                item.Price = Convert.ToDecimal(PriceBox.Text.Trim());
                item.ImageURL = ImageUrlBox.Text.Trim();
                item.IsAvailable = AvailableCheck.Checked;

                if (item.ItemID == 0)
                    menuDAL.AddMenuItem(item);
                else
                    menuDAL.UpdateMenuItem(item);

                Response.Redirect("ManageMenu.aspx");
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = "Error saving item: " + ex.Message;
                ErrorLabel.Visible = true;
            }
        }
    }
}
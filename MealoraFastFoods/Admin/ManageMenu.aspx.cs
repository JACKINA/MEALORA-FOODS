using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods.Admin
{
    public partial class ManageMenu : System.Web.UI.Page
    {
        MenuDAL menuDAL = new MenuDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null || ((User)Session["User"]).Role != "Admin")
                Response.Redirect("~/Login.aspx");

            if (!IsPostBack)
                LoadMenu();
        }

        private void LoadMenu()
        {
            MenuGridView.DataSource = menuDAL.GetAllMenuItems();
            MenuGridView.DataBind();
        }

        protected void MenuGridView_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditItem")
                Response.Redirect("AddEditMenuItem.aspx?id=" + id);

            else if (e.CommandName == "DeleteItem")
            {
                menuDAL.DeleteMenuItem(id);
                LoadMenu();
            }
        }
    }
}
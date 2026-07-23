using System;
using System.Collections.Generic;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MenuDAL menuDAL = new MenuDAL();
                List<MenuItem> items = menuDAL.GetAllMenuItems();
                // Show only first 4 items on home page
                FeaturedItemsRepeater.DataSource = items.GetRange(0, Math.Min(4, items.Count));
                FeaturedItemsRepeater.DataBind();
            }
        }
    }
}
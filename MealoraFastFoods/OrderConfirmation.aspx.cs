using System;

namespace MealoraFastFoods
{
    public partial class OrderConfirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            OrderIDLabel.Text = Request.QueryString["id"];
        }
    }
}
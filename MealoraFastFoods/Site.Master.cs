using System;
using System.Web;
using System.Web.UI;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var user = Session["User"] as User;
            bool isAuthenticated = user != null;
            bool isAdmin = isAuthenticated && user.Role == "Admin";

            AdminNavPlaceHolder.Visible = isAdmin;
            CustomerNavPlaceHolder.Visible = !isAdmin;
            LoggedInPlaceHolder.Visible = isAuthenticated;
            LoggedOutPlaceHolder.Visible = !isAuthenticated;

            if (isAuthenticated)
                UserNameLiteral.Text = user.FullName ?? user.Username;
        }

        // Helper to resolve URLs correctly from any folder
        public string Url(string path)
        {
            return ResolveUrl(path);
        }
    }
}
using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class Login : System.Web.UI.Page
    {
        protected void LoginBtn_Click(object sender, EventArgs e)
        {
            UserDAL dal = new UserDAL();
            User user = dal.AuthenticateUser(UsernameBox.Text, PasswordBox.Text);
            if (user != null)
            {
                Session["User"] = user;
                if (user.Role == "Admin")
                    Response.Redirect("~/Admin/Default.aspx");
                else
                {
                    string returnUrl = Request.QueryString["returnUrl"];
                    Response.Redirect(string.IsNullOrEmpty(returnUrl) ? "~/Default.aspx" : returnUrl);
                }
            }
            else
            {
                ErrorLabel.Text = "Invalid credentials";
                ErrorLabel.Visible = true;
            }
        }
    }
}
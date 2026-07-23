using System;
using MealoraFastFoods.DAL;
using MealoraFastFoods.Models;

namespace MealoraFastFoods
{
    public partial class Register : System.Web.UI.Page
    {
        protected void RegisterBtn_Click(object sender, EventArgs e)
        {
            if (PasswordBox.Text != ConfirmPasswordBox.Text)
            {
                ErrorLabel.Text = "Passwords do not match.";
                ErrorLabel.Visible = true;
                return;
            }
            User newUser = new User
            {
                Username = UsernameBox.Text,
                Email = EmailBox.Text,
                FullName = FirstNameBox.Text + " " + LastNameBox.Text,
                PhoneNumber = PhoneBox.Text,
                Address = AddressBox.Text,
                Role = "Customer"
            };
            UserDAL dal = new UserDAL();
            if (dal.RegisterUser(newUser, PasswordBox.Text))
                Response.Redirect("Login.aspx");
            else
            {
                ErrorLabel.Text = "Registration failed. Username may exist.";
                ErrorLabel.Visible = true;
            }
        }
    }
}
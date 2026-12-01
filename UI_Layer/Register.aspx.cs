using System;
using Business_Logic_Layer;
using Business_Logic_Layer.Security;

namespace UI_Layer
{
    public partial class Register : System.Web.UI.Page
    {
        private readonly AuthService authService = new AuthService();

        protected void registerButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(password.Text))
            {
                MessageLabel.Text= "All fields are required.";
                return;
            }

            if (password.Text != confirm_password.Text)
            {
                MessageLabel.Text = "Passwords do not match.";
                return;
            }

            if (authService.UserExists(username.Text, email.Text))
            {
                MessageLabel.Text = "Username or email already exists.";
                return;
            }

            string passwordHash = PasswordHasher.Hash(password.Text);
            int userId = authService.CreateUser(username.Text, email.Text, passwordHash);
            Session["UserId"] = userId;
            Session["Username"] = username.Text;
            Session["PomoCycleSessions"] = 0;
            System.Web.Security.FormsAuthentication.SetAuthCookie(username.Text, false);
            Response.Redirect("~/Pomodoro.aspx");
        }


        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}
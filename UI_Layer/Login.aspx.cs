using System;
using Business_Logic_Layer;

namespace UI_Layer
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly AuthService authService = new AuthService();

        protected void loginButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(username.Text) ||
                string.IsNullOrWhiteSpace(password.Text))
            {
                MessageLabel.Text = "Username and password are required.";
                return;
            }

            AuthenticatedUser user = authService.AuthenticateUser(username.Text, password.Text);

            if (user == null)
            {
                MessageLabel.Text = "Invalid username or password.";
                return;
            }

            Session["UserId"] = user.UserId;
            Session["Username"] = user.Username;
            Session["PomoCycleSessions"] = 0;
            System.Web.Security.FormsAuthentication.SetAuthCookie(user.Username, false);
            Response.Redirect("~/Pomodoro.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}
using System;
using System.Collections.Generic;
using Business_Logic_Layer;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UI_Layer
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["UserId"] != null || !Context.User.Identity.IsAuthenticated)
            {
                return;
            }

            AuthenticatedUser user = new AuthService().GetAuthenticatedUser(Context.User.Identity.Name);
            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["Username"] = user.Username;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string currentPage = Page.AppRelativeVirtualPath;
            bool isLoginOrRegisterPage =
                string.Equals(currentPage, "~/Login.aspx", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentPage, "~/Register.aspx", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentPage, "~/Login", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentPage, "~/Register", StringComparison.OrdinalIgnoreCase);

            SiteNavbar.Visible = !isLoginOrRegisterPage;
            PlayerStatsPanel.Visible = !isLoginOrRegisterPage;

            ThemeLink.Href = ResolveUrl("~/Themes/default.css");
            HatLink.Href = ResolveUrl("~/Hats/default-hat.css");

            int? userId = Session["UserId"] as int?;
            if (!userId.HasValue)
            {
                PlayerStatsPanel.Visible = false;
                return;
            }

            var shopService = new ShopService();
            ThemeLink.Href = ResolveUrl("~/Themes/" + shopService.GetThemeCssFile(userId.Value));
            HatLink.Href = ResolveUrl("~/Hats/" + shopService.GetHatCssFile(userId.Value));

            if (!PlayerStatsPanel.Visible)
            {
                return;
            }

            PlayerProgressView progress = new PlayerService().GetProgress(userId.Value);

            if (progress == null)
            {
                PlayerStatsPanel.Visible = false;
                return;
            }

            PlayerUsernameLabel.Text = Server.HtmlEncode(progress.Username);
            PlayerLevelLabel.Text = progress.Level.ToString();
            PlayerCurrencyLabel.Text = progress.Currency.ToString();
            PlayerExpLabel.Text = $"{progress.CurrentExp} / {progress.CoinsToNextLevel}";

        }

        //protected override void OnPreRender(EventArgs e)
        //{
        //    base.OnPreRender(e);
        //    ApplyDropAnimation();
        //}

        //private void ApplyDropAnimation()
        //{
        //     if (Session["drop"] != null && Session["drop"].ToString() == "true")
        //    {
        //        QuestBookImage.CssClass += "drop";
        //        Session.Remove("drop");
        //    }
        //}

        protected void QuestBookImage_Click(object sender, EventArgs e)
        {
            Session["drop"] = "true";
            Response.Redirect("~/Akashic.aspx");
        }

        protected void LogoutButton_Click(object sender, EventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
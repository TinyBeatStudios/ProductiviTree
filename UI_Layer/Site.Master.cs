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
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Session["UserId"] = 1; // Default user ID for testing
            }

            int? userId = (Session["UserId"] as int?);
            var shopService = new ShopService();
            ThemeLink.Href = ResolveUrl("~/Themes/" + shopService.GetThemeCssFile(userId.Value));
            HatLink.Href = ResolveUrl("~/Hats/" + shopService.GetHatCssFile(userId.Value));

            string currentPage = Page.AppRelativeVirtualPath;

            bool isLoginOrRegisterPage =
                string.Equals(currentPage, "~/Login.aspx", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentPage, "~/Register.aspx", StringComparison.OrdinalIgnoreCase);

            PlayerStatsPanel.Visible = !isLoginOrRegisterPage && Session["UserId"] != null;

            if (!PlayerStatsPanel.Visible)
            {
                return;
            }

            if (!userId.HasValue)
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
    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SAWManager
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        public int MenuIndex
        {
            get
            {
                if (Session["menuIndex"] == null)
                    return 0;
                else
                    return Convert.ToInt32(Session["menuIndex"]);
            }
            set
            {
                Session["menuIndex"] = value;
            }
        }

        public string PageTitle
        {
            set
            {
                this.lblPageTitle.Text = value;
            }
        }

        public string SearchString
        {
            get
            {
                return Search1.SearchString;
            }
        }

        public SummaryType OnPage
        {
            set
            {
                this.DateNSummary1.OnPage = value;
            }
        }

        public string PortfolioValue
        {
            set
            {
                this.DateNSummary1.PortfoioValue = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (Request["ReturnUrl"] != null)
            {
                lblError.Text = "You need to login inorder to acces this section of SAWManager!";
            }
            if (ConfigurationManager.AppSettings["betaFlag"] == "ON")
            {
                lblBeta.Visible = true;
                lblBetaWarning.Visible = true;
            }
            else
            {
                lblBeta.Visible = false;
                lblBetaWarning.Visible = false;
            }
        }

        protected void mainMenu_Click(object sender, BulletedListEventArgs e)
        {
            MenuIndex = e.Index;
            Response.Redirect(mainMenu.Items[MenuIndex].Value);
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (MenuIndex < mainMenu.Items.Count)
            {
                mainMenu.Items[MenuIndex].Attributes["id"] = "current";
            }
            base.Render(writer);

        }
    }
}

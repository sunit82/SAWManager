using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SAWManager.uc;

namespace SAWManager
{
    public partial class About : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "About Us";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.About;
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Response.Redirect("Explorer.aspx?search=" + ((MasterPage)Master).SearchString);
        }
    }
}

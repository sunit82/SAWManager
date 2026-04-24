using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public partial class Explorer : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Search Results";
                if (Request["search"] != null && Request["search"].ToString() != "")
                {
                    Search(Request["search"]);
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Search(((MasterPage)Master).SearchString);
        }

        private void Search(string strSearch)
        {
            DataSet ds;
            ds = GenericSearch(strSearch);
            gvContacts.DataSource = ds.Tables[0];
            gvContacts.DataBind();

            gvTasks.DataSource = ds.Tables[1];
            gvTasks.DataBind();
        }
    }
}

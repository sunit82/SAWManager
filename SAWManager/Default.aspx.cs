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
    public partial class Default : BasePageAnonymous
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);

            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Home";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Home;
            }
            if (Page.User.Identity.IsAuthenticated)
            {
                MultiView1.ActiveViewIndex = 1;                
            }
            else
            {
                MultiView1.ActiveViewIndex = 0;
            }
            
        }        

        protected void MultiView1_ActiveViewChanged(object sender, EventArgs e)
        {
            if (MultiView1.ActiveViewIndex == 1)
            {
                DataSet ds = new DataSet();
                List<SqlParameter> lstParams = new List<SqlParameter>();
                lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                ds = SAWDB.GetDataset("SAW_getHomeSummary", CommandType.StoredProcedure, lstParams);

                rpTasksSummary.DataSource = ds.Tables[0];
                rpTasksSummary.DataBind();

                lbThisMonthBdayCount.Text = ds.Tables[1].Rows[0][0].ToString();

                rpContactsSummary.DataSource = ds.Tables[2];
                rpContactsSummary.DataBind();
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Response.Redirect("Explorer.aspx?search=" + ((MasterPage)Master).SearchString);
        }
    }
}

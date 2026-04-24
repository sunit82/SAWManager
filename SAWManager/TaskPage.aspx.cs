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
    public partial class TaskPage : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Task Page";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Tasks;
                ((MasterPage)Master).OnPage = SummaryType.Tasks;
                GetTaskPage();
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Server.Transfer("TaskManager.aspx?search=1");
        }
        private void GetTaskPage()
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstSP = new List<SqlParameter>();
            lstSP.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getTasksList", CommandType.StoredProcedure,
                lstSP);
            gvTasks.DataSource = ds;
            gvTasks.DataBind();
        }
    }
}

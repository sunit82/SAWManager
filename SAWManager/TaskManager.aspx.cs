using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public partial class TaskManager : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Label1.Text = "";
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Task List";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Tasks;
                ((MasterPage)Master).OnPage = SummaryType.Tasks;
                if (Request["search"] == null)
                {
                    GetTasks();
                }
                else
                {

                    Search(((MasterPage)PreviousPage.Master).SearchString);
                    NameValueCollection obj = new NameValueCollection (Request.QueryString);
                    obj.Remove("search");

                }
            }
        }
        private int SelectedTask
        {
            get
            {
                if (string.IsNullOrEmpty(Request.Form["editTask"]))
                    return -1;
                else
                    return Convert.ToInt32(Request.Form["editTask"]);
            }
        }

        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Search(((MasterPage)Master).SearchString);
        }
        private void Search(string strSearch)
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstParams = new List<SqlParameter>();
            lstParams.Add(new SqlParameter("@Search",strSearch ));
            lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getSearchTasks", CommandType.StoredProcedure, lstParams);
            gvTasks.DataSource = ds;
            gvTasks.DataBind();
            lbClearSearch.Visible = true;
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {           
            if (SelectedTask >0)
            {
                Response.Redirect("TaskEditor.aspx?edit=" + SelectedTask.ToString());
            }             
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Page.User.IsInRole("demo"))
            {
                lblMessage.Text = "Demo users do not have this access rights !!!";
            }
            else
            {
                string strKeys = "";
                foreach (GridViewRow dvr in gvTasks.Rows)
                {
                    if (dvr.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox cb = (CheckBox)dvr.FindControl("chkDelete");
                        if (cb.Checked)
                        {
                            if (strKeys == "")
                                strKeys += gvTasks.DataKeys[dvr.RowIndex].Value.ToString();
                            else
                                strKeys += "," + gvTasks.DataKeys[dvr.RowIndex].Value.ToString();
                        }
                    }
                }
                if (strKeys != "")
                {
                    List<SqlParameter> lstSQLP = new List<SqlParameter>();
                    lstSQLP.Add(new SqlParameter("@TaskIDs", strKeys));
                    SAWDB.Excecute("SAW_delTasks", CommandType.StoredProcedure, lstSQLP);
                    Label1.Text = "Delete success.";
                    GetTasks();
                }
            }
        }

        private void GetTasks()
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstParams = new List<SqlParameter>();
            lstParams.Add(new SqlParameter("@TaskID", "0"));
            lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getTasks", CommandType.StoredProcedure, lstParams);
            gvTasks.DataSource = ds;
            gvTasks.DataBind();
        }

        protected void lbClearSearch_Click(object sender, EventArgs e)
        {
            NameValueCollection obj = new NameValueCollection(Request.QueryString);
            obj.Remove("search");
            lbClearSearch.Visible = false;
            GetTasks();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SAWDAL;
using System.Data;
using System.Data.SqlClient;
using SAWManager.uc;

namespace SAWManager
{
    public partial class TaskEditor : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);            
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            if (!Page.IsPostBack)
            {
                
                if (Request["edit"] != null)
                {
                    ((MasterPage)Master).PageTitle = "Edit Task";
                    ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Tasks;
                    ((MasterPage)Master).OnPage = SummaryType.Tasks;

                    List<SqlParameter> lstParams = new List<SqlParameter>();
                    lstParams.Add(new SqlParameter("@TaskID", Request["edit"]));
                    lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                    DataSet ds = SAWDB.GetDataset("SAW_getTasks", CommandType.StoredProcedure, lstParams);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        txtName.Text = dr["Name"].ToString();
                        txtOccurs.Text = dr["occurs"].ToString();
                        ddlRepeats.SelectedIndex = ddlRepeats.Items.IndexOf(ddlRepeats.Items.FindByValue(dr["Repeats"].ToString()));
                        txtDesc.Text = dr["Description"].ToString();
                        chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]);
                        hdnTaskID.Value = dr["TaskID"].ToString();
                    }
                    else
                    {
                        lblMessage.Text = "Task is not accessible";
                    }
                }
                else
                {
                    ((MasterPage)Master).PageTitle = "Add Task";
                    hdnTaskID.Value = "0";
                }
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.User.IsInRole("demo"))
            {
                lblMessage.Text = "Demo users do not have this access rights !!!";
            }
            else
            {
                List<SqlParameter> lstSP = new List<SqlParameter>();
                if (Request["edit"] != null)
                {
                    lstSP.Add(new SqlParameter("@TaskID", Request["edit"]));
                }
                else
                {
                    lstSP.Add(new SqlParameter("@TaskID", "0"));
                }
                lstSP.Add(new SqlParameter("@UserID", Context.User.Identity.Name));
                lstSP.Add(new SqlParameter("@Name", txtName.Text.Trim()));
                lstSP.Add(new SqlParameter("@Occurs", txtOccurs.Text.Trim()));
                lstSP.Add(new SqlParameter("@Repeats", ddlRepeats.SelectedValue));
                lstSP.Add(new SqlParameter("@Description", txtDesc.Text.Trim()));
                lstSP.Add(new SqlParameter("@IsActive", chkIsActive.Checked));

                int res = SAWDB.Excecute(
                    "SAW_addEditTask",
                    CommandType.StoredProcedure,
                    lstSP);

                if (res > 0)
                {
                    Response.Redirect("TaskPage.aspx");
                }
                else
                {
                    Label6.Text = "Error Saving Task";
                }
            }
        }
    }
}

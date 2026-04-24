using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public partial class Contacts : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            PageContacts1.evtClick += new CommandEventHandler(PageContacts1_evtClick);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Contacts";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Contacts;
                ((MasterPage)Master).OnPage = SummaryType.Contacts;
                if (Request["search"] == null)
                {
                    GetContacts();
                }
                else
                {

                    Search(((MasterPage)PreviousPage.Master).SearchString);
                    NameValueCollection obj = new NameValueCollection(Request.QueryString);
                    obj.Remove("search");

                }
            }
        }

        void PageContacts1_evtClick(object sender, CommandEventArgs e)
        {
            DataSet ds = (DataSet)ViewState["AllContacts"];
            DataRow[] dr = ds.Tables[0].Select("Name like '" +
                ((LinkButton)sender).Text + "%'");
            DataTable dt = ds.Tables[0].Clone();
            foreach (DataRow r in dr)
            {
                DataRow dtRow = dt.NewRow();
                foreach (DataColumn c in ds.Tables[0].Columns)
                {
                    dtRow[c.ColumnName] = r[c];
                }
                dt.Rows.Add(dtRow);
            }

            gvContacts.DataSource = dt;
            gvContacts.DataBind();
        }

        private int SelectedTask
        {
            get
            {
                if (string.IsNullOrEmpty(Request.Form["editContact"]))
                    return -1;
                else
                    return Convert.ToInt32(Request.Form["editContact"]);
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
            lstParams.Add(new SqlParameter("@Search", strSearch));
            lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getSearchContacts", CommandType.StoredProcedure, lstParams);
            gvContacts.DataSource = ds;
            gvContacts.DataBind();            
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (SelectedTask > 0)
            {
                Response.Redirect("EditContacts.aspx?edit=" + SelectedTask.ToString());
            }
            
        }

        private void GetContacts()
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstParams = new List<SqlParameter>();
            lstParams.Add(new SqlParameter("@ContactID", "0"));
            lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getContacts", CommandType.StoredProcedure, lstParams);
            gvContacts.DataSource = ds;
            PageContacts1.DataSource = ds;
            gvContacts.DataBind();
            ViewState["AllContacts"] = ds;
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
                foreach (GridViewRow dvr in gvContacts.Rows)
                {
                    if (dvr.RowType == DataControlRowType.DataRow)
                    {
                        CheckBox cb = (CheckBox)dvr.FindControl("chkDelete");
                        if (cb.Checked)
                        {
                            if (strKeys == "")
                                strKeys += gvContacts.DataKeys[dvr.RowIndex].Value.ToString();
                            else
                                strKeys += "," + gvContacts.DataKeys[dvr.RowIndex].Value.ToString();
                        }
                    }
                }
                if (strKeys != "")
                {
                    List<SqlParameter> lstSQLP = new List<SqlParameter>();
                    lstSQLP.Add(new SqlParameter("@ContactIDs", strKeys));
                    SAWDB.Excecute("SAW_delContacts", CommandType.StoredProcedure, lstSQLP);
                    lblMessage.Text = "Delete success.";
                    GetContacts();
                }
            }
        }         
    }
}

using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public class BasePage : System.Web.UI.Page
    {
        public string PaymentDate
        {
            get 
            {
                if (ViewState["PaymentDate"] == null)
                    return "";
                else
                    return ViewState["PaymentDate"].ToString();
            }
            set { ViewState["PaymentDate"] = value; }
        }

        public string PaymentCheckID
        {
            get 
            {
                if (ViewState["PaymentCheckID"] == null)
                    return "";
                else
                    return ViewState["PaymentCheckID"].ToString();
            }
            set { ViewState["PaymentCheckID"] = value; }
        }

        protected virtual void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated && !User.IsInRole("SAWManager"))
            {
                if (!Request.Url.AbsolutePath.Contains("PaymentGateway.aspx"))
                Response.Redirect("PaymentGateway.aspx");
            }
            if (!User.Identity.IsAuthenticated)
                Response.Redirect("Default.aspx?ReturnUrl=" +
                    VirtualPathUtility.GetFileName(Request.FilePath) +
                    Request.Url.Query);
            if (!Page.IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    DataSet ds = new DataSet();
                    List<SqlParameter> lstParams = new List<SqlParameter>();
                    lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                    ds = SAWDB.GetDataset("get_UserInfo", CommandType.StoredProcedure, lstParams);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        PaymentDate = Convert.IsDBNull(ds.Tables[0].Rows[0]["PaymentDate"]) ? "Not Paid(New User)" : Convert.ToDateTime(ds.Tables[0].Rows[0]["PaymentDate"]).ToShortDateString();
                        PaymentCheckID = ds.Tables[0].Rows[0]["PaymentCheckID"].ToString();
                    }
                }
            }
        }

        protected DataSet GenericSearch(string strquery)
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstParams = new List<SqlParameter>();
            lstParams.Add(new SqlParameter("@Search", strquery));
            lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getSearchResults", CommandType.StoredProcedure, lstParams);
            return ds;
        }

        public void Page_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            Response.Write(" Message: " + ex.Message + "<br><br>" +
                   "Inner Exception: " + ex.InnerException + "<br><br>" +
                   "StackTrace: " + ex.StackTrace);
            Server.ClearError();
        }
    }

    public enum PageMenuIndex
    {
        Home = 0,
        Tasks,
        Contacts,
        Shares,
        About,
        Help,
        ContactUs,
        SiteMap

    }

    public enum CalendarTypes
    {
        Tasks = 0,
        Contacts 
    }

    public enum SummaryType
    {
        Tasks=0,
        Shares,
        Contacts
    }


}

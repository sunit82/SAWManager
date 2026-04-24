using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using SAWDAL;

namespace SAWManager.uc
{
    public partial class DateNSummary : System.Web.UI.UserControl
    {
        public SummaryType OnPage
        {
            get
            {
                if (ViewState["SummaryOnPage"] == null)
                    return SummaryType.Tasks;
                else
                    return (SummaryType)ViewState["SummaryOnPage"];
            }
            set
            {
                ViewState["SummaryOnPage"] = value;
            }
        }

        public string PortfoioValue
        {
            get
            {
                if (Session["PortfoioValue"] == null)
                    return "0";
                else
                    return Session["PortfoioValue"].ToString();
            }
            set
            {
                Session["PortfoioValue"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
            date.Text = DateTime.Now.Day.ToString();
            month.Text = DateTime.Now.ToString("MMMM");
            if (!Page.IsPostBack)
            {
                if (Page.User.Identity.IsAuthenticated)
                {
                    SetSummary();
                }
            }
            
        }

        private void SetSummary()
        {
            switch (OnPage)
            {
                case SummaryType.Tasks:
                case SummaryType.Contacts:
                    DataSet ds = new DataSet();
                    List<SqlParameter> lstParams = new List<SqlParameter>();
                    lstParams.Add(new SqlParameter("@Type", (int)OnPage));
                    lstParams.Add(new SqlParameter("@UserID", Page.User.Identity.Name));
                    ds = SAWDB.GetDataset("SAW_getCallOutSummary", CommandType.StoredProcedure, lstParams);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        dataNumber.Text = ds.Tables[0].Rows[0]["CNT"].ToString();
                        dataDesc.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                    }
                    else
                    {
                        dataNumber.Text = "0";
                        dataDesc.Text = "Comments";
                    }
                    if (OnPage == SummaryType.Tasks)
                        commentsLink.PostBackUrl = "~/TaskPage.aspx";
                    else if (OnPage == SummaryType.Contacts)
                        commentsLink.PostBackUrl = "~/Contacts.aspx";
                    break;
                case SummaryType.Shares:
                    dataNumber.Text = PortfoioValue;
                    dataDesc.Text = "% Gain";
                    if (dataNumber.Text.IndexOf("-") >= 0)
                    {
                        dataNumber.ForeColor = System.Drawing.Color.Red;
                    }
                    break;
                
            }
        }
        
        protected void lbLogOut_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Cache.Remove("portfolio_" + Page.User.Identity.Name);
            Response.Redirect("Default.aspx");
        }

        protected void Login1_LoggedIn(object sender, EventArgs e)
        {
            if (Request["ReturnUrl"] != null)
            {
                if (Request["ReturnUrl"].ToString() != "")
                {
                    Response.Redirect(Request["ReturnUrl"].ToString());
                }

            }
        }
    }
}
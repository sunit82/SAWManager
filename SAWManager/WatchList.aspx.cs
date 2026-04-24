using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.IO;
using SAWManager.uc;

namespace SAWManager
{
    public partial class WatchList : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);            
            
            Search objSearch = (Search)Page.Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            ScripInfo1.OnAddScripClick += new ScripInfo.AddScripClick(ScripInfo1_OnAddScripClick);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Watchlist";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Shares;
                ((MasterPage)Master).OnPage = SummaryType.Shares;
                DataSet ds = new DataSet();

                if (!File.Exists(Server.MapPath("docs") + string.Format("\\{0}_watchlist.xml", User.Identity.Name)))
                {
                    ds.ReadXmlSchema(Server.MapPath("docs") + "\\watchlist.xsd");
                    DataTable dt = ds.Tables[0];
                    dt.Columns.Add("MktPrice", typeof(System.Double));
                    dt.Columns.Add("BuyOffset");
                    dt.Columns.Add("SellOffset");
                }
                else
                {
                    ds.ReadXml(Server.MapPath("docs") + string.Format("\\{0}_watchlist.xml", User.Identity.Name));

                    DataTable dt = ds.Tables[0];
                    dt.Columns.Add("MktPrice", typeof(System.Double));
                    dt.Columns.Add("BuyOffset");
                    dt.Columns.Add("SellOffset");
                    fillWatchlist(ref ds);
                }

                gvWatchlist.DataSource = ds;
                gvWatchlist.DataBind();
                Session["watchlist"] = ds;
            }
        }

        void ScripInfo1_OnAddScripClick(object sender, EventArgs e)
        {
            DataSet ds = (DataSet)Session["watchlist"];
            gvWatchlist.DataSource = ds;
            gvWatchlist.DataBind();
            
        }

        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            WebRequest objWReq = WebRequest.Create(@"http://www.nseindia.com/marketinfo/equities/ajaxGetQuote.jsp?symbol=" + ((MasterPage)Master).SearchString.ToUpper().Trim() + "&section=7");

            objWReq.Credentials = CredentialCache.DefaultCredentials;
            WebResponse objRes = objWReq.GetResponse();
            Stream objStream = objRes.GetResponseStream();
            StreamReader objSReader = new StreamReader(objStream);
            string sss = objSReader.ReadToEnd();
            sss = sss.Replace("\n", "");
            string[] arrsss = sss.Split(new char[] { ';' });
            // last price : 14
            // 52WH : 7
            // 52WL : 8


            string stable = "<TABLE border='0'><TR><TD colspan='2'>{0}</TD></TR><TR><TD align='right'>Last Price:</TD>" +
    "<TD>{1}</TD></TR><TR><TD align='right'>52 Week High:</TD><TD>{2}</TD></TR><TR><TD align='right'>52 Week Low:</TD><TD>{3}</TD>" +
    "</TR><TR><TD></TD><TD></TD></TR></TABLE>";
            if (arrsss.Length < 15)
            {
                ScripInfo1.ScripInfoTable = "";
                ScripInfo1.ScripName = ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.LastPrice = -99;
            }
            else
            {                
                ScripInfo1.ScripInfoTable = string.Format(stable, ((MasterPage)Master).SearchString.ToUpper().Trim(), arrsss[14], arrsss[7], arrsss[8]);
                ScripInfo1.ScripName = ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.LastPrice = Convert.ToDouble(arrsss[14]);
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
                string codes = "";
                foreach (GridViewRow r in gvWatchlist.Rows)
                {
                    CheckBox chk = (CheckBox)r.Cells[gvWatchlist.Columns.Count -1].FindControl("chkDelete");

                    if (chk.Checked)
                    {
                        codes = codes + "'" + gvWatchlist.DataKeys[r.RowIndex].Value.ToString() + "',";
                    }
                }
                if (codes.Length > 0)
                {
                    codes = codes.Substring(0, codes.Length - 1);
                    DataSet ds = (DataSet)Session["watchlist"];
                    DataRow[] drCheck;
                    drCheck = ds.Tables[0].Select("Code in (" + codes + ")");
                    foreach (DataRow dr in drCheck)
                    {
                        ds.Tables[0].Rows.Remove(dr);
                    }
                    gvWatchlist.DataSource = ds;
                    gvWatchlist.DataBind();
                    Session["watchlist"] = ds;
                    DataSet dsClone = ds.Copy();
                    dsClone.Tables[0].Columns.Remove("MktPrice");
                    dsClone.Tables[0].Columns.Remove("BuyOffset");
                    dsClone.Tables[0].Columns.Remove("SellOffset");
                    dsClone.WriteXml(Server.MapPath("docs") + string.Format("\\{0}_watchlist.xml", User.Identity.Name), XmlWriteMode.WriteSchema);
                }
            }
        }

        protected void gvWatchlist_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label l1 = (Label)e.Row.FindControl("lblBOS");
                Label l2 = (Label)e.Row.FindControl("lblSOS");
                Label l3 = (Label)e.Row.FindControl("lblBMsg");
                Label l4 = (Label)e.Row.FindControl("lblSMsg");
                double d1 = Convert.ToDouble(l1.Text);
                double d2 = Convert.ToDouble(l2.Text);
                if (d1 > 10)
                {
                    l1.ForeColor = System.Drawing.Color.Green;
                    l3.Text = "Cold, Ignore";
                    l3.ForeColor = System.Drawing.Color.Green;
                }
                else if (d1 > 4)
                {
                    l1.ForeColor = System.Drawing.Color.Orange;
                    l3.Text = "Warm, Watch";
                    l3.ForeColor = System.Drawing.Color.Orange;
                }
                else
                {
                    l1.ForeColor = System.Drawing.Color.Red;
                    l3.Text = "Hot, Buy Now!";
                    l3.ForeColor = System.Drawing.Color.Red;
                }

                if (d2 > 10)
                {
                    l2.ForeColor = System.Drawing.Color.Green;
                    l4.Text = "Cold, Ignore";
                    l4.ForeColor = System.Drawing.Color.Green;
                }
                else if (d2 > 4)
                {
                    l2.ForeColor = System.Drawing.Color.Orange;
                    l4.Text = "Warm, Watch";
                    l4.ForeColor = System.Drawing.Color.Orange;
                }
                else
                {
                    l2.ForeColor = System.Drawing.Color.Red;
                    l4.Text = "Hot, Sell Now!";
                    l4.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private void fillWatchlist(ref DataSet ds)
        {
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                dr["MktPrice"] = GetSingleQuote(dr["Code"].ToString());
                dr["BuyOffset"] =Math.Round((Convert.ToDouble(dr["MktPrice"]) - Convert.ToDouble(dr["BuyAlert"]))/Convert.ToDouble(dr["BuyAlert"])*100,2);
                dr["SellOffset"] = Math.Round((Convert.ToDouble(dr["SellAlert"]) - Convert.ToDouble(dr["MktPrice"])) / Convert.ToDouble(dr["SellAlert"])*100,2) ;
            }
        }

        private System.Double GetSingleQuote(string strCode)
        {
            WebRequest objWReq = WebRequest.Create(@"http://www.nseindia.com/marketinfo/equities/ajaxGetQuote.jsp?symbol=" + strCode.ToUpper() + "&section=7");


            objWReq.Credentials = CredentialCache.DefaultCredentials;
            WebResponse objRes = objWReq.GetResponse();
            Stream objStream = objRes.GetResponseStream();
            StreamReader objSReader = new StreamReader(objStream);
            string sss = objSReader.ReadToEnd();
            sss = sss.Replace("\n", "");
            string[] arrsss = sss.Split(new char[] { ';' });
            // last price : 14
            // 52WH : 7
            // 52WL : 8
            string sLastPrice;
             
            if (arrsss.Length < 15)
            {

            }
            else
            {
                sLastPrice = arrsss[14];

                double lastPrice;
                if (double.TryParse(sLastPrice, out lastPrice))
                    return lastPrice;
                else
                    return 0;
            }
            return 0;
        }
    }
}

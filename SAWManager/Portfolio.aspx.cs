using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Caching;
using System.Data;
using System.Net;
using System.IO;
using SAWManager.uc;

namespace SAWManager
{
    public partial class Portfolio : BasePage
    {

        CacheItemRemovedCallback OnRemove;
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Label8.Text = ""; 
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            ScripInfo1.OnAddScripClick += new ScripInfo.AddScripClick(ScripInfo1_OnAddScripClick);
            OnRemove = new CacheItemRemovedCallback(RemovedCallback);

            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Portfolio";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Shares;
                ((MasterPage)Master).OnPage = SummaryType.Shares;
                DataSet ds = new DataSet();
                string portfolioFilePath =  Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", User.Identity.Name);

                
                if (Cache["portfolio_"+ User.Identity.Name] == null)
                {
                    if (!File.Exists(portfolioFilePath))
                    {
                        ds.ReadXmlSchema(Server.MapPath("docs") + "\\protfolio.xsd");
                        DataTable dt = ds.Tables[0];
                        dt.Columns.Add("MktPrice", typeof(System.Double));
                        dt.Columns.Add("Gain", typeof(System.Double));
                        Cache.Insert("portfolio_" + User.Identity.Name, ds, new CacheDependency(
                            portfolioFilePath), DateTime.Now.AddHours(1), TimeSpan.Zero);  
                    }
                    else
                    {
                        ds.ReadXml(portfolioFilePath);

                        DataTable dt = ds.Tables[0];
                        dt.Columns.Add("MktPrice", typeof(System.Double));
                        dt.Columns.Add("Gain", typeof(System.Double));
                        fillPortfolio(ref ds);
                        Cache.Insert("portfolio_" + User.Identity.Name, ds, new CacheDependency(
                            portfolioFilePath), DateTime.Now.AddHours(1), TimeSpan.Zero);                           
                                                  
                    }
                }
                else
                {
                    ds = (DataSet)Cache["portfolio_" + User.Identity.Name];
                }

                gvPortfolio.DataSource = ds;
                gvPortfolio.DataBind();
                //Session["portfolio"] = ds;

            }
        }

        void ScripInfo1_OnAddScripClick(object sender, EventArgs e)
        {
            SetCache();
            DataSet ds = (DataSet)Cache["portfolio_" + User.Identity.Name];
            gvPortfolio.DataSource = ds;
            gvPortfolio.DataBind();            
        }

        public void RemovedCallback(String k, Object v, CacheItemRemovedReason r)
        {
            try
            {
                DataSet ds = new DataSet();
                string portfolioFilePath = Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", User.Identity.Name);
                ds.ReadXml(portfolioFilePath);

                DataTable dt = ds.Tables[0];
                dt.Columns.Add("MktPrice", typeof(System.Double));
                dt.Columns.Add("Gain", typeof(System.Double));
                fillPortfolio(ref ds);
                Cache.Insert("portfolio_" + User.Identity.Name, ds, new CacheDependency(
                                portfolioFilePath), DateTime.Now.AddHours(1), TimeSpan.Zero);
            }
            catch (Exception ex)
            {

            }
        }

        private void SetCache()
        {
            if (Cache["portfolio_" + User.Identity.Name] == null)
            {
                DataSet ds = new DataSet();
                string portfolioFilePath = Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", User.Identity.Name);
                ds.ReadXml(portfolioFilePath);

                DataTable dt = ds.Tables[0];
                dt.Columns.Add("MktPrice", typeof(System.Double));
                dt.Columns.Add("Gain", typeof(System.Double));
                fillPortfolio(ref ds);
                Cache.Insert("portfolio_" + User.Identity.Name, ds, new CacheDependency(
                                portfolioFilePath), DateTime.Now.AddHours(1), TimeSpan.Zero);
            }
        }

        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            //WebRequest objWReq = WebRequest.Create(@"http://www.nseindia.com/marketinfo/equities/ajaxGetQuote.jsp?symbol=" + ((MasterPage)Master).SearchString.ToUpper().Trim() + "&section=7");

            //WebRequest objWReq = WebRequest.Create(@"http://www.nseindia.com/marketinfo/companyinfo/companysearch.jsp?cons=" + ((MasterPage)Master).SearchString.ToUpper().Trim() + "&section=7");

            HttpWebRequest objWReq = (HttpWebRequest)WebRequest.Create(@"http://www.nseindia.com/marketinfo/companyinfo/companysearch.jsp?cons=" + ((MasterPage)Master).SearchString.ToUpper().Trim() + "&section=7");
            objWReq.Referer = "http://www.nseindia.com/marketinfo/companyinfo/companysearch.jsp?cons=RCOM&section=7";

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
    "</TR><TR><TD></TD><TD></TD></TR></TABLE>",
    sLastPrice;
            if (arrsss.Length < 15)
            {
                ScripInfo1.ScripInfoTable = "No records found for " + ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.ScripName = ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.LastPrice = -99;
            }
            else
            {
                sLastPrice = arrsss[14];
                ScripInfo1.ScripInfoTable = string.Format(stable, ((MasterPage)Master).SearchString.ToUpper().Trim(), arrsss[14], arrsss[7], arrsss[8]);
                ScripInfo1.ScripName = ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.LastPrice = Convert.ToDouble(arrsss[14]); 
            }
        }        

        private void GetQuote()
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


            string stable = "<TABLE border='1'><TR><TD colspan='2'>{0}</TD></TR><TR><TD>Last Price:</TD>" +
    "<TD>{1}</TD></TR><TR><TD>52 Week High:</TD><TD>{2}</TD></TR><TR><TD>52 Week Low:</TD><TD>{3}</TD>" +
    "</TR><TR><TD></TD><TD></TD></TR></TABLE>";
            if (arrsss.Length < 15)
            {
                ScripInfo1.ScripInfoTable = "No records found for " + ((MasterPage)Master).SearchString.ToUpper().Trim();
            }
            else
            {               
                ScripInfo1.ScripInfoTable = string.Format(stable, ((MasterPage)Master).SearchString.ToUpper().Trim(), arrsss[14], arrsss[7], arrsss[8]);
                ScripInfo1.ScripName = ((MasterPage)Master).SearchString.ToUpper().Trim();
                ScripInfo1.LastPrice = Convert.ToDouble(arrsss[14]);
            }
        }

        private System.Double GetSingleQuote(string strCode)
        {
            try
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

                string stable = "<TABLE border='1'><TR><TD colspan='2'>{0}</TD></TR><TR><TD>Last Price:</TD>" +
        "<TD>{1}</TD></TR><TR><TD>52 Week High:</TD><TD>{2}</TD></TR><TR><TD>52 Week Low:</TD><TD>{3}</TD>" +
        "</TR><TR><TD></TD><TD></TD></TR></TABLE>",
        sLastPrice;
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
            }
            catch (Exception)
            {

                
            }           

            return 0;
        }

        private void fillPortfolio(ref DataSet ds)
        {
            double sumMKP =0 , sumPrice =0 ;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                dr["MktPrice"] = GetSingleQuote(dr["Code"].ToString());
                dr["Gain"] = (Convert.ToDouble(dr["MktPrice"]) -
                    Convert.ToDouble(dr["Price"])) * Convert.ToDouble(dr["Qty"]);
                sumPrice += Convert.ToDouble(dr["Price"]);
                sumMKP += Convert.ToDouble(dr["MktPrice"]);

            }

            ((MasterPage)Master).PortfolioValue = Math.Round(((sumMKP - sumPrice) / sumPrice * 100), 2).ToString();
        }
       
        protected void portfolio_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                double gain;
                if (double.TryParse(e.Row.Cells[4].Text, out gain))
                {
                    if (gain > 0)
                    {
                        e.Row.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        e.Row.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (Page.User.IsInRole("demo"))
            {
                lblMessage.Text = "Demo users do not have this access rights !!!";
            }
            else
            {
                string codes = "";
                foreach (GridViewRow r in gvPortfolio.Rows)
                {
                    CheckBox chk = (CheckBox)r.Cells[5].FindControl("chkDelete");

                    if (chk.Checked)
                    {
                        codes = codes + "'" + r.Cells[0].Text + "',";
                    }
                }
                if (codes.Length > 0)
                {
                    codes = codes.Substring(0, codes.Length - 1);
                    DataSet ds = (DataSet)Cache["portfolio_" + User.Identity.Name];
                    DataRow[] drCheck;
                    drCheck = ds.Tables[0].Select("Code in (" + codes + ")");
                    foreach (DataRow dr in drCheck)
                    {
                        ds.Tables[0].Rows.Remove(dr);
                    }
                    gvPortfolio.DataSource = ds;
                    gvPortfolio.DataBind();
                    //Session["portfolio"] = ds;
                    DataSet dsClone = ds.Copy();
                    dsClone.Tables[0].Columns.Remove("MktPrice");
                    dsClone.Tables[0].Columns.Remove("Gain");
                    dsClone.WriteXml(Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", User.Identity.Name), XmlWriteMode.WriteSchema);
                    dsClone.Dispose();
                    dsClone = null;
                    SetCache();
                    
                }
            }
        }

    }
}
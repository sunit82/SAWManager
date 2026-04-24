using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Net;
using System.IO;

namespace SAWManager.uc
{
    public partial class ScripInfo : System.Web.UI.UserControl
    {         
        public delegate void AddScripClick(object sender, EventArgs e);

        public event AddScripClick OnAddScripClick;

        public double LastPrice
        {            
             
            set 
            { 
                ViewState["LastPrice"] = value;
                if (LastPrice == -99)
                {
                    Panel1.Visible = false;
                    lblMessage.Text = string.Format("No results found for {0}", ScripName);
                }
                else
                {
                    Panel1.Visible = true;
                    txtPriceBuyAlert.Text = "";
                    txtQtySellAlert.Text = "";
                    lblMessage.Text = "Enter Scrip above to get info";
                }
            }
            get
            {
                if (ViewState["LastPrice"] == null)
                    return 0;
                else
                    return Convert.ToDouble(ViewState["LastPrice"]);
            }
        }        

        public string ScripName
        {            
            set 
            { 
                ViewState["ScripName"] = value;                
            }
            get
            {
                if (ViewState["ScripName"] == null)
                    return "";
                else
                    return ViewState["ScripName"].ToString();
            }
        }         
        
        public enum ScripInfoTypes
        {
            PortFolio = 1,
            WatchList
        };

        public ScripInfoTypes ScripInfoType
        {
            get
            {
                if (ViewState["scripInfoType"] == null)
                    return ScripInfoTypes.PortFolio;
                else
                    return (ScripInfoTypes)ViewState["scripInfoType"];
            }
            set 
            { 
                ViewState["scripInfoType"] = value; 
            }
        }
              
        public string ScripInfoTable 
        {
            set 
            { 
                ltScripInfo.Text = value;
                
            }
        }
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!Page.IsPostBack)
            {
                if (ScripInfoType == ScripInfoTypes.PortFolio)
                {
                    lblPriceBuyAlert.Text = "Price:";
                    lblQtySellAlert.Text = "Qty:";
                    btnAdd.Text = "Add to Portfolio";                   
                }
                else
                {
                    lblPriceBuyAlert.Text = "Buy Alert:";
                    lblQtySellAlert.Text = "Sell Alert:";
                    btnAdd.Text = "Add to Watchlist";
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Page.User.IsInRole("demo"))
            {
                lblMessage.Text = "Demo users do not have this access rights !!!";
            }
            else
            {
                if (ScripInfoType == ScripInfoTypes.PortFolio)
                {
                    AddToPortfolio();
                }
                else
                {
                    AddToWatchList();
                }
                OnAddScripClick.Invoke(sender, e);
            }
        }

        private void AddToWatchList()
        {            
            DataSet ds = (DataSet)Session["watchlist"];
            DataRow[] drCheck;
            drCheck = ds.Tables[0].Select("Code='" + ScripName + "'");
            if (drCheck.Length == 0)
            {

                DataRow dr = ds.Tables[0].NewRow();
                dr["Code"] = ScripName.ToUpper();
                dr["BuyAlert"] = Convert.ToInt32(txtPriceBuyAlert.Text.Trim());
                dr["SellAlert"] = Convert.ToInt32(txtQtySellAlert.Text.Trim());
                dr["MktPrice"] = LastPrice;
                dr["BuyOffset"] = Math.Round((Convert.ToDouble(dr["MktPrice"]) - Convert.ToDouble(dr["BuyAlert"])) / Convert.ToDouble(dr["BuyAlert"]) * 100, 2);
                dr["SellOffset"] = Math.Round((Convert.ToDouble(dr["SellAlert"]) - Convert.ToDouble(dr["MktPrice"])) / Convert.ToDouble(dr["SellAlert"]) * 100, 2);

                ds.Tables[0].Rows.Add(dr);
                Session["watchlist"] = ds;

                DataSet dsClone = ds.Copy();
                dsClone.Tables[0].Columns.Remove("MktPrice");
                dsClone.Tables[0].Columns.Remove("BuyOffset");
                dsClone.Tables[0].Columns.Remove("SellOffset");
                dsClone.WriteXml(Server.MapPath("docs") + string.Format("\\{0}_watchlist.xml", Page.User.Identity.Name), XmlWriteMode.WriteSchema);
                txtQtySellAlert.Text = "";
                txtPriceBuyAlert.Text = "";
                Panel1.Visible = false;
            }
            else
            {
                lblMessage.Text = "SCRIP already in WatchList!";
            }
            
            
        }

        private void AddToPortfolio()
        {
            DataSet ds = (DataSet)Cache["portfolio_" + Page.User.Identity.Name];
            DataRow[] drCheck;
            drCheck = ds.Tables[0].Select("Code='" + ScripName + "'");
            if (drCheck.Length == 0)
            {

                DataRow dr = ds.Tables[0].NewRow();
                dr["Code"] = ScripName;
                dr["Price"] = Convert.ToDouble(txtPriceBuyAlert.Text.Trim());
                dr["Qty"] = txtQtySellAlert.Text.Trim();
                dr["MktPrice"] = LastPrice;
                dr["Gain"] = (Convert.ToDouble(dr["MktPrice"]) -
                        Convert.ToDouble(dr["Price"])) * Convert.ToDouble(dr["Qty"]);
                ds.Tables[0].Rows.Add(dr);
                //Cache["portfolio"] = ds;
                DataSet dsClone = ds.Copy();
                dsClone.Tables[0].Columns.Remove("MktPrice");
                dsClone.Tables[0].Columns.Remove("Gain");
                dsClone.WriteXml(Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", Page.User.Identity.Name), XmlWriteMode.WriteSchema);
                txtQtySellAlert.Text = "";
                txtPriceBuyAlert.Text = "";
                Panel1.Visible = false;
            }
            else
            {
                lblMessage.Text = "SCRIP already in portfolio!";
            }            
        }

    }
}
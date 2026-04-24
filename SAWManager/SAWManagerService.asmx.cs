using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Data;
using System.Net;
using System.IO;
using System.Data.SqlClient;
using SAWDAL;
namespace SAWManager
{
    /// <summary>
    /// Summary description for SAWManagerService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    [ScriptService]
    public class SAWManagerService : System.Web.Services.WebService
    {

        [WebMethod]
        public string HelloWorld(string date )
        {
            return "Hello World" + date;
        }

        [WebMethod]
        public string GetCalendarDateTasks(string date, string userid)
        {
            List<SqlParameter> lstParams = new List<SqlParameter>();
            lstParams.Add(new SqlParameter("@selDate", SqlDbType.DateTime2) { Value = Convert.ToDateTime(date) });
            lstParams.Add(new SqlParameter("@UserID", userid));
            DataSet ds = SAWDB.GetDataset("SAW_getCalendarDayTasks", CommandType.StoredProcedure, lstParams);
            string retValue = "";
            string tblCols = "";
            foreach (DataRow dr in ds.Tables[0].Rows)
            {                
                foreach (DataColumn dc in ds.Tables[0].Columns)
                {
                    tblCols += "<td>" + dr[dc].ToString() + "</td>";
                }
                retValue += "<tr class='popUpRow'>" + tblCols + "</tr>";
            }
            retValue = "<table border=0 width='100%'>" + "<tr><td align='right' colspan =" + ds.Tables[0].Columns.Count + 
                "><a href=# onclick='closeMyPopup();'>close</a><td><tr>" +
                retValue + "</table>";
            if(ds.Tables[0].Rows.Count <5)
            {
                for (int i = 0; i < 5 - ds.Tables[0].Rows.Count; i++)
                {
                    retValue += "<br>";
                }
            }
            return retValue;
        }

        [WebMethod]
        public List<PortfolioData> GetPortFolioStats(string userid)
        {
            DataSet ds = new DataSet();
            List<PortfolioData> lstPD = new List<PortfolioData>();
            if (File.Exists(Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", userid)))
            {
                ds.ReadXml(Server.MapPath("docs") + string.Format("\\{0}_portfolio.xml", userid));

                DataTable dt = ds.Tables[0];
                dt.Columns.Add("MktPrice", typeof(System.Double));
                dt.Columns.Add("Gain", typeof(System.Double));
                fillPortfolio(ref ds);
                
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    PortfolioData objPD = new PortfolioData(dr["Code"].ToString(),
                        Convert.ToDouble(dr["MktPrice"]), Convert.ToDouble(dr["Price"]));
                    lstPD.Add(objPD);
                }
                
            }
            return lstPD;
        }

        private void fillPortfolio(ref DataSet ds)
        {
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                dr["MktPrice"] = GetSingleQuote(dr["Code"].ToString());
                dr["Gain"] = (Convert.ToDouble(dr["MktPrice"]) -
                    Convert.ToDouble(dr["Price"])) * Convert.ToDouble(dr["Qty"]);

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

    public class PortfolioData
    {
        public string Code;
        public double MKPrice;
        public double BuyPrice;

        public PortfolioData()
        {
        }
        public PortfolioData(string code, double mkprice, double buyprice)
        {
            Code = code;
            MKPrice = mkprice;
            BuyPrice = buyprice;
        }
    }
}

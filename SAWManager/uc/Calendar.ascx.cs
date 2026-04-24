using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SAWDAL;
using System.Data;
using System.Data.SqlClient;

namespace SAWManager.uc
{
    public partial class Calendar : System.Web.UI.UserControl
    {
        public CalendarTypes CalendarType
        {
            get
            {
                if (ViewState["CalendarType"] == null)
                    return CalendarTypes.Tasks;
                else
                    return (CalendarTypes)ViewState["CalendarType"];
            }
            set
            {
                ViewState["CalendarType"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                DataSet ds = new DataSet();
                List<SqlParameter> lstSP = new List<SqlParameter>();
                lstSP.Add(new SqlParameter("@UserID", Page.User.Identity.Name));
                lstSP.Add(new SqlParameter("@Month", DateTime.Now.Month));
                lstSP.Add(new SqlParameter("@Year", DateTime.Now.Year));
                string spName = "";
                if (CalendarType == CalendarTypes.Tasks)
                    spName = "SAW_getCalendarMonthTasks";
                else if (CalendarType == CalendarTypes.Contacts)
                    spName = "SAW_getCalendarMonthContacts";
                ds = SAWDB.GetDataset(spName, CommandType.StoredProcedure,
                    lstSP);

                Session["CalendarList"] = ds;
                 
            }
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        protected void Calendar1_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            DataSet ds = new DataSet();
            List<SqlParameter> lstSP = new List<SqlParameter>();
            lstSP.Add(new SqlParameter("@UserID", Page.User.Identity.Name));
            lstSP.Add(new SqlParameter("@Month", e.NewDate.Month));
            lstSP.Add(new SqlParameter("@Year", e.NewDate.Year));
            string spName = "";
            if (CalendarType == CalendarTypes.Tasks)
                spName = "SAW_getCalendarMonthTasks";
            else if (CalendarType == CalendarTypes.Contacts)
                spName = "SAW_getCalendarMonthContacts";
            ds = SAWDB.GetDataset(spName, CommandType.StoredProcedure,
                lstSP);             
            Session["CalendarList"] = ds;
        }

        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
        {
            if (Session["CalendarList"] != null)
            {
                DataSet ds = (DataSet)Session["CalendarList"];
                DataRow [] dr = ds.Tables[0].Select("OcTx ='" +e.Day.Date.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture) + "'");

                string names = "";
                foreach (DataRow datarow in dr)
                {
                    names += datarow["Name"].ToString() + ",";
                }

                if (dr.Length>0)
                {
                    e.Cell.Controls.Clear();
                    HyperLink link = new HyperLink();
                    link.Text = e.Day.Date.Day.ToString();
                    link.NavigateUrl = "#";
                    link.Font.Bold = true;
                    if (CalendarType == CalendarTypes.Tasks)
                        link.Attributes.Add("onclick", "return setLyr(this,'myPopup','" + e.Day.Date.ToShortDateString() + "','" + Page.User.Identity.Name + "');");
                    else if (CalendarType == CalendarTypes.Contacts)
                        link.Attributes.Add("onclick", "return setLyrBDays(this,'myPopup','" + names+ "');");
                    e.Cell.Controls.Add(link);
                    e.Day.IsSelectable = true;
                    
                }
                else
                {
                    e.Day.IsSelectable = false;
                }
            }
        }
         
    }
}
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using SAWDAL;

namespace SAWManager
{
    public partial class TaskList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.IsInRole("SAWManager"))
                Response.Redirect("Login.aspx");
            DataSet ds = new DataSet();
            List<SqlParameter> lstSP = new List<SqlParameter>();
            lstSP.Add(new SqlParameter("@UserID", User.Identity.Name));
            ds = SAWDB.GetDataset("SAW_getTasksList", CommandType.StoredProcedure,
                lstSP);
            gvAlerts.DataSource = ds;
            gvAlerts.DataBind();
        }
    }
}

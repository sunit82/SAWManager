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
    public partial class TaskControl : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = "";
            if (!User.IsInRole("SAWManager"))
                Response.Redirect("Login.aspx");
            if (!Page.IsPostBack)
            {
                DataSet ds = new DataSet();
                List<SqlParameter> lstParams = new List<SqlParameter>();
                lstParams.Add(new SqlParameter("@AlertID", "0"));
                lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                ds = SAWDB.GetDataset("SAW_getTasks", CommandType.StoredProcedure, lstParams);
                gvAlerts.DataSource = ds;
                gvAlerts.DataBind();
            }
            
        }
        
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow dvr in gvAlerts.Rows)
            {
                if (dvr.RowType == DataControlRowType.DataRow)
                {
                    RadioButton rb = (RadioButton) dvr.FindControl("rdbEdit");
                    if (rb.Checked)
                    {
                        Response.Redirect("TaskEditor.aspx?edit=" + gvAlerts.DataKeys[dvr.RowIndex].Value.ToString()) ;
                    }
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string strKeys = "";
            foreach (GridViewRow dvr in gvAlerts.Rows)
            {
                if (dvr.RowType == DataControlRowType.DataRow)
                {
                    CheckBox cb = (CheckBox)dvr.FindControl("chkDelete");
                    if (cb.Checked)
                    {
                        if(strKeys == "")
                            strKeys += gvAlerts.DataKeys[dvr.RowIndex].ToString();
                        else
                            strKeys += "," +gvAlerts.DataKeys[dvr.RowIndex].ToString() ;
                    }
                }
            }
            if (strKeys != "")
            {
                List<SqlParameter> lstSQLP = new List<SqlParameter>();
                lstSQLP.Add(new SqlParameter("@AlertIDs", strKeys));
                SAWDB.Excecute("SAW_delTasks", CommandType.StoredProcedure, lstSQLP);
                Label1.Text = "Delete success.";
            }
        }
    }
}

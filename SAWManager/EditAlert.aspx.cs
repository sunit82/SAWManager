using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SAWDAL;
using System.Data;
using System.Data.SqlClient;
 

namespace SAWManager
{
    public partial class EditAlert : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.IsInRole("SAWManager"))
                Response.Redirect("Login.aspx");
            Label6.Text = Context.User.Identity.Name;
            if (!Page.IsPostBack)
            {
                if (Request["edit"] != null)
                {
                    List<SqlParameter> lstParams = new List<SqlParameter>();
                    lstParams.Add(new SqlParameter("@AlertID", Request["edit"]));
                    lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                    DataSet ds = SAWDB.GetDataset("SAW_getTasks", CommandType.StoredProcedure, lstParams);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        txtName.Text = dr["Name"].ToString();
                        txtOccurs.Text = dr["occurs"].ToString();
                        ddlRepeats.SelectedIndex = ddlRepeats.Items.IndexOf(ddlRepeats.Items.FindByValue(dr["Repeats"].ToString()));
                        txtDesc.Text = dr["Description"].ToString();
                        chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]);
                        hdnAlertID.Value = dr["AlertID"].ToString();
                    }
                    else
                    {
                        lblMessage.Text = "Alert is not accessible"; 
                    }
                }
                else
                {
                    hdnAlertID.Value = "0";
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            List<SqlParameter> lstSP = new List<SqlParameter>();
            lstSP.Add(new SqlParameter("@AlertID","0"));
            lstSP.Add(new SqlParameter("@UserID",Context.User.Identity.Name));
            lstSP.Add(new SqlParameter("@Name",txtName.Text.Trim()));
            lstSP.Add(new SqlParameter("@Occurs",txtOccurs.Text.Trim()));
            lstSP.Add(new SqlParameter("@Repeats",ddlRepeats.SelectedValue));
            lstSP.Add(new SqlParameter("@Description",txtDesc.Text.Trim()));
            lstSP.Add(new SqlParameter("@IsActive",chkIsActive.Checked));

            int res = SAWDB.Excecute(
                "SAW_addEditTask",
                CommandType.StoredProcedure,
                lstSP);

            if (res > 0)
            {
                Label6.Text = "Alert saved";
            }
            else
            {
                Label6.Text = "Error";
            }
        }
    }
}

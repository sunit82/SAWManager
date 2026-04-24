using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Specialized;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public partial class EditContacts : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            Label6.Text = "";
            lblMessage.Text = "";
            if (!Page.IsPostBack)
            {
                if (Request["edit"] != null)
                {
                    ((MasterPage)Master).PageTitle = "Edit Contact";
                    ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.Contacts;
                    ((MasterPage)Master).OnPage = SummaryType.Contacts;

                    List<SqlParameter> lstParams = new List<SqlParameter>();
                    lstParams.Add(new SqlParameter("@ContactID", Request["edit"]));
                    lstParams.Add(new SqlParameter("@UserID", User.Identity.Name));
                    DataSet ds = SAWDB.GetDataset("SAW_getContacts", CommandType.StoredProcedure, lstParams);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        txtName.Text = dr["Name"].ToString();
                        txtEmail.Text = dr["Email"].ToString();
                        txtPhone.Text = dr["Phone"].ToString();
                        txtAddress.Text = dr["Address"].ToString();
                        txtNotes.Text = dr["Notes"].ToString();
                        txtDOB.Text = (Convert.IsDBNull(dr["DOB"]))? "" : Convert.ToDateTime(dr["DOB"]).ToShortDateString();
                        hdnContactID.Value = dr["ContactID"].ToString();
                    }
                    else
                    {
                        lblMessage.Text = "Task is not accessible";
                    }
                }
                else
                {
                    ((MasterPage)Master).PageTitle = "Add Contact";
                    hdnContactID.Value = "0";
                }
            }

        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {

        }

        protected void btnSaveContacts_Click(object sender, EventArgs e)
        {
            if (Page.User.IsInRole("demo"))
            {
                lblMessage.Text = "Demo users do not have this access rights !!!";
            }
            else
            {
                List<SqlParameter> lstSP = new List<SqlParameter>();
                if (Request["edit"] != null)
                {
                    lstSP.Add(new SqlParameter("@ContactID", Request["edit"]));
                }
                else
                {
                    lstSP.Add(new SqlParameter("@ContactID", "0"));
                }
                lstSP.Add(new SqlParameter("@UserID", Context.User.Identity.Name));
                lstSP.Add(new SqlParameter("@Name", txtName.Text.Trim()));
                lstSP.Add(new SqlParameter("@Email", txtEmail.Text.Trim()));
                lstSP.Add(new SqlParameter("@Phone", txtPhone.Text.Trim()));
                lstSP.Add(new SqlParameter("@Address", txtAddress.Text.Trim()));
                lstSP.Add(new SqlParameter("@Notes", txtNotes.Text));
                if (string.IsNullOrEmpty(txtDOB.Text.Trim()))
                    lstSP.Add(new SqlParameter("@DOB",  DBNull.Value));
                else
                    lstSP.Add(new SqlParameter("@DOB", txtDOB.Text.Trim()));

                int res = SAWDB.Excecute(
                    "SAW_addEditContacts",
                    CommandType.StoredProcedure,
                    lstSP);

                if (res > 0)
                {
                    Response.Redirect("Contacts.aspx");
                }
                else
                {
                    Label6.Text = "Error Saving Contacts";
                }
            }
        }
    }
}

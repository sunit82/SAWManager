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
using SAWManager.uc;

namespace SAWManager
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Register";
            }
        }

        protected void CreateUser_Click(object sender, EventArgs e)
        {
            List<SqlParameter> lstSP = new List<SqlParameter>();
            lstSP.Add(new SqlParameter("@UserID",((CreateUserWizard)sender).UserName));             

            int res = SAWDB.Excecute(
                "upd_UserInfoPaymentDate",
                CommandType.StoredProcedure,
                lstSP);
        }
    }
}

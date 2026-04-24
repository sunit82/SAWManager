using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;
using System.Collections.Specialized;
using SAWDAL;
using SAWManager.uc;

namespace SAWManager
{
    public partial class PaymentSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request["userid"] != null && Request["transid"] != null)
                {
                    lblUserName.Text = Request["userid"].ToString();

                    List<SqlParameter> lstSP = new List<SqlParameter>();
                    lstSP.Add(new SqlParameter("@UserID", Request["userid"].ToString()));
                    lstSP.Add(new SqlParameter("@PaymentCheckID", Request["transid"].ToString()));
                    lstSP.Add(new SqlParameter("@AppName", "SAWM"));

                    int res = SAWDB.Excecute(
                        "SAW_insPaymentHistory",
                        CommandType.StoredProcedure,
                        lstSP);

                    // aMembershipUser objUsr = Membership.GetUser(Request["userid"].ToString());
                    if (res > 0)
                    {
                        Roles.AddUserToRole(Request["userid"].ToString(), "SAWManager");

                        lblSuccessMessage.Text = "Thank for the successfull payment.<br>" +
                            "You can now login and start using SAWManager. Please share " +
                            "your experience or issues using <a href='ContactUs.aspx'>Contact Us</a>";
                    }
                    else
                    {
                        lblSuccessMessage.Text = "No record updated. Please check your payment.";
                    }

                }
            }
        }
    }
}

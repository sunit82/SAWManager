using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using SAWManager.uc;

namespace SAWManager
{
    public partial class ContactUs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Search objSearch = (Search)Master.FindControl("Search1");
            objSearch.btnSearchClick += new Search.SearchEvent(objSearch_btnSearchClick);
            
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Contact Us";
                ((MasterPage)Master).MenuIndex = (int)PageMenuIndex.ContactUs;
            }
        }
        void objSearch_btnSearchClick(object sender, EventArgs e)
        {
            Response.Redirect("Explorer.aspx?search=" + ((MasterPage)Master).SearchString);
        }
        protected void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                MultiView1.ActiveViewIndex = 1;

                MailMessage objMail = new MailMessage(txtEmail.Text.Trim(), "<contact-email-address>",
                    "SAWM-comment by " + txtName.Text.Trim(), txtComment.Text.Trim());
                SmtpClient objSMTP = new SmtpClient("mail.sawinfotech.com");
                objSMTP.Credentials = new System.Net.NetworkCredential("<smtp-user-name>", "<smtp-password>");
                objSMTP.Send(objMail);
            }
            catch (System.Net.Mail.SmtpException ex)
            {
                MultiView1.ActiveViewIndex = 2;
            }           
        }         
    }
}

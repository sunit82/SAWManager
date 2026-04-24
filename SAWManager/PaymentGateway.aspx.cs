using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SAWManager
{
    public partial class PaymentGateway : BasePage
    {
        protected override void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            if (!User.Identity.IsAuthenticated)
                Response.Redirect("Default.aspx?ReturnUrl=" +
                    VirtualPathUtility.GetFileName(Request.FilePath) +
                    Request.Url.Query);
            if (!Page.IsPostBack)
            {
                ((MasterPage)Master).PageTitle = "Payment Gateway";
                Page.Title = "Payment Gateway";
                lblUserID.Text = Page.User.Identity.Name;
                lblLastPaymentDate.Text = this.PaymentDate;
            }
        }         

        protected void ibPayNow_Click(object sender, ImageClickEventArgs e)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder("") ;
                           
            sb = new System.Text.StringBuilder(@"<form action='https://www.paypal.com/cgi-bin/webscr' method='post'>" + 
                "<input type='hidden' name='cmd' value='_s-xclick'><input type='hidden' name='hosted_button_id' value='ACHXLGKWX5T7W'>" +
                "<input type='image' src='https://www.paypal.com/en_GB/i/btn/btn_paynowCC_LG.gif' border='0' name='submit' alt='PayPal - The safer, easier way to pay online.'>" +
                "<img alt='' border='0' src='https://www.paypal.com/en_GB/i/scr/pixel.gif' width='1' height='1'>" +
                "<input type='hidden' name='rm' value='2' />" +
                "<input type ='hidden' name='return' value='http://" + Request.Url.Host + Page.ResolveUrl("PaymentSuccess.aspx") + "?userid=" + Page.User.Identity.Name + "&transid=" + this.PaymentCheckID + "' />" +
                "</form><script>document.forms[0].submit();</script>");

            Response.Write(sb);
            Response.End();
        }

         
    }
}

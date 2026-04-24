using System;
using System.Collections.Generic;
using System.Web;

namespace SAWManager
{
    public class BasePageAnonymous : System.Web.UI.Page
    {
        // We can handle the common application level using this event as this is the base page for all the pages in the app.
        public void Page_Error(object sender, EventArgs e)
        {                       
            Exception ex = Server.GetLastError();
            Response.Write(" Message: " + ex.Message + "<br><br>" +
                   "Inner Exception: " + ex.InnerException + "<br><br>" +
                   "StackTrace: " + ex.StackTrace);
            Server.ClearError();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SAWManager.uc
{
    public partial class Search : System.Web.UI.UserControl
    {
        public delegate void SearchEvent(object sender,EventArgs e);
        public event SearchEvent btnSearchClick;

        public string SearchString
        {
            get
            {
                return txtSearch.Text.Trim();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            btnSearchClick.Invoke(sender, e);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;

namespace SAWManager.uc
{
    public partial class PageContacts : System.Web.UI.UserControl
    {
        public event CommandEventHandler evtClick;
        string strAlphabets = "ABCDEFGHIJKLMNOPQRSTUVWXYZ *";
        public DataSet DataSource {
            get
            {
                return (DataSet)ViewState["pageContacts"];
            }

            set
            {
                ViewState["pageContacts"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Generate();
        }

        private void Generate()
        {
            StringBuilder sb = new StringBuilder(strAlphabets);
            DataRow[] dr;
            for (int i = 0; i < sb.Length; i++)
            {

                dr = DataSource.Tables[0].Select("Name like'"+ sb[i].ToString() + "%'");
                LinkButton lb = new LinkButton();
                lb.Text = sb[i].ToString();
                lb.Click += new EventHandler(handleLInkClick);
                if (dr.Length > 0 || sb[i].ToString() == "*")
                {
                    lb.Enabled = true;
                }
                else
                {
                    lb.Enabled = false;
                }
                this.Controls.Add(lb);
            }
        }
        public void handleLInkClick(object o, EventArgs e)
        {
            CommandEventArgs arg = new CommandEventArgs("lbAlpha_Click", o);
            evtClick.Invoke(o, arg);
        }

    }
}
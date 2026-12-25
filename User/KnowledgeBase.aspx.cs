using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace desksync.User
{
    public partial class KnowledgeBase : System.Web.UI.Page
    {
        desksync_bl cs;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                filldatalist();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            cs.getcon();
        }

        void filldatalist()
        {
            startcon();
            DataList1.DataSource = cs.select_articles();
            DataList1.DataBind();
        }

        void clear()
        {
            txttitle.Text = "";
            txtcnt.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            startcon();
            cs.insert_article(txttitle.Text, drpcat.SelectedValue, txtcnt.Text, DateTime.Now.ToString("MMM dd, yyyy"));
            clear();
            filldatalist();
        }
    }
}
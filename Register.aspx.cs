using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace desksync
{
    public partial class Register : System.Web.UI.Page
    {
        desksync_bl cs;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
        }

        void startcon()
        {
            cs = new desksync_bl();
            cs.getcon();
        }

        void clear()
        {
            txtnm.Text = "";
            txteml.Text = "";
            txtpwd.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            cs = new desksync_bl();
            cs.getcon();
            cs.insert_user(txtnm.Text, txteml.Text, txtpwd.Text, "User", "General", "uploads/avatars/default.png", "Active");
            clear();
            Response.Redirect("Login.aspx");
        }
    }
}
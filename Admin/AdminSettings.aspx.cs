using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace desksync.Admin
{
    public partial class AdminSettings : System.Web.UI.Page
    {
        desksync_bl cs;

        protected void Page_Load(object sender, EventArgs e)
        {            
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (Session["role"].ToString() != "Admin")
            {
                Response.Redirect("~/Dashboard.aspx");
            }

            if (!IsPostBack)
            {
                fillgrid();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            cs.getcon();
        }

        void fillgrid()
        {
            startcon();
            GridView1.DataSource = cs.select_categories();
            GridView1.DataBind();
        }

        void clear()
        {
            txtcat.Text = "";
            txtdesc.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            startcon();
            cs.insert_category(txtcat.Text, txtdesc.Text);
            clear();
            fillgrid();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_del")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                startcon();
                cs.delete_category(id);
                fillgrid();
            }
        }
    }
}
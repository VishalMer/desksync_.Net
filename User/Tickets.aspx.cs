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
    public partial class Tickets : System.Web.UI.Page
    {
        desksync_bl cs;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                fillgrid();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void fillgrid()
        {
            con = cs.getcon();
            if (Session["role"].ToString() == "User")
            {
                da = new SqlDataAdapter("select * from Tickets_tbl where Ticket_User_Id='" + Session["uid"] + "'", con);
            }
            else
            {
                da = new SqlDataAdapter("select * from Tickets_tbl", con);
            }
            ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            con = cs.getcon();
            string q = "select * from Tickets_tbl where 1=1";
            if (Session["role"].ToString() == "User")
            {
                q = q + " and Ticket_User_Id='" + Session["uid"] + "'";
            }
            if (drpStatus.SelectedValue != "All")
            {
                q = q + " and Status='" + drpStatus.SelectedValue + "'";
            }
            if (drpPriority.SelectedValue != "All")
            {
                q = q + " and Priority='" + drpPriority.SelectedValue + "'";
            }
            da = new SqlDataAdapter(q, con);
            ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_view")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("TicketDetails.aspx?id=" + id);
            }
            else if (e.CommandName == "cmd_del")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                startcon();
                cs.delete_ticket(id);
                fillgrid();
            }
        }
    }
}
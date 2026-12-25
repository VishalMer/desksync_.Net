using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace desksync.Agent
{
    public partial class AgentBoard : System.Web.UI.Page
    {
        desksync_bl cs;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        int aid;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (Session["role"].ToString() == "User")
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
            con = cs.getcon();
        }

        void fillgrid()
        {
            startcon();
            GridView1.DataSource = cs.select_tickets();
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int tid = Convert.ToInt32(e.CommandArgument);
            con = cs.getcon();
            da = new SqlDataAdapter("select User_Id from Users_tbl where Email='" + Session["unm"] + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            aid = Convert.ToInt16(ds.Tables[0].Rows[0][0].ToString());

            if (e.CommandName == "cmd_prog")
            {
                cs.update_ticket_status(tid, "In Progress", aid);
                fillgrid();
            }
            else if (e.CommandName == "cmd_res")
            {
                cs.update_ticket_status(tid, "Resolved", aid);
                fillgrid();
            }
        }
    }
}
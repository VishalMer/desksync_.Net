using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace desksync
{
    public partial class Dashboard : System.Web.UI.Page
    {
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        desksync_bl cs = new desksync_bl();
        private CrystalDecisions.CrystalReports.Engine.ReportDocument cr = new CrystalDecisions.CrystalReports.Engine.ReportDocument();
        static string Crypath = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    filluser();
                    fillcounts();
                    fillgrid();
                }
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void filluser()
        {
            con = cs.getcon();
            da = new SqlDataAdapter("select Name from Users_tbl where Email='" + Session["unm"] + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblWelcome.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            }
        }

        void fillcounts()
        {
            con = cs.getcon();
            string filter = "";
            if (Session["role"].ToString() == "User")
            {
                filter = " where Ticket_User_Id='" + Session["uid"] + "'";
            }

            cmd = new SqlCommand("select count(*) from Tickets_tbl" + filter, con);
            lblTotal.Text = cmd.ExecuteScalar().ToString();

            string andFilter = filter == "" ? " where " : filter + " and ";
            cmd = new SqlCommand("select count(*) from Tickets_tbl" + andFilter + "Status='Open'", con);
            lblOpen.Text = cmd.ExecuteScalar().ToString();

            cmd = new SqlCommand("select count(*) from Tickets_tbl" + andFilter + "Status='In Progress'", con);
            lblProgress.Text = cmd.ExecuteScalar().ToString();

            cmd = new SqlCommand("select count(*) from Tickets_tbl" + andFilter + "Status='Resolved'", con);
            lblResolved.Text = cmd.ExecuteScalar().ToString();
        }

        void fillgrid()
        {
            con = cs.getcon();
            if (Session["role"].ToString() == "User")
            {
                da = new SqlDataAdapter("select top 5 * from Tickets_tbl where Ticket_User_Id='" + Session["uid"] + "' order by Ticket_Id desc", con);
            }
            else
            {
                da = new SqlDataAdapter("select top 5 * from Tickets_tbl order by Ticket_Id desc", con);
            }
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
                Response.Redirect("User/TicketDetails.aspx?id=" + id);
            }
        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            con = cs.getcon();
            da = new SqlDataAdapter("select * from Tickets_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            string s = Server.MapPath("~/tickets.xml");
            ds.WriteXmlSchema(s);

            string path = Server.MapPath("~/Tickets_Report.rpt");
            cr.Load(path);
            cr.SetDataSource(ds.Tables[0]);
            cr.Refresh();
            CrystalReportViewer1.ReportSource = cr;
            cr.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Tickets_Report");
        }
    }
}
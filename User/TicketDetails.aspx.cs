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
    public partial class TicketDetails : System.Web.UI.Page
    {
        desksync_bl cs;
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        string uid;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (Session["role"].ToString() == "User")
            {
                pnlStatus.Visible = false;
            }
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    ViewState["id"] = Request.QueryString["id"];
                    fillticket();
                    fillcomments();
                }
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void fillticket()
        {
            con = cs.getcon();
            ds = cs.select_ticket_byid(Convert.ToInt32(ViewState["id"]));
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblTicketId.Text = ds.Tables[0].Rows[0]["Ticket_Id"].ToString();
                lblSubject.Text = ds.Tables[0].Rows[0]["Subject"].ToString();
                lblDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                lblStatus.Text = ds.Tables[0].Rows[0]["Status"].ToString();
                lblPriority.Text = ds.Tables[0].Rows[0]["Priority"].ToString();
                lblDate.Text = ds.Tables[0].Rows[0]["Created_Date"].ToString();
                drpStatus.SelectedValue = ds.Tables[0].Rows[0]["Status"].ToString();
            }
            if (Session["role"].ToString() == "User" && ds.Tables[0].Rows[0]["Ticket_User_Id"].ToString() != Session["uid"].ToString())
            {
                Response.Redirect("Tickets.aspx");
            }
        }

        void fillcomments()
        {
            con = cs.getcon();
            DataList1.DataSource = cs.select_comments_byticket(Convert.ToInt32(ViewState["id"]));
            DataList1.DataBind();
        }

        protected void btnReply_Click(object sender, EventArgs e)
        {
            if (txtReply.Text != "")
            {
                con = cs.getcon();
                da = new SqlDataAdapter("select User_Id from Users_tbl where Email='" + Session["unm"] + "'", con);
                ds = new DataSet();
                da.Fill(ds);
                uid = ds.Tables[0].Rows[0][0].ToString();

                cs.insert_comment(Convert.ToInt32(ViewState["id"]), Convert.ToInt16(uid), txtReply.Text, DateTime.Now.ToString("MMM dd, yyyy hh:mm tt"));
                txtReply.Text = "";
                fillcomments();
            }
        }

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            startcon();
            cs.update_ticket_status(Convert.ToInt32(ViewState["id"]), drpStatus.SelectedValue, 0);
            fillticket();
        }
    }
}
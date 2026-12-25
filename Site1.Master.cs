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
    public partial class Site1 : System.Web.UI.MasterPage
    {
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        desksync_bl cs = new desksync_bl();

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            else
            {
                con = cs.getcon();
                da = new SqlDataAdapter("select Name, Role from Users_tbl where Email='" + Session["unm"] + "'", con);
                ds = new DataSet();
                da.Fill(ds);


                if (ds.Tables[0].Rows.Count > 0)
                {
                    string nm = ds.Tables[0].Rows[0]["Name"].ToString();
                    lblUserName.Text = nm;
                    lblUserRole.Text = ds.Tables[0].Rows[0]["Role"].ToString();
                    lblAvatar.Text = nm.Substring(0, 1).ToUpper();
                }

                string role = Session["role"].ToString();
                if (role == "User")
                {
                    pnlAgent.Visible = false;
                    pnlAdmin.Visible = false;
                }
                else if (role == "Agent")
                {
                    pnlAgent.Visible = true;
                    pnlAdmin.Visible = false;
                }
                else if (role == "Admin")
                {
                    pnlAgent.Visible = true;
                    pnlAdmin.Visible = true;
                }
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            cs.getcon();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
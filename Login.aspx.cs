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
    public partial class Login : System.Web.UI.Page
    {
        desksync_bl cs = new desksync_bl();
        SqlConnection con;
        SqlCommand cmd;
        DataSet ds;
        SqlDataAdapter da;
        int i;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
        }

        void startcon()
        {
            cs = new desksync_bl();
            cs.getcon();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (txtunm.Text != null && txtpwd.Text != null)
            {
                con = cs.getcon();
                da = new SqlDataAdapter("select * from Users_tbl where Email='" + txtunm.Text + "' AND Password='" + txtpwd.Text + "'", con);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    Session["uid"] = ds.Tables[0].Rows[0]["User_Id"].ToString();
                    Session["unm"] = ds.Tables[0].Rows[0]["Email"].ToString();
                    Session["role"] = ds.Tables[0].Rows[0]["Role"].ToString();
                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Invalid Username and Password')</script>");
                }
            }
        }
    }
}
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
    public partial class Settings : System.Web.UI.Page
    {
        desksync_bl cs;
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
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
                fillprofile();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void fillprofile()
        {
            con = cs.getcon();
            da = new SqlDataAdapter("select * from Users_tbl where Email='" + Session["unm"] + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                txtnm.Text = ds.Tables[0].Rows[0]["Name"].ToString();
                txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            con = cs.getcon();
            if (txtpwd.Text != "")
            {
                cmd = new SqlCommand("update Users_tbl set Name='" + txtnm.Text + "', Department='" + txtdept.Text + "', Password='" + txtpwd.Text + "' where Email='" + Session["unm"] + "'", con);
            }
            else
            {
                cmd = new SqlCommand("update Users_tbl set Name='" + txtnm.Text + "', Department='" + txtdept.Text + "' where Email='" + Session["unm"] + "'", con);
            }
            cmd.ExecuteNonQuery();
            Response.Write("<script>alert('Profile Updated Successfully')</script>");
        }
    }
}
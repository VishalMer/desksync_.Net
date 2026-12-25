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
    public partial class Users : System.Web.UI.Page
    {
        desksync_bl cs;
        DataSet ds;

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
            GridView1.DataSource = cs.select_users();
            GridView1.DataBind();
        }

        void clear()
        {
            txtnm.Text = "";
            txteml.Text = "";
            txtpwd.Text = "";
            txtdept.Text = "";
            Button1.Text = "Save User";
        }

        void filltext()
        {
            startcon();
            ds = cs.select_user_byid(Convert.ToInt16(ViewState["id"]));
            txtnm.Text = ds.Tables[0].Rows[0]["Name"].ToString();
            txteml.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtdept.Text = ds.Tables[0].Rows[0]["Department"].ToString();
            drprole.SelectedValue = ds.Tables[0].Rows[0]["Role"].ToString();
            drpst.SelectedValue = ds.Tables[0].Rows[0]["Status"].ToString();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "cmd_edt")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                ViewState["id"] = id;
                Button1.Text = "Update";
                filltext();
            }
            else if (e.CommandName == "cmd_del")
            {
                int id = Convert.ToInt16(e.CommandArgument);
                startcon();
                cs.delete_user(id);
                fillgrid();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Button1.Text == "Save User")
            {
                startcon();
                cs.insert_user(txtnm.Text, txteml.Text, txtpwd.Text, drprole.SelectedValue, txtdept.Text, "uploads/avatars/default.png", drpst.SelectedValue);
                clear();
                fillgrid();
            }
            else
            {
                startcon();
                cs.update_user(Convert.ToInt16(ViewState["id"]), txtnm.Text, txteml.Text, drprole.SelectedValue, txtdept.Text, drpst.SelectedValue);
                clear();
                fillgrid();
            }
        }
    }
}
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
    public partial class Notifications : System.Web.UI.Page
    {
        desksync_bl cs;
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        int uid;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                filldatalist();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void getuid()
        {
            con = cs.getcon();
            da = new SqlDataAdapter("select User_Id from Users_tbl where Email='" + Session["unm"] + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            uid = Convert.ToInt16(ds.Tables[0].Rows[0][0].ToString());
        }

        void filldatalist()
        {
            getuid();
            DataList1.DataSource = cs.select_notifications(uid);
            DataList1.DataBind();
        }

        protected void btnReadAll_Click(object sender, EventArgs e)
        {
            getuid();
            cmd = new SqlCommand("update Notifications_tbl set Is_Read='Yes' where Notif_User_Id='" + uid + "'", con);
            cmd.ExecuteNonQuery();
            filldatalist();
        }
    }
}
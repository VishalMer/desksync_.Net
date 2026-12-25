using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data.SqlClient;
using System.Data;

namespace desksync.User
{
    public partial class CreateTicket : System.Web.UI.Page
    {
        desksync_bl cs;
        string path, fnm, uid;
        DataSet ds;
        SqlConnection con;
        SqlDataAdapter da;

        protected void Page_Load(object sender, EventArgs e)
        {
            startcon();
            if (Session["unm"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }
            if (!IsPostBack)
            {
                fillcombo();
            }
        }

        void startcon()
        {
            cs = new desksync_bl();
            con = cs.getcon();
        }

        void fillcombo()
        {
            con = cs.getcon();
            da = new SqlDataAdapter("select * from Categories_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                drpcat.Items.Add(ds.Tables[0].Rows[i][1].ToString());
            }
        }

        void imageupload()
        {
            if (flpatt.HasFile)
            {
                path = Path.GetExtension(flpatt.FileName);
                if (path == ".png" || path == ".jpg")
                {
                    fnm = "uploads/attachments/" + flpatt.FileName;
                    flpatt.SaveAs(Server.MapPath("~/" + fnm));
                }
                else
                {
                    Response.Write("<script>alert('Please select .PNG or .JPG File')</script>");
                }
            }
            else
            {
                fnm = "";
            }
        }

        void clear()
        {
            txtsub.Text = "";
            txtdesc.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            con = cs.getcon();
            imageupload();

            // Get logged-in User_Id
            da = new SqlDataAdapter("select User_Id from Users_tbl where Email='" + Session["unm"] + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            uid = ds.Tables[0].Rows[0][0].ToString();

            // Get selected Cat_Id
            int cid = 0;
            if (drpcat.Items.Count > 0)
            {
                da = new SqlDataAdapter("select Cat_Id from Categories_tbl where Cat_Name='" + drpcat.SelectedItem + "'", con);
                ds = new DataSet();
                da.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    cid = Convert.ToInt16(ds.Tables[0].Rows[0][0].ToString());
                }
            }

            cs.insert_ticket(Convert.ToInt16(uid), 0, cid, txtsub.Text, txtdesc.Text, drpprio.SelectedValue, "Open", fnm, DateTime.Now.ToString("MMM dd, yyyy"));
            clear();
            Response.Redirect("Tickets.aspx");
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;

namespace desksync
{
    public class desksync_bl
    {
        SqlConnection con;
        SqlDataAdapter da;
        DataSet ds;
        SqlCommand cmd;

        string s = ConfigurationManager.
            ConnectionStrings["db"].ConnectionString;

        public SqlConnection getcon()
        {
            if (con == null)
            {
                con = new SqlConnection(s);
            }
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            return con;
        }

        // Users
        public void insert_user(string nm, string eml, string pwd, string role, string dept, string avt, string st)
        {
            cmd = new SqlCommand("insert into Users_tbl(Name,Email,Password,Role,Department,Avatar,Status)values('" + nm + "','" + eml + "','" + pwd + "','" + role + "','" + dept + "','" + avt + "','" + st + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_users()
        {
            da = new SqlDataAdapter("select * from Users_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }

        public DataSet select_user_byid(int id)
        {
            da = new SqlDataAdapter("select * from Users_tbl where User_Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }

        public void update_user(int id, string nm, string eml, string role, string dept, string st)
        {
            cmd = new SqlCommand("update Users_tbl set Name='" + nm + "',Email='" + eml + "',Role='" + role + "',Department='" + dept + "',Status='" + st + "' where User_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void delete_user(int id)
        {
            cmd = new SqlCommand("delete from Users_tbl where User_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        // Categories
        public void insert_category(string nm, string desc)
        {
            cmd = new SqlCommand("insert into Categories_tbl(Cat_Name,Cat_Description)values('" + nm + "','" + desc + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_categories()
        {
            da = new SqlDataAdapter("select * from Categories_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }

        public void delete_category(int id)
        {
            cmd = new SqlCommand("delete from Categories_tbl where Cat_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        // Tickets 
        public void insert_ticket(int uid, int aid, int cid, string sub, string desc, string prio, string st, string att, string dt)
        {
            cmd = new SqlCommand("insert into Tickets_tbl(Ticket_User_Id,Ticket_Agent_Id,Ticket_Cat_Id,Subject,Description,Priority,Status,Attachment,Created_Date)values('" + uid + "','" + aid + "','" + cid + "','" + sub + "','" + desc + "','" + prio + "','" + st + "','" + att + "','" + dt + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_tickets()
        {
            da = new SqlDataAdapter("select * from Tickets_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }

        public DataSet select_ticket_byid(int id)
        {
            da = new SqlDataAdapter("select * from Tickets_tbl where Ticket_Id='" + id + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }

        public void update_ticket_status(int id, string st, int aid)
        {
            cmd = new SqlCommand("update Tickets_tbl set Status='" + st + "',Ticket_Agent_Id='" + aid + "' where Ticket_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void delete_ticket(int id)
        {
            cmd = new SqlCommand("delete from Tickets_tbl where Ticket_Id='" + id + "'", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        // Comments 
        public void insert_comment(int tid, int uid, string msg, string dt)
        {
            cmd = new SqlCommand("insert into Comments_tbl(Comment_Ticket_Id,Comment_User_Id,Message,Created_Date)values('" + tid + "','" + uid + "','" + msg + "','" + dt + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_comments_byticket(int tid)
        {
            da = new SqlDataAdapter("select * from Comments_tbl where Comment_Ticket_Id='" + tid + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }


        // Knowledge Base 
        public void insert_article(string ttl, string cat, string cnt, string dt)
        {
            cmd = new SqlCommand("insert into KB_Articles_tbl(Title,Category,Content,Created_Date)values('" + ttl + "','" + cat + "','" + cnt + "','" + dt + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_articles()
        {
            da = new SqlDataAdapter("select * from KB_Articles_tbl", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }


        // Notifications 
        public void insert_notification(int uid, string msg, string isread, string dt)
        {
            cmd = new SqlCommand("insert into Notifications_tbl(Notif_User_Id,Message,Is_Read,Created_Date)values('" + uid + "','" + msg + "','" + isread + "','" + dt + "')", con);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataSet select_notifications(int uid)
        {
            da = new SqlDataAdapter("select * from Notifications_tbl where Notif_User_Id='" + uid + "'", con);
            ds = new DataSet();
            da.Fill(ds);
            con.Close();
            return ds;
        }
    }
}
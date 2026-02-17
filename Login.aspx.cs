using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Project75_JobPortal_220723
{
    public partial class Login : System.Web.UI.Page
    {
     SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowUserType();
            }
        }
        public void ShowUserType()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Login_Proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "USERTYPE");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddlusertype.DataValueField = "usertype_id";
            ddlusertype.DataTextField = "usertype_name";
            ddlusertype.DataSource = dt;
            ddlusertype.DataBind();
            ddlusertype.Items.Insert(0, new ListItem("--Select--","0"));
        }

        public void Clear()
        {   
            ddlusertype.SelectedValue = "0";
            txtemail.Text = "";
            txtpass.Text = "";
            btnlogin.Text = "Login";
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            if (ddlusertype.SelectedValue == "1") 
            {
                //admin
                con.Open();
                //SqlCommand cmd = new SqlCommand("Admin_proc", con);
                SqlCommand cmd = new SqlCommand("Login_Proc", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action","ADMIN");
                cmd.Parameters.AddWithValue("@Login_UserType", ddlusertype.SelectedValue);
                cmd.Parameters.AddWithValue("@Login_Email_id", txtemail.Text);
                cmd.Parameters.AddWithValue("@Login_Password", txtpass.Text);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                con.Close();
                if (dt.Rows.Count > 0)
                {
                    Session["ADMINID"] = dt.Rows[0]["admin_Id"];
                    Response.Redirect("Admin/HomeAdmin.aspx");
                    //lblmsg.Text = "Login Succesfull!!";
                }
                else
                {
                    lblmsg.Text = "Login Failed!!";
                }

            }
            else if(ddlusertype.SelectedValue == "2")
            {
                //jobseeker
                con.Open();
                //SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
                SqlCommand cmd = new SqlCommand("Login_Proc", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "JOBSEEKER");
                cmd.Parameters.AddWithValue("@Login_UserType", ddlusertype.SelectedValue);
                cmd.Parameters.AddWithValue("@Login_Email_id", txtemail.Text);
                cmd.Parameters.AddWithValue("@Login_Password", txtpass.Text);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                con.Close();
                if(dt.Rows.Count > 0)
                {
                    Session["JSID"] = dt.Rows[0]["js_Id"];
                    Response.Redirect("JobSeeker/HomeJobSeeker.aspx");
                    //lblmsg.Text = "Login Succesfull!!";

                }
                else 
                {
                    lblmsg.Text = "Login Failed!!";
                }

            }
            else if( ddlusertype.SelectedValue == "3")
            {
                //jobrecruiter
                con.Open();
                //SqlCommand cmd = new SqlCommand("JobRecruiter_proc", con);
                SqlCommand cmd = new SqlCommand("Login_Proc", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "JOBRECRUITER");
                cmd.Parameters.AddWithValue("@Login_UserType", ddlusertype.SelectedValue);
                cmd.Parameters.AddWithValue("@Login_Email_id", txtemail.Text);
                cmd.Parameters.AddWithValue("@Login_Password", txtpass.Text);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                con.Close();
                if (dt.Rows.Count > 0)
                {
                    Session["JRID"] = dt.Rows[0]["jr_Id"];
                    Response.Redirect("JobRecruiter/HomeJobRecruiter.aspx");
                    //lblmsg.Text = "Login Succesfull!!";
                }
                else
                {
                    lblmsg.Text = "Login Failed!!";
                }
            }
        }
    }
}
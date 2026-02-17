using Project75_JobPortal_220723.JobRecruiter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.Admin
{
    public partial class Manage_JobSeeker : System.Web.UI.Page
    {
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL_2026; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobSeeker();                               //Show();
            }
        }
        public void BindJobSeeker()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Manage_JS");
            cmd.Parameters.AddWithValue("@js_Id", Session["JSID"]);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            GvJobSeeker.DataSource = dt;
            GvJobSeeker.DataBind();
        }
        protected void GvJobSeeker_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "A")
            {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobSeeker_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "StatusChange_JS");
            cmd.Parameters.AddWithValue("@js_Id", e.CommandArgument);
            cmd.ExecuteNonQuery();
            con.Close();
            BindJobSeeker();
            }
            else if(e.CommandName == "R")
            {
                Response.Redirect("../JobSeeker\\JobSeekerRESUME\\" + e.CommandArgument);
            }
        }
    }
}
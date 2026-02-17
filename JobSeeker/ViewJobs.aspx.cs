using Project75_JobPortal_220723.JobRecruiter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Project75_JobPortal_220723.JobSeeker
{
    public partial class ViewJobs : System.Web.UI.Page
    {
    SqlConnection con = new SqlConnection("Data Source=LAPTOP-8E1LD448\\SQLEXPRESS; initial catalog=DB_JOBPORTAL; integrated security=true");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindJobLocation();
                BindJobPost();                              //Show();
            }
        }
        public void BindJobLocation()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "SELECT_JobLocation");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            ddljoblocation.DataValueField = "jl_id";
            ddljoblocation.DataTextField = "jl_name";
            ddljoblocation.DataSource = dt;
            ddljoblocation.DataBind();
            ddljoblocation.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void BindJobPost()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "View_JobPost");
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            GvJobs.DataSource = dt;
            GvJobs.DataBind();
        }

        protected void btnsearch_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("JobPost_proc", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@action", "Search_Job_Location");
            cmd.Parameters.AddWithValue("@jp_Location", ddljoblocation.SelectedValue);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            GvJobs.DataSource = dt;
            GvJobs.DataBind();
        }
    }
}